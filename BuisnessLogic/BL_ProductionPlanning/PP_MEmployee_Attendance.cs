using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_MEmployee_Attendance
    {
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;

        public DataSet Search_Detail_Information
          (
            short varSoftwareSubComponentID,
            DateTime varFromDate,
            DateTime varToDate,
            int varDepartment,
            int varEmployee,
            int varOUId, int varlocation,
            string varSelectedEmployees,int varType,int varProcessID,
            bool varTimeInTimeOut, bool varMorethanDutyHr,
             int varLoginCompanyID, int varLoginUserID
          )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_memployee_attendance";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUId", varOUId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LocationID", varlocation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", 1);                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MultipleEmp", varSelectedEmployees);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Type", varType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowTimeINTimeOut", varTimeInTimeOut);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowMoreThanDutyHr", varMorethanDutyHr);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);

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
            return returnDataSet;
        }

        public DataSet Verify_Attendance_Search_Detail_Information
         (
           short varSoftwareSubComponentID,
           DateTime varFromDate,
           DateTime varToDate,
           int varDepartment,
           int varEmployee,
           int varOUId,
           int varVerifyStatus, 
           int varLoaction,
           bool varShowInProperInOut,
           int varLoginUserID,
           int varLoginCompanyID
         )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployee_Verify_Attendance";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUId", varOUId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VerifyStatus", varVerifyStatus);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LocationID", varLoaction);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowInProperInOut", varShowInProperInOut);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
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
            return returnDataSet;
        }
        public DataSet Verify_Attendance
        (
         string varDataSetName,
         string varTableName,
         int varLoginUserID,
         DataSet Ds

        )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_update_PP_MEmployee_Verify_Attendance";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", Ds.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);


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
            return returnDataSet;
        }


        public DataSet Rectify_Attendance
      (
       string varDataSetName,
       string varTableName,
       int varLoginUserID,
       DataSet Ds

      )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_update_PP_MEmployee_Rectify_Attendance";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", Ds.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);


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
            return returnDataSet;
        }

        //=======================================================================================
        //Vishal

        public DataSet View_EmployeeInOutDetails_Report
          (
            int employeeID,
            DateTime dtSelectedDate,
            out DataSet returnDataSet
          )
        {
            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select__EmployeeInOutDetails_Report";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", employeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectedDate", dtSelectedDate);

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
            return returnDataSet;
        }

        public DataSet View_EmployeeAdjustmentDetails_Report
     (
       int employeeID,
       DateTime dtSelectedDate,
       out DataSet returnDataSet
     )
        {
            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_EmployeeAttendanceAdjustmentDetails_Report";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", employeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectedDate", dtSelectedDate);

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
            return returnDataSet;
        }
        //=======================================================================================


        public int Save_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                // SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                // SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeAttendanceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MEmployee_Attendance";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        // SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeAttendanceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeAttendanceID"]));

                        // SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeAttendanceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MEmployee_Attendance";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        // SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeAttendanceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeAttendanceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TimeIn", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TimeIn", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"]));
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TimeOut", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TimeOut", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]));
                        }

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Absent", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Absent"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalTime"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TotalTime", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TotalTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalTime"]));
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //  SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }

            return returnVal;
        }
        public DataSet Search_Detail_Information_HR_TEmployeeShortFallAdjustment
  (
     int varAdjustmentTypeID,
     int varOUID,
     int varEmployeeID,

     int varYear,
     string varMonth,
     bool varShowAdjust,
     int varSituationID,
     int varLocationID,
     out string varGetValidationMsg, int varLoginUserID
            , int VarLoginCompanyID
  )
        {
            DataSet returnDataSet = new DataSet();
            varGetValidationMsg = "";
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_EmployeeMonthlyShortFallHrsOrDayAdjustment";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdjustmentTypeID", varAdjustmentTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsAdjust", varShowAdjust);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LocationID", varLocationID);
                //Output Parameter
                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@ValidationMsg", SqlDbType.NVarChar, 1000));
                SQL_MyDataAdapter.SelectCommand.Parameters["@ValidationMsg"].Direction = ParameterDirection.Output;
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);

                SQL_MyDataAdapter.Fill(returnDataSet);

                varGetValidationMsg = SQL_MyDataAdapter.SelectCommand.Parameters["@ValidationMsg"].Value.ToString();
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
            return returnDataSet;
        }

        public DataSet Save_Detail_Information_HR_TEmployeeShortFallAdjustment
          (
              System.Web.SessionState.HttpSessionState Session,
              int varCreatedByID,
              DataSet SQL_MyDataSet_Detail_Information,
              int varAdjustmentTypeID,
              bool varShowAdjust
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_insert_EmployeeMonthlyShortFallHrsOrDayAdjustment";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", SQL_MyDataSet_Detail_Information.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", SQL_MyDataSet_Detail_Information.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", SQL_MyDataSet_Detail_Information.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varCreatedByID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdjustmentTypeID", varAdjustmentTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAdjust", varShowAdjust);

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
            return returnDataSet;
        }



    }
}
