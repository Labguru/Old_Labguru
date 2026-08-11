using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
namespace BL_HR
{
    public class HR_Edit_Attendance
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_DetailInformation;
        //Search_Detail_Information
        public DataSet Search
                    (
                       //System.Web.SessionState.HttpSessionState Session,
                       int varEmployeeID,
                       DateTime varDate,
                        int varDepartmentID
                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployee_Attendance_Biometrics";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", varDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);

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


        public DataSet Search_Attendance_Adjus
            (
               int varEmployeeID,
               string varMonth,
            int varYear,
            int varOrganizationUnitID,
            DateTime Date, int AttendanceType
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TAttendanceAdjustment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForMonth", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForYear", varYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttendanceType", AttendanceType);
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


        //rupesh
        public DataSet Search_Allowance_Adjus
           (
              int varEmployeeID,
              string varMonth,
           int varYear,
           int varOrganizationUnitID,
           DateTime Date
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TAllowanceAdjustment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForMonth", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForYear", varYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", Date);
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







        public DataSet Search_Calendar
            (
              int varEmployeeID,
               int Month,
               int Year
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployee_Attendance_Biometrics_HrsMonthly";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", Month);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", Year);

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
        //Save
        public int Save_EmployeeAdvance_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               DataSet SQL_MyDataSet_Detail_Information,
               int varModifyByID,
               int varEmployeeID,
               DateTime varDate,
               bool varIsAbsent,
               string varRemarks,
                bool varIsHoliday
           )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MEmployee_Attendance_Absent";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Date", varDate);
                SQL_MyCommand.Parameters.AddWithValue("@Absent", varIsAbsent);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemarks);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@RemoveAttendanceForSundayOrHoliday", varIsHoliday);
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LogID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MEmployee_Attendance_Biometrics";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@LogID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LogID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LogID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MEmployee_Attendance_Biometrics";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand.Transaction = SQL_MyTran;							



                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AttendanceDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@InOut", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InOut"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ConsiderInOut", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderInOut"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LogID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_pp_memployee_attendance_Biometrics";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        // SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LogID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LogID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AttendanceDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@InOut", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InOut"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ConsiderInOut", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderInOut"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }

        public bool Check_IsVerifiedAttendance
      (
          int EmployeeID,
          DateTime dtAttendanceDate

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

                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_PP_MEmployee_Attendance_IsVerify] (" + EmployeeID + ",'" + Convert.ToDateTime(dtAttendanceDate).ToString("yyyy-MM-dd") + "')";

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


        public DataSet Search_Process_Attendance_GetDetail
                    (
                        //System.Web.SessionState.HttpSessionState Session,
                        int varEmployeeID,
                        int varDepartmentID,
                        string varSelectedMonth,
                        string varSelectedYear,
                         int varOrganizationUnitID,
                         int varProcessAttendanceID,
                         int varReferenceID,
                         int varSituationID,
                         out string varErrorMsg, int varLoginUserID
            , int VarLoginCompanyID,
                         int varCategory

                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                varErrorMsg = "";
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_Process_Attendance_GetDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUId", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessAttendanceID", varProcessAttendanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCategoryID", varCategory);
                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception ex)
            {
                varErrorMsg = ex.Message;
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


        public DataSet Search_ProcessTargetUnits_GetDetail
                    (
                        int varOrganizationUnitID,
                        int varDepartmentID,
                        int varEmployeeID,
                        DateTime varFromDate,
                        DateTime varToDate,
                        int varProcessTargetUnitsID,
                        int varProcessTargetUnitReferenceID,
                        int varSituationID,
                        out string varErrorMsg

                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                varErrorMsg = "";
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TProcessTargetUnit_GetDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUId", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessTargetUnitsID", varProcessTargetUnitsID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessTargetUnitReferenceID", varProcessTargetUnitReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception ex)
            {
                varErrorMsg = ex.Message;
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

        public int Insert
           (
                System.Web.SessionState.HttpSessionState Session,

               string varTransactionNumber,
               DateTime varTransactionDate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               string varRemark,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               string varDataBaseName,
               string varTableName,
               int varLoginUserID,
               out int varProcessEmployeePaymentReceiptID,
               out int varProcessEmployeePaymentReceiptReferenceID,
            out string varProcessEmployeePaymentReceiptTransactionNumber
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {

                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_Process_Attendance_Header";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@Processno", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@Processno"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessAttendanceID", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@ProcessAttendanceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessAttendanceReferenceID", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@ProcessAttendanceReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//


                SQL_MyCommand.ExecuteNonQuery();
                varProcessEmployeePaymentReceiptTransactionNumber = SQL_MyCommand.Parameters["@Processno"].Value.ToString();
                varProcessEmployeePaymentReceiptID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessAttendanceID"].Value);
                varProcessEmployeePaymentReceiptReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessAttendanceReferenceID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, 0, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyTran.Connection);
                //}
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, SQL_MyTran, SQL_MyCommand.Connection);
                }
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
                varProcessEmployeePaymentReceiptTransactionNumber = "";
                varProcessEmployeePaymentReceiptID = 0;
                varProcessEmployeePaymentReceiptReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varProcessEmployeePaymentReceiptTransactionNumber = "";
                varProcessEmployeePaymentReceiptID = 0;
                varProcessEmployeePaymentReceiptReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnval;
        }

        public int Save_HR_TProcessTargetUnit
          (
               System.Web.SessionState.HttpSessionState Session,

              string varTransactionNumber,
              DateTime varTransactionDate,
              string varReferenceEntryNumber,
              DateTime varEntryDate,
              string varRemark,
              bool varAutomaticNumberingSystem,
              DataSet SQL_MyDataSet_Detail_Information,
              string varDataBaseName,
              string varTableName,
              int varLoginUserID,
               DateTime varFromDate,
            DateTime varToDate,
              out int varProcessTargetUnitID,
           out int varProcessTargetUnitReferenceID,
           out string varProcessTransactionNumber
           )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {

                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_TProcessTargetUnit_Header";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcessTargetUnits);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@Processno", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@Processno"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessTargetUnitID", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@ProcessTargetUnitID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessTargetUnitReferenceID", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@ProcessTargetUnitReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//


                SQL_MyCommand.ExecuteNonQuery();
                varProcessTransactionNumber = SQL_MyCommand.Parameters["@Processno"].Value.ToString();
                varProcessTargetUnitID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessTargetUnitID"].Value);
                varProcessTargetUnitReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessTargetUnitReferenceID"].Value);


                if (returnval == 0)
                {
                    returnval = Save_HR_TProcessTargetUnitDetail(Session, SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID, varProcessTargetUnitID, varProcessTargetUnitReferenceID, SQL_MyTran, SQL_MyCommand.Connection);
                }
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
                varProcessTransactionNumber = "";
                varProcessTargetUnitID = 0;
                varProcessTargetUnitReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varProcessTransactionNumber = "";
                varProcessTargetUnitID = 0;
                varProcessTargetUnitReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnval;
        }

        public DataSet Check_Process_Attendance_Detail
               (
                DataSet SQL_MyDataSet_Detail_Information,
                string varDataBaseName,
                string varTableName,
                int varLoginUserID,
                int varSituationID,
                out string varErrorMsg
               )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                varErrorMsg = "";
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Check_HR_Process_Attendance_Detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataBaseName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", (SQL_MyDataSet_Detail_Information == null ? "" : SQL_MyDataSet_Detail_Information.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception ex)
            {
                returnDataSet = null;
                varErrorMsg = ex.Message;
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

        public int Update
           (
                System.Web.SessionState.HttpSessionState Session,
             int varProcessAttendanceID,
            int varReferenceID,
                DateTime varTransactionDate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               string varRemark,
               DataSet SQL_MyDataSet_Detail_Information,
               string varDataBaseName,
               string varTableName, int varLoginUserID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {

                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_Update_HR_Process_Attendance_Header";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                //SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance);
                //SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);

                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessAttendanceID", varProcessAttendanceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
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
                    returnval = Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID, varProcessAttendanceID, varReferenceID, SQL_MyTran, SQL_MyCommand.Connection);
                }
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
        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                DataSet SQL_MyDataSet_Detail_Information,
                string varDataBaseName,
                string varTableName,
                int varLoginUserID,
                int varProcessAttendanceID,
                int varReferenceID,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection
            )
        {

            int returnVal = 0;
            try
            {

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_Process_Attendance_Detail";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DataSetName", varDataBaseName);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@xmltext", (SQL_MyDataSet_Detail_Information == null ? "" : SQL_MyDataSet_Detail_Information.GetXml()));

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessAttendanceID", varProcessAttendanceID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();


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


        public int Save_HR_TProcessTargetUnitDetail
     (
         System.Web.SessionState.HttpSessionState Session,
         DataSet SQL_MyDataSet_Detail_Information,
         string varDataBaseName,
         string varTableName,
         int varLoginUserID,
         int varProcessTargetUnitID,
         int varProcessTargetUnitReferenceID,
         SqlTransaction SQL_MyTran,
         System.Data.SqlClient.SqlConnection SQL_MyConnection
     )
        {

            int returnVal = 0;
            try
            {

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_TProcessTargetUnit_Detail";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DataSetName", varDataBaseName);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@xmltext", (SQL_MyDataSet_Detail_Information == null ? "" : SQL_MyDataSet_Detail_Information.GetXml()));

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessTargetUnitID", varProcessTargetUnitID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessTargetUnitReferenceID", varProcessTargetUnitReferenceID);

                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();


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

        public int DeletedProcessAttendance(int varProcessAttendanceID, int varDeletedReferenceID)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_Process_Attendance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@ProcessAttendanceID", varProcessAttendanceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varDeletedReferenceID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();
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
            }
            return returnval;
        }

        public int Delete_HR_TProcessTargetUnit(int varProcessTargetUnitID, int varProcessTargetUnitReferenceID)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_TProcessTargetUnit";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@ProcessTargetUnitID", varProcessTargetUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessTargetUnitReferenceID", varProcessTargetUnitReferenceID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();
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
            }
            return returnval;
        }

        //

        public DataSet Search_Earning_Deduction_Deatil
                    (
                        int varEmployeeID,
                        string varSelectedMonth,
                        string varSelectedYear,
             byte varSituationID
                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Earning_Deduction";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Situation", varSituationID);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Process_Attendance_Header
              (
                System.Web.SessionState.HttpSessionState Session,

                string varProcessNumber,
                string varReferenceEntryNumber,
                DateTime varTransactionDate,
                DateTime varEntryDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter, int varLoginUserID
            , int VarLoginCompanyID,int varOUID
            )
        {

            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_Process_Attendance_Header";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Processno", varProcessNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);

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
                objLogin_Information = null;
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_ProcessTargetUnits_Header
          (
            System.Web.SessionState.HttpSessionState Session,

            string varProcessNumber,
            string varReferenceEntryNumber,
            DateTime varTransactionDate,
            DateTime varEntryDate,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
        )
        {

            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TProcessTargetUnit_Header";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Processno", varProcessNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);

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
                objLogin_Information = null;
            }
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Process_Attendance_Detail
              (
                System.Web.SessionState.HttpSessionState Session,
                string varSelectedMonth,
                string varSelectedYear,
                string varProcessNumber,
                string varReferenceEntryNumber,
                DateTime varTransactionDate,
                DateTime varEntryDate, int varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varEmployeeID
            )
        {

            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_Process_Attendance_Detail";//usp_select_HR_TProcessAttendance
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Processno", varProcessNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@situation", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                objLogin_Information = null;
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_HR_TProcessTargetUnit_Detail
           (
             System.Web.SessionState.HttpSessionState Session,

             string varProcessNumber,
             string varReferenceEntryNumber,
             DateTime varTransactionDate,
             DateTime varEntryDate, int varSituationID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter
         )
        {

            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TProcessTargetUnit_Detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Processno", varProcessNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);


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
                objLogin_Information = null;
            }
        }
        public string Save_Attendance_Insert_Monthly
   (
      System.Web.SessionState.HttpSessionState Session,
            int varMonth,
            int varYear,
            int varModifybyID,
               int varEmployeeID,
               List<DateTime> varDate,
               bool varIsAbsent,
               string varRemarks
   )
        {
            string returnval = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                string varDates = "";
                for (int i = 0; i < varDate.Count; i++)
                {
                    varDates = varDates + varDate[i].ToString("yyyy-MM-dd") + ",";
                }
                if (varDate.Count > 0)
                {
                    varDates = varDates.Remove(varDates.Length - 1);
                    // string varDates = string.Join(",", varDate.ToArray());

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_insert_PP_MEmployee_Attendance_Biometrics_HrsMonthly";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                    // SQL_MyCommand.Parameters.AddWithValue("@AttendanceDate", varDate[i]);
                    SQL_MyCommand.Parameters.AddWithValue("@AttendanceDate", objLogin_Information.NullDate);
                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifybyID);
                    SQL_MyCommand.Parameters.AddWithValue("@Dates", varDates);


                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }

                    SQL_MyCommand.ExecuteNonQuery();
                }

                //SQL_MyCommand = new SqlCommand();
                //SQL_MyCommand.CommandText = "usp_update_PP_MEmployee_Attendance_Biometrics_HrsMonthly";
                //SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                //SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyCommand.Parameters.AddWithValue("@Month", varMonth);
                //SQL_MyCommand.Parameters.AddWithValue("@Year", varYear);
                //SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                //SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifybyID);
                //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                //if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                //{
                //    SQL_MyCommand.Connection.Open();
                //}

                //SQL_MyCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                returnval = ex.Message;
            }
            catch (Exception ex)
            {
                returnval = ex.Message;
            }
            return returnval;
        }


        public string Save_Saturday_Attendance_Monthly()
        {
            string returnval = "";
          
            try
            {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandText = "usp_Insert_Saturday_Attendance";
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                   


            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }

            SQL_MyCommand.ExecuteNonQuery();
              
                
            }
            catch (SqlException ex)
            {
                returnval = ex.Message;
            }
            catch (Exception ex)
            {
                returnval = ex.Message;
            }
            return returnval;
        }

        public string Save_Attendance_Delete_Monthly
    (
            System.Web.SessionState.HttpSessionState Session,
            int varMonth,
            int varYear,
            int varModifybyID,
            int varEmployeeID,
            List<DateTime> varDate,
            bool varIsAbsent,
            string varRemarks
)
        {
            string returnval = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                string varMissingDates = "";
                for (int i = 0; i < varDate.Count; i++)
                {
                    varMissingDates = varMissingDates + varDate[i].ToString("yyyy-MM-dd") + ",";
                }
                if (varDate.Count > 0)
                {
                    varMissingDates = varMissingDates.Remove(varMissingDates.Length - 1);
                    // string varMissingDates = string.Join(",", varDate.ToArray());
                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_delete_PP_MEmployee_Attendance_Biometrics_HrsMonthly";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                    // SQL_MyCommand.Parameters.AddWithValue("@Date", varDate[i]);
                    SQL_MyCommand.Parameters.AddWithValue("@Date", objLogin_Information.NullDate);
                    SQL_MyCommand.Parameters.AddWithValue("@MissingDates", varMissingDates);
                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifybyID);
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }

                    SQL_MyCommand.ExecuteNonQuery();
                }

                //SQL_MyCommand = new SqlCommand();
                //SQL_MyCommand.CommandText = "usp_update_PP_MEmployee_Attendance_Biometrics_HrsMonthly";
                //SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                //SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyCommand.Parameters.AddWithValue("@Month", varMonth);
                //SQL_MyCommand.Parameters.AddWithValue("@Year", varYear);
                //SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                //SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifybyID);
                //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                //if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                //{
                //    SQL_MyCommand.Connection.Open();
                //}

                //SQL_MyCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                returnval = ex.Message;
            }
            catch (Exception ex)
            {
                returnval = ex.Message;
            }
            return returnval;
        }



        public int Save_AttendanceAdjustment_Information
   (
       System.Web.SessionState.HttpSessionState Session,
       DataSet SQL_MyDataSet_Detail_Information,
       int varModifyByID
   )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceAdjustmentID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_HR_TAttendanceAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@AttendanceAdjustmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceAdjustmentID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceAdjustmentID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TAttendanceAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@HRs", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HRs"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HRs"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Mins", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Day", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Day"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Day"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsProcessed", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Isapproved", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Isapproved"].ToString());
                        //SQL_MyCommand.Parameters.AddWithValue("@AdjustmentDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentDate"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AdjustmentDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentDate"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentDate"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceAdjustmentID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_HR_TAttendanceAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        // SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AttendanceAdjustmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceAdjustmentID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@HRs", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HRs"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HRs"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Mins", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Day", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Day"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Day"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Isapproved", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Isapproved"].ToString());
                        //SQL_MyCommand.Parameters.AddWithValue("@AdjustmentDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentDate"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AdjustmentDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentDate"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentDate"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }



        public int Save_AttendanceAdjustment_Bulk_Insert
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
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TAttendanceAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@HRs", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HRs"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HRs"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Mins", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Day", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Day"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Day"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsProcessed", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Isapproved", 1);
                        SQL_MyCommand.Parameters.AddWithValue("@AdjustmentDate", objLogin_Information.NullDate);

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
                    //$$$ Check case for update                     
                }

                //SQL_MyCommand.Transaction.Commit();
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


        //rupesh

        public int Save_AllowanceAdjustment_Information
   (
       System.Web.SessionState.HttpSessionState Session,
       DataSet SQL_MyDataSet_Detail_Information,
       int varModifyByID
   )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceAdjustmentID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_HR_TAllowanceAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@AllowanceAdjustmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceAdjustmentID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceAdjustmentID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TAllowanceAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AllowanceType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceType"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceType"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AdjustmentType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentType"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentType"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsProcessed", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceAdjustmentID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_HR_TAllowanceAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        // SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AllowanceAdjustmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceAdjustmentID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AllowanceType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceType"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceType"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AdjustmentType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentType"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentType"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }


        public DataSet Search_SalaryHold
           (
              int varEmployeeID,
              string varMonth,
           int varYear,
           int varOrganizationUnitID, int varLoginUserID, int VarLoginCompanyID
           )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TSalaryHold";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForMonth", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForYear", varYear);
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


        public int Insert_SalaryHold_DetailInforamtion(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information, int varModifyByID)
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHoldID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_HR_TSalaryHold";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHoldID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHoldID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHoldID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TSalaryHold";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsSalaryBlocked", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSalaryBlocked"].ToString() == "0" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSalaryBlocked"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Dont_send_pay_slip", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Dont_send_pay_slip"].ToString() == "0" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Dont_send_pay_slip"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsProcessed", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);


                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHoldID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_HR_TSalaryHold";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        // SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHoldID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHoldID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@AllowanceType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceType"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AllowanceType"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsSalaryBlocked", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSalaryBlocked"].ToString() == "0" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSalaryBlocked"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Dont_send_pay_slip", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSalaryBlocked"].ToString() == "0" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Dont_send_pay_slip"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }


        public DataSet Search_Attendance_Adjus_Bulk
            (
                int varAttendanceType,
                int varShiftID,
                DateTime varDate
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TAttendanceAdjustment_Bulk";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", varDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShiftID", varShiftID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttendanceType", varAttendanceType);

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




        public DataSet Process_Attendance_Employee_Search
                 (
                    System.Web.SessionState.HttpSessionState Session,
                    int varEmployeeID,
                    int varProcessAttendanceID,
                    int varReferenceID,
                    int varSituationID,
                    decimal varESICAmount
                   )
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();

            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_Utility";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessAttendanceID", varProcessAttendanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ESICAmount", varESICAmount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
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





        public int Update_ESIC
            (System.Web.SessionState.HttpSessionState Session,
                    int varEmployeeID,
                    int varProcessAttendanceID,
                    int varReferenceID,
                    int varSituationID,
                    decimal varESICAmount
            )
        {
            int returnVal = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_select_HR_Utility";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessAttendanceID", varProcessAttendanceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyCommand.Parameters.AddWithValue("@ESICAmount", varESICAmount);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();
                if (returnVal == 0)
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

        public int Save_CfOtAndLeaveAdjustment
        (
        System.Web.SessionState.HttpSessionState Session,
        DataSet SQL_MyDataSet_Detail_Information,
        int varTypeID,
        int varModifyByID,
        int varAttendanceTypeID
        )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_Hr_TCfOTAndLeaveAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", varTypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@AttendanceTypeID", varAttendanceTypeID);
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

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_Hr_TCfOTAndLeaveAdjustment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@HRs", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Hrs"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Hrs"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Mins", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Days", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Days"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Days"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsProcessed", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", varTypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@AttendanceTypeID", varAttendanceTypeID);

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

                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    //{

                    //    SQL_MyCommand = new SqlCommand();
                    //    SQL_MyCommand.CommandText = "usp_update_Hr_TCfOTAndLeaveAdjustment";
                    //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    //    // SQL_MyCommand.Transaction = SQL_MyTran;

                    //    SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@ID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Hrs", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Hrs"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Hrs"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Mins", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mins"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Days", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Days"].ToString() == "" ? 0 : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Days"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@ForMonth", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ForMonth"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));                       
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                    //    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand.Connection.Open();
                    //    }

                    //    SQL_MyCommand.ExecuteNonQuery();
                    //}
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
            return returnval;
        }



        public DataSet Search_CfOtAndLeaveAdjustment
            (
                int varEmployeeID,
                int varOrganizationUnitID,
                int varYear,
                string varMonth,
                int varTypeID,
                int varAttendanceTypeID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Hr_TCfOTAndLeaveAdjustment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttendanceTypeID", varAttendanceTypeID);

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


        public DataSet Get_CfOtAndLeaveAdjustment_Balance
           (
               int varEmployeeID,
               int varTypeID,
               int varAttendanceTypeID,
               int varSituationID
           )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Get_Hr_TCfOTAndLeaveAdjustment_Balance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttendanceTypeID", varAttendanceTypeID);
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
            }
            return returnDataSet;
        }




        public int Save_CompOffAdjustment_Information
       (
           int varModifyByID,
           int varEmployeeID,
           DateTime varDate,
           bool varIsCompOffAdjustment,
           string varRemarks,
           DateTime varCompOffAdjustmentDate,
           DateTime varTimeIn,
           DateTime varTimeOut,
           DateTime varTotalTime,
           out string Transactionnumber,
           out int CompOffAdjustmentID,
           int updateCompOffAdjustmentID,
           string CompOffAdjustmentNo

       )
        {
            int returnval = 0;
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "Usp_Insert_HR_TCompOffAdjustment";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Date", varDate);
                SQL_MyCommand.Parameters.AddWithValue("@IsCompOffAdjustment", varIsCompOffAdjustment);
                SQL_MyCommand.Parameters.AddWithValue("@CompOffAdjustmentDate", varCompOffAdjustmentDate);
                SQL_MyCommand.Parameters.AddWithValue("@TimeIn", varTimeIn);
                SQL_MyCommand.Parameters.AddWithValue("@TimeOut", varTimeOut);
                SQL_MyCommand.Parameters.AddWithValue("@TotalTime", varTotalTime);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemarks);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateCompOffAdjustmentID", updateCompOffAdjustmentID);
                SQL_MyCommand.Parameters.AddWithValue("@CompOffAdjustmentNo", CompOffAdjustmentNo);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Transactionnumber", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@Transactionnumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CompOffAdjustmentID", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@CompOffAdjustmentID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                Transactionnumber = SQL_MyCommand.Parameters["@Transactionnumber"].Value.ToString();
                CompOffAdjustmentID = Convert.ToInt32(SQL_MyCommand.Parameters["@CompOffAdjustmentID"].Value);
            }
            catch (SqlException ex)
            {
                Transactionnumber = "";
                CompOffAdjustmentID = 0;
                returnval = ex.Number;
            }
            catch
            {
                Transactionnumber = "";
                CompOffAdjustmentID = 0;
                returnval = -1;
            }
            finally
            {           
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }


        public DataSet Search_HR_TCompOffAdjustment
            (
                DateTime varDate,
                int varEmployeeID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_select_HR_TCompOffAdjustment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", varDate);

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


        public int Delete_TCompOff(int varCompOffAdjustmentID, string Transactionnumber)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_TCompOffAdjustment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CompOffAdjustmentID", varCompOffAdjustmentID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", Transactionnumber);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();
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
            }
            return returnval;
        }
    }
}
