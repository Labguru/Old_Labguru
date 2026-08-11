//CHANGED BY VIKRAM
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_SalesDistribution
{
    public class SD_TCustomerInquiry
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;
        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                byte varStatusID,
                int varSalesPersonEmployeeID,
                int varCustomerBranchID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                string varContactPerson,
                string varCustomerReferenceNo,
                DateTime varCustomerReferenceDate,
                DateTime varCustomerInquiryValidTill,
                byte varCurrencyID,
                byte varCrosscorrespondencemodeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                int varAddressClassID,
                int varcontactClassID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_AddressContactDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
            //DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
            //DataSet SQL_MyDataSet_ItemAttribute_Information,
                bool varAuthorize,
                out string varCustomerInquiryTransactionNumber,
                out int varCustomerInquiryID,
                out int varCustomerInquiryReferenceID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;
            varCustomerInquiryID = 0;
            varCustomerInquiryReferenceID = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 0, 0, 
                        varReferenceEntryNumber, 
                        varRemark,
                        varCustomerReferenceNo,
                        varCustomer,
                        varContactPerson);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varCustomerReferenceNo = arr[2].ToString();
                    varCustomer = arr[3].ToString();
                    varContactPerson = arr[4].ToString();
                }


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_SD_TCustomerInquiry";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerReferenceNo", varCustomerReferenceNo);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerReferenceDate", varCustomerReferenceDate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerInquiryValidTill", varCustomerInquiryValidTill);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@CrosscorrespondencemodeID", varCrosscorrespondencemodeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerInquiryTransactionNumber", SqlDbType.VarChar, 15));
                SQL_MyCommand.Parameters["@CustomerInquiryTransactionNumber"].Direction = ParameterDirection.Output;

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerInquiryID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CustomerInquiryID"].Direction = ParameterDirection.Output;
                //New Added Code//

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerInquiryReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CustomerInquiryReferenceID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varCustomerInquiryTransactionNumber = SQL_MyCommand.Parameters["@CustomerInquiryTransactionNumber"].Value.ToString();
                varCustomerInquiryID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerInquiryID"].Value);
                varCustomerInquiryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerInquiryReferenceID"].Value);



                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 0, varCustomerInquiryID, varCustomerInquiryReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0 && SQL_MyDataSet_AddressContactDetail_Information != null)
                {
                    if (returnval == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varAddressClassID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 1.ToString(), varAddressClassID, varCustomerInquiryID, varCustomerInquiryReferenceID, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (returnval == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varcontactClassID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 1.ToString(), varcontactClassID, varCustomerInquiryID, varCustomerInquiryReferenceID, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }

                }
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varCustomerInquiryID, varCustomerInquiryReferenceID, varTransactionDate, SQL_MyDataSet_Detail_Information, SQL_MyTran, true, SQL_MyCommand.Connection);

                    if (varAuthorize == true)
                    {
                        returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, varCustomerInquiryID, varCustomerInquiryReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }


                //if (returnval == 0 && SQL_MyDataSet_ClassManagementLanguage_Information != null)
                //{
                //    if (returnval == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varAddressClassID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //    {
                //        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 1.ToString(), varAddressClassID, varCustomerInquiryID, varCustomerInquiryReferenceID, SQL_MyDataSet_ClassManagementLanguage_Information, SQL_MyTran);
                //    }
                //}

                //if (returnval == 0 && SQL_MyDataSet_ClassManagementLanguage_Information != null)
                //{
                //    if (returnval == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //    {
                //        returnval = BL_Common.MultiLanguage.Save_Other_Language_Information_AddressContact(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, varCustomerInquiryID, varCustomerInquiryReferenceID, (SQL_MyDataSet_ClassManagementLanguage_Information == null ? SQL_MyDataSet_AddressContactDetail_Information.Tables[0] : SQL_MyDataSet_ClassManagementLanguage_Information.Tables[0]), SQL_MyTran);
                //    }
                //}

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
                varCustomerInquiryTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varCustomerInquiryTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnval;
        }


        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCustomerInquiryID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varSalesPersonEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                string varContactPerson,
                int varCustomerBranchID,
                string varCustomerReferenceNo,
                DateTime varCustomerReferenceDate,
                DateTime varCustomerInquiryValidTill,
                byte varCurrencyID,
                byte varCrosscorrespondencemodeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                int varAddressClassID,
                int varcontactClassID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_AddressContactDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, varCustomerInquiryID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark,
                        varCustomerReferenceNo,
                        varCustomer,
                        varContactPerson);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varCustomerReferenceNo = arr[2].ToString();
                    varCustomer = arr[3].ToString();
                    varContactPerson = arr[4].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_SD_TCustomerInquiry";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@CustomerInquiryID", varCustomerInquiryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerReferenceNo", varCustomerReferenceNo);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerReferenceDate", varCustomerReferenceDate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerInquiryValidTill", varCustomerInquiryValidTill);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@CrosscorrespondencemodeID", varCrosscorrespondencemodeID);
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


                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 0, varCustomerInquiryID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0 && SQL_MyDataSet_AddressContactDetail_Information != null)
                {
                    if (returnVal == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varAddressClassID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 1.ToString(), varAddressClassID, varCustomerInquiryID, varReferenceID, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (returnVal == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varcontactClassID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 1.ToString(), varcontactClassID, varCustomerInquiryID, varReferenceID, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }

                }

                if (returnVal == 0)
                {

                    returnVal = Save_Detail_Information(Session, varCustomerInquiryID, varReferenceID, varTransactionDate, SQL_MyDataSet_Detail_Information, SQL_MyTran, true, SQL_MyCommand.Connection);
                }


                if (varAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, varCustomerInquiryID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete(int varCustomerInquiryID, int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_SD_TCustomerInquiry";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@CustomerInquiryID", varCustomerInquiryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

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
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varCustomerInquiryID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                int varSalesOrganizationID,
                byte varStatusID,
                int varSalesPersonEmployeeID,
                int varCustomerBranchID,
                DateTime varEntryDate,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                string varContactPerson,
                string varCustomerReferenceNo,
                DateTime varCustomerReferenceDate,
                DateTime varCustomerInquiryValidTill,
                byte varCurrencyID,
                byte varCrosscorrespondencemodeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_TCustomerInquiry";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInquiryID", varCustomerInquiryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerReferenceNo", varCustomerReferenceNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerReferenceDate", varCustomerReferenceDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInquiryValidTill", varCustomerInquiryValidTill);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CrosscorrespondencemodeID", varCrosscorrespondencemodeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);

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
            int varCustomerInquiryDetailID,
            int varReferenceID,
            int varCustomerInquiryID
          )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_TCustomerInquiryDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInquiryDetailID", varCustomerInquiryDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInquiryID", varCustomerInquiryID);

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

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCustomerInquiryID,
                int varReferenceID,
                DateTime varTransactionDate,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                bool varInsertOnly,
                SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;
            string varRemark = "";
            string varRemark1 = "";
            int varCustomerInquiryDetailID = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    }

                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInquiryDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_SD_TCustomerInquirydetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerInquiryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInquiryDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerInquiryID", varCustomerInquiryID);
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
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                        {
                            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInquiryDetailID"].ToString()) == 0)
                                    && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_SD_TCustomerInquirydetail";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerInquiryID", varCustomerInquiryID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EnquiredUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EnquiredUnits"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"] == DBNull.Value ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"])));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


                                SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@CustomerInquiryDetailID", SqlDbType.Int));
                                SQL_MyCommand_DetailInformation.Parameters["@CustomerInquiryDetailID"].Direction = ParameterDirection.Output;

                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                                varCustomerInquiryDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@CustomerInquiryDetailID"].Value);


                                //if (SQL_MyDataSet_ItemAttribute_Information != null && returnVal == 0)
                                //{
                                // //   returnVal = BL_General.MM_Common_ItemAttribute.Save_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString(), (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, varCustomerInquiryDetailID, varReferenceID, SQL_MyDataSet_ItemAttribute_Information, varTransactionDate, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), true, SQL_MyTran);
                                //}

                            }
                            //$$$ Check case for update
                            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInquiryDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_update_SD_TCustomerInquirydetail";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerInquiryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInquiryDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EnquiredUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EnquiredUnits"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"] == DBNull.Value ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"])));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"].ToString() == "" ? Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"])));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }
                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                                //if (SQL_MyDataSet_ItemAttribute_Information != null && returnVal == 0)
                                //{
                                ////    returnVal = BL_General.MM_Common_ItemAttribute.Save_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString(), (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInquiryDetailID"]), Convert.ToInt32(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"])), SQL_MyDataSet_ItemAttribute_Information, varTransactionDate, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), false, SQL_MyTran);
                                //}

                                varCustomerInquiryDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInquiryDetailID"]);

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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }
        public int Save_SchedulingDetail_Information
       (
            System.Web.SessionState.HttpSessionState Session,
            int varCustomerInquiryDetailID,
            int varReferenceID,
            short varSerialNo,
            DataSet SQL_MyDataSet_SchedulingDetail_Information,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow[] My_DataRow;

                My_DataRow = SQL_MyDataSet_SchedulingDetail_Information.Tables[1].Select("DetailSerialNo = " + varSerialNo);

                for (int j = 0; j < My_DataRow.Length; j++)
                {
                    if ((Convert.ToBoolean(My_DataRow[j]["Delete"]) == false) && (Convert.ToInt32(My_DataRow[j]["ModuleDetailID"].ToString()) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_Common_mscheduling";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varCustomerInquiryDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(My_DataRow[j]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", My_DataRow[j]["CustomerBranchID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetQuantity", Convert.ToDecimal(My_DataRow[j]["NetQuantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScheduleDate", Convert.ToDateTime(My_DataRow[j]["ScheduleDate"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }
        public DataSet Search_CostCenter_Scheduling_GroupTCDDetail_Information
         (
            System.Web.SessionState.HttpSessionState Session,
            int varModuleID,
            int varModuleReferenceID,
            bool varIncludeTCDDetail,
            int varGroupTCDID

             )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_common_costcenter_schedule_tcd_detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeTCDDetail", varIncludeTCDDetail);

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

        public int Save_Common_Admin_AdddressContactClassDetailInformation
          (
            System.Web.SessionState.HttpSessionState Session,
              short varSerialNo,
              int varClassManagementID,
              int varModuleID,
              int varModuleReferenceID,
              DataSet SQL_MyDataSet_AddressContactDetail_Information,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

            if (SQL_MyDataSet_AddressContactDetail_Information.Tables.Contains(varSerialNo.ToString()) == true)
            {
                SqlCommand SQL_MyCommand_DetailInformation;
                DataRow[] My_DataRow;
                My_DataRow = SQL_MyDataSet_AddressContactDetail_Information.Tables[varSerialNo.ToString()].Select(("ClassManagementID = " + varClassManagementID + "and SerialNo =" + varSerialNo));

                try
                {
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    for (int i = 0; i < My_DataRow.Length; i++)
                    {   //$$$ Check case for delete 
                        {

                            if ((Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"].ToString()) != 0))
                            {
                                if (My_DataRow[i]["AttributeValidRangeID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType && My_DataRow[i]["CharValue"].ToString() == "" && My_DataRow[i]["CharValue1"].ToString() == "" && My_DataRow[i]["NumberValue"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType && My_DataRow[i]["DateValue"].ToString() == objLogin_Information.NullDate.ToString())
                                {
                                    SQL_MyCommand_DetailInformation = new SqlCommand();
                                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Admin_mclassdetailInformation";
                                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"])); ;
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);

                                    SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                    {
                                        SQL_MyCommand_DetailInformation.Connection.Open();
                                    }

                                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                                }
                            }
                            if ((Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"].ToString()) == 0))
                            {
                                if (My_DataRow[i]["AttributeValidRangeID"].ToString() != My_DataRow[i]["AttributeValidRangeID_Old"].ToString() || My_DataRow[i]["CharValue"].ToString() != My_DataRow[i]["CharValue_Old"].ToString() || My_DataRow[i]["CharValue1"].ToString() != My_DataRow[i]["CharValue1_Old"].ToString() || Convert.ToInt32(My_DataRow[i]["NumberValue"]) != Convert.ToInt32(My_DataRow[i]["NumberValue_Old"]) || My_DataRow[i]["DateValue"].ToString() != My_DataRow[i]["DateValue_Old"].ToString())
                                {
                                    SQL_MyCommand_DetailInformation = new SqlCommand();
                                    SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_mclassdetailInformation";
                                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(My_DataRow[i]["InfoTypeID"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", Convert.ToInt32(My_DataRow[i]["ClassManagementID"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(My_DataRow[i]["AttributeFormatTypeID"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", My_DataRow[i]["ValidRange"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(My_DataRow[i]["ClassAttributeID"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", My_DataRow[i]["AttributeValidRangeID"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", My_DataRow[i]["CharValue"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateValue", Convert.ToDateTime(My_DataRow[i]["DateValue"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberValue", Convert.ToDecimal(My_DataRow[i]["NumberValue"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue1", My_DataRow[i]["CharValue1"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                                    SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                    {
                                        SQL_MyCommand_DetailInformation.Connection.Open();
                                    }

                                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                                }
                            }
                            //$$$ Check case for update
                            if ((Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"].ToString()) != 0))
                            {
                                if (My_DataRow[i]["AttributeValidRangeID"].ToString() != My_DataRow[i]["AttributeValidRangeID_Old"].ToString() || My_DataRow[i]["CharValue"].ToString() != My_DataRow[i]["CharValue_Old"].ToString() || My_DataRow[i]["CharValue1"].ToString() != My_DataRow[i]["CharValue1_Old"].ToString() || Convert.ToInt32(My_DataRow[i]["NumberValue"]) != Convert.ToInt32(My_DataRow[i]["NumberValue_Old"]) || My_DataRow[i]["DateValue"].ToString() != My_DataRow[i]["DateValue_Old"].ToString())
                                {
                                    SQL_MyCommand_DetailInformation = new SqlCommand();
                                    SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_mclassdetailInformation";
                                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"])); ;
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToInt32(My_DataRow[i]["InfoTypeID"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(My_DataRow[i]["AttributeFormatTypeID"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", My_DataRow[i]["ValidRange"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(My_DataRow[i]["ClassAttributeID"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", My_DataRow[i]["AttributeValidRangeID"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", My_DataRow[i]["CharValue"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateValue", Convert.ToDateTime(My_DataRow[i]["DateValue"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberValue", Convert.ToDecimal(My_DataRow[i]["NumberValue"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue1", My_DataRow[i]["CharValue1"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                                    SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                    {
                                        SQL_MyCommand_DetailInformation.Connection.Open();
                                    }
                                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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
                finally
                {
                    objLogin_Information = null;
                }
            }

            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varReferenceID,
                int varCustomerInquiryID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_sd_tcustomerinquiry_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInquiryID", varCustomerInquiryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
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

    }
}
