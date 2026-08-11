using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
namespace BL_HR
{
    public class HR_MEmployeeWorkProfile
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_Detail_Information;

        public int Insert
        (
            System.Web.SessionState.HttpSessionState Session,
            int varParentWorkProfileID,
            int varWorkProfileID,
            byte varStatusID,
            string varCode,
            string varDescription,
            bool varDeactivate,
            byte varVersionNo,
            bool varIsLastVersion,
            short varNoOfWorkingHoursPerDay,
            short varWorkingDaysInAYear,
            short varOvertimeStartAfter,
            decimal varOvertimeRate,
            decimal varDeductiontimeRate,
            decimal varOvertimeRateOnHoliday,
            decimal varAbsentRateWithPermission,
            decimal varAbsentRateWithoutPermission,
            decimal varToleranceMinutes,
            bool varConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff,
            bool varConsiderOvertimeGraceDurationAsDeduction,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Detail_Information_WeeklyOff,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            bool varActive,
            bool varVersion,
            DateTime varEffectiveFrom,
            DateTime varEffectiveTo,
            out string varWorkProfileCode,
            out int varOutPutWorkProfileID
        )
        {
            int returnval = 0;
            int varOutPutParentWorkProfileID;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                
                //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                //{
                //    ArrayList arr = new ArrayList();
                //    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, varWorkProfileID, 0, varDescription, varComments, null, null, null, null, null, null, null, null, null, null, varProfileDescription, varJobTitle);
                //    varDescription = arr[0].ToString();
                //    varComments = arr[1].ToString();
                //    varProfileDescription = arr[2].ToString();
                //    varJobTitle = arr[3].ToString();

                //}

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_mworkprofile";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentWorkProfileID", varParentWorkProfileID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyCommand.Parameters.AddWithValue("@IsLastVersion", varIsLastVersion);
                SQL_MyCommand.Parameters.AddWithValue("@NumberOfWorkingHoursPerDay", varNoOfWorkingHoursPerDay);
                SQL_MyCommand.Parameters.AddWithValue("@WorkingDaysAYear", varWorkingDaysInAYear);
                SQL_MyCommand.Parameters.AddWithValue("@OvertimeStartAfter", varOvertimeStartAfter);
                SQL_MyCommand.Parameters.AddWithValue("@OvertimeRate", varOvertimeRate);
                SQL_MyCommand.Parameters.AddWithValue("@DeductiontimeRate", varDeductiontimeRate);
                SQL_MyCommand.Parameters.AddWithValue("@OvertimeRateOnHoliday", varOvertimeRateOnHoliday);
                SQL_MyCommand.Parameters.AddWithValue("@AbsentRateWithPermission", varAbsentRateWithPermission);
                SQL_MyCommand.Parameters.AddWithValue("@AbsentRateWithoutPermission", varAbsentRateWithoutPermission);
                SQL_MyCommand.Parameters.AddWithValue("@ToleranceMinutes", varToleranceMinutes);
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff", varConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff);
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderOvertimeGraceDurationAsDeduction", varConsiderOvertimeGraceDurationAsDeduction);

                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);

                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@WorkProfileCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@WorkProfileCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@WorkProfileID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@WorkProfileID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutParentWorkProfileID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@OutPutParentWorkProfileID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                //New Added Code//
                SQL_MyCommand.ExecuteNonQuery();
                varWorkProfileCode = SQL_MyCommand.Parameters["@WorkProfileCode"].Value.ToString();
                varOutPutWorkProfileID = Convert.ToInt32(SQL_MyCommand.Parameters["@WorkProfileID"].Value);
                varOutPutParentWorkProfileID = Convert.ToInt32(SQL_MyCommand.Parameters["@OutPutParentWorkProfileID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description), varOutPutParentWorkProfileID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, 0, varOutPutWorkProfileID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varOutPutWorkProfileID, varVersion, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                    returnval = Save_Detail_Information_WeeklyOff(Session, varOutPutWorkProfileID, varVersion, SQL_MyDataSet_Detail_Information_WeeklyOff, SQL_MyTran, SQL_MyCommand.Connection);

                    if (returnval == 0 && varVersion == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, varOutPutWorkProfileID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend), varOutPutParentWorkProfileID, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }

                    if (returnval == 0 && varActive == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, varOutPutWorkProfileID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), varOutPutParentWorkProfileID, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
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
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varWorkProfileCode = "";
                varOutPutWorkProfileID = 0;
                varOutPutParentWorkProfileID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varWorkProfileCode = "";
                varOutPutWorkProfileID = 0;
                varOutPutParentWorkProfileID = 0;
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
            int varWorkProfileID,
            int varParentWorkProfileID,
            string varCode,
            string varDescription,
            short varNoOfWorkingHoursPerDay,
            short varWorkingDaysInAYear,
            short varOvertimeStartAfter,
            decimal varOvertimeRate,
            decimal varDeductiontimeRate,
            decimal varOvertimeRateOnHoliday,
            decimal varAbsentRateWithPermission,
            decimal varAbsentRateWithoutPermission,
            decimal varToleranceMinutes,
            bool varConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff,
            bool varConsiderOvertimeGraceDurationAsDeduction,
            bool varAutomaticNumberingSystem,
            bool varActive,
            bool varDeactivate,
            DateTime varEffectiveFrom,
            DateTime varEffectiveTo,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Detail_Information_WeeklyOff,
            DataSet SQL_MyDataSet_LanguageSetting_Information
        )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                //{
                //    ArrayList arr = new ArrayList();
                //    if (SQL_MyDataSet_LanguageSetting_Information == null)
                //    {
                //        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, varWorkProfileID, 0);
                //    }
                //    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, varWorkProfileID, 0, varDescription, varComments, null, null, null, null, null, null, null, null, null, null, varProfileDescription, varJobTitle);
                //    varDescription = arr[0].ToString();
                //    varComments = arr[1].ToString();
                //    varProfileDescription = arr[2].ToString();
                //    varJobTitle = arr[3].ToString();

                //}

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_mworkprofile";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@WorkProfileID", varWorkProfileID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentWorkProfileID", varParentWorkProfileID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@NumberOfWorkingHoursPerDay", varNoOfWorkingHoursPerDay);
                SQL_MyCommand.Parameters.AddWithValue("@WorkingDaysAYear", varWorkingDaysInAYear);
                SQL_MyCommand.Parameters.AddWithValue("@OvertimeStartAfter", varOvertimeStartAfter);
                SQL_MyCommand.Parameters.AddWithValue("@OvertimeRate", varOvertimeRate);
                SQL_MyCommand.Parameters.AddWithValue("@DeductiontimeRate", varDeductiontimeRate);
                SQL_MyCommand.Parameters.AddWithValue("@OvertimeRateOnHoliday", varOvertimeRateOnHoliday);
                SQL_MyCommand.Parameters.AddWithValue("@AbsentRateWithPermission", varAbsentRateWithPermission);
                SQL_MyCommand.Parameters.AddWithValue("@AbsentRateWithoutPermission", varAbsentRateWithoutPermission);
                SQL_MyCommand.Parameters.AddWithValue("@ToleranceMinutes", varToleranceMinutes);
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff", varConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff);
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderOvertimeGraceDurationAsDeduction", varConsiderOvertimeGraceDurationAsDeduction);
                
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                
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

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description), varParentWorkProfileID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, 0, varWorkProfileID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varWorkProfileID, false, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                    returnVal = Save_Detail_Information_WeeklyOff(Session, varWorkProfileID, false, SQL_MyDataSet_Detail_Information_WeeklyOff, SQL_MyTran, SQL_MyCommand.Connection);

                    if (returnVal == 0 && varActive == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, varWorkProfileID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), varParentWorkProfileID, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnVal = 0;
                        }
                        else
                        {
                            returnVal = -1;
                        }
                    }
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

        public int Delete
            (int varWorkProfileID, int varParentWorkProfileID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_mworkprofile";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@WorkProfileID", varWorkProfileID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentWorkProfileID", varParentWorkProfileID);


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
           (
                System.Web.SessionState.HttpSessionState Session,
                byte varStatusID,
                int varParentWorkProfileID,
                string varCode,
                string varDescription,
                byte varVersionNo,
                bool varIsLastVersion,
                short varNoOfWorkingHoursPerDay,
                short varWorkingDaysInAYear,
                short varOvertimeStartAfter,
                decimal varOvertimeRate,
                decimal varDeductiontimeRate,
                decimal varOvertimeRateOnHoliday,
                decimal varAbsentRateWithPermission,
                decimal varAbsentRateWithoutPermission,
                decimal varToleranceMinutes,
                bool varVersionWise,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varDeactivate,
                bool varShowAll,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mworkprofile";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentWorkProfileID", varParentWorkProfileID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLastVersion", varIsLastVersion);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberOfWorkingHoursPerDay", varNoOfWorkingHoursPerDay);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WorkingDaysAYear", varWorkingDaysInAYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OvertimeStartAfter", varOvertimeStartAfter);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OvertimeRate", varOvertimeRate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DeductiontimeRate", varDeductiontimeRate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OvertimeRateOnHoliday", varOvertimeRateOnHoliday);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AbsentRateWithPermission", varAbsentRateWithPermission);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AbsentRateWithoutPermission", varAbsentRateWithoutPermission);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToleranceMinutes", varToleranceMinutes); 
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionWise", varVersionWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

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

        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varWorkProfileDetailID,
                int varWorkProfileID,
                decimal varSalaryDeduction
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mworkprofiledetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WorkProfileDetailID", varWorkProfileDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WorkProfileID", varWorkProfileID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryDeduction", varSalaryDeduction);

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


        public DataSet Search_Detail_Information_WeeklyOff
          (
            System.Web.SessionState.HttpSessionState Session,
            int varWorkProfileID
          )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mworkprofile_weeklyoff";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WorkProfileID", varWorkProfileID);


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
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varWorkProfileID,
                bool varVersion,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_HR_mworkprofiledetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WorkProfileID", varWorkProfileID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WorkProfileDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["@WorkProfileDetailID"]));

                        //SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileID"]) == 0 || varVersion == true) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_HR_mworkprofiledetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WorkProfileID", varWorkProfileID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalaryDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryDeduction"]));
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ToleranceMinutes", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["@ToleranceMinutes"] == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["@ToleranceMinutes"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        //SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && varVersion == false)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_HR_mworkprofiledetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WorkProfileID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WorkProfileDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalaryDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryDeduction"]));
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ToleranceMinutes", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["@ToleranceMinutes"] == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["@ToleranceMinutes"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                        //SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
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
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }

        public int Save_Detail_Information_WeeklyOff
          (
            System.Web.SessionState.HttpSessionState Session,
            int varOutWorkProfileID,
            bool varVersion,
            DataSet SQL_MyDataSet_Detail_Information,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileID"].ToString()) != 0) && varVersion == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mworkprofile_weeklyoff";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkProfileID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WeekdayID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeekdayID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    else if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true &&
                            ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileID"].ToString()) == 0) || varVersion == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mworkprofile_weeklyoff";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkProfileID", varOutWorkProfileID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WeekdayID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeekdayID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OverTimeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverTimeRate"]));
                        
                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkProfileID"].ToString()) != 0) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && varVersion == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mworkprofile_weeklyoff";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkProfileID", varOutWorkProfileID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WeekdayID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeekdayID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OverTimeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverTimeRate"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
          (
            System.Web.SessionState.HttpSessionState Session,
            int varParentWorkProfileID,
            int varWorkProfileID,
            string varCodeDescription,
            bool varDeactivate,
            bool varShowAll,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mworkprofile_quicksearch";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentWorkProfileID", varParentWorkProfileID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WorkProfileID", varWorkProfileID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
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



        //public bool Check_HR_mworkprofile_Parent_deactivate(int varParentWorkProfileID, int varWorkProfileID)
        //{
        //    bool varRetValue;
        //    SqlCommand SQL_MyCommand = new SqlCommand();
        //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //    try
        //    {
        //        SQL_MyCommand.CommandType = CommandType.Text;
        //        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State != ConnectionState.Open)
        //            SQL_MyCommand.Connection.Open();

        //        SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_mworkprofile_parent_deactivate](" + varParentWorkProfileID + ", " + varWorkProfileID + ")";

        //        return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //}
    }
}
