using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_Controlling
{
    public class Ctrl_MProfitCenterGroup
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;

        public int Insert
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string  varCode,
                string  varDescription,
                short varCreatedbyID,
                short varModifyByID,
                bool    varManualNumberingtype,
                out string varProfitCenterCode
            )
        {

            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_ctrl_mprofitcentergroup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varManualNumberingtype);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProfitCenterGroupCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ProfitCenterGroupCode"].Direction = ParameterDirection.Output;

                
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.ExecuteNonQuery();
                varProfitCenterCode = SQL_MyCommand.Parameters["@ProfitCenterGroupCode"].Value.ToString();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varProfitCenterCode = "";
            }
            catch
            {
                returnval = -1;
                varProfitCenterCode = "";
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }


        public int Update
            (
                int varProfitCenterGroupID,
                string varCode,
                string varDescription,
                short varModifyByID              
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_ctrl_mprofitcentergroup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@ProfitCenterGroupID", varProfitCenterGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                

                //SQL_MyCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.ExecuteNonQuery();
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
                SQL_MyCommand.Connection.Dispose();
            }
            return returnVal;
        }

        public int Delete(int varProfitCenterGroupID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_ctrl_mprofitcentergroup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProfitCenterGroupID", varProfitCenterGroupID);

                //SQL_MyCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
                SQL_MyCommand.Connection.Open();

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
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }

        public DataSet Search
            (
                int varProfitCenterGroupID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_ctrl_mprofitcentergroup";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@ProfitCenterGroupID", varProfitCenterGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);

                

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch 
            {

            }
            finally
            {
                SQL_MyDataAdapter.SelectCommand.Connection.Close();
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

    }
}
