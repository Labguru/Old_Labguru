using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_TLeaveApplication
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran;

        const byte pconstDataSet_Table_TLeaveProcess = 0;

        //public int Insert
        //    (short varSoftwareSubComponentID,
        //        int varReferenceID,
        //        short varCreatedbyID,
        //        short varModifyByID,
        //        DataSet SQL_MyDataSet_Detail_Information
        //    )
        //{
        //    int returnval = 0;

        //    try
        //    {
        //        //New Added Code//
        //        // returnval = Save_Detail_Information(varSoftwareSubComponentID,varReferenceID, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        //        //New Added Code//
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;

        //    }
        //    catch
        //    {
        //        returnval = -1;

        //    }

        //    return returnval;
        //}


        //public int Update
        //    (short varSoftwareSubComponentID,
        //        int varReferenceID,
        //        short varModifyByID,
        //        DataSet SQL_MyDataSet_Detail_Information)
        //{
        //    int returnVal = 0;

        //    try
        //    {
        //        //New Added Code//
        //        // returnVal = Save_Detail_Information(varSoftwareSubComponentID, varReferenceID, varModifyByID, SQL_MyDataSet_Detail_Information);
        //        //New Added Code//
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;

        //    }
        //    catch
        //    {
        //        returnVal = -1;

        //    }

        //    return returnVal;
        //}

        //public DataSet Search
        //     (short varSoftwareSubComponentID,
        //         byte varOrganizationLanguageID,
        //         byte varLoginLanguageid,
        //         short varLoginUserid,
        //         int varLeaveApplicationID,
        //         int varReferenceID,
        //         int varEmployeeID,
        //         int varGradeID,
        //         int varPositionID,
        //         int varDepartmentID,
        //         int varJobID,
        //         int varSupervisorEmployeeID,
        //         string varFromTransactionnumber,
        //         string varToTransactionnumber,
        //         DateTime varFromDate,
        //         DateTime varToDate,
        //         DateTime varFromTime,
        //         DateTime varToTime,
        //         byte varStatusID,
        //         out SqlDataAdapter returnDataAdapter)
        //{
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_tleaveapplication";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveApplicationID", varLeaveApplicationID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GradeID", varGradeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PositionID", varPositionID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobID", varJobID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupervisorEmployeeID", varSupervisorEmployeeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromTransactionnumber", varFromTransactionnumber);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToTransactionnumber", varToTransactionnumber);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromTime", varFromTime);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToTime", varToTime);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch (Exception ex)
        //    {
        //        returnDataSet = null;
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //    returnDataAdapter = SQL_MyDataAdapter;
        //    return returnDataSet;
        //}

        public int SaveDetailInformation
          (   DataSet SQL_MyDataSet_Detail_Information
             )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TLeaveProcess].Rows.Count; i++)
                {   //$$$ Check case for delete 
                        
                   
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TLeaveProcess].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TLeaveProcess].Rows[i]["SingleTransactionAmount"]) != Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TLeaveProcess].Rows[i]["SingleTransactionAmount_Old"])) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TLeaveProcess].Rows[i]["Select_Old"]) == true)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_HR_tleaveapplication";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LeaveApplicationID", varLeaveApplicationID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StatusID", varStatusID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LeaveStatusID", varLeaveStatusID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LeaveTypeSetupID", varLeaveTypeSetupID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AppliedFrom", varAppliedFrom);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AppliedTo", varAppliedTo);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WorkedOnHolidayCount", varWorkedOnHolidayCount);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RequestedUnit", varRequestedUnit);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LeaveReasonUserDefineTypeID", varLeaveReasonUserDefineTypeID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AuthorizedUnit", varAuthorizedUnit);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AuthorizedFrom", varAuthorizedFrom);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AuthorizedTo", varAuthorizedTo);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", varRemark);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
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

        #region---not don
       
        public int Insert
            (
            System.Web.SessionState.HttpSessionState Session, 
             byte varStatusID,
            int varWorkLocationID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntrynumber,
            DateTime varEntrydate,
            byte varAmendmentNo,
            int varEmployeeID,
            byte varLeaveStatusID,
            int varLeaveTypeSetupID,
            DateTime varAppliedFrom,
            DateTime varAppliedTo,
            decimal varWorkedOnHolidayCount,
            decimal varRequestedUnit,
            int varLeaveReasonUserDefineTypeID,
            short varAuthorizedUnit,
            DateTime varAuthorizedFrom,
            DateTime varAuthorizedTo,
            string varRemark,
            bool varAutomaticNumberingSystem,
            int varPrevLeaveApplicationID,
            bool varAuthorize,
            out string varLeaveApplicationTransactionNumber,
            out int varLeaveApplicationID,
            out int varLeaveApplicationReferenceID,
           // DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information
           // DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            int returnval = 0;
            varLeaveApplicationID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication, varLeaveApplicationID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information,(short) (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication, 0, 0, null, varRemark);
                    varRemark = arr[0].ToString();
                }


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_tleaveapplication";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@WorkLocationID", varWorkLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntrynumber", varReferenceEntrynumber);
                SQL_MyCommand.Parameters.AddWithValue("@Entrydate", varEntrydate);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveStatusID", varLeaveStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveTypeSetupID", varLeaveTypeSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@AppliedFrom", varAppliedFrom);
                SQL_MyCommand.Parameters.AddWithValue("@AppliedTo", varAppliedTo);
                SQL_MyCommand.Parameters.AddWithValue("@WorkedOnHolidayCount", varWorkedOnHolidayCount);
                SQL_MyCommand.Parameters.AddWithValue("@RequestedUnit", varRequestedUnit);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveReasonUserDefineTypeID", varLeaveReasonUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizedUnit", varAuthorizedUnit);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizedFrom", varAuthorizedFrom);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizedTo", varAuthorizedTo);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@PrevLeaveApplicationID", varPrevLeaveApplicationID);
               
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveApplicationTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@LeaveApplicationTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveApplicationID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@LeaveApplicationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveApplicationReferenceID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@LeaveApplicationReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varLeaveApplicationTransactionNumber = SQL_MyCommand.Parameters["@LeaveApplicationTransactionNumber"].Value.ToString();
                varLeaveApplicationID = Convert.ToInt32(SQL_MyCommand.Parameters["@LeaveApplicationID"].Value);
                varLeaveApplicationReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@LeaveApplicationReferenceID"].Value);

                //New Added Code//
                if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    //BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication, 0, varLeaveApplicationID, varLeaveApplicationReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);

                    if (returnval == 0 && varAuthorize == true)
                    {
                        returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication, varLeaveApplicationID, varLeaveApplicationReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//  
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varLeaveApplicationTransactionNumber = "";
                varLeaveApplicationID = 0;
                varLeaveApplicationReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varLeaveApplicationTransactionNumber = "";
                varLeaveApplicationID = 0;
                varLeaveApplicationReferenceID = 0;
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
            int varLeaveApplicationID,
            int varReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntrynumber,
            DateTime varEntrydate,
            int varEmployeeID,
            byte varLeaveStatusID,
            int varLeaveTypeSetupID,
            DateTime varAppliedFrom,
            DateTime varAppliedTo,
            decimal varWorkedOnHolidayCount,
            decimal varRequestedUnit,
            int varLeaveReasonUserDefineTypeID,
            short varAuthorizedUnit,
            DateTime varAuthorizedFrom,
            DateTime varAuthorizedTo,
            string varRemark,
            bool varIsAuthorize,
            bool varAutomaticNumberingSystem,
            // DataSet SQL_MyDataSet_Detail_Information,
          DataSet SQL_MyDataSet_LanguageSetting_Information
          // DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
          )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication, varLeaveApplicationID,varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication, varLeaveApplicationID, 0, null, varRemark);
                    varRemark = arr[0].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_tleaveapplication";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LeaveApplicationID", varLeaveApplicationID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntrynumber", varReferenceEntrynumber);
                SQL_MyCommand.Parameters.AddWithValue("@Entrydate", varEntrydate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveStatusID", varLeaveStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveTypeSetupID", varLeaveTypeSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@AppliedFrom", varAppliedFrom);
                SQL_MyCommand.Parameters.AddWithValue("@AppliedTo", varAppliedTo);
                SQL_MyCommand.Parameters.AddWithValue("@WorkedOnHolidayCount", varWorkedOnHolidayCount);
                SQL_MyCommand.Parameters.AddWithValue("@RequestedUnit", varRequestedUnit);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveReasonUserDefineTypeID", varLeaveReasonUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizedUnit", varAuthorizedUnit);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizedFrom", varAuthorizedFrom);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizedTo", varAuthorizedTo);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;


                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication, 0, varLeaveApplicationID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication, varLeaveApplicationID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
          (
            System.Web.SessionState.HttpSessionState Session, 
            int varLeaveApplicationID,
            byte varStatusID,
            int varWorkLocationID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntrynumber,
            DateTime varEntrydate,
            int varEmployeeID,
            byte varLeaveStatusID,
            int varLeaveTypeSetupID,
            int varLeaveReasonUserDefineTypeID,
            string varRemark,
            bool varForLeaveProcess,
            int varSupervisorEmployeeID,
            int varParentPositionID,
            int varParentJobID,
            int varDepartmentID,
            int varParentGradeID,
            DateTime varFromDate,
            DateTime varToDate,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_tleaveapplication";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID",objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveApplicationID", varLeaveApplicationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WorkLocationID", varWorkLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntrynumber", varReferenceEntrynumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Entrydate", varEntrydate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveStatusID", varLeaveStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveTypeSetupID", varLeaveTypeSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveReasonUserDefineTypeID", varLeaveReasonUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForLeaveProcess", varForLeaveProcess);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupervisorEmployeeID", varSupervisorEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varParentPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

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

        #endregion

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Quick_Search
         (
            System.Web.SessionState.HttpSessionState Session, 
            int varLeaveApplicationID,
            byte varStatusID,
            string varTransactionnumber,
            byte varLeaveStatusID,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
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
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_tleaveapplication_quicksearch";

               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID",(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication );
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveApplicationID", varLeaveApplicationID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveStatusID", varLeaveStatusID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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
                   SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
               }
               objLogin_Information = null;
           }
       }

    }
}
