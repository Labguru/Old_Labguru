using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace HR
{
    public sealed class hr_MAutomaticAllotmentConfiguration
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTrans;

        public int Insert
            (
                byte varLoginLanguageID,
                int varLeaveTypeID,
                DateTime varEffectiveFrom,
                int varPeriodInDay,
                int varNoOfLeave,

                Int16 varCreatedbyID,
                Int16 varModifyByID,
                bool varAutomaticNumberingSystem,
                out int varAutoAllotementConfigID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_mautoallotementconfig";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                //SQL_MyCommand.Parameters.AddWithValue("@AutoAllotementConfigID", varAutoAllotementConfigID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveTypeID", varLeaveTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@PeriodInDay", varPeriodInDay);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfLeave", varNoOfLeave);

                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@AutoAllotementConfigID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@AutoAllotementConfigID"].Direction = ParameterDirection.Output;

                // SQL_MyCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTrans = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTrans;
                SQL_MyCommand.ExecuteNonQuery();
                                
                varAutoAllotementConfigID = Convert.ToInt32(SQL_MyCommand.Parameters["@AutoAllotementConfigID"].Value.ToString());

                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varAutoAllotementConfigID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varAutoAllotementConfigID = 0;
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
           (
                int varAutoAllotementConfigID,
                int varLeaveTypeID,
                DateTime varEffectiveFrom,
                int varPeriodInDay,
                int varNoOfLeave,

                Int16 varModifyByID,
                bool varAutomaticNumberingSystem

           )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_mautoallotementconfig";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AutoAllotementConfigID", varAutoAllotementConfigID);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveTypeID", varLeaveTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@PeriodInDay", varPeriodInDay);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfLeave", varNoOfLeave);


                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@autocodeincremrent", varAutomaticNumberingSystem);


                //  SQL_MyCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTrans = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTrans;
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

        public int Delete(int varAutoAllotementConfigID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_mautoallotementconfig";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AutoAllotementConfigID", varAutoAllotementConfigID);

                // SQL_MyCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                int varAutoAllotementConfigID,
                byte varLoginLanguageID,
                int varLeaveTypeID,
                DateTime varEffectiveFrom,
                int varPeriodInDay,
                int varNoOfLeave,

                int varExcludeID,
                int varFuzzySearchOnUniqueField
            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mautoallotementconfig";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                //  SQL_MyDataAdapter.SelectCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Connection.Open();
               

                SQL_MyCommand.Parameters.AddWithValue("@AutoAllotementConfigID", varAutoAllotementConfigID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveTypeID", varLeaveTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@PeriodInDay", varPeriodInDay);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfLeave", varNoOfLeave);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeID", varExcludeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FuzzySearchOnUniqueField", varFuzzySearchOnUniqueField);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch 
            {

            }
            finally
            {
                SQL_MyDataAdapter.SelectCommand.Connection.Close();
            }
            return returnDataSet;
        }

    }
}




