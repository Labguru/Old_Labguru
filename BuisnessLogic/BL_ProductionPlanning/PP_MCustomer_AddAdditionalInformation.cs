using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BL_ProductionPlanning
{
    public class PP_MCustomer_AddAdditionalInformation
    {
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand;


        public DataSet MCustomer_AddAdditionalInformation_Search_Detail_Information
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varLoginOrganizationUnitID,
            byte varLoginLanguageID,
            int varCustomerID
        )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_MCustomer_AddAdditionalInformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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

        public DataSet MCustomer_BDE_DeliveryBoy_Mapping
       (
           int varCustomerID,
           int varTypeID
       )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_BDE_DeliveryBoy_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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


        public DataSet MProduct_Warranty_Mapping
    (
        int varProductID

    )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct_Warranty_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
               

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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


        
        public DataSet MCustomer_CreditCardAndeChecks
     (
         int varCustomerID
         
     )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_CreditCard";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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

        public DataSet MCustomer_eChecks
         (
             int varCustomerID
    
         )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_eChecks";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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





        public int Save_Information_MCustomer_BDE_DeliveryBoy_Mapping
           (
               System.Web.SessionState.HttpSessionState Session, int CustomerID, int TypeID, string type,
                int varCreatedByID, int varModifyByID,
               DataSet SQL_MyDataSet_Detail_Information
           )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_BDE_DeliveryBoy_Mapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", TypeID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                         && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_BDE_DeliveryBoy_Mapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", TypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@Type", type);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@NewEffectiveFrom", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                        && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_BDE_DeliveryBoy_Mapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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
            return returnval;
        }


        public int Save_Information_PP_MProduct_Warranty_Mapping
           (
               System.Web.SessionState.HttpSessionState Session, int ProductID,
                int varCreatedByID, int varModifyByID,
               DataSet SQL_MyDataSet_Detail_Information
           )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrantyMappingID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MProduct_Warranty_Mapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@WarrantyMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrantyMappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", ProductID);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                      

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrantyMappingID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                         && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MProduct_Warranty_Mapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                      
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", ProductID);
                        SQL_MyCommand.Parameters.AddWithValue("@WarrantyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrantyID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@NewEffectiveFrom", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]));
                      
                       
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrantyMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                        && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MProduct_Warranty_Mapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@WarrantyMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrantyMappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", ProductID);
                        SQL_MyCommand.Parameters.AddWithValue("@WarrantyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrantyID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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
            return returnval;
        }



        
        public int Save_Information_MCustomer_CreditCard
          (
              System.Web.SessionState.HttpSessionState Session, int CustomerID,
               int varCreatedByID, int varModifyByID,
              DataSet SQL_MyDataSet_Detail_Information
          )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditCardID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_CreditCard";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@CreditCardID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditCardID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                       

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditCardID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_save_PP_MCustomer_CreditCard";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CreditCardID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditCardID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@CreditCardNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditCardNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Month", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Month"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Year", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Year"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Name", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Name"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Address1"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address2", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Address2"]));
                        SQL_MyCommand.Parameters.AddWithValue("@City", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["City"]));
                        SQL_MyCommand.Parameters.AddWithValue("@StateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StateID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ZipCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ZipCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Country", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Country"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SecurityCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SecurityCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditCardID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_save_PP_MCustomer_CreditCard";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@CreditCardID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditCardID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@CreditCardNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditCardNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Month", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Month"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Year", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Year"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Name", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Name"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Address1"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address2", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Address2"]));
                        SQL_MyCommand.Parameters.AddWithValue("@City", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["City"]));
                        SQL_MyCommand.Parameters.AddWithValue("@StateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StateID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ZipCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ZipCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Country", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Country"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SecurityCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SecurityCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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
            return returnval;
        }


        public int Save_Information_MCustomer_echakes
        (
            System.Web.SessionState.HttpSessionState Session, int CustomerID,
             int varCreatedByID, int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["eCheckID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_eChecks";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@eCheckID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["eCheckID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);


                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["eCheckID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_save_PP_MCustomer_eChecks";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@eCheckID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["eCheckID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@eChecksName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["eChecksName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@BankRoutingNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankRoutingNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AccountNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DriverLicense", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DriverLicense"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TaxID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TaxID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Name", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Name"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Address1"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address2", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Address2"]));
                        SQL_MyCommand.Parameters.AddWithValue("@City", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["City"]));
                        SQL_MyCommand.Parameters.AddWithValue("@StateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StateID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ZipCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ZipCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Country", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Country"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CheckTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CheckTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["eCheckID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_save_PP_MCustomer_eChecks";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@eCheckID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["eCheckID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@eChecksName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["eChecksName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@BankRoutingNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankRoutingNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AccountNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DriverLicense", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DriverLicense"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TaxID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TaxID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Name", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Name"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Address1"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address2", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Address2"]));
                        SQL_MyCommand.Parameters.AddWithValue("@City", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["City"]));
                        SQL_MyCommand.Parameters.AddWithValue("@StateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StateID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ZipCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ZipCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Country", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Country"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CheckTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CheckTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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
            return returnval;
        }



        //rupesh
        public DataSet MUser_AddAdditionalInformation_Search_Detail_Information
       (
           BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           int varLoginOrganizationUnitID,
           byte varLoginLanguageID,
           int varUserID
       )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_Admin_muser_AddAdditionalInformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);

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

        public int MCustomer_AddAdditionalInformation_Save_Detail_Information
        (
            int varCustomerID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
           )
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RemarkID"]) == 0)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_AddAdditionalInformation";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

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
                if (SQL_MyCommand_DetailInformation != null)
                {
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }

        //rupesh
        public int MUser_AddAdditionalInformation_Save_Detail_Information
    (
        int varCustomerID,
        int varCreatedByID,
        DataSet SQL_MyDataSet_Detail_Information
       )
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RemarkID"]) == 0)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_muser_AddAdditionalInformation";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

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
                if (SQL_MyCommand_DetailInformation != null)
                {
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }



        public int MUser_MappingBranch_Save_Detail_Information
 (
     int varCustomerID,
     int varCreatedByID,
     DataSet SQL_MyDataSet_Detail_Information,
     DataSet DataSet_Customer_Role_Mapping
    )
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchMappingID"]) == 0)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_MUser_Branch_Mapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageGroupPortalID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageGroupPortalID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageGroupMobileID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageGroupMobileID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                }

                for (int i = 0; i < DataSet_Customer_Role_Mapping.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(DataSet_Customer_Role_Mapping.Tables[0].Rows[i]["Select"]) == true)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_muser_Customer_RoleMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RoleMappingID", Convert.ToInt32(DataSet_Customer_Role_Mapping.Tables[0].Rows[i]["RoleMappingID"]));                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RoleTypeID", Convert.ToInt32(DataSet_Customer_Role_Mapping.Tables[0].Rows[i]["RoleTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RoleID", Convert.ToInt32(DataSet_Customer_Role_Mapping.Tables[0].Rows[i]["RoleID"]));                       
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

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
                if (SQL_MyCommand_DetailInformation != null)
                {
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }


        public DataSet MUser_MappingBranch_Search_Detail_Information
   (
       BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
       int varLoginOrganizationUnitID,
       byte varLoginLanguageID,
       int varUserID
   )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_Admin_MUser_Branch_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);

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



        public int MEmployee_AddAdditionalInformation_Save_Detail_Information
   (
       int varCustomerID,
       int varCreatedByID,
       DataSet SQL_MyDataSet_Detail_Information
      )
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RemarkID"]) == 0)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR1_MEmployee_AddAdditionalInformation";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID ", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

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
                if (SQL_MyCommand_DetailInformation != null)
                {
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }



        public int MProduct_AddAdditionalInformation_Save_Detail_Information
(
  int varProductID,
  int varCreatedByID,
  DataSet SQL_MyDataSet_Detail_Information
 )
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RemarkID"]) == 0)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MProduct_AddAdditionalInformation";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", varProductID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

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
                if (SQL_MyCommand_DetailInformation != null)
                {
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }









        public DataSet MEmployee_AddAdditionalInformation_Search_Detail_Information
      (
          BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
          int varLoginOrganizationUnitID,
          byte varLoginLanguageID,
          int varEmployeeID
      )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_HR1_MEmployee_AddAdditionalInformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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


        public DataSet MProduct_AddAdditionalInformation_Search_Detail_Information
  (
      int varSoftwareSubComponentID,
      int varLoginOrganizationUnitID,
      byte varLoginLanguageID,
      int varProductID
  )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_MProduct_AddAdditionalInformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);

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

        public DataSet PP_MCustomer_FaceBow
(
    int varCustomerID

)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_FaceBow";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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

        public int Save_Information_PP_MCustomer_FaceBow
      (
           int varCreatedByID,
          DataSet SQL_MyDataSet_Detail_Information
      )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FaceBowID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_FaceBow";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@FaceBowID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FaceBowID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));


                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FaceBowID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_FaceBow";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FaceBowID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_FaceBow";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@FaceBowID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FaceBowID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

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
            return returnval;
        }



        public DataSet PP_MProduct_Digital_Model
(
int varProductID

)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct_Digital_Model ";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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


        public int Save_Information_PP_MProduct_Digital_Model
   (
        int varCreatedByID,
       DataSet SQL_MyDataSet_Detail_Information
   )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModelID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MProduct_Digital_Model ";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@ModelID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModelID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));


                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModelID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MProduct_Digital_Model";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModelID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MProduct_Digital_Model";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@ModelID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModelID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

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
            return returnval;
        }


    }
}
