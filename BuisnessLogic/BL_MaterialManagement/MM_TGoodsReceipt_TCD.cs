using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace BL_MaterialManagement
{
    public class MM_TGoodsReceipt_TCD
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
       
        public DataSet Search_PendingGoodsReceipt_Information
             (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varSituationID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TGoodsReceipt_Dashboard";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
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

        public int Save_GoodsReceipt_TCD
       (
            System.Web.SessionState.HttpSessionState Session,
           short varSoftwareSubComponentID,
           short varModuleSoftwareSubComponentID,
           int varModuleID,
           int varModuleReferenceID,
           byte varTCDTypeID,
           byte varTCDLevelID,
           DataSet GoodsReceipt_TCD_Information
       )
        {
            int returnval = 0;

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < GoodsReceipt_TCD_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["CommonTCDDetailID"]) != 0) && (Convert.ToBoolean(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_MM_TGoodsReceipt_TCDDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CommonTCDDetailID", Convert.ToInt32(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["CommonTCDDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID ", varModuleReferenceID);

                        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();


                    }
                    if (Convert.ToInt32(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["CommonTCDDetailID"].ToString()) == 0 && (Convert.ToBoolean(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_insert_MM_TGoodsReceipt_TCDDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDLevelID", varTCDLevelID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", 143);
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", 1);
                        SQL_MyCommand.Parameters.AddWithValue("@FileName", GoodsReceipt_TCD_Information.Tables[0].Rows[i]["FileName"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@FilePath", GoodsReceipt_TCD_Information.Tables[0].Rows[i]["FilePath"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Value", Convert.ToDecimal(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Value"]));

                        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if (Convert.ToInt32(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["CommonTCDDetailID"].ToString()) != 0 && (Convert.ToBoolean(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_update_MM_TGoodsReceipt_TCDDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CommonTCDDetailID", Convert.ToInt32(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["CommonTCDDetailID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", 143);
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", 1);
                        SQL_MyCommand.Parameters.AddWithValue("@Value", Convert.ToDecimal(GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Value"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", GoodsReceipt_TCD_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@FileName", GoodsReceipt_TCD_Information.Tables[0].Rows[i]["FileName"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@FilePath", GoodsReceipt_TCD_Information.Tables[0].Rows[i]["FilePath"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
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

            return returnval;
        }

        public DataSet Search_GoodsReceipt_TCD_Information
            (
               System.Web.SessionState.HttpSessionState Session,
               int varModuleSoftwaresubcomponentID,
               int varModuleID,
               int varModuleReferenceID,
               byte varSituationID
           )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TGoodsReceipt_TCDDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varModuleSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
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
        public int Update_GoodsReceipt_TCD_ItemWise
            (
           System.Web.SessionState.HttpSessionState Session,
           short varSoftwareSubComponentID,
           short varModuleSoftwareSubComponentID,
           int varModuleID,
           int varModuleReferenceID,
           decimal varTCDAmount,
           decimal varTotalAmount,
           byte varSituationID,
           string varBillOfEntryNumber
           )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int varReturn = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
               
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_update_MM_TGoodsReceipt_ITEMWISE_TCD";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TotalAmount", varTotalAmount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BillOfEntryNumber", varBillOfEntryNumber);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch(Exception ex) 
            {
                varReturn = -1;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return varReturn;
        }

    }

}