using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_TAllowanceApplicable
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_DetailInformation;

        public DataSet Search_Allowance_Applicable
          (
              int varEmployeeID,
              int varOrganizationUnitID,
              string varForMonth,
              int varForYear,
              DateTime varDate,
              int varStatusID,
               bool varExportSummary
            , int varLoginUserID
            , int VarLoginCompanyID
          )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TAllowanceApplicable";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForMonth", varForMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForYear", varForYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttendanceDate", varDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Status", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExportSummary", varExportSummary);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);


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

        public int Save_AllowanceApplicable_Insert
              (
              System.Web.SessionState.HttpSessionState Session,
                int varCreatedbyID,
              DataSet SQL_MyDataSet_Detail_Information
          )
        {
            int returnval = 0;
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsProcessed"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TAllowanceApplicable";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@IsSelect", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AttendanceDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceDate"]));                        
                        SQL_MyCommand.Parameters.AddWithValue("@AllowanceTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedbyID);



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
                }


            }
            catch (SqlException ex)
            {
                returnval = ex.Number;

                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception ex)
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

        public bool Check_IsAllowanceApplicableInAttendanceRule
        (
             int varForYear,
             string varForMonth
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

                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_IsAllowanceApplicableInAttendanceRule] (" + varForYear + ",'" + varForMonth + "')";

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

        public bool Check_IsAllowanceApplicableFromPage
     (
           int varEmployeeID,
         DateTime varAttendanceDate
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

                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_IsAllowanceApplicableFromPage](" + varEmployeeID + ",'" + Convert.ToDateTime(varAttendanceDate).ToString("yyyy-MM-dd") + "')";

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
        public string Check_ShortfallAdjustment
   (
         int varEmployeeID,
       DateTime varAttendanceDate
   )
        {

            string varRetValue = "";

            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_ShortfallAdjustment](" + varEmployeeID + ",'" + Convert.ToDateTime(varAttendanceDate).ToString("yyyy-MM-dd") + "')";

                varRetValue = Convert.ToString(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                varRetValue = ex.Message;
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
