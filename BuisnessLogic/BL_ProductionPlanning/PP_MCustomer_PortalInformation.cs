using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MCustomer_PortalInformation
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran;

        public int Save
        (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            int varCustomerID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_CustomerBranch_Detail_Information,
            DataSet SQL_MyDataSet_CustomerBranchDoctor_Detail_Information
        )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_CustomerBranch_Detail_Information, SQL_MyDataSet_CustomerBranchDoctor_Detail_Information, SQL_MyTran);
                if (returnVal == 0)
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
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
                returnVal = ex.Number;

            }
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
                returnVal = -1;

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


        public int Delete
            (
                int varCustomerID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_mcustomer_portalinfo";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerPortalID", 0);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public DataSet Search_Detail_Information
                   (short varSoftwareSubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageID,
                    int varCustomerPortalID,
                    int varCustomerID
                   )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_mcustomer_portalinfo";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);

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

        private int Save_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varCustomerID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_CustomerBranch_Detail_Information,
               DataSet SQL_MyDataSet_CustomerBranchDoctor_Detail_Information,
               SqlTransaction SQL_MyTran
              )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPortalID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_PP_mcustomer_portalinfo";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerPortalID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPortalID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        BL_ProductionPlanning.PP_MCustomerPortal_Branch.RemoveCustomer_Branch_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPortalID"]), SQL_MyTran, SQL_MyTran.Connection);
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPortalID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_PP_mcustomer_portalinfo";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Password", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Password"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RoleID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmailID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DisplayName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisplayName"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MobileNo", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNo"])); 
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Language", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Language"]));
                        SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@CustomerPortalID", SqlDbType.Int));
                        SQL_MyCommand_Detail_Information.Parameters["@CustomerPortalID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                        if (SQL_MyDataSet_CustomerBranch_Detail_Information != null)
                        {
                            BL_ProductionPlanning.PP_MCustomerPortal_Branch.SaveCustomer_Branch_Detail_Information(Session, Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@CustomerPortalID"].Value.ToString()), SQL_MyDataSet_CustomerBranch_Detail_Information, SQL_MyDataSet_CustomerBranchDoctor_Detail_Information, i.ToString(), SQL_MyTran, SQL_MyTran.Connection);
                        }

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPortalID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_PP_mcustomer_portalinfo";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerPortalID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPortalID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Password", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Password"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RoleID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmailID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Deactivate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deactivate"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DisplayName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisplayName"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MobileNo", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNo"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Language", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Language"]));
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                        if (SQL_MyDataSet_CustomerBranch_Detail_Information != null)
                        {
                            BL_ProductionPlanning.PP_MCustomerPortal_Branch.SaveCustomer_Branch_Detail_Information(Session, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPortalID"]), SQL_MyDataSet_CustomerBranch_Detail_Information, SQL_MyDataSet_CustomerBranchDoctor_Detail_Information, i.ToString(), SQL_MyTran, SQL_MyTran.Connection);
                        }
                    }
                }

            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch(Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }

        //Neha
        public bool Check_UserNameExist
            (
            string varUserName,
            int CustomerPortalID
            )
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_check_UserNameExist] ('" + varUserName + "'," + CustomerPortalID +")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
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
