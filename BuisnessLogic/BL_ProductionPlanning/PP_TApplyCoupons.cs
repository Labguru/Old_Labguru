using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_TApplyCoupons
    {
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand;
        SqlTransaction SQL_MyTran;


        //public void Validate_PP_TJobEntry_AppliedCoupons
        //    (
        //        int varLoginUserID,
        //        int varLoginOrganizationUnitID,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        out string varMessage 
        //    )
        //{
        //    DataSet returnDataSet = new DataSet();
        //    varMessage = "";
        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Validate_PP_TDepartment_Movement";
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Connection.Open();

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOUID", varLoginOrganizationUnitID);
        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDetailID"]));
        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Coupon", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Coupon"].ToString());
        //        SQL_MyDataAdapter.Fill(returnDataSet);

        //        varMessage = SQL_MyDataAdapter.SelectCommand.Parameters["@Message"].Value.ToString();
        //    }
        //    catch
        //    {
        //        returnDataSet = null;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
        //        }
        //    }
        //}

        public int Save_Detail_Information
        (short varSoftwareSubComponentID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varCreatedByID,
            int varLoginRoleTypeID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AppliedCouponID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AppliedCouponID"].ToString()) != 0))
                        {

                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                            {
                                SQL_MyCommand_DetailInformation.Parameters.Clear();
                                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_AppliedCoupons";
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AppliedCouponID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AppliedCouponID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Coupon", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Coupon"].ToString());

                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AppliedCouponID"].ToString()) == 0)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false) && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Coupon"].ToString() != "")
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_AppliedCoupons";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SelectedTeeth", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SelectedTeeth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Coupon", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Coupon"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Price", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Price"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Discount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FlatAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FlatAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //}

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AppliedCouponID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_AppliedCoupons";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AppliedCouponID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AppliedCouponID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SelectedTeeth", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SelectedTeeth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Coupon", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Coupon"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Price", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Price"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Discount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FlatAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FlatAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyBy", varCreatedByID);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }

                if (returnVal == 0)
                {
                    SQL_MyCommand_DetailInformation.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_DetailInformation.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
            }
            return returnVal;
        }

        public DataSet Search_Detail_Information
        (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerID,
                int varJobEntryID,
                int varJobEntryReferenceID,
                int varProductID,
                int varJobDesignID,
                string varJobEntryNo,
                out SqlDataAdapter returnDataAdapter
        )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_AppliedCoupons";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);


                returnDataAdapter = SQL_MyDataAdapter;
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
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public int JobEntry_ApplyCoupon
        (
        string varTransactionnumber
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_PP_TJobEntry_ApplyCoupon";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
    }
}
