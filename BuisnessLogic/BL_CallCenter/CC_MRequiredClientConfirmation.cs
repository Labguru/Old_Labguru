using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_CallCenter
{
    public class CC_MRequiredClientConfirmation
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran; //Grid New Code

        public int Save_Detail_Information
            (short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginReferenceID,
                int varOrganizationUnitID,
                int varRequestCreatedByID,
                int varRequestModifyByID,
                DataSet SQL_MyDataSet_Detail_Information)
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

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerConfirmationID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.Clear();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TCustomerConfirmation";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerConfirmationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerConfirmationID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        }
                    }

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerConfirmationID"]) == 0)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TCustomerConfirmation";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginOrganizationUnitID", Convert.ToInt16(varOrganizationUnitID));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredConfirmation", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredConfirmation"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerSuggestion", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSuggestion"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestedEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestedEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestDateTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestDateTime"]));
                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignToEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignToEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignDateTime", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignDateTime"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ContactedEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ContactedEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ContactedDateTime", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ContactedDateTime"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConfirmationReceived", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConfirmationReceived"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Viewed", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Viewed"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestCreatedByID", varRequestCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestModifyByID", varRequestCreatedByID);

                        //Output Parameter
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@CustomerConfirmationID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@CustomerConfirmationID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@CustomerConfirmationReferenceID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@CustomerConfirmationReferenceID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerConfirmationID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TCustomerConfirmation";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerConfirmationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerConfirmationID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredConfirmation", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredConfirmation"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerSuggestion", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSuggestion"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestedEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestedEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestDateTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestDateTime"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignToEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignToEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignDateTime", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignDateTime"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ContactedEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ContactedEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ContactedDateTime", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ContactedDateTime"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConfirmationReceived", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConfirmationReceived"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Viewed", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Viewed"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestModifyByID", varRequestCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ViewedByID", varRequestCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignedByID", varRequestCreatedByID);

                        
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                }
                SQL_MyCommand_DetailInformation.Transaction.Commit();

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
                    SQL_MyCommand_DetailInformation.Connection.Close();
                }
            }
            return returnVal;
            
        }

        public int Save_Detail_Information_AssignedToEmployee
            (short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginReferenceID,
                int varOrganizationUnitID,
                int varRequestCreatedByID,
                int varRequestModifyByID,
                DataSet SQL_MyDataSet_Detail_Information)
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
                {   
                    //$$$ Check case for update
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerConfirmationID"]) != 0)
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TCustomerConfirmation";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerConfirmationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerConfirmationID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredConfirmation", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredConfirmation"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerSuggestion", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSuggestion"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestedEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestedEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestDateTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestDateTime"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignToEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignToEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignDateTime", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignDateTime"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ContactedEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ContactedEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ContactedDateTime", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ContactedDateTime"]);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConfirmationReceived", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConfirmationReceived"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Viewed", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Viewed"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequestModifyByID", varRequestCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ViewedByID", varRequestCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignedByID", varRequestCreatedByID);


                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                }
                SQL_MyCommand_DetailInformation.Transaction.Commit();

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
                    SQL_MyCommand_DetailInformation.Connection.Close();
                }
            }
            return returnVal;

        }

        public DataSet Search
            (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerConfirmationID,
                int varReferenceID,
                int varRequestedEmployeeID,
                int varAssignToEmployeeID,
                DateTime varAssignedDate,
                int varJobEntryID,
                int varJobEntryReferenceID,
                int varCountryID,
                int varCustomerID,
                int varBranchID,
                string varReferenceEntryNo,
                byte varAssignedUnAssignedID,
                DateTime varFromDate,
                DateTime varToDatetime,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCustomerConfirmation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerConfirmationID", varCustomerConfirmationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequestedEmployeeID", varRequestedEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssignToEmployeeID", varAssignToEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("AssignedDate", varAssignedDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CountryID", varCountryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssignedUnAssignedID", varAssignedUnAssignedID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDatetime", varToDatetime);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }
    }
}
