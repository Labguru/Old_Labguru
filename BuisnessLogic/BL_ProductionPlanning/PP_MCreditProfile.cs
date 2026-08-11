using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_MCreditProfile
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varIsCurrent,
                decimal varCurrentOutstanding,
                bool varIsPhase1,
                decimal varPhase1Outstanding,
                bool varIsPhase2,
                decimal varPhase2Outstanding,
                bool varIsPhase3,
                decimal varPhase3Outstanding,
                bool varIsPhase4,
                decimal varPhase4Outstanding,
                bool varIsPhase5,
                decimal varPhase5Outstanding,
                bool varIsPhase6,
                decimal varPhase6Outstanding,
                bool varIsPhase7,
                decimal varPhase7Outstanding,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCreditProfileCode)
        {
            int returnval = 0;
            int varCreditProfileID;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MCreditProfile";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@IsCurrent", varIsCurrent);
                SQL_MyCommand.Parameters.AddWithValue("@CurrentOutstanding", varCurrentOutstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase1", varIsPhase1);
                SQL_MyCommand.Parameters.AddWithValue("@Phase1Outstanding", varPhase1Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase2", varIsPhase2);
                SQL_MyCommand.Parameters.AddWithValue("@Phase2Outstanding", varPhase2Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase3", varIsPhase3);
                SQL_MyCommand.Parameters.AddWithValue("@Phase3Outstanding", varPhase3Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase4", varIsPhase4);
                SQL_MyCommand.Parameters.AddWithValue("@Phase4Outstanding", varPhase4Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase5", varIsPhase5);
                SQL_MyCommand.Parameters.AddWithValue("@Phase5Outstanding", varPhase5Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase6", varIsPhase6);
                SQL_MyCommand.Parameters.AddWithValue("@Phase6Outstanding", varPhase6Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase7", varIsPhase7);
                SQL_MyCommand.Parameters.AddWithValue("@Phase7Outstanding", varPhase7Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CreditProfileCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CreditProfileCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CreditProfileID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CreditProfileID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varCreditProfileCode = SQL_MyCommand.Parameters["@CreditProfileCode"].Value.ToString();
                varCreditProfileID = Convert.ToInt32(SQL_MyCommand.Parameters["@CreditProfileID"].Value);
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varCreditProfileCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varCreditProfileCode = "";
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
            (int varCreditProfileID,
            string varCode,
            string varDescription,
            bool varIsCurrent,
            decimal varCurrentOutstanding,
            bool varIsPhase1,
            decimal varPhase1Outstanding,
            bool varIsPhase2,
            decimal varPhase2Outstanding,
            bool varIsPhase3,
            decimal varPhase3Outstanding,
            bool varIsPhase4,
            decimal varPhase4Outstanding,
            bool varIsPhase5,
            decimal varPhase5Outstanding,
            bool varIsPhase6,
            decimal varPhase6Outstanding,
            bool varIsPhase7,
            decimal varPhase7Outstanding,
            int varModifyByID,
            bool varAutomaticNumberingSystem)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MCreditProfile";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CreditProfileID", varCreditProfileID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@IsCurrent", varIsCurrent);
                SQL_MyCommand.Parameters.AddWithValue("@CurrentOutstanding", varCurrentOutstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase1", varIsPhase1);
                SQL_MyCommand.Parameters.AddWithValue("@Phase1Outstanding", varPhase1Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase2", varIsPhase2);
                SQL_MyCommand.Parameters.AddWithValue("@Phase2Outstanding", varPhase2Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase3", varIsPhase3);
                SQL_MyCommand.Parameters.AddWithValue("@Phase3Outstanding", varPhase3Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase4", varIsPhase4);
                SQL_MyCommand.Parameters.AddWithValue("@Phase4Outstanding", varPhase4Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase5", varIsPhase5);
                SQL_MyCommand.Parameters.AddWithValue("@Phase5Outstanding", varPhase5Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase6", varIsPhase6);
                SQL_MyCommand.Parameters.AddWithValue("@Phase6Outstanding", varPhase6Outstanding);
                SQL_MyCommand.Parameters.AddWithValue("@IsPhase7", varIsPhase7);
                SQL_MyCommand.Parameters.AddWithValue("@Phase7Outstanding", varPhase7Outstanding);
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

        public int Delete
            (int varCreditProfileID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MCreditProfile";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CreditProfileID", varCreditProfileID);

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
            (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCreditProfileID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {


            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCreditProfile";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreditProfileID", varCreditProfileID);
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

    }
}
