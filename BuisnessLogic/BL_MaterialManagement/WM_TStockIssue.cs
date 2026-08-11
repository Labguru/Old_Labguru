//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;

namespace BL_MaterialManagement
{
    public class WM_TStockIssue
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                byte varTransactionTypeID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varStockIssueTransactionNumber
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnval = 0;
            int varStockIssueID;
            int varStockIssueReferenceID;
            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company, 0, 0, varReferenceEntryNo, varRemark);

                    varReferenceEntryNo = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_WM_tstockissue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionTypeID", varTransactionTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);

                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@StockIssueID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@StockIssueID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@StockIssueTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@StockIssueTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@StockIssueReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@StockIssueReferenceID"].Direction = ParameterDirection.Output;
                //Output Parameter

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varStockIssueTransactionNumber = SQL_MyCommand.Parameters["@StockIssueTransactionNumber"].Value.ToString();
                varStockIssueID = Convert.ToInt32(SQL_MyCommand.Parameters["@StockIssueID"].Value);
                varStockIssueReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@StockIssueReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varStockIssueReferenceID, varStockIssueID, varTransactionTypeID, varRefDocID, varRefDocReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    //returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company, 0, varStockIssueID, varStockIssueReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company, varStockIssueID, varStockIssueReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varStockIssueTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varStockIssueTransactionNumber = "";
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
            return returnval;
        }

        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varStockIssueID,
                int varReferenceID,
                byte varTransactionTypeID,
                string varStockIssueTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company, varStockIssueID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company, varStockIssueID, varReferenceID, varReferenceEntryNo, varRemark);

                    varReferenceEntryNo = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_WM_tstockissue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionTypeID", varTransactionTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varStockIssueTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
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

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varReferenceID, varStockIssueID, varTransactionTypeID, 0, 0, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    //returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company, 0, varStockIssueID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company, varStockIssueID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            int varStockIssueID,
            int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_WM_tstockissue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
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
                int varStockIssueID,
                byte varTransactionTypeID,
                byte varStatusID,
                int varNumberingsystemID,
                string varStockIssueTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                DateTime varReferenceEntryDate,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_WM_tstockissue";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionTypeID", varTransactionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varStockIssueTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varReferenceEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);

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
                short varSoftwaresubComponentID,
                int varStockIssueDetailID,
                int varStockIssueID,
                int varReferenceID,
                byte varTransactionTypeID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                bool varGetDetail,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
           )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_WM_tstockIssuedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwaresubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockIssueDetailID", varStockIssueDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionTypeID", varTransactionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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
                int varReferenceID,
                int varStockIssueID,
                byte varTransactionTypeID,
                int varRefDocID,
                int varRefDocReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
            )
            {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockIssueDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_WM_tstockIssuedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockIssueDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockIssueDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockIssueID", varStockIssueID);


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockIssueDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_WM_tstockIssuedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TransactionTypeID", varTransactionTypeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssueUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnitsRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnitsRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageSectionID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageBinID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageBinID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockIssueDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_WM_tstockIssuedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockIssueDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockIssueDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssueUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnitsRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnitsRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageSectionID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageBinID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageBinID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varWarehouseID,
                int varStockIssueID,
                byte varStatusID,
                byte varTransactionTypeID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_WM_tstockissue_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionTypeID", varTransactionTypeID);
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

        public bool Check_For_TStockIssue(
            int varStockIssueID,
            int varStockIssueReferenceID,
            short varRefDocSoftwaresubcomponentID, 
            int varRefDocID, 
            int varRefDocReferenceID, 
            int varRefDocDetailID, 
            byte varItemNatureID, 
            int varItemID, 
            string varItem, 
            int varUOMID, 
            byte varStockTypeID, 
            byte varStockSubTypeID, 
            byte varStockStatusID, 
            decimal varUnits, 
            byte varSituationID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_WM_tstockissue](" + varStockIssueID+ "," + varStockIssueReferenceID+ "," + varRefDocSoftwaresubcomponentID + "," + varRefDocID + "," + varRefDocReferenceID + "," + varRefDocDetailID + "," + varItemNatureID + "," + varItemID + ",'" + varItem + "'," + varUOMID + "," + varStockTypeID + "," + varStockSubTypeID + "," + varStockStatusID + "," + varUnits + "," + varSituationID + ")";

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