using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BL_ProductionPlanning
{
    public class PP_Product_ItemMapping
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;


        public int Product_Details_Insert
            (
                int varProductID,
                 int varUserID,
                DataSet SQL_MyDataSet_Product_Information
             )
        {
            {
                int returnval = 0;
                try
                {

                    for (int i = 0; i < SQL_MyDataSet_Product_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_PP_MProduct_ItemMapping";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "USP_INSERT_PP_MProduct_ItemMapping";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                            SQL_MyCommand.Parameters.AddWithValue("@ItemID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ItemID"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ItemID"]).ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varUserID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {

                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_Update_PP_MProduct_ItemMapping";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                            SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ItemID"]));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                finally
                {
                    if (SQL_MyCommand != null)
                    {
                        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                        {
                            SQL_MyCommand.Connection.Dispose();
                        }
                    }

                }
                return returnval;
            }
        }
        public DataSet Search
            (
            int varProductID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct_ItemMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);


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
            }
            return returnDataSet;
        }


        //*****Material**Material****Material****Material**Material****Material***Material***Material*****Material***Material***\\
        public DataSet MaterialMapping_Search
           (
           int varProductID
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct_MaterialMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);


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
            }
            return returnDataSet;
        }


        public int MaterialMapping_Insert
            (
                int varProductID,
                 int varUserID,
                DataSet SQL_MyDataSet_Product_Information
             )
        {
            {
                int returnval = 0;
                try
                {

                    for (int i = 0; i < SQL_MyDataSet_Product_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductMaterialMappingID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_PP_MProduct_MaterialMapping";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@ProductMaterialMappingID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductMaterialMappingID"]));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductMaterialMappingID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_insert_PP_MProduct_MaterialMapping";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                            SQL_MyCommand.Parameters.AddWithValue("@MaterialInformationID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MaterialInformationID"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MaterialInformationID"]).ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varUserID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Remark"].ToString());
                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductMaterialMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {

                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_Update_PP_MProduct_MaterialMapping";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                            SQL_MyCommand.Parameters.AddWithValue("@ProductMaterialMappingID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductMaterialMappingID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@MaterialInformationID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MaterialInformationID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Remark"].ToString());
                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                catch (Exception ex)
                {
                    returnval = -1;
                }
                finally
                {
                    if (SQL_MyCommand != null)
                    {
                        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                        {
                            SQL_MyCommand.Connection.Dispose();
                        }
                    }

                }
                return returnval;
            }
        }
    }
}
