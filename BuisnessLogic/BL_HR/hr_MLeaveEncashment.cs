using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace HR
{
    public sealed class hr_MLeaveEncashment
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTrans;

        public int Insert
            (
                int varReferenceID,
                byte varLoginLanguageID,
                int varEmployeeID,
                int varLeavetypeID,
                DateTime varFromDate,
                DateTime varToDate,
                byte varLeaveForID,
                Int16 varCreatedbyID,
                Int16 varModifyByID,
                 bool varAutomaticNumberingSystem,
                out int varLeaveRegisterID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_tleaveregister";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                //SQL_MyCommand.Parameters.AddWithValue("@LeaveRegisterID", varLeaveRegisterID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@LeavetypeID", varLeavetypeID);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveForID", varLeaveForID);


                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);

                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveRegisterID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@LeaveRegisterID"].Direction = ParameterDirection.Output;

                // SQL_MyCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
                SQL_MyCommand.Connection.Open();

                SQL_MyTrans = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTrans;

                SQL_MyCommand.ExecuteNonQuery();

                SQL_MyCommand.Transaction.Commit();

                varLeaveRegisterID = Convert.ToInt32(SQL_MyCommand.Parameters["@LeaveRegisterID"].Value.ToString());
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varLeaveRegisterID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varLeaveRegisterID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }
        public int Update
           (
                int varLeaveRegisterID,
                int varReferenceID,
                int varEmployeeID,
                int varLeavetypeID,
                DateTime varFromDate,
                DateTime varToDate,
                byte varLeaveForID,

                Int16 varModifyByID,
                bool varAutomaticNumberingSystem

           )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_tleaveregister";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@LeaveRegisterID", varLeaveRegisterID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@LeavetypeID", varLeavetypeID);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveForID", varLeaveForID);

                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@autocodeincremrent", varAutomaticNumberingSystem);


                //  SQL_MyCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
                SQL_MyCommand.Connection.Open();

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
                SQL_MyCommand.Connection.Dispose();
            }
            return returnVal;
        }

        public int Delete(int varLeaveRegisterID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_tleaveregister";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LeaveRegisterID", varLeaveRegisterID);

                // SQL_MyCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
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
               int varLeaveRegisterID,
                int varReferenceID,
                byte varLoginLanguageID,
                int varEmployeeID,
                int varLeavetypeID,
                DateTime varFromDate,
                DateTime varToDate,
                byte varLeaveForID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_tleaveregister";
                //  SQL_MyDataAdapter.SelectCommand.Connection = BL_Common.Login_Inoformation.SQL_MyConnection;
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LeaveRegisterID", varLeaveRegisterID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@LeavetypeID", varLeavetypeID);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveForID", varLeaveForID);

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




