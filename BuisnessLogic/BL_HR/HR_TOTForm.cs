using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_TOTForm
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;


        public int Insert
       (
            System.Web.SessionState.HttpSessionState Session,
                int varSoftwareSubComponentID,
                bool varAutomaticNumberingSystem,
             DateTime varDate,
                int varEmployeeID,
                byte varOTType,
                 DateTime varTimeIn,
                DateTime varTimeOut,
                string varTotalTime,
                decimal varTotalUnit,
                decimal varTotalUnitOT,
                DateTime varOThrs,
                bool varIsApproveRM,
                int varRMID,
                bool varIsApproveHR,
                int varHRID,

                string varSource,
                int varCreatedByID,
                int varModifyByID,
                out string varOTNo,
                 DateTime varExtrahrs,
                 string varRemark,
                int varReasonID,
                out string varErrorMsg,
            string varApplicable_For

       )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            string varMsg = "";
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_TOTForm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Date", varDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OTType", varOTType);

                SQL_MyCommand.Parameters.AddWithValue("@TimeIn", varTimeIn);
                SQL_MyCommand.Parameters.AddWithValue("@TimeOut", varTimeOut);
                SQL_MyCommand.Parameters.AddWithValue("@TotalTime", varTotalTime);
                SQL_MyCommand.Parameters.AddWithValue("@TotalUnitsNormalTime", varTotalUnit);
                SQL_MyCommand.Parameters.AddWithValue("@TotalUnitsOverTime", varTotalUnitOT);
                SQL_MyCommand.Parameters.AddWithValue("@OTHrs", varOThrs);

                SQL_MyCommand.Parameters.AddWithValue("@IsApproveRM", varIsApproveRM);
                SQL_MyCommand.Parameters.AddWithValue("@ApproveRMByID", varRMID);
                SQL_MyCommand.Parameters.AddWithValue("@IsApproveHR", varIsApproveHR);
                SQL_MyCommand.Parameters.AddWithValue("@ApproveHRByID", varHRID);

                SQL_MyCommand.Parameters.AddWithValue("@Source", varSource);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@IsFromBulk", false);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ReasonID", varReasonID);                
                SQL_MyCommand.Parameters.AddWithValue("@Applicable_For", varApplicable_For);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@OTNo", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@OTNo"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ErrorMsg", SqlDbType.VarChar, 1000));
                SQL_MyCommand.Parameters["@ErrorMsg"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@ExtraHrs", varExtrahrs);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varOTNo = SQL_MyCommand.Parameters["@OTNo"].Value.ToString();
                varMsg = SQL_MyCommand.Parameters["@ErrorMsg"].Value.ToString();
                varErrorMsg = varMsg;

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
                varOTNo = "";
                varErrorMsg = SQL_MyCommand.Parameters["@ErrorMsg"].Value.ToString();
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varOTNo = "";
                varErrorMsg = SQL_MyCommand.Parameters["@ErrorMsg"].Value.ToString(); ;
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


        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOTID,
                DateTime varDate,
                int varEmployeeID,
                byte varOTType,
                int varModifyByID,
                 DateTime varTimeIn,
                DateTime varTimeOut,
                string varTotalTime,
                decimal varTotalUnit,
                decimal varTotalUnitOT,
                DateTime varOThrs,
                bool varIsApproveRM,
                int varRMID,
                bool varIsApproveHR,
                int varHRID,
                DateTime varExtrahrs,
                string varRemark,
                int varReasonID,
                string varApplicable_For
             )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_TOTForm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@OTID", varOTID);
                SQL_MyCommand.Parameters.AddWithValue("@Date", varDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OTType", varOTType);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                SQL_MyCommand.Parameters.AddWithValue("@TimeIn", varTimeIn);
                SQL_MyCommand.Parameters.AddWithValue("@TimeOut", varTimeOut);
                SQL_MyCommand.Parameters.AddWithValue("@TotalTime", varTotalTime);
                SQL_MyCommand.Parameters.AddWithValue("@TotalUnitsNormalTime", varTotalUnit);
                SQL_MyCommand.Parameters.AddWithValue("@TotalUnitsOverTime", varTotalUnitOT);
                SQL_MyCommand.Parameters.AddWithValue("@OTHrs", varOThrs);

                SQL_MyCommand.Parameters.AddWithValue("@IsApproveRM", varIsApproveRM);
                SQL_MyCommand.Parameters.AddWithValue("@ApproveRMByID", varRMID);
                SQL_MyCommand.Parameters.AddWithValue("@IsApproveHR", varIsApproveHR);
                SQL_MyCommand.Parameters.AddWithValue("@ApproveHRByID", varHRID);
                SQL_MyCommand.Parameters.AddWithValue("@ExtraHrs", varExtrahrs);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ReasonID", varReasonID);               
                SQL_MyCommand.Parameters.AddWithValue("@Applicable_For", varApplicable_For);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete(
                            int varOTID,
                            int varModifyByID
                          )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_TOTForm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@OTID", varOTID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_TOTForm
           (
               System.Web.SessionState.HttpSessionState Session,
           string varCode,
           DateTime varDate,
           int varEmployeeID,
           byte varOTType,
           int varSituationID,
           out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter
            , int varLoginUserID
            , int VarLoginCompanyID,
               int varOrganizationUnitID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TOT_Form";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", varDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OTType", varOTType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);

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



        public DataSet Search_TOTForm_Bulk(DateTime varDate, byte varOTType,string varEmpCode,int varLocation, int varOUId,string varEmployeeCode_Split, int varSituationID, int varMonth, int varYear, int varLoginUserID, int VarLoginCompanyID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TOTBulk_Form";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", varDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OTType", varOTType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCode", varEmpCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Locationid", varLocation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUId", varOUId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCode_Split", varEmployeeCode_Split);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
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




        public int OTBulk_Insert
                (
                System.Web.SessionState.HttpSessionState Session, DateTime varDate, byte varOTType,
                bool varIsApproveRM,
                int varRMID,
                bool varIsApproveHR,
                int varHRID, bool varAutomaticNumberingSystem, int varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnval = 0;
            // int varUserID = 0;
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                   if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        string varSource = "Labguru";
                        //string varOTNo = "";

                        string varNullDate = "1900-01-01";
                        string varTotalTime = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalTime"]);

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TOTForm";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.HR_TOverrTimeForm);
                        SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OTType", varOTType);
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepartmentID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TotalUnitsNormalTime", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalUnitsNormalTime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TotalUnitsOverTime", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalUnitsOverTime"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@TimeIn", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TimeOut", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TotalTime", (varNullDate + " " + varTotalTime));
                        SQL_MyCommand.Parameters.AddWithValue("@OTHrs", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OTHrs"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@IsNightShift", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsNightShift"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@IsApproveRM", varIsApproveRM);
                        SQL_MyCommand.Parameters.AddWithValue("@ApproveRMByID", varRMID);
                        SQL_MyCommand.Parameters.AddWithValue("@IsApproveHR", varIsApproveHR);
                        SQL_MyCommand.Parameters.AddWithValue("@ApproveHRByID", varHRID);
                        SQL_MyCommand.Parameters.AddWithValue("@ExtraHrs", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExtraHrs"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsFromBulk", true);

                        SQL_MyCommand.Parameters.AddWithValue("@Source", varSource);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedbyID);

                        SQL_MyCommand.Parameters.AddWithValue("@Applicable_For", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Applicable_For"]));

                        SQL_MyCommand.Parameters.Add(new SqlParameter("@OTNo", SqlDbType.NVarChar, 20));
                        SQL_MyCommand.Parameters["@OTNo"].Direction = ParameterDirection.Output;

                        SQL_MyCommand.Parameters.Add(new SqlParameter("@ErrorMsg", SqlDbType.NVarChar, 100));
                        SQL_MyCommand.Parameters["@ErrorMsg"].Direction = ParameterDirection.Output;

                       
                        //SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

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


        public int Save_TOTForm_Bulk(
         System.Web.SessionState.HttpSessionState Session,
        DataSet SQL_MyDataSet_Detail_Information,
        SqlTransaction SQL_MyTran
            )
        {
            int returnval = 0;

            try
            {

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

        //========================\\
        public int Insert_LeaveForm
       (
                System.Web.SessionState.HttpSessionState Session,
                int varSoftwareSubComponentID,
                bool varAutomaticNumberingSystem,
                int varEmployeeID,
                byte varTypeOfLeave,
                string varEmailID,
                string varPhoneno,
                DateTime varFromDate,
                DateTime varToDate,
                DateTime varReportingType,
                DateTime varEntryDate,
                int varTotalLeave,
                string varRemark,
                string varSource,
                bool varIsApprove,
                int varCreatedByID,
                int varModifyByID,
                int varApproveBy,
                out string varLeaveNo
       )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_TLeaveForm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@TypeOfLeave", varTypeOfLeave);
                SQL_MyCommand.Parameters.AddWithValue("@EmailID", varEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@Phoneno", varPhoneno);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReportingDate", varReportingType);
                SQL_MyCommand.Parameters.AddWithValue("@TotalLeave", varTotalLeave);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Source", varSource);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@IsApprove", varIsApprove);
                SQL_MyCommand.Parameters.AddWithValue("@ApproveBy", varApproveBy);
                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveNo", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@LeaveNo"].Direction = ParameterDirection.Output;
                //Output Parameter
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varLeaveNo = SQL_MyCommand.Parameters["@LeaveNo"].Value.ToString();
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
                varLeaveNo = "";
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
                varLeaveNo = "";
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

        public int Update_LeaveForm
            (
               int varLeaveID,
                byte varTypeOfLeave,
                string varEmailID,
                string varPhoneno,
                DateTime varFromDate,
                DateTime varToDate,
                DateTime varReportingType,
                DateTime varEntryDate,
                int varTotalLeave,
                string varRemark,
                bool varIsApprove,
                int varModifyByID,
            int varApproveBy
             )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_TLeaveForm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LeaveID", varLeaveID);
                SQL_MyCommand.Parameters.AddWithValue("@TypeOfLeave", varTypeOfLeave);
                SQL_MyCommand.Parameters.AddWithValue("@EmailID", varEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@Phoneno", varPhoneno);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReportingDate", varReportingType);
                SQL_MyCommand.Parameters.AddWithValue("@TotalLeave", varTotalLeave);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@IsApprove", varIsApprove);
                SQL_MyCommand.Parameters.AddWithValue("@ApproveBy", varApproveBy);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_TLeaveForm
              (
                System.Web.SessionState.HttpSessionState Session,
                string varCode,
                int varEmployeeID,
                byte varTypeOfLeave,
                string varEmailID,
                string varPhoneno,
                DateTime varFromDate,
                DateTime varToDate,
                DateTime varReportingType,
                DateTime varEntryDate,
                int varTotalLeave,
                string varRemark,
                int varsituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter, int varLoginUserID
            , int VarLoginCompanyID
            ,int varOrganizationUnitID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TLeaveForm";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeOfLeave", varTypeOfLeave);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);               
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportingDate", varReportingType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@situationID", varsituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOrganizationUnitID);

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
            catch(Exception ex)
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

        public int Delete_TLeaveform(int varLeaveID)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_TLeaveForm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@LeaveID", varLeaveID);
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