using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;


namespace BL_General
{
    public class Common_AvailiblityRule
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran; //Grid New Code       
                    
        public DataSet Search_Detail_Information
            (   short varSoftwareSubComponentID,
                int varModuleID,
                byte varLoginLanguageID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_AvailabilityRule";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
               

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
        //Grid New Code

        public int SaveDetailInformation
            (short varSoftwareSubComponentID,
                int varModuleID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information
               )
        {
            int returnVal = 0;
            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand_Detail_Information.Connection.Open();
            }

            SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Common_AvailabilityRule";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleID"] == 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Common_AvailabilityRule";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SaleTypeID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleTypeID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SaleTypeGroupID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleTypeGroupID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CostCenterID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IsDefaultOU", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefaultOU"].ToString() == "0" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefaultOU"]));
                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_Update_Common_AvailabilityRule";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SaleTypeID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleTypeID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SaleTypeGroupID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleTypeGroupID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CostCenterID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IsDefaultOU", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefaultOU"].ToString() == "0" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefaultOU"]));
                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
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
        //Grid New Code

        public bool Check_Availability_Rule_Exists(short varSoftwareSubComponentID, int varModuleID, int varCompanyID, int varExcludeModuleID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Common_AvailabilityRule_Exists](" + varSoftwareSubComponentID + "," + varModuleID + "," + varCompanyID + "," + varExcludeModuleID + ")";


                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = true;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }
    }
}
