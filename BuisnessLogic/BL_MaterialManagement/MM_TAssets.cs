//Checked 24/07/2010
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
    public class MM_TAssets
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                out string varItemRequestTransactionNumber,
                out int varAssetsID,
                out int varAssetsReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Maintenance_Detail,
                bool varAuthorize
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TAssets);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_TAssets";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TransactionCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@TransactionCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AssetsID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@AssetsID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AssetsReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@AssetsReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;


                SQL_MyCommand.ExecuteNonQuery();
                varItemRequestTransactionNumber = SQL_MyCommand.Parameters["@TransactionCode"].Value.ToString();
                varAssetsID = Convert.ToInt32(SQL_MyCommand.Parameters["@AssetsID"].Value);
                varAssetsReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@AssetsReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varAuthorize, Session, varAssetsReferenceID, varAssetsID, varTransactiondate, varItemRequestTransactionNumber, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Maintenance_Detail, SQL_MyTran, SQL_MyCommand.Connection);
                    if (returnval == 0 && varAuthorize == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varAssetsID, varAssetsReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
                SQL_MyCommand.Transaction.Rollback();
                returnval = ex.Number;
                varItemRequestTransactionNumber = "";
                varAssetsID = 0;
                varAssetsReferenceID = 0;

            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback();
                returnval = -1;
                varItemRequestTransactionNumber = "";
                varAssetsID = 0;
                varAssetsReferenceID = 0;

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
            int varAssetsID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Maintenance_Detail,
            bool varAuthorize
        )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TAssets);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_TAssets";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AssetsID", varAssetsID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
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


                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(varAuthorize, Session, varReferenceID, varAssetsID, varTransactiondate, varTransactionnumber, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Maintenance_Detail, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varAssetsID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
             int varAssetsID,
             int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_TAssets";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AssetsID", varAssetsID);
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
                int varOrganizationUnitID,
                int varAssetsID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TAssets";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TAssets));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetsID", varAssetsID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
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
                int varAssetsDetailID,
                int varReferenceID,
                int varAssetsID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TAssetsdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TAssets));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetsDetailID", varAssetsDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetsID", varAssetsID);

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
        public DataSet Search_Asset_Past_History
           (
               System.Web.SessionState.HttpSessionState Session,
               string varBarcodeNo,
               byte varCurrentStatusID,
                int varAssetsDetailID,
                int varOrganizationUnitID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TAssets_Past_History";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarcodeNo", varBarcodeNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrentStatusID", varCurrentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetsDetailID", varAssetsDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);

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
        public DataSet Search_Asset_Maintenance_Details
          (
              System.Web.SessionState.HttpSessionState Session,
                int varAssetsDetailID,
                int varReferenceID,
                int varBarcodeID,
                int varBarcodeDetailID,
                string varBarcodeNo,
                int varItemID, int varOUID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TAssets_MaintenanceDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetsDetailID", varAssetsDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarcodeID", varBarcodeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarcodeDetailID", varBarcodeDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarcodeNo", varBarcodeNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOUID);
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
                bool varAuthorize,
                System.Web.SessionState.HttpSessionState Session,
                int varReferenceID,
                int varAssetsID,
                DateTime varTransactionDate,
                string varTransactionNumber,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Maintenance_Detail,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            int varAssetsDetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetsDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_TAssetsdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetsDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetsDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetsID", varAssetsID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetsDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TAssetsdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TAssets));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetsID", varAssetsID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", objLogin_Information.LocalCurrencyID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetStatusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@oldStatusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["oldStatusID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssueTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaintenanceCost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaintenanceCost"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShelvesID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeshelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeshelvesID"]));
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@AssetsDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@AssetsDetailID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varAssetsDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@AssetsDetailID"].Value);
                        Save_Maintenance_Detail(varAuthorize, Session, varReferenceID, varAssetsDetailID, varTransactionNumber, Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]), SQL_MyDataSet_Maintenance_Detail,
                        SQL_MyTran, SQL_MyConnection, Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), varTransactionDate,
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetsDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_TAssetsdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetsDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetsDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetsID", varAssetsID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@oldStatusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["oldStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetStatusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssueTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaintenanceCost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaintenanceCost"]));


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShelvesID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeshelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeshelvesID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        Save_Maintenance_Detail(varAuthorize, Session, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetsDetailID"]), varTransactionNumber, Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]), SQL_MyDataSet_Maintenance_Detail,
                       SQL_MyTran, SQL_MyConnection, Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]),
                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), varTransactionDate,
                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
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

        public int Save_Maintenance_Detail
            (
                bool varAuthorize,
                System.Web.SessionState.HttpSessionState Session,
                int varReferenceID,
                int varAssetsDetailID,
                string varTransactionNumber,
                string varBarcodeNo,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection,
                string ParentBarcodeno,
                int varEmployeeID,
                DateTime varTransactiondate,
                int varItemID
                )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (SQL_MyDataSet_Detail_Information.Tables.Contains(varBarcodeNo) == true)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows.Count; i++)
                    {

                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["Select"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TAssets_MaintenanceDetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetsDetailID", varAssetsDetailID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaintenanceCostID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["MaintenanceCostID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", varItemID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["BarcodeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["BarcodeDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["BarcodeNo"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SparePartID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["SparePartID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["Cost"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["Remarks"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["FileName"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhysicalFilePath", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["PhysicalFilePath"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileSize", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["FileSize"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["FileType"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentBarcodeNo", ParentBarcodeno);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Transactiondate", varTransactiondate);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StatusID", varAuthorize == true ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["UOMID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LogincurrencyID", objLogin_Information.LocalCurrencyID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsTransactionCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["ConsTransactionCode"]));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["ShelvesID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeshelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varBarcodeNo].Rows[i]["BarcodeshelvesID"]));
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
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varAssetsID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TAssets_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TAssets));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetsID", varAssetsID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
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


        public decimal Check_For_MM_TAssets(int varAssetsID, int varReferenceID, DateTime varTransactionDate,
            int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID)
        {
            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_TAssets](" + varAssetsID + "," + varReferenceID + "," + "'" + varTransactionDate + "', " + varBarcodeID + "," + varBarcodeDetailID + ",'" + varBarcodeNo + "', " + varItemID + "" + "," + varSituationID + ")";
                return varRetValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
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



        public DataSet Search_Asset_Associated_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID
            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TItemBarcode_AssociatedInfo";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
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
            }
            return returnDataSet;
        }


        public int Save_Asset_Associated_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               DataSet SQL_MyDataSet_Detail_Information,
                int IsAutoGeneratedSerialNo
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
               
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if(IsAutoGeneratedSerialNo==1)
                {
                   
                        SQL_MyDataAdapter = new SqlDataAdapter();
                        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                         SQL_MyCommand_DetailInformation = new SqlCommand();
                         SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TItemBarcode_AssociatedInfo";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", "");
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID",0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", "");
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarantyInDays", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark","");
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAutoGenerated", IsAutoGeneratedSerialNo);

                    

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssociateInfoDataSetName", SQL_MyDataSet_Detail_Information.DataSetName);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssociateInfoTableName", SQL_MyDataSet_Detail_Information.Tables[0].TableName);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssociateInfoxmlText", SQL_MyDataSet_Detail_Information.GetXml());

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseDate", objLogin_Information.NullDate);
                       
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", 0);//Srinivas
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", 0);//Srinivas
                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
              
                else
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TItemBarcode_AssociatedInfo";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarantyInDays", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarantyInDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAutoGenerated", IsAutoGeneratedSerialNo);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssociateInfoDataSetName", SQL_MyDataSet_Detail_Information.DataSetName);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssociateInfoTableName", SQL_MyDataSet_Detail_Information.Tables[0].TableName);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssociateInfoxmlText", SQL_MyDataSet_Detail_Information.GetXml());
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseDate"].ToString() != "")
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseDate"]));
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseDate", objLogin_Information.NullDate);
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeID"]));//Srinivas
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]));//Srinivas
                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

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
            catch(Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }


        #region Select & Update Lot Number
        public DataSet LotNumber_Barcode
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varItemID
            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_mm_tItembarcode_LotNumber";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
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
            }
            return returnDataSet;
        }

        public int Update_LotItemBarCode_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               DataSet SQL_MyDataSet_Detail_Information,
                int varSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID 
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand_DetailInformation = new SqlCommand();
                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_DetailInformation.CommandText = "usp_update_mm_tItembarcode_LotNumber";
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNo"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varSoftwareSubComponentID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", varRefDocID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNoExpiryDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNoExpiryDate"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNoExpiryDate"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SequenceNumber", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNumber"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ManufacturingDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ManufacturingDate"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ManufacturingDate"]));

                    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Open();
                    }

                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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
        #endregion


        public DataSet Get_InspectionDeatil
    (
        System.Web.SessionState.HttpSessionState Session,
        int varGoodsReceiptID,
        int varReferenceID,
        int varGoodsReceiptDetailID
    )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TGoodsReceipt_Inspection";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GoodsReceiptDetailID", varGoodsReceiptDetailID);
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
            }
            return returnDataSet;
        }



        public int Save_InspectionDeatil_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varGoodsReceiptID,
                int varReferenceID,
                int varGoodsReceiptDetailID,
                string varComment,
                DataSet SQL_MyDataSet_Detail_Information
             )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptInspectionID"].ToString()) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TGoodsReceipt_Inspection";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptDetailID", varGoodsReceiptDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InspectionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InspectionID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@YesNo", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["YesNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comment", varComment);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptInspectionID"].ToString()) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_TGoodsReceipt_Inspection";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptInspectionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptInspectionID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptDetailID", varGoodsReceiptDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InspectionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InspectionID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@YesNo", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["YesNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comment", varComment);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            return returnVal;
        }

        public DataSet Get_EvaluationDeatil
        (
           System.Web.SessionState.HttpSessionState Session,
           int varSupplierID,
           int varMonthID,
           int varYearID
        )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_MSupplier_Evaluation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MonthID", varMonthID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@YearID", varYearID);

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
            }
            return returnDataSet;
        }


        public int Save_EvaluationDeatil_Information
    (
        System.Web.SessionState.HttpSessionState Session,
        int varSupplierID,
        int varMonthID,
        int varYearID,
        DataSet SQL_MyDataSet_Detail_Information, DateTime VarEvaluationDate, DateTime VarNextEvaluationDate, string VarRemark
     )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationID"].ToString()) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_MSupplier_Evaluation";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", varSupplierID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EvaluationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EvaluationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Month", varMonthID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Year", varYearID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EvaluationDate", VarEvaluationDate);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NextEvaluationDate", VarNextEvaluationDate);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark_Header", VarRemark);
                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationID"].ToString()) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_MSupplier_Evaluation";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierEvaluationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", varSupplierID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EvaluationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EvaluationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Month", varMonthID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Year", varYearID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EvaluationDate", VarEvaluationDate);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NextEvaluationDate", VarNextEvaluationDate);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark_Header", VarRemark);
                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            return returnVal;
        }
    }
}
