using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BL_ProductionPlanning
{
    public class PP_Product_Details
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;


        public int Product_Details_Insert
            (
                int varCustomerID,
                int varCouponID,
                DataSet SQL_MyDataSet_Product_Information,
                int varCreatedbyID
             )
        {

            {
                int returnval = 0;
                try
                {

                    for (int i = 0; i < SQL_MyDataSet_Product_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ApplicableProductsID"]) == 0) && (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["OldProductID"]) != Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductID"])))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_Coupon_ApplicableProducts";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@CouponID", varCouponID);
                            SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                            SQL_MyCommand.Parameters.AddWithValue("@ProductID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductID"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductID"]).ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ApplicableProductsID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_Coupon_ApplicableProducts";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@ApplicableProductsID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ApplicableProductsID"]));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ApplicableProductsID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {

                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_Coupon_ApplicableProducts";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@ApplicableProductsID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ApplicableProductsID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CouponID", varCouponID);
                            SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                            SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductID"]));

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

        // public int Save_Detail_Information_1
        //(
        //     int varCustomerID,
        //     int varCouponID,
        //      DataSet SQL_MyDataSet_Product_Information,
        //      int varReferenceID,
        //      int varNumberingsystemDetailID,
        //      DateTime varTransactiondate,
        //      short varCreatedByID,
        //      int varLoginRoleTypeID,
        //      DataSet SQL_MyDataSet_Detail_Information,
        //      string varDiscountName,
        //      Boolean varUsePercentage,
        //      decimal varDiscountAmt,
        //      decimal varDiscountPercentage,
        //      DateTime varStartDate,
        //      DateTime varEndDate,
        //      Boolean varCouponRequired,
        //      int varPreUnits,
        //      int varDiscounttype,
        //     int varEvents)
        // {
        //     int returnVal = 0;
        //     varCouponID = 0;
        //     try
        //     {

        //         SQL_MyCommand = new SqlCommand();
        //         SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_Coupon";
        //         SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //         SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //         SQL_MyCommand.Transaction = SQL_MyTran;
        //         //SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varLoginOrganizationUnitID);
        //         SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //         SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
        //         SQL_MyCommand.Parameters.AddWithValue("@DiscountName", varDiscountName);
        //         SQL_MyCommand.Parameters.AddWithValue("@UsePercentage", varUsePercentage);
        //         SQL_MyCommand.Parameters.AddWithValue("@DiscountPercentage", varDiscountPercentage);
        //         SQL_MyCommand.Parameters.AddWithValue("@StartDate", varStartDate);
        //         SQL_MyCommand.Parameters.AddWithValue("@EndDate", varEndDate);
        //         SQL_MyCommand.Parameters.AddWithValue("@CouponRequired", varCouponRequired);
        //         SQL_MyCommand.Parameters.AddWithValue("@PreUnits", varPreUnits);
        //         SQL_MyCommand.Parameters.AddWithValue("@Discounttype", varDiscounttype);
        //         SQL_MyCommand.Parameters.AddWithValue("@loginUserID", varCreatedByID);
        //         SQL_MyCommand.Parameters.AddWithValue("@Events", varEvents);

        //         SQL_MyCommand.Parameters.Add(new SqlParameter("@CouponID", SqlDbType.Int, 15));
        //         SQL_MyCommand.Parameters["@CouponID"].Direction = ParameterDirection.Output;

        //         SQL_MyCommand.Connection = SQL_MyTran.Connection;

        //         if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //         {
        //             SQL_MyCommand.Connection.Open();
        //         }
        //         SQL_MyCommand.ExecuteNonQuery();

        //         varCouponID = Convert.ToInt32(SQL_MyCommand.Parameters["@CouponID"].Value);
        //         if (returnVal == 0)
        //         {
        //             Product_Details_Insert(varCustomerID, varCouponID, SQL_MyDataSet_Product_Information);
        //         }

        //     }
        //     catch (SqlException ex)
        //     {
        //         returnVal = ex.Number;
        //     }
        //     catch
        //     {
        //         returnVal = -1;
        //     }
        //     return returnVal;
        // }





        public int Save_Detail_Information_1
            (
             int varCustomerID,
             int varCouponID,
             DataSet SQL_MyDataSet_Product_Information,
             int varReferenceID,
             int varNumberingsystemDetailID,
             DateTime varTransactiondate,
             int varCreatedByID,
             int varLoginRoleTypeID,
             DataSet SQL_MyDataSet_Detail_Information,
             string varDiscountName,
             Boolean varUsePercentage,
             decimal varDiscountAmt,
             decimal varDiscountPercentage,
             DateTime varStartDate,
             DateTime varEndDate,
             Boolean varCouponRequired,
             int varPreUnits,
             int varDiscounttype,
            int varEvents,
            int varLoginOrganizationUnitID,
            decimal  varDiscountFlatCharge
            )
        {
            int returnVal = 0;
            varCouponID = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_Coupon";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountName", varDiscountName);
                SQL_MyCommand.Parameters.AddWithValue("@UsePercentage", varUsePercentage);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountPercentage", varDiscountPercentage);
                SQL_MyCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyCommand.Parameters.AddWithValue("@CouponRequired", varCouponRequired);
                SQL_MyCommand.Parameters.AddWithValue("@PreUnits", varPreUnits);
                SQL_MyCommand.Parameters.AddWithValue("@Discounttype", varDiscounttype);
                SQL_MyCommand.Parameters.AddWithValue("@loginUserID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@Events", varEvents);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmt", varDiscountAmt);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountFlatCharge", varDiscountFlatCharge);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CouponID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@CouponID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varDiscountName = SQL_MyCommand.Parameters["@CouponID"].Value.ToString();
                SQL_MyCommand.Transaction.Commit();
                if (returnVal == 0)
                {
                    Product_Details_Insert(varCustomerID, varCouponID, SQL_MyDataSet_Product_Information, varCreatedByID);
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                varDiscountName = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                varDiscountName = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }

        public DataSet Search1
            (
            int varCouponID,
            int varCustomerID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Coupon";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CouponID", varCouponID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DiscountName", varDiscountName);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UsePercentage", varUsePercentage);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DiscountPercentage", varDiscountPercentage);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CouponRequired", varCouponRequired);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreUnits", varPreUnits);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Discounttype", varDiscounttype);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Events", varEvents);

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

        public int Save_Detail_Information_Update
                    (
                     int varCustomerID,
                     int varCouponID,
                     DataSet SQL_MyDataSet_Product_Information,
                     int varReferenceID,
                     int varNumberingsystemDetailID,
                     DateTime varTransactiondate,
                     int varCreatedByID,
                     int varLoginRoleTypeID,
                     DataSet SQL_MyDataSet_Detail_Information,
                     string varDiscountName,
                     Boolean varUsePercentage,
                     decimal varDiscountAmt,
                     decimal varDiscountPercentage,
                     DateTime varStartDate,
                     DateTime varEndDate,
                     Boolean varCouponRequired,
                     int varPreUnits,
                     int varDiscounttype,
                    int varEvents,
                    int varLoginOrganizationUnitID,
                    decimal  varDiscountFlatCharge
                    )
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_Coupon";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CouponID", varCouponID);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountName", varDiscountName);
                SQL_MyCommand.Parameters.AddWithValue("@UsePercentage", varUsePercentage);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountPercentage", varDiscountPercentage);
                SQL_MyCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyCommand.Parameters.AddWithValue("@CouponRequired", varCouponRequired);
                SQL_MyCommand.Parameters.AddWithValue("@PreUnits", varPreUnits);
                SQL_MyCommand.Parameters.AddWithValue("@Discounttype", varDiscounttype);
                //SQL_MyCommand.Parameters.AddWithValue("@loginUserID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@Events", varEvents);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmt", varDiscountAmt);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountFlatCharge", varDiscountFlatCharge);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                SQL_MyCommand.Transaction.Commit();

                if (returnVal == 0)
                {
                    Product_Details_Insert(varCustomerID, varCouponID, SQL_MyDataSet_Product_Information, varCreatedByID);
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                varDiscountName = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                varDiscountName = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }



        public DataSet Search(int varCouponID,
            int varCustomerID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Coupon_ApplicableProducts";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CouponID", varCouponID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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



        //CouponDetails

        public int Save_CouponViewDetail_Information_Update
      (

       int varCouponID,
         int varCustomerID,
         int varLoginUserID,
          DataSet SQL_MyDataSet_Detail_Information

      )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

            try
            {



                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_CouponDetails";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CouponID", Convert.ToInt32(varCouponID));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(varCustomerID));
                        SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt32(varLoginUserID));
                        SQL_MyCommand.Parameters.AddWithValue("@CouponDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsUsed", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsUsed"]));
                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }

            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;

            }
            catch (Exception exc)
            {
                throw exc;
                returnVal = -1;

            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }





    }
}
