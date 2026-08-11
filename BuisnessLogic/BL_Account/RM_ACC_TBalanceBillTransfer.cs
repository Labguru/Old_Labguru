using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
namespace BL_Account
{
   
    public class RM_ACC_TBalanceBillTransfer
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand sql_mycommand_detail_information;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varFromSalesPersonEmployeeID,
                int varToSalesPersonEmployeeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                out string varBalanceBillTransferTransactionNumber,
                out int varBalanceBillTransferID,
                out int varBalanceBillTransferReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {

            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer);
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0,
                        varReferenceEntryNumber,
                        varRemark);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_RM_ACC_TBalanceBillTransfer";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@FromSalesPersonEmployeeID", varFromSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@ToSalesPersonEmployeeID", varToSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@BalanceBillTransferTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@BalanceBillTransferTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@BalanceBillTransferID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@BalanceBillTransferID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@BalanceBillTransferReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@BalanceBillTransferReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varBalanceBillTransferTransactionNumber = SQL_MyCommand.Parameters["@BalanceBillTransferTransactionNumber"].Value.ToString();
                varBalanceBillTransferID = Convert.ToInt32(SQL_MyCommand.Parameters["@BalanceBillTransferID"].Value);
                varBalanceBillTransferReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@BalanceBillTransferReferenceID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varBalanceBillTransferID, varBalanceBillTransferReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
               
                if (returnval == 0)
                {
                    returnval = save_detail_information(Session, varBalanceBillTransferReferenceID, varBalanceBillTransferID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    
                    if (returnval == 0 && varAuthorize == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varBalanceBillTransferID, varBalanceBillTransferReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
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
                varBalanceBillTransferTransactionNumber = "";
                varBalanceBillTransferID = 0;
                varBalanceBillTransferReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varBalanceBillTransferTransactionNumber = "";
                varBalanceBillTransferID = 0;
                varBalanceBillTransferReferenceID = 0;

                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }


        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varBalanceBillTransferID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varFromSalesPersonEmployeeID,
                int varToSalesPersonEmployeeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();

                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varBalanceBillTransferID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_RM_ACC_TBalanceBillTransfer";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@BalanceBillTransferID", varBalanceBillTransferID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@FromSalesPersonEmployeeID", varFromSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@ToSalesPersonEmployeeID", varToSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);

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
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varBalanceBillTransferID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0)
                {
                    returnVal = save_detail_information(Session, varReferenceID, varBalanceBillTransferID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varBalanceBillTransferID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
                int varBalanceBillTransferID,
                int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_RM_ACC_TBalanceBillTransfer";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@BalanceBillTransferID", varBalanceBillTransferID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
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
                int varOrganizationLanguageID,
                int varBalanceBillTransferID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varFromSalesPersonEmployeeID,
                int varToSalesPersonEmployeeID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TBalanceBillTransfer";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BalanceBillTransferID", varBalanceBillTransferID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromSalesPersonEmployeeID", varFromSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToSalesPersonEmployeeID", varToSalesPersonEmployeeID);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
           (
                System.Web.SessionState.HttpSessionState Session,
                int varBalanceBillTransferDetailID,
                int varReferenceID,
                int varBalanceBillTransferID,
                int varFromSalesPersonEmployeeID,
                int varOrganizationUnitID,
                int varSalesTerritoryID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                short varRefDocSoftwareSubComponentID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                byte varSituationID,
                out DataSet returnDataSet
               //DataSet varxmlDataSet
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TBalanceBillTransferdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BalanceBillTransferDetailID", varBalanceBillTransferDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BalanceBillTransferID", varBalanceBillTransferID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromSalesPersonEmployeeID", varFromSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryID", varSalesTerritoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocNo", varFromRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocNo", varToRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocDate", varFromRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocDate", varToRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                //if (varxmlDataSet == null)
                //{
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", "");
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
                //}
                //else
                //{
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", varxmlDataSet.GetXml());
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varxmlDataSet.DataSetName);
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varxmlDataSet.Tables[0].TableName);
                //}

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


        public int save_detail_information
           (
               System.Web.SessionState.HttpSessionState Session,
               int varReferenceID,
               int varBalanceBillTransferID,
               DataSet sql_mydataset_detail_information,
               SqlTransaction SQL_MyTran,
               SqlConnection SQL_MyConnection
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < sql_mydataset_detail_information.Tables[0].Rows.Count; i++)
                {   //$$$ check case for delete 
                    if ((Convert.ToBoolean(sql_mydataset_detail_information.Tables[0].Rows[i]["select"]) == false) && (Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["BalanceBillTransferDetailID"]) != 0))
                    {
                        sql_mycommand_detail_information = new SqlCommand();
                        sql_mycommand_detail_information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        sql_mycommand_detail_information.CommandText = "usp_delete_RM_ACC_TBalanceBillTransferdetail";
                        sql_mycommand_detail_information.CommandType = CommandType.StoredProcedure;
                        sql_mycommand_detail_information.Transaction = SQL_MyTran;

                        sql_mycommand_detail_information.Parameters.AddWithValue("@BalanceBillTransferDetailID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["BalanceBillTransferDetailID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@BalanceBillTransferID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["BalanceBillTransferID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["ReferenceID"]));


                        sql_mycommand_detail_information.Connection = SQL_MyConnection;
                        if (sql_mycommand_detail_information.Connection.State == ConnectionState.Closed)
                        {
                            sql_mycommand_detail_information.Connection.Open();
                        }

                        sql_mycommand_detail_information.ExecuteNonQuery();
                    }
                    //$$$ check case for insert
                    if ((Convert.ToBoolean(sql_mydataset_detail_information.Tables[0].Rows[i]["select"]) == true) && (Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["BalanceBillTransferDetailID"]) == 0))
                    {
                        sql_mycommand_detail_information = new SqlCommand();
                        sql_mycommand_detail_information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        sql_mycommand_detail_information.CommandText = "usp_insert_RM_ACC_TBalanceBillTransferdetail";
                        sql_mycommand_detail_information.CommandType = CommandType.StoredProcedure;
                        sql_mycommand_detail_information.Transaction = SQL_MyTran;

                        sql_mycommand_detail_information.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer);
                        sql_mycommand_detail_information.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        sql_mycommand_detail_information.Parameters.AddWithValue("@BalanceBillTransferID", varBalanceBillTransferID);
                        sql_mycommand_detail_information.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(sql_mydataset_detail_information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["RefDocID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["RefDocDetailID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["CustomerID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@CompanyDecision", Convert.ToBoolean(sql_mydataset_detail_information.Tables[0].Rows[i]["CompanyDecision"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(sql_mydataset_detail_information.Tables[0].Rows[i]["CurrencyID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(sql_mydataset_detail_information.Tables[0].Rows[i]["ExchangeRate"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@BalanceAmount", Convert.ToDecimal(sql_mydataset_detail_information.Tables[0].Rows[i]["BalanceAmount"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@RefDocAmount", Convert.ToDecimal(sql_mydataset_detail_information.Tables[0].Rows[i]["RefDocAmount"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@FromEmpCommissionPercentage", Convert.ToDecimal(sql_mydataset_detail_information.Tables[0].Rows[i]["FromEmpCommissionPercentage"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(sql_mydataset_detail_information.Tables[0].Rows[i]["SerialNo"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        sql_mycommand_detail_information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        

                        sql_mycommand_detail_information.Connection = SQL_MyConnection;
                        if (sql_mycommand_detail_information.Connection.State == ConnectionState.Closed)
                        {
                            sql_mycommand_detail_information.Connection.Open();
                        }

                        sql_mycommand_detail_information.ExecuteNonQuery();
                    }

                    if ((Convert.ToBoolean(sql_mydataset_detail_information.Tables[0].Rows[i]["select"]) == true) &&( Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["BalanceBillTransferDetailID"]) != 0))
                    {
                        sql_mycommand_detail_information = new SqlCommand();
                        sql_mycommand_detail_information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        sql_mycommand_detail_information.CommandText = "usp_update_RM_ACC_TBalanceBillTransferdetail";
                        sql_mycommand_detail_information.CommandType = CommandType.StoredProcedure;
                        sql_mycommand_detail_information.Transaction = SQL_MyTran;

                        sql_mycommand_detail_information.Parameters.AddWithValue("@BalanceBillTransferDetailID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["BalanceBillTransferDetailID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(sql_mydataset_detail_information.Tables[0].Rows[i]["ReferenceID"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@CompanyDecision", Convert.ToBoolean(sql_mydataset_detail_information.Tables[0].Rows[i]["CompanyDecision"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@BalanceAmount", Convert.ToDecimal(sql_mydataset_detail_information.Tables[0].Rows[i]["BalanceAmount"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@FromEmpCommissionPercentage", Convert.ToDecimal(sql_mydataset_detail_information.Tables[0].Rows[i]["FromEmpCommissionPercentage"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(sql_mydataset_detail_information.Tables[0].Rows[i]["SerialNo"]));
                        sql_mycommand_detail_information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        sql_mycommand_detail_information.Connection = SQL_MyConnection;
                        if (sql_mycommand_detail_information.Connection.State == ConnectionState.Closed)
                        {
                            sql_mycommand_detail_information.Connection.Open();
                        }

                        sql_mycommand_detail_information.ExecuteNonQuery();

                    }
                }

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
                objLogin_Information = null;
            }
            return returnval;
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
             (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                int varOrganizationUnitID,
                int varBalanceBillTransferID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                int varEmployeeID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TBalanceBillTransfer_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BalanceBillTransferID", varBalanceBillTransferID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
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

        public byte check_RM_ACC_TBalanceBillTransfer
           (int varFromSalesPersonEmployeeID,
            DateTime varTransactionDate,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            int varSituationID

           )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.Parameters.AddWithValue("@FromSalesPersonEmployeeID", varFromSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_RM_ACC_TBalanceBillTransfer] ( @FromSalesPersonEmployeeID, @TransactionDate, @RefDocSoftwaresubcomponentID, @RefDocID, @RefDocReferenceID,@RefDocDetailID, @SituationID)";
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_RM_ACC_TBalanceBillTransfer] (" + varFromSalesPersonEmployeeID + ",'" +  varTransactionDate + "'," + varRefDocSoftwaresubcomponentID + "," + varRefDocID + "," + varRefDocReferenceID + "," + varSituationID + ")";
                return Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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
