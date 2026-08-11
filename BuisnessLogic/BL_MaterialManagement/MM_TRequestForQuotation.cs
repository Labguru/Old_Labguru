using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_MaterialManagement
{
    public class MM_TRequestForQuotation
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
           (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,                
                int varCompanyID,
                int varOrganizationUnitID,
                byte varStatusID,
                short varRFQTypeUsageSSCID,
                int varNumberingsystemID,
                string varTransactionnumber,
                byte varAmendmentNo,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRequestTrackingNumber,
                DateTime varRFQCloseDate,
                int varPurchasingOrganizationID,
                byte varCurrencyID,
                string varRemark,                
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_ItemDetail_Information,
                DataSet SQL_MyDataSet_SupplierDetail_Information,
                DataSet SQL_MyDataSet_AddressContactDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                bool varAuthorize,
                bool varAmmend,
                out string varTransactionCode,
                out int varRFQID,
                out int varRFQReferenceID
            )
        {
            int returnval = 0;
            varRFQID = 0;
            varRFQReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0, varReferenceEntryNumber, varRequestTrackingNumber, varRemark);
                    varReferenceEntryNumber= arr[0].ToString();
                    varRequestTrackingNumber = arr[1].ToString();
                    varRemark = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_TRequestForQuotation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@RFQTypeUsageSSCID", varRFQTypeUsageSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@RequestTrackingNumber", varRequestTrackingNumber);
                SQL_MyCommand.Parameters.AddWithValue("@RFQCloseDate", varRFQCloseDate);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@RFQTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@RFQTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@RFQID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@RFQID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@RFQReferenceID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@RFQReferenceID"].Direction = ParameterDirection.Output;
                //               
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();

                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();

                varTransactionCode = SQL_MyCommand.Parameters["@RFQTransactionNumber"].Value.ToString();
                varRFQID = Convert.ToInt32(SQL_MyCommand.Parameters["@RFQID"].Value);
                varRFQReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@RFQReferenceID"].Value);

                //New Added Code//
                returnval = Save_SupplierDetail_Information(Session, varSoftwareSubComponentID, varRFQID, varRFQReferenceID, SQL_MyDataSet_SupplierDetail_Information, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyTran, varAmmend, SQL_MyCommand.Connection);

                if (returnval == 0)
                {
                    returnval = Save_ItemDetail_Information(Session, varSoftwareSubComponentID, varRFQID, varRFQReferenceID, varTransactiondate, SQL_MyDataSet_ItemDetail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyTran, varAmmend, SQL_MyCommand.Connection);
                }
                
                if (returnval == 0 && varAmmend == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varRFQID, varRFQReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnval = 0;
                    }
                    else
                    {
                        returnval = -1;
                    }
                }

                if (returnval == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varRFQID, varRFQReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnval = 0;
                    }
                    else
                    {
                        returnval = -1;
                    }
                }
                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varTransactionCode = "";
                varRFQID = 0;
                varRFQReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varTransactionCode = "";
                varRFQID = 0;
                varRFQReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }

        public int Update
            (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,                 
                int varRFQID, 
                int varReferenceID,   
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varAmendmentNo,
                string varRequestTrackingNumber,
                DateTime varRFQCloseDate,
                int varPurchasingOrganizationID,
                byte varCurrencyID,
                string varRemark,                
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_ItemDetail_Information,
                DataSet SQL_MyDataSet_SupplierDetail_Information,
                DataSet SQL_MyDataSet_AddressContactDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                bool varAuthorize
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varRFQID, varReferenceID, varReferenceEntryNumber,varRequestTrackingNumber,varRemark);
                    varReferenceEntryNumber= arr[0].ToString();
                    varRequestTrackingNumber = arr[1].ToString();
                    varRemark = arr[2].ToString();

                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_TRequestForQuotation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@RFQID", varRFQID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@RequestTrackingNumber", varRequestTrackingNumber);
                SQL_MyCommand.Parameters.AddWithValue("@RFQCloseDate", varRFQCloseDate);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();

                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                returnVal = Save_SupplierDetail_Information(Session, varSoftwareSubComponentID, varRFQID, varReferenceID, SQL_MyDataSet_SupplierDetail_Information, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyTran, false, SQL_MyCommand.Connection);

                if (returnVal == 0)
                {
                    returnVal = Save_ItemDetail_Information(Session, varSoftwareSubComponentID, varRFQID, varReferenceID, varTransactiondate, SQL_MyDataSet_ItemDetail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyTran, false, SQL_MyCommand.Connection);
                }
                

                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varRFQID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnVal = 0;
                    }
                    else
                    {
                        returnVal = -1;
                    }
                }
                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }

            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete
            (
                int varRFQID,
                int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_TRequestForQuotation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@RFQID", varRFQID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,                
                int varRFQID,                
                byte varStatusID,
                short varRFQTypeUsageSSCID,
                int varNumberingsystemID,
                string varTransactionnumber,
                byte varAmendmentNo,
                bool varAmendmentNoWise,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRequestTrackingNumber,
                DateTime varRFQCloseDate,
                int varPurchasingOrganizationID,
                byte varCurrencyID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TRequestForQuotation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQID", varRFQID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQTypeUsageSSCID", varRFQTypeUsageSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequestTrackingNumber", varRequestTrackingNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQCloseDate", varRFQCloseDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShortCloseReasonUserDefineTypeID", varShortCloseReasonUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentWise", varAmendmentNoWise);


                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch 
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }

        }

        public DataSet Search_Detail_Information
             (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,                
                int varRFQSupplierDetailID,
                int varReferenceID,
                int varRFQID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TRequestForQuotation_supplierdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQSupplierDetailID", varRFQSupplierDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQID", varRFQID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {
                returnDataSet = null;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public DataSet Search_ItemDetail_Information
             (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,                
                int varRFQDetailID,
                int varReferenceID,
                int varRFQID,
                int varPurchasingOrganizationID,
                short varRefDocSoftwareSubComponentID,                
                int varOrganizationUnitID,
                //int varRefDocReferenceID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                int varItemID

            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {

                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_trequestforquotationdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQDetailID", varRFQDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQID", varRFQID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocNo", varFromRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocNo", varToRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocDate", varFromRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocDate", varToRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);


                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {
                returnDataSet = null;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public int Save_SupplierDetail_Information
            (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,
                int varRFQID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_AddressContactDetail_Information,
                SqlTransaction SQL_MyTran,
                bool varVersion,
                SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            int RFQSupplierDetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQSupplierDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varVersion == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_TRequestForQuotation_supplierdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQSupplierDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQSupplierDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQID", varRFQID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQSupplierDetailID"].ToString()) == 0 || varVersion == true) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TRequestForQuotation_supplierdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQID", varRFQID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OnetimeRegularID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OnetimeRegularID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierName", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierName"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierName1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierName1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayTermID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayTermID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@RFQSupplierDetailID", SqlDbType.Int, 20));
                        SQL_MyCommand_DetailInformation.Parameters["@RFQSupplierDetailID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        RFQSupplierDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@RFQSupplierDetailID"].Value);

                        if (SQL_MyDataSet_AddressContactDetail_Information != null)
                        {
                            if (returnVal == 0 && Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OnetimeRegularID"]) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"]), RFQSupplierDetailID, varReferenceID, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                            }
                        }
                    }

                    //$$$ Check case for update
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQSupplierDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQSupplierDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)) && varVersion == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_TRequestForQuotation_supplierdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQSupplierDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQSupplierDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQID", varRFQID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OnetimeRegularID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OnetimeRegularID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierName", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierName"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierName1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierName1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayTermID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayTermID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        RFQSupplierDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQSupplierDetailID"]);

                        if (SQL_MyDataSet_AddressContactDetail_Information != null)
                        {
                            if (returnVal == 0 && Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OnetimeRegularID"]) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"]), RFQSupplierDetailID, varReferenceID, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                            }
                        }
                    }

                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }


        public int Save_ItemDetail_Information
           (
               System.Web.SessionState.HttpSessionState Session, 
               short varSoftwareSubComponentID,
               int varRFQID,
               int varReferenceID,
               DateTime varTransactionDate,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_ItemAttribute_Information,
               SqlTransaction SQL_MyTran,
               bool varVersion,
               SqlConnection SQL_MyConnection 
           )
        {
            int returnVal = 0;
            int varRFQDetailID = 0;
            string varRemark = "";
            string varRemark1 = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        //SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryReceiptDetailID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]), Convert.ToInt16(i), SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    }

                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varVersion == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_trequestforquotationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQID", varRFQID);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQDetailID"].ToString()) == 0 || varVersion == true) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_trequestforquotationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQID", varRFQID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestedUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestedUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaxRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaxRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingCompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingCompanyID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingOrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingOrganizationUnitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingWareHouseID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingWareHouseID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@RFQDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@RFQDetailID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varRFQDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@RFQDetailID"].Value);

                        if (SQL_MyDataSet_ItemAttribute_Information != null && returnVal == 0)
                        {
                            returnVal = BL_General.MM_Common_ItemAttribute.Save_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString(), varSoftwareSubComponentID, varRFQDetailID, varReferenceID, SQL_MyDataSet_ItemAttribute_Information, varTransactionDate, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), true, SQL_MyTran);
                        }
                    }

                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)) && varVersion == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_trequestforquotationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RFQDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestedUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestedUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaxRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaxRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingCompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingCompanyID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingOrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingOrganizationUnitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingWareHouseID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingWareHouseID"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        if (SQL_MyDataSet_ItemAttribute_Information != null && returnVal == 0)
                        {
                            returnVal = BL_General.MM_Common_ItemAttribute.Save_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RFQDetailID"]), Convert.ToInt32(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"])), SQL_MyDataSet_ItemAttribute_Information, varTransactionDate, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), false, SQL_MyTran);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }
       

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
             (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                 int varCompanyID,
                 int varOrganizationUnitID,
                 int varPurchasingOrganizationID,                 
                 short varRFQTypeID,
                 int varRFQID,
                 byte varStatusID,
                 string varTransactionnumber,
                 byte varSituationID,
                 out SqlDataAdapter returnDataAdapter,
                 out DataSet returnDataSet
             )
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_trequestforquotation_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQTypeID", varRFQTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQID", varRFQID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                //<< New code for search component .......

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                //>>

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value = objLogin_Information.NullDate;
                    returnDataAdapter = SQL_MyDataAdapter;
                    SQL_MyDataAdapter.Fill(returnDataSet);

                    if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                    else
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch 
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }



        public bool Check_MM_TRequstForQuotation(
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            byte varSituationID
          )
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_trequestforquotation](" + varRefDocSoftwaresubcomponentID + ",'" + varRefDocID + "','" + varRefDocReferenceID + "','" + varRefDocDetailID + "'," + varSituationID + ")";
                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }




    }
}
