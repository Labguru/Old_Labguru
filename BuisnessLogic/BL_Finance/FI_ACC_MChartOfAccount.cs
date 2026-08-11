using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
    public class FI_ACC_MChartOfAccount
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        // Gokul
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
          (
               System.Web.SessionState.HttpSessionState Session,
               int varChartOfAccountID,
               string varCodeDescription,
               bool varDeactivate,
               bool varShowAll,
               byte varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_MChartofaccount_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }
        //
        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varChartofaccountCode)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_FI_ACC_MChartOfAccount";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ChartofaccountCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ChartofaccountCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varChartofaccountCode = SQL_MyCommand.Parameters["@ChartofaccountCode"].Value.ToString();

                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varChartofaccountCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varChartofaccountCode = "";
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

        public int Update
           (int varChartofaccountID,
               string varCode,
               string varDescription,
               int varModifyByID,
               bool varAutomaticNumberingSystem)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_FI_ACC_MChartOfAccount";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@ChartofaccountID", varChartofaccountID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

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
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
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



        public int Delete(int varChartofaccountID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_FI_ACC_MChartOfAccount";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@ChartofaccountID", varChartofaccountID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MChartOfAccount";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch 
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
        }

        public bool Check_For_Existing_ChartofAccount(int varChartOfAccountID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_FI_ACC_MChartOfAccount_IsExists](" + varChartOfAccountID + ")";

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

        public bool FI_MChartOfAccount_IsDeactivate(int varChartofAccountID)
        {
            bool varReturnValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_FI_mchartofaccount_deactivate](" + varChartofAccountID + ")";
                return varReturnValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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
    }
}
