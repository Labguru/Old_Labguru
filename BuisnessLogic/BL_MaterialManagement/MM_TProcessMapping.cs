using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BL_MaterialManagement
{
    public class MM_TProcessMapping
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;


        public int Process_Details_Insert
            (
                int varItemID,
                int varUserID,
                DataSet SQL_MyDataSet_Product_Information
             )
        {
            {
                int returnval = 0;
                try
                {
                    if (SQL_MyDataSet_Product_Information.Tables[0].Columns[3].ToString() == "ProcessID")
                    {
                        for (int i = 0; i < SQL_MyDataSet_Product_Information.Tables[0].Rows.Count; i++)
                        {
                            if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == true))
                            {
                                SQL_MyCommand = new SqlCommand();
                                SQL_MyCommand.CommandText = "usp_delete_MM_MItem_ProcessMapping";
                                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);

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
                                SQL_MyCommand.CommandText = "usp_insert_MM_MItem_ProcessMapping";
                                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                                SQL_MyCommand.Parameters.AddWithValue("@ProcessID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProcessID"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProcessID"]).ToString()));
                                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                                SQL_MyCommand.Parameters.AddWithValue("@Units", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Units"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Units"]).ToString()));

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
                                SQL_MyCommand.CommandText = "usp_Update_MM_MItem_ProcessMapping";
                                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                                SQL_MyCommand.Parameters.AddWithValue("@Units", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Units"]));
                                SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProcessID"]));

                                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand.Connection.Open();
                                }

                                SQL_MyCommand.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < SQL_MyDataSet_Product_Information.Tables[0].Rows.Count; i++)
                        {
                            if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == true))
                            {
                                SQL_MyCommand = new SqlCommand();
                                SQL_MyCommand.CommandText = "usp_delete_MM_MItem_DepartmentMapping";
                                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);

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
                                SQL_MyCommand.CommandText = "usp_insert_MM_MItem_DepartmentMapping";
                                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["DepartmentID"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["DepartmentID"]).ToString()));
                                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                                SQL_MyCommand.Parameters.AddWithValue("@Units", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Units"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Units"]).ToString()));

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
                                SQL_MyCommand.CommandText = "usp_Update_MM_MItem_DepartmentMapping";
                                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                                SQL_MyCommand.Parameters.AddWithValue("@Units", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Units"]));
                                SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["MappingID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["DepartmentID"]));

                                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand.Connection.Open();
                                }

                                SQL_MyCommand.ExecuteNonQuery();
                            }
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
            int varItemID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_MItem_ProcessMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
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
            }
            return returnDataSet;
        }

        public DataSet Search_Department
            (
            int varItemID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_MItem_DepartmentMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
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
            }
            return returnDataSet;
        }

        public bool Check_Allready_Inserted_value(int varItemID)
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_Allready_Inserted_value](" + varItemID + ")";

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

        public bool Check_Allready_Inserted_value_Process(int varItemID)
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_Allready_Inserted_value_Process](" + varItemID + ")";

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


        public int Delete
            (
            int varItemID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_MItem_ProcessMapping";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@MappingID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);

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

        public int Delete_Department
            (
            int varItemID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_MItem_DepartmentMapping";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@MappingID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);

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
        public DataSet GetItemTaxMapping_SearchDetail(int varModuleID, int varSSCID, out string varErrorMsg )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_MM_mitemTaxMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCID", varSSCID);


                SQL_MyDataAdapter.Fill(returnDataSet);
                varErrorMsg = "";
            }
            catch (Exception ex)
            {
                varErrorMsg = ex.Message;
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

        public string Save_ItemTaxMapping
          (
               int varUserID,
               int varSSCID,
               int varModuleID,
               int varIGST_SaleTypeID,
               int varCGST_SaleTypeID,
               int varSGST_SaleTypeID,

               int varIGST_ParentTCDID,
               int varCGST_ParentTCDID,
               int varSGST_ParentTCDID,

               decimal varIGST_SalePercentage,
               decimal varCGST_SalePercentage,
               decimal varSGST_SalePercentage,

               int varIGST_LocalPurchaseTypeID,
               int varCGST_LocalPurchaseTypeID,
               int varSGST_LocalPurchaseTypeID,


               int varIGST_ImportPurchaseTypeID,
               int varCGST_ImportPurchaseTypeID,
               int varSGST_ImportPurchaseTypeID,

               decimal varIGST_PurchasePercentage,
               decimal varCGST_PurchasePercentage,
               decimal varSGST_PurchasePercentage,

               int varIGST_ExportSaleTypeID,
               int varCGST_ExportSaleTypeID,
               int varSGST_ExportSaleTypeID
           )
        {
            {
                string varErrorMsg = "";
                try
                {

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_Insert_MM_mItemTaxMapping";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                    SQL_MyCommand.Parameters.AddWithValue("@SSCID", varSSCID);
                    SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);


                    int varIGST_GL_RevenueTCDID = 0;
                    int varCGST_GL_RevenueTCDID = 0;
                    int varSGST_GL_RevenueTCDID = 0;

                    int varIGST_GL_PurchaseLocalTCDID = 0;
                    int varCGST_GL_PurchaseLocalTCDID = 0;
                    int varSGST_GL_PurchaseLocalTCDID = 0;


                    int varIGST_GL_PurchaseImportTCDID = 0;
                    int varCGST_GL_PurchaseImportTCDID = 0;
                    int varSGST_GL_PurchaseImportTCDID = 0;

                    int varIGST_GL_ExportSaleTCDID = 0;
                    int varCGST_GL_ExportSaleTCDID = 0;
                    int varSGST_GL_ExportSaleTCDID = 0;

                    if (varSSCID == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination)
                    {
                        varIGST_GL_PurchaseLocalTCDID = varIGST_LocalPurchaseTypeID;
                        varCGST_GL_PurchaseLocalTCDID = varCGST_LocalPurchaseTypeID;
                        varSGST_GL_PurchaseLocalTCDID = varSGST_LocalPurchaseTypeID;

                        varIGST_GL_PurchaseImportTCDID = varIGST_ImportPurchaseTypeID;
                        varCGST_GL_PurchaseImportTCDID = varCGST_ImportPurchaseTypeID;
                        varSGST_GL_PurchaseImportTCDID = varSGST_ImportPurchaseTypeID;

                        varIGST_LocalPurchaseTypeID = 0;
                        varCGST_LocalPurchaseTypeID = 0;
                        varSGST_LocalPurchaseTypeID = 0;

                        varIGST_ImportPurchaseTypeID = 0;
                        varCGST_ImportPurchaseTypeID = 0;
                        varSGST_ImportPurchaseTypeID = 0;
                        

                    }

                    if (varSSCID == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
                    {
                        varIGST_GL_RevenueTCDID = varIGST_SaleTypeID;
                        varCGST_GL_RevenueTCDID = varCGST_SaleTypeID;
                        varSGST_GL_RevenueTCDID = varSGST_SaleTypeID;

                       
                        varIGST_GL_ExportSaleTCDID = varIGST_ExportSaleTypeID;
                        varCGST_GL_ExportSaleTCDID = varCGST_ExportSaleTypeID;
                        varSGST_GL_ExportSaleTCDID = varSGST_ExportSaleTypeID;

                        varIGST_SaleTypeID = 0;
                        varCGST_SaleTypeID = 0;
                        varSGST_SaleTypeID = 0;

                        varIGST_ExportSaleTypeID = 0;
                        varCGST_ExportSaleTypeID = 0;
                        varSGST_ExportSaleTypeID = 0;

                    }


                    SQL_MyCommand.Parameters.AddWithValue("@IGST_SaleTypeID", varIGST_SaleTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_SaleTypeID", varCGST_SaleTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_SaleTypeID", varSGST_SaleTypeID);

                    SQL_MyCommand.Parameters.AddWithValue("@IGST_ParentTCDID", varIGST_ParentTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_ParentTCDID", varCGST_ParentTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_ParentTCDID", varSGST_ParentTCDID);

                    SQL_MyCommand.Parameters.AddWithValue("@IGST_SalePercentage", varIGST_SalePercentage);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_SalePercentage", varCGST_SalePercentage);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_SalePercentage", varSGST_SalePercentage);


                    SQL_MyCommand.Parameters.AddWithValue("@IGST_LocalPurchaseTypeID", varIGST_LocalPurchaseTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_LocalPurchaseTypeID", varCGST_LocalPurchaseTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_LocalPurchaseTypeID", varSGST_LocalPurchaseTypeID);

                    SQL_MyCommand.Parameters.AddWithValue("@IGST_ImportPurchaseTypeID", varIGST_ImportPurchaseTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_ImportPurchaseTypeID", varCGST_ImportPurchaseTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_ImportPurchaseTypeID", varSGST_ImportPurchaseTypeID);


                    SQL_MyCommand.Parameters.AddWithValue("@IGST_PurchasePercentage", varIGST_PurchasePercentage);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_PurchasePercentage", varCGST_PurchasePercentage);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_PurchasePercentage", varSGST_PurchasePercentage);


                  
                    SQL_MyCommand.Parameters.AddWithValue("@IGST_GL_RevenueTCDID", varIGST_GL_RevenueTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_GL_RevenueTCDID", varCGST_GL_RevenueTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_GL_RevenueTCDID", varSGST_GL_RevenueTCDID);

                    SQL_MyCommand.Parameters.AddWithValue("@IGST_GL_PurchaseLocalTCDID", varIGST_GL_PurchaseLocalTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_GL_PurchaseLocalTCDID", varCGST_GL_PurchaseLocalTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_GL_PurchaseLocalTCDID", varSGST_GL_PurchaseLocalTCDID);

                    SQL_MyCommand.Parameters.AddWithValue("@IGST_GL_PurchaseImportTCDID", varIGST_GL_PurchaseImportTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_GL_PurchaseImportTCDID", varCGST_GL_PurchaseImportTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_GL_PurchaseImportTCDID", varSGST_GL_PurchaseImportTCDID);


                    SQL_MyCommand.Parameters.AddWithValue("@IGST_ExportSaleTypeID", varIGST_ExportSaleTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_ExportSaleTypeID", varCGST_ExportSaleTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_ExportSaleTypeID", varSGST_ExportSaleTypeID);

                    SQL_MyCommand.Parameters.AddWithValue("@IGST_GL_ExportSaleTCDID", varIGST_GL_ExportSaleTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@CGST_GL_ExportSaleTCDID", varCGST_GL_ExportSaleTCDID);
                    SQL_MyCommand.Parameters.AddWithValue("@SGST_GL_ExportSaleTCDID", varSGST_GL_ExportSaleTCDID);

                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }
                    SQL_MyCommand.ExecuteNonQuery();


                }
                catch (SqlException sqlEx)
                {
                    varErrorMsg = sqlEx.Message;
                }
                catch(Exception ex)
                {
                    varErrorMsg = ex.Message;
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
                return varErrorMsg;
            }
        }

    }
}
