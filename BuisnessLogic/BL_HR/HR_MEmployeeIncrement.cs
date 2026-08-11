using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Web.UI;
using System.Data.OleDb;

namespace BL_HR
{
    public class HR_MEmployeeIncrement
    {
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran; //Grid New Code
        SqlCommand SQL_MyCommand;
        public DataSet Search_Detail_Information_SalaryDetail
            (
        System.Web.SessionState.HttpSessionState Session,
        int varEmployeeID,
        int varParentDepartmentID,
        int varCalendarID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployeeIncrement";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentDepartmentID", varParentDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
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
                objLogin_Information = null;
            }
            return returnDataSet;
        }


        public DataSet Search_Detail_Information_IncrementSlip
           (
       System.Web.SessionState.HttpSessionState Session,
        int varEmployeeID,
           int varSituationID
           )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployee_Increment_slip";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }


        public int EmployeeIncrementSlip_Export
     (
          int varEmployeeID,
          string varYear,
          string varServerFolderPath,
          string varPassword,
          int varCreatedByID
     )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Export_PP_MEmployee_Increment_slip";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Year", Convert.ToInt32(varYear));
                SQL_MyCommand.Parameters.AddWithValue("@serverPhysicalFilePath", varServerFolderPath);
                SQL_MyCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);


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
                throw ex;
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

        public int Save_Detail_Information_salary_detail
        (System.Web.SessionState.HttpSessionState Session,
            DataSet SQL_MyDataSet_Detail_Information,
            int varCalendarID
        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand_DetailInformation.Parameters.Clear();

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeIncrementID"].ToString()) != 0) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString()) != 0) &&
                        //(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromYear"].ToString()) != "" && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"].ToString()) != "" 
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MEmployeeIncrement";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeIncrementID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeIncrementID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeIncrementID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                          //&& (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromYear"].ToString()) != "" && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"].ToString()) != ""
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value
                        )
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MEmployeeIncrement";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Salary", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Salary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromMonth", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromMonth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromYear", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromYear"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToMonth", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToMonth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToYear", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CalendarID", varCalendarID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeIncrementID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MEmployeeIncrement";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeIncrementID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeIncrementID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Salary", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Salary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromMonth", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromMonth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromYear", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromYear"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToMonth", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToMonth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToYear", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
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
                objLogin_Information = null;
            }
            return returnVal;
        }


        public bool Check_HR_MEmployeeIncrement_Date
         (
            int varEmployeeIncrementID,
            int varEmployeeID,
            int varFromYear,
            int varFromMonth,
            int varToYear,
            int varToMonth,
            int varSituationID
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


                SQL_MyCommand.CommandText = "select [dbo].[fn_check_PP_MEmployeeIncrement] (" + varEmployeeIncrementID + "," + varEmployeeID + "," + varFromYear + "," + varFromMonth + "," + varToYear + "," + varToMonth + "," + varSituationID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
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


        public DataSet Search_Detail_Information_PerformanceBonus
    (
System.Web.SessionState.HttpSessionState Session,
int varEmployeeID,
int varParentDepartmentID,
int varCalendarID
    )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Hr_MPerformanceBonus";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentDepartmentID", varParentDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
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
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public int Hr_MEmployeePerformanceBonus_Save_Detail_Information
(System.Web.SessionState.HttpSessionState Session,
    DataSet SQL_MyDataSet_Detail_Information,
    int varCalendarID
)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand_DetailInformation.Parameters.Clear();

                    SQL_MyCommand_DetailInformation.CommandText = "usp_update_Hr_MPerformanceBonus";
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerformanceBonusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformanceBonusID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMonthApplicable", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsMonthApplicable"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Month", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Month"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Year", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Year"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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
                objLogin_Information = null;
            }
            return returnVal;
        }



        public int Hr_MEmployeePerformanceBonus_Insert
            (
                System.Web.SessionState.HttpSessionState Session,

                int varEmployeeID, string varPerformanceBonusAmout
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{   //$$$ Check case for delete 
                SQL_MyCommand_DetailInformation.Parameters.Clear();

                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Hr_MPerformanceBonus";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", varPerformanceBonusAmout);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                //}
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
                objLogin_Information = null;
            }
            return returnVal;
        }


        public DataSet Get_Bonus
        (
                System.Web.SessionState.HttpSessionState Session,
                int varEmployeeID, int varCalendarID, int varTypeID, string varMonth, int varYear, int varLoginUserID, int VarLoginCompanyID,int OUID
        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_BONUS_and_LEAVE_SALARY";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Amount", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@month", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@year", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModifyByID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MonthText", varMonth);//Filter
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@YearID", varYear);//Filter
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", OUID);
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
                objLogin_Information = null;
            }
            return returnDataSet;
        }




        public int Bonus_salary_Update
        (System.Web.SessionState.HttpSessionState Session,
            DataSet SQL_MyDataSet_Detail_Information, int varType

        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand_DetailInformation.Parameters.Clear();

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_select_BONUS_and_LEAVE_SALARY";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CalendarID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["calendarID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TypeID", varType);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@month", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Month"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@year", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Year"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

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
                objLogin_Information = null;
            }
            return returnVal;
        }

        public DataSet Gratuity_Import(string varFileType, string varFilePath, int varCalendarID, int varLoginUserId, int varLoginCompanyId, int varOrganizationUnitId)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;


            string varexcelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";
            OleDbConnection conn = new OleDbConnection(varexcelConnectionString);
            try
            {

                string sheet = "Sheet1$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;

                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);

                oad.Fill(My_Excel_DataTable);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Gratuity_ImportData";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", varLoginUserId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyId", varLoginCompanyId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganisaztionId", varOrganizationUnitId);
                SQL_MyDataAdapter.Fill(My_Return_DataSet);

                conn.Close();
                return My_Return_DataSet;
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                My_Return_DataSet = null;
                throw ex;
            }
        }



        public bool Check_calendar_Date
 (
    int varCalendarID,
    DateTime varDate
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

                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyCommand.Parameters.AddWithValue("@Date", varDate);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_calendar_Date]( @CalendarID, @Date)";

                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());

            }
            catch (Exception ex)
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
