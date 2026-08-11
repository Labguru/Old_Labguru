using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;


namespace BL_ProductionPlanning
{
    public class PP_MCustomer_AllowWeight_AWMapping
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information; 
        SqlTransaction SQL_MyTran; //Grid New Code       
                    
        public DataSet Search_Detail_Information
            (  
            int varCustomerID,
            int varSituationID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_AllowWeight_AWMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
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
            }
            return returnDataSet;
        }
        //Grid New Code

        public int SaveDetailInformation
               (
                int varCustomerID,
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
                    //if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerTaxID"] != 0))
                    //{
                    //    SQL_MyCommand_Detail_Information.CommandText = "usp_delete_PP_MCustomer_Tax";
                    //    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        
                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerTaxId", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerTaxId"]);

                    //    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_Detail_Information.Connection.Open();
                    //    }

                    //    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    //    SQL_MyCommand_Detail_Information.Parameters.Clear();
                    //}
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyMappingID"] == 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_PP_MCustomer_AllowWeight_AWMapping";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ProductID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IgnoreWeight", (Boolean)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IgnoreWeight"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Weight", (decimal)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifiedByID", varCreatedByID);                       

                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }

                    else if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyMappingID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_PP_MCustomer_AllowWeight_AWMapping";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AlloyMappingID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyMappingID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ProductID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IgnoreWeight", (Boolean)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IgnoreWeight"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Weight", (decimal)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"]);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifiedByID", varCreatedByID);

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

        //public bool Check_Availability_Rule_Exists(short varSoftwareSubComponentID, int varModuleID, int varCompanyID, int varExcludeModuleID)
        //{

        //    bool varRetValue;
        //    SqlCommand SQL_MyCommand = new SqlCommand();
        //    try
        //    {
        //        SQL_MyCommand.CommandType = CommandType.Text;
        //        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State != ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }
        //        SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Common_AvailabilityRule_Exists](" + varSoftwareSubComponentID + "," + varModuleID + "," + varCompanyID + "," + varExcludeModuleID + ")";


        //        varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        //    }

        //    catch (Exception)
        //    {
        //        varRetValue = true;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Dispose();
        //        }
        //    }
        //    return varRetValue;
        //}
    }
}
