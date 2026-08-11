using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_MEmployeeShiftMapping
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran; //Grid New Code

        public DataSet Search_Detail_Information
        (
            System.Web.SessionState.HttpSessionState Session,
            int varEmployeeID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varParentDepartmentID,
            int varParentJobID,
            int varParentGradeID,
            int varParentPositionID,
            int varParentTimeTableID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MEmployeeShiftMapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeShiftMapping);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentDepartmentID", varParentDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varParentPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentTimeTableID", varParentTimeTableID);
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

        public DataSet Search_Detail_Information_SalaryDetail
            (
        System.Web.SessionState.HttpSessionState Session,
        int varEmployeeID,
        int varParentDepartmentID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployee_SalaryDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentDepartmentID", varParentDepartmentID);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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

        public int Save_Detail_Information_salary_detail
        (System.Web.SessionState.HttpSessionState Session,
            DataSet SQL_MyDataSet_Detail_Information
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

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"].ToString()) != 0) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString()) != 0) &&
                      //(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromYear"].ToString()) != ""
                      (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"].ToString()) != "" && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MEmployee_SalaryDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeSalaryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));


                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        //&& (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromYear"].ToString()) != "" 
                        //&& (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"].ToString()) != ""
                        && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value
                        )
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MEmployee_SalaryDetail";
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
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"].ToString()) != 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                        && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromYear"].ToString()) != "" && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"].ToString()) != "")
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MEmployee_SalaryDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeSalaryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"]));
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
                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}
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

        public int HR_EmployeeTransfer_AttendanceTransfer(System.Web.SessionState.HttpSessionState Session,string EmployeeCode,string DatabaseName,int LoginUserId)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionStringTransfer);
                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_pp_memployee_attendance_biometrics_EmployeeTransfer";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeCode",EmployeeCode);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SourceDatabaseName", DatabaseName);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginUserId",LoginUserId);


               

                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                SQL_MyCommand_DetailInformation.Transaction.Commit();


            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                
                //throw exc;
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }




        public int Save_Detail_Information
        (System.Web.SessionState.HttpSessionState Session,
            DataSet SQL_MyDataSet_Detail_Information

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

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"].ToString()) != 0) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString()) != 0) &&
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MEmployeeShiftMapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeShiftMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));


                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    // if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        //SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MEmployeeShiftMapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentTimeTableID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NewEffectiveFrom", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeWorkingHours", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeWorkingHours"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeWorkingHours"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        //SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_MEmployeeShiftMapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeShiftMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentTimeTableID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeWorkingHours", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeWorkingHours"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeWorkingHours"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}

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
            catch (Exception exc)
            {
                throw exc;
                //returnVal = -1;
                //SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }


        public DataSet HR_SyncAttendance_Check_Detail_Information
        (
            System.Web.SessionState.HttpSessionState Session,
            DateTime dtFromDate,
            DateTime dtToDate,
            string varEmployeeCode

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_SyncAttendance_HR_MEmployeeShiftMapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", dtFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", dtToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCode", varEmployeeCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", 0);
                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception ex)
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


        public int HR_SyncAttendance_Save_Detail_Information
        (
            System.Web.SessionState.HttpSessionState Session,
            DateTime dtFromDate,
            DateTime dtToDate,
            string varEmployeeCode

        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int returnVal = 0;


            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.CommandText = "usp_SyncAttendance_HR_MEmployeeShiftMapping";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@FromDate", dtFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", dtToDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeCode", varEmployeeCode);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", 1);

                SQL_MyCommand.ExecuteNonQuery();

            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;

            }
            catch (Exception exc)
            {

                throw exc;
                //returnVal = -1;
                //SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public byte check_HR_MEmployeeShiftMapping
         (
           int varEmployeeID,
           DateTime varNewEffectiveFrom,
           byte varSituationID
         )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@NewEffectiveFrom", varNewEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_memployeeshiftmapping] ( @EmployeeID, @NewEffectiveFrom, @SituationID)";
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_memployeeshiftmapping] (" + varEmployeeID+ ",'" + varNewEffectiveFrom + "'," + varSituationID + ")";
                return Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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

        public string Validation_HR_MEmployeeShiftMapping
        (
          int varEmployeeID,
          int varShiftID,
          int varSituationID
        )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@ShiftID", varShiftID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Validation_HR_MEmployeeShiftMapping] ( @EmployeeID, @ShiftID, @SituationID)";
                return Convert.ToString(SQL_MyCommand.ExecuteScalar());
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

        //_____________________________________________Department Meppaing_________________________________________________
        //_________________________________________________________________________________________________________________


        public DataSet Department_Search_Detail_Information(System.Web.SessionState.HttpSessionState Session, int varEmployeeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MEmployeeDepartmentmapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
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

        public int Department_Save_Detail_Information(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information)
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

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeDepartmentMappingID"].ToString()) != 0) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString()) != 0) &&
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MEmployeeDepartmentmapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeDepartmentMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeDepartmentMappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));


                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeDepartmentMappingID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    // if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        //SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MEmployeeDepartmentmapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeDepartmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeDepartmentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NewEffectiveFrom", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrentProcessID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeDepartmentMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        //SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_memployeeDepartmentmapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeDepartmentMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeDepartmentMappingID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeDepartmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeDepartmentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrentProcessID"]));
                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}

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
            catch (Exception exc)
            {
                throw exc;
                //returnVal = -1;
                //SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int PP_MEmployee_Transfer_Insert
        (
            System.Web.SessionState.HttpSessionState Session,
            int OrgUnitCodeID,
            int EmployeeID,
            string EmployeeCode,
            string Employee,
            int DepartmentID,
            int ShiftID,
            int DesignationID,
            int EmployeeTypeID,
            int WorkLocationID,
            int AdvanceACGroupID,
            int LoanACGroupID,
            int StateID,
            int CityID,
            DataSet DataSet_transfer
         )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "Usp_Insert_PP_MEmployee_Transfer";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@OUID", OrgUnitCodeID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                SQL_MyCommand.Parameters.AddWithValue("@Employee", Employee);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", DepartmentID);
                SQL_MyCommand.Parameters.AddWithValue("@ShiftID", ShiftID);
                SQL_MyCommand.Parameters.AddWithValue("@DesignationID", DesignationID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeID", EmployeeTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@WorkLocationID", WorkLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@AdvanceACGroupID", AdvanceACGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@LoanACGroupID", LoanACGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@StateID", StateID);
                SQL_MyCommand.Parameters.AddWithValue("@CityID", CityID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);


                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", DataSet_transfer.Tables[0].Rows[0]["Code"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@Description", DataSet_transfer.Tables[0].Rows[0]["Description"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@HandlesDelResponsibility", DataSet_transfer.Tables[0].Rows[0]["HandlesDelResponsibility"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", DataSet_transfer.Tables[0].Rows[0]["GenderID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@DateOfBirth", DataSet_transfer.Tables[0].Rows[0]["DateOfBirth"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@MaritalStatusID", DataSet_transfer.Tables[0].Rows[0]["MaritalStatusID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@NationalityCountryID", DataSet_transfer.Tables[0].Rows[0]["NationalityCountryID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ReligionID", DataSet_transfer.Tables[0].Rows[0]["ReligionID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@DateOfJoining", DataSet_transfer.Tables[0].Rows[0]["DateOfJoining"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", DataSet_transfer.Tables[0].Rows[0]["ReferenceEntryNumber"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodUnit", DataSet_transfer.Tables[0].Rows[0]["ProbationPeriodUnit"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodDurationID", DataSet_transfer.Tables[0].Rows[0]["ProbationPeriodDurationID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeUserdefineTypeID", DataSet_transfer.Tables[0].Rows[0]["EmployeeTypeUserdefineTypeID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationDate", DataSet_transfer.Tables[0].Rows[0]["ConfirmationDate"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@DesignationUserdefineTypeID", DataSet_transfer.Tables[0].Rows[0]["DesignationUserdefineTypeID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ActualConfirmationDate", DataSet_transfer.Tables[0].Rows[0]["ActualConfirmationDate"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@OfficialEmailID", DataSet_transfer.Tables[0].Rows[0]["OfficialEmailID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@PersonalEmailID", DataSet_transfer.Tables[0].Rows[0]["PersonalEmailID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingGroupMember", DataSet_transfer.Tables[0].Rows[0]["PurchasingGroupMember"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@AllowSystemLogin", DataSet_transfer.Tables[0].Rows[0]["AllowSystemLogin"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@UserID", DataSet_transfer.Tables[0].Rows[0]["UserID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@DateOfSeparation", DataSet_transfer.Tables[0].Rows[0]["DateOfSeparation"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ReasonOfSeparationUserdefineTypeID", DataSet_transfer.Tables[0].Rows[0]["ReasonOfSeparationUserdefineTypeID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", 1);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", 1);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", 0);
                SQL_MyCommand.Parameters.AddWithValue("@ShiftID", ShiftID);
                SQL_MyCommand.Parameters.AddWithValue("@LocationID", WorkLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@AirTicketID", DataSet_transfer.Tables[0].Rows[0]["AirTicketID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@BonusTypeID", DataSet_transfer.Tables[0].Rows[0]["BonusTypeID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@Bonus", DataSet_transfer.Tables[0].Rows[0]["Bonus"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@AssetLocationID", DataSet_transfer.Tables[0].Rows[0]["AssetLocationID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@VacationStartDate", DataSet_transfer.Tables[0].Rows[0]["VacationStartDate"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@VacationReentryDate", DataSet_transfer.Tables[0].Rows[0]["VacationReentryDate"].ToString());

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsManager", DataSet_transfer.Tables[0].Rows[0]["EmployeeIsManager"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsPartner", DataSet_transfer.Tables[0].Rows[0]["EmployeeIsPartner"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", DataSet_transfer.Tables[0].Rows[0]["CostCenterID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@Agreementfor", DataSet_transfer.Tables[0].Rows[0]["Agreementfor"].ToString());

                SQL_MyCommand.Parameters.AddWithValue("@EOSCalculationTemplateID", DataSet_transfer.Tables[0].Rows[0]["EOSCalculationTemplateID"].ToString());

                SQL_MyCommand.Parameters.AddWithValue("@BloodGroupID", DataSet_transfer.Tables[0].Rows[0]["BloodGroupID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@TicketMoneyApplicable", DataSet_transfer.Tables[0].Rows[0]["TicketMoneyApplicable"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@SalaryDoesNotDependOnAttendance", DataSet_transfer.Tables[0].Rows[0]["SalaryDoesNotDependOnAttendance"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@RaiseEmployeeDocumentExpiryAlert", DataSet_transfer.Tables[0].Rows[0]["RaiseEmployeeDocumentExpiryAlert"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", DataSet_transfer.Tables[0].Rows[0]["ContactPerson"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", DataSet_transfer.Tables[0].Rows[0]["ContactNumber"].ToString());

                SQL_MyCommand.Parameters.AddWithValue("@RelationUserdefineTypeID", DataSet_transfer.Tables[0].Rows[0]["RelationUserdefineTypeID"].ToString());

                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays1", DataSet_transfer.Tables[0].Rows[0]["VacationAllowForDays1"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays2", DataSet_transfer.Tables[0].Rows[0]["VacationAllowForDays2"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays3", DataSet_transfer.Tables[0].Rows[0]["VacationAllowForDays3"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays4", DataSet_transfer.Tables[0].Rows[0]["VacationAllowForDays4"].ToString());

                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays1", DataSet_transfer.Tables[0].Rows[0]["totalservicedays1"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays2", DataSet_transfer.Tables[0].Rows[0]["totalservicedays2"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays3", DataSet_transfer.Tables[0].Rows[0]["totalservicedays3"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays4", DataSet_transfer.Tables[0].Rows[0]["totalservicedays4"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@TotalLeaves", DataSet_transfer.Tables[0].Rows[0]["TotalLeaves"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeID", EmployeeTypeID);

                SQL_MyCommand.Parameters.AddWithValue("@AuthorizeRedoProcess", DataSet_transfer.Tables[0].Rows[0]["AuthorizeRedoProcess"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@PFno", DataSet_transfer.Tables[0].Rows[0]["PFno"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@UANno", DataSet_transfer.Tables[0].Rows[0]["UANno"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@location", WorkLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@GrossSalary", DataSet_transfer.Tables[0].Rows[0]["GrossSalary"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@SalaryType", DataSet_transfer.Tables[0].Rows[0]["SalaryType"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeWorking", DataSet_transfer.Tables[0].Rows[0]["EmployeeWorking"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@BankName", DataSet_transfer.Tables[0].Rows[0]["BankName"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@AccountNo", DataSet_transfer.Tables[0].Rows[0]["AccountNo"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@SalaryBaseOn", DataSet_transfer.Tables[0].Rows[0]["SalaryBaseOn"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@PANNo", DataSet_transfer.Tables[0].Rows[0]["PANNo"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ESICNo", DataSet_transfer.Tables[0].Rows[0]["ESICNo"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@BankAccActivationDate", DataSet_transfer.Tables[0].Rows[0]["BankAccActivationDate"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@HolidayMasterID", DataSet_transfer.Tables[0].Rows[0]["HolidayMasterID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizeRequery", DataSet_transfer.Tables[0].Rows[0]["AuthorizeRequery"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@IsRepotingMang", DataSet_transfer.Tables[0].Rows[0]["IsRepotingMang"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@MangerRepotingID", DataSet_transfer.Tables[0].Rows[0]["MangerRepotingID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ISPhysicallydisable", DataSet_transfer.Tables[0].Rows[0]["ISPhysicallydisable"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", DepartmentID);
                SQL_MyCommand.Parameters.AddWithValue("@IsLeft", DataSet_transfer.Tables[0].Rows[0]["IsLeft"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@StateID", StateID);
                SQL_MyCommand.Parameters.AddWithValue("@AdharCardNo", DataSet_transfer.Tables[0].Rows[0]["AdharCardNo"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@IFSCcode", DataSet_transfer.Tables[0].Rows[0]["IFSCcode"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", DataSet_transfer.Tables[0].Rows[0]["GeneralLedgerAccountID"].ToString());

                SQL_MyCommand.Parameters.AddWithValue("@OptForPF", DataSet_transfer.Tables[0].Rows[0]["OptForPF"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@OptforESIC", DataSet_transfer.Tables[0].Rows[0]["OptforESIC"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@SmeAsCurrAdd", DataSet_transfer.Tables[0].Rows[0]["SmeAsCurrAdd"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", OrgUnitCodeID);
                SQL_MyCommand.Parameters.AddWithValue("@AttendanceBasedonShift", DataSet_transfer.Tables[0].Rows[0]["AttendanceBasedonShift"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@TDSApplicable", DataSet_transfer.Tables[0].Rows[0]["TDSApplicable"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@AadharcarInfo", DataSet_transfer.Tables[0].Rows[0]["AadharcarInfo"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@AdvanceACGroup", DataSet_transfer.Tables[0].Rows[0]["AdvanceACGroup"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@LoanAdvanceGroup", DataSet_transfer.Tables[0].Rows[0]["LoanAdvanceGroup"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@LoginChartOfAccountID", DataSet_transfer.Tables[0].Rows[0]["LoginChartOfAccountID"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@ControlAccountTypeID", Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Employee));
                SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@LocalCurrencyID", DataSet_transfer.Tables[0].Rows[0]["CurrencyID"].ToString());


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionStringTransfer);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                if (returnval == 0)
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
                objLogin_Information = null;
            }
            return returnval;
        }


        public int PP_MEmployeeTransferDetail_Insert
        (
            System.Web.SessionState.HttpSessionState Session,
            int OrgUnitCodeID,
            int EmployeeID,
            int DepartmentID,
            int ShiftID,
            int DesignationID,
            int EmployeeTypeID,
            int WorkLocationID,
            int AdvanceACGroupID,
            int LoanACGroupID,
            int StateID,
            int CityID,
            int varCostCenter
            ,string TransferTo
         )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "Usp_insert_PP_MEmployeeTransferDetail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@OUID", OrgUnitCodeID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", DepartmentID);
                SQL_MyCommand.Parameters.AddWithValue("@ShiftID", ShiftID);
                SQL_MyCommand.Parameters.AddWithValue("@DesignationID", DesignationID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeID", EmployeeTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@WorkLocationID", WorkLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@AdvanceACGroupID", AdvanceACGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@LoanACGroupID", LoanACGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@StateID", StateID);
                SQL_MyCommand.Parameters.AddWithValue("@CityID", CityID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID); 
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", varCostCenter);
                SQL_MyCommand.Parameters.AddWithValue("@TransferTo", TransferTo);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                if (returnval == 0)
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
                objLogin_Information = null;
            }
            return returnval;
        }

        

        public bool Check_Employee_Exists(
            string EmployeeCode,
            string Employee
            )
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {

                SQL_MyCommand.CommandType = CommandType.Text;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                SQL_MyCommand.Parameters.AddWithValue("@Employee", Employee);

                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Employee_Exists]( @EmployeeCode, @Employee)";

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionStringTransfer);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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
            return varRetValue;
        }
        public DataSet GetChartOfAccountIdAndCompanyId(System.Web.SessionState.HttpSessionState Session, int OrganizationUnitID)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Get_ChartOfAccountIdAndCompamyId_EmployeeTransfer";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionStringTransfer);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", OrganizationUnitID);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch(Exception ex)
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


        public DataSet Search_Detail_Information_Tranfer
        (
            System.Web.SessionState.HttpSessionState Session,
            int varEmployeeID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_memployeeshiftmapping_Tranfer";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close(); // dispose to close added by Milind
                }
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public int Save_Detail_Information_Transfer
          (
              System.Web.SessionState.HttpSessionState Session,
              int varEmployee,
              DataSet SQL_MyDataSet_Detail_Information
          )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionStringTransfer);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand_DetailInformation.Parameters.Clear();
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    //    && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    //{
                    SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MEmployeeShiftMapping";
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployee);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentTimeTableID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetShiftID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NewEffectiveFrom", Convert.IsDBNull(objLogin_Information.NullDate));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeWorkingHours", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeWorkingHours"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeWorkingHours"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", 1);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", 1);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));

                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                }
                SQL_MyCommand_DetailInformation.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                throw exc;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }


        public bool fn_check_AttendenceProcess
           (
                int varEmployeeID,
                DateTime varFromDate,
                DateTime varToDate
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
                SQL_MyCommand.CommandText = "select [dbo].[fn_check_AttendanceProcessed_ForShiftMapping] (" + varEmployeeID + ",'" + varFromDate.ToString("yyyy-MM-dd") + "','" + varToDate.ToString("yyyy-MM-dd") + "')";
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


        public int IncentiveTemplate_Save_Detail_Information(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information)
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

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "Usp_Delete_HR_MEmployee_IncentiveTemplate_Mapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentiveTemplateMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateMappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateMappingID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "Usp_Insert_HR_MEmployee_IncentiveTemplate_Mapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentIncentiveTemplateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentIncentiveTemplateID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsActive", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsActive"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "Usp_Update_HR_MEmployee_IncentiveTemplate_Mapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentiveTemplateMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateMappingID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentIncentiveTemplateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentIncentiveTemplateID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsActive", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsActive"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));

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
            catch (Exception exc)
            {
                throw exc;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }
        public DataSet IncentiveTemplate_Search_Detail_Information(System.Web.SessionState.HttpSessionState Session, int varEmployeeID, int varLoginUserID, int VarLoginCompanyID,int varOUID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_HR_MEmployee_IncentiveTemplate_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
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
    }
}
