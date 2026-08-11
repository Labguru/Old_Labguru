using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_ProductionPlanning
{
    public class PP_MCustomer_Coupon
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;
        SqlDataAdapter SQL_MyDataAdapter;

        public int Insert
            (
                int varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information,
                int varCustomerID,
                string varDiscountName,
                Boolean varUsePercentage,
                decimal varDiscountAmt,
                decimal varDiscountPercentage,
                DateTime varStartDate,
                DateTime varEndDate,
                Boolean varCouponRequired,
                int varPreUnits,
                int varDiscounttype,
                out int varCouponID,
                DataSet SQL_MyDataSet_Product_Information,
                int varEvents,
                decimal varDiscountFlatCharge,
                string varRemarks,
                string varTransactionNumber,
                decimal varCouponAmount
            )
        {
            int returnval = 0;
            varCouponID = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information_1(varSoftwareSubComponentID, varReferenceID, varLoginOrganizationUnitID, varNumberingsystemDetailID, varTransactiondate, varCreatedbyID, varLoginRoleTypeID, SQL_MyDataSet_Detail_Information, SQL_MyTran, varCustomerID,
                       varDiscountName, varUsePercentage, varDiscountAmt, varDiscountPercentage, varStartDate, varEndDate, varCouponRequired, varPreUnits, varDiscounttype, out varCouponID, SQL_MyDataSet_Product_Information, varEvents, varDiscountFlatCharge, varRemarks, varTransactionNumber, varCouponAmount);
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

        public int Save_Detail_Information
              (
              int varSoftwareSubComponentID,
              int varReferenceID,
              int varLoginOrganizationUnitID,
              int varNumberingsystemDetailID,
              DateTime Transactiondate,
              int varCreatedByID,
              int varLoginRoleTypeID,
              DataSet SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran,
              int varCustomerID,
              string varDiscountName,
              Boolean varUsePercentage,
              decimal varDiscountAmt,
              decimal varDiscountPercentage,
              DateTime varStartDate,
              DateTime varEndDate,
              Boolean varCouponRequired,
              int varPreUnits,
              int varDiscounttype,
              int varCouponID,
              DataSet SQL_MyDataSet_Product_Information)
        {
            int returnVal = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_CouponDetails";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponID", varCouponID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Transactiondate", Transactiondate);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Transactionnumber", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TransactionNo"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", varCustomerID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Product_Information(varCustomerID, varCouponID, varCreatedByID, SQL_MyDataSet_Product_Information);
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

        public int Save_Detail_Product_Information
      (
        int varCustomerID,
        int varCouponID,
         int varCreatedByID,
        DataSet SQL_MyDataSet_Product_Information)
        {
            int returnVal = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Product_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_Coupon_ApplicableProducts";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponID", varCouponID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;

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

        public int Save_Detail_Information_1
        (
              int varSoftwareSubComponentID,
              int varReferenceID,
              int varLoginOrganizationUnitID,
              int varNumberingsystemDetailID,
              DateTime varTransactiondate,
              int varCreatedByID,
              int varLoginRoleTypeID,
              DataSet SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran,
              int varCustomerID,
              string varDiscountName,
              Boolean varUsePercentage,
              decimal varDiscountAmt,
              decimal varDiscountPercentage,
              DateTime varStartDate,
              DateTime varEndDate,
              Boolean varCouponRequired,
              int varPreUnits,
              int varDiscounttype,
              // decimal DiscountFlatAmt,
              out int varCouponID,
              DataSet SQL_MyDataSet_Product_Information,
              int varEvents,
              decimal varDiscountFlatCharge,
            string varRemarks,
            string varTransactionNumber,
            decimal varCouponAmount
            )
        {
            int returnVal = 0;
            varCouponID = 0;
            try
            {

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_Coupon";
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountName", varDiscountName);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UsePercentage", varUsePercentage);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountAmt", varDiscountAmt);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountPercentage", varDiscountPercentage);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponRequired", varCouponRequired);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PreUnits", varPreUnits);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discounttype", varDiscounttype);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@loginUserID", varCreatedByID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Events", varEvents);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountFlatCharge", varDiscountFlatCharge);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", varRemarks); 
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber); 
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponAmount", varCouponAmount);

                SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@CouponID", SqlDbType.Int, 15));
                SQL_MyCommand_DetailInformation.Parameters["@CouponID"].Direction = ParameterDirection.Output;

                SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;

                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                varCouponID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@CouponID"].Value);

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(varSoftwareSubComponentID, varReferenceID, varLoginOrganizationUnitID, varNumberingsystemDetailID, varTransactiondate, varCreatedByID, varLoginRoleTypeID, SQL_MyDataSet_Detail_Information, SQL_MyTran, varCustomerID,
                        varDiscountName, varUsePercentage, varDiscountAmt, varDiscountPercentage, varStartDate, varEndDate, varCouponRequired, varPreUnits, varDiscounttype, varCouponID, SQL_MyDataSet_Product_Information);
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
        public DataSet GetTransactionDetail(string varTransactionNumber)
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "USP_Select_TransactionDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            return returnDataSet;
        }

        public DataSet Search_Reprint
           (short varSoftwareSubComponentID,
               int varLoginUserid,
               byte varLoginRoleTypeID,
               int varReferenceID,
               int varOrganizationUnitID,
               string varCodeFrom,
               string varCodeTo,
               byte varSituationID,
               int varCustomerID
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Coupon_Reprint";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeFrom", varCodeFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeTo", varCodeTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CouponNo", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CouponID", 0);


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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            return returnDataSet;
        }


        /////////      ****         ///////////      *****       //////////     *****     //////////   ****   /////////

        public int Coupon_AddAdditionalInformation_Save_Detail_Information
    (
        int varCouponID,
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
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_Coupon_Remark";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponID", varCouponID);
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
        public DataSet Coupon_Search
       (
           int varCouponID
       )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Coupon_Remark";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CouponID", varCouponID);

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

    }
}
