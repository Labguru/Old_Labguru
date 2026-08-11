using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_MaterialManagement
{
    public class MM_MItem_ReorderConfiguration
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran; //Grid New Code       


        public DataSet Search_Detail_Information_OU
            (
                System.Web.SessionState.HttpSessionState Session,
                int varItemID,
                int varSituationID,
                int varLevelID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem_reorderconfiguration";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LevelID", varLevelID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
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


        public DataSet Search_Detail_Information_WH
            (
                System.Web.SessionState.HttpSessionState Session,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_WM_mitem_reorderconfiguration";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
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


        public int SaveDetailInformation_OU
        (
            System.Web.SessionState.HttpSessionState Session,
            int varItemID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Detail_Information_warehouse
        )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand_Detail_Information.Connection.Open();
            }

            SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_MM_mitem_reorderconfiguration";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", varItemID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"] == 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_MM_mitem_reorderconfiguration";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", varItemID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReOrderLevel", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReorderLevel"]));

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AverageConsumption", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AverageConsumption"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LeadTime", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LeadTime"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SafetyStock", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SafetyStock"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LevelID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LevelID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Stocks", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Stocks"]));

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReOrderQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReorderQuantity"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReorderPoint", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReorderPoint"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();

                    }
                    //$$$ Check case for update 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_MM_mitem_reorderconfiguration";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", varItemID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReOrderLevel", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReOrderLevel"]));

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AverageConsumption", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AverageConsumption"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LeadTime", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LeadTime"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SafetyStock", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SafetyStock"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LevelID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LevelID"])); 
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Stocks", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Stocks"])); 
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReOrderQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReOrderQuantity"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReorderPoint", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReorderPoint"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();

                    }
                }

                if (SQL_MyDataSet_Detail_Information_warehouse != null)
                {
                    SaveDetailInformation_WareHouse(Session, varItemID, SQL_MyDataSet_Detail_Information_warehouse, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                }

                SQL_MyCommand_Detail_Information.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand_Detail_Information.Connection.Dispose();
            }

            return returnVal;
        }


        protected void SaveDetailInformation_WareHouse
           (
               System.Web.SessionState.HttpSessionState Session,
               int varItemID,
               DataSet SQL_MyDataSet_Detail_Information_warehouse,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
           )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand_Detail_Information.Connection.Open();
            }

            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["ItemID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_WM_mitem_reorderconfiguration";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", varItemID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["WarehouseID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["CompanyID"]));

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["ItemID"] == 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_WM_mitem_reorderconfiguration";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", varItemID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["WarehouseID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReOrderLevel", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["ReOrderLevel"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReOrderQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["ReOrderQuantity"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                    //$$$ Check case for update 
                    if (((bool)SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["ItemID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_WM_mitem_reorderconfiguration";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", varItemID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["WarehouseID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReOrderLevel", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["ReOrderLevel"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReOrderQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_warehouse.Tables[0].Rows[i]["ReOrderQuantity"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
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
        }


        public int Delete
        (
            int varItemID
        )
        {
            int returnVal = 0;
            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand_Detail_Information.Connection.Open();
            }

            SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
            try
            {
                {
                    SQL_MyCommand_Detail_Information.CommandText = "usp_delete_MM_mitem_reorderconfiguration";
                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", varItemID);
                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", 0);

                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_Detail_Information.Connection.Open();
                    }

                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    SQL_MyCommand_Detail_Information.Parameters.Clear();
                }
                DeleteWareHouseDetail(varItemID, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                SQL_MyCommand_Detail_Information.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand_Detail_Information.Connection.Dispose();
            }
            return returnVal;
        }


        protected void DeleteWareHouseDetail
            (
                int varItemID,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand_Detail_Information.Connection.Open();
            }

            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
            try
            {
                {
                    SQL_MyCommand_Detail_Information.CommandText = "usp_delete_WM_mitem_reorderconfiguration";
                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", varItemID);
                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WarehouseID", 0);
                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", 0);

                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_Detail_Information.Connection.Open();
                    }

                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    SQL_MyCommand_Detail_Information.Parameters.Clear();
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
        }
    }
}
