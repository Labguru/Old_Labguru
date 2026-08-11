using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_MLeaveTypeSetup
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session, 
		        string varCode,
		        string varDescription,
		        bool varDeactivate,
		        int varParentLeaveTypeSetupID,
		        byte varStatusID,
		        int varVersionNo,
		        DateTime varEffectiveFrom,
		        DateTime varEffectiveTo,
		        byte varLeaveDurationID,
		        decimal varEntitlementUnits,
		        decimal varMinimumServiceMonths,
		        decimal varMaximumTimesPerCalendar,
	            byte varGenderID,
		        bool varPaid,
		        bool varConfirmationRequired,
		        int varParentEligibilityAndRecoveryRuleID,
		        decimal varMinimumLeaveUnits,
		        decimal varMaximumLeaveUnits,
		        bool varNegativeBalanceAllowed,
		        bool varSupportingDocuments,
		        bool varHolidayInclusive,
		        byte varCompOffID,
		        decimal varCompOffAllowedInDays,
		        byte varAvailingPeriodLimitID,
		        bool varCarryOver,
		        decimal varRatioNum,
		        decimal varRatioDen,
		        byte varRoundTypeID,
		        bool varCarryOverNegativeBalanceAllowed,
		        int varCarryOverParentLeaveTypeSetupID,
		        decimal varMinCarryOverUnits,
		        decimal varMaxCarryOverUnits,
		        bool varEncashment,
		        decimal varEncashmentRatioNum,
		        decimal varEncashmentRatioDen,
		        byte varEncashmentRoundTypeID,
                bool varEncashmentOnlyOnNotice,
		        decimal varMinimumBalanceRequired,
		        decimal varMaximumEncashment,
		        bool varAdjustment,
		        decimal varMaximumAdjustableUnits,
		        decimal varMinimumAdjustableUnits,
		        string varRemark,
		        bool varAutomaticNumberingSystem,
		        out string varLeaveTypeSetupCode,
		        out int varLeaveTypeSetupID,
		        out int varOutPutParentLeaveTypeSetupID,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varActivate,                
                bool varVersion
          )
        {
            int returnval = 0;
            varLeaveTypeSetupID = 0;
            varOutPutParentLeaveTypeSetupID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, varLeaveTypeSetupID, 0, varDescription, varRemark, null);
                    varDescription = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_mleavetypesetup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@ParentLeaveTypeSetupID", varParentLeaveTypeSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveDurationID", varLeaveDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@EntitlementUnits", varEntitlementUnits);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumServiceMonths", varMinimumServiceMonths);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumTimesPerCalendar", varMaximumTimesPerCalendar);
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyCommand.Parameters.AddWithValue("@Paid", varPaid);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationRequired", varConfirmationRequired);
                SQL_MyCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumLeaveUnits", varMinimumLeaveUnits);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumLeaveUnits", varMaximumLeaveUnits);
                SQL_MyCommand.Parameters.AddWithValue("@NegativeBalanceAllowed", varNegativeBalanceAllowed);
                SQL_MyCommand.Parameters.AddWithValue("@SupportingDocuments", varSupportingDocuments);
                SQL_MyCommand.Parameters.AddWithValue("@HolidayInclusive", varHolidayInclusive);
                SQL_MyCommand.Parameters.AddWithValue("@CompOffID", varCompOffID);
                SQL_MyCommand.Parameters.AddWithValue("@CompOffAllowedInDays", varCompOffAllowedInDays);
                SQL_MyCommand.Parameters.AddWithValue("@AvailingPeriodLimitID", varAvailingPeriodLimitID);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOver", varCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@RatioNum", varRatioNum);
                SQL_MyCommand.Parameters.AddWithValue("@RatioDen", varRatioDen);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverNegativeBalanceAllowed", varCarryOverNegativeBalanceAllowed);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverParentLeaveTypeSetupID", varCarryOverParentLeaveTypeSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@MinCarryOverUnits", varMinCarryOverUnits);
                SQL_MyCommand.Parameters.AddWithValue("@MaxCarryOverUnits", varMaxCarryOverUnits);
                SQL_MyCommand.Parameters.AddWithValue("@Encashment", varEncashment);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentRatioNum", varEncashmentRatioNum);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentRatioDen", varEncashmentRatioDen);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentRoundTypeID", varEncashmentRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentOnlyOnNotice", varEncashmentOnlyOnNotice);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumBalanceRequired", varMinimumBalanceRequired);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumEncashment", varMaximumEncashment);
                SQL_MyCommand.Parameters.AddWithValue("@Adjustment", varAdjustment);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumAdjustableUnits", varMaximumAdjustableUnits);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumAdjustableUnits", varMinimumAdjustableUnits);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveTypeSetupCode", SqlDbType.VarChar, 15));
                SQL_MyCommand.Parameters["@LeaveTypeSetupCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveTypeSetupID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@LeaveTypeSetupID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutParentLeaveTypeSetupID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@OutPutParentLeaveTypeSetupID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                
                
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varLeaveTypeSetupCode = SQL_MyCommand.Parameters["@LeaveTypeSetupCode"].Value.ToString();
                varLeaveTypeSetupID = Convert.ToInt32(SQL_MyCommand.Parameters["@LeaveTypeSetupID"].Value);
                varOutPutParentLeaveTypeSetupID = Convert.ToInt32(SQL_MyCommand.Parameters["@OutPutParentLeaveTypeSetupID"].Value);
                
                    if (returnval == 0 && varVersion == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, varLeaveTypeSetupID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned), varOutPutParentLeaveTypeSetupID, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }

                    if (returnval == 0 && varActivate == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, varLeaveTypeSetupID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), varOutPutParentLeaveTypeSetupID, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }
                    //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                    //{
                    //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description), varOutPutParentLeaveTypeSetupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                    //}
                    //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                    //{
                    //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, 0, varLeaveTypeSetupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                    //}

                //New Added Code//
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
                varLeaveTypeSetupCode = "";
                varLeaveTypeSetupID = 0;
                varOutPutParentLeaveTypeSetupID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varLeaveTypeSetupCode = "";
                varLeaveTypeSetupID = 0;
                varOutPutParentLeaveTypeSetupID = 0;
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
                int varLeaveTypeSetupID,
		        int varParentLeaveTypeSetupID,
		        string varCode,
		        string varDescription,
		        bool varDeactivate,
		        DateTime varEffectiveFrom,
		        byte varLeaveDurationID,
		        decimal varEntitlementUnits,
		        decimal varMinimumServiceMonths,
		        decimal varMaximumTimesPerCalendar,
		        byte varGenderID,
		        bool varPaid,
		        bool varConfirmationRequired,
		        int varParentEligibilityAndRecoveryRuleID,
		        decimal varMinimumLeaveUnits,
		        decimal varMaximumLeaveUnits,
		        bool varNegativeBalanceAllowed,
		        bool varSupportingDocuments,
		        bool varHolidayInclusive,
		        byte varCompOffID,
		        decimal varCompOffAllowedInDays,
		        byte varAvailingPeriodLimitID,
		        bool varCarryOver,
		        decimal varRatioNum,
		        decimal varRatioDen,
		        byte varRoundTypeID,
		        bool varCarryOverNegativeBalanceAllowed,
		        int varCarryOverParentLeaveTypeSetupID,
		        decimal varMinCarryOverUnits,
		        decimal varMaxCarryOverUnits,
		        bool varEncashment,
		        decimal varEncashmentRatioNum,
		        decimal varEncashmentRatioDen,
		        byte varEncashmentRoundTypeID,
                bool varEncashmentOnlyOnNotice,
		        decimal varMinimumBalanceRequired,
		        decimal varMaximumEncashment,
		        bool varAdjustment,
		        decimal varMaximumAdjustableUnits,
		        int varMinimumAdjustableUnits,
		        string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varActive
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
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, varLeaveTypeSetupID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, varLeaveTypeSetupID, 0, varDescription, varRemark, null);
                    varDescription = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_mleavetypesetup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LeaveTypeSetupID", varLeaveTypeSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentLeaveTypeSetupID", varParentLeaveTypeSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveDurationID", varLeaveDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@EntitlementUnits", varEntitlementUnits);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumServiceMonths", varMinimumServiceMonths);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumTimesPerCalendar", varMaximumTimesPerCalendar);
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyCommand.Parameters.AddWithValue("@Paid", varPaid);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationRequired", varConfirmationRequired);
                SQL_MyCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumLeaveUnits", varMinimumLeaveUnits);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumLeaveUnits", varMaximumLeaveUnits);
                SQL_MyCommand.Parameters.AddWithValue("@NegativeBalanceAllowed", varNegativeBalanceAllowed);
                SQL_MyCommand.Parameters.AddWithValue("@SupportingDocuments", varSupportingDocuments);
                SQL_MyCommand.Parameters.AddWithValue("@HolidayInclusive", varHolidayInclusive);
                SQL_MyCommand.Parameters.AddWithValue("@CompOffID", varCompOffID);
                SQL_MyCommand.Parameters.AddWithValue("@CompOffAllowedInDays", varCompOffAllowedInDays);
                SQL_MyCommand.Parameters.AddWithValue("@AvailingPeriodLimitID", varAvailingPeriodLimitID);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOver", varCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@RatioNum", varRatioNum);
                SQL_MyCommand.Parameters.AddWithValue("@RatioDen", varRatioDen);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverNegativeBalanceAllowed", varCarryOverNegativeBalanceAllowed);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverParentLeaveTypeSetupID", varCarryOverParentLeaveTypeSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@MinCarryOverUnits", varMinCarryOverUnits);
                SQL_MyCommand.Parameters.AddWithValue("@MaxCarryOverUnits", varMaxCarryOverUnits);
                SQL_MyCommand.Parameters.AddWithValue("@Encashment", varEncashment);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentRatioNum", varEncashmentRatioNum);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentRatioDen", varEncashmentRatioDen);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentRoundTypeID", varEncashmentRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentOnlyOnNotice", varEncashmentOnlyOnNotice);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumBalanceRequired", varMinimumBalanceRequired);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumEncashment", varMaximumEncashment);
                SQL_MyCommand.Parameters.AddWithValue("@Adjustment", varAdjustment);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumAdjustableUnits", varMaximumAdjustableUnits);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumAdjustableUnits", varMinimumAdjustableUnits);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varRemark);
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
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description), varParentLeaveTypeSetupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, 0, varLeaveTypeSetupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0 && varActive == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, varLeaveTypeSetupID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), varLeaveTypeSetupID, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnVal = 0;
                    }
                    else
                    {
                        returnVal = -1;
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


        public int Delete(int varLeaveTypeSetupID, int varParentLeaveTypeSetupID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_mleavetypesetup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LeaveTypeSetupID", varLeaveTypeSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentLeaveTypeSetupID", varParentLeaveTypeSetupID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session, 
                byte varStatusID,
                int varLeaveTypeSetupID,
                int varParentLeaveTypeSetupID,
                string varCode,
                string varDescription,
                byte varVersionNo,
                bool varIsLastVersion,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                byte varGenderID,
                int varParentEligibilityAndRecoveryRuleID,
                int varCarryOverParentLeaveTypeSetupID,
                string varRemark,
                bool varVersionWise,                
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mleavetypesetup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveTypeSetupID", varLeaveTypeSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentLeaveTypeSetupID", varParentLeaveTypeSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionWise", varVersionWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CarryOverParentLeaveTypeSetupID", varCarryOverParentLeaveTypeSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Comments", varRemark);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
        (
            System.Web.SessionState.HttpSessionState Session, 
            int varParentLeaveTypeSetupID,
            int varLeaveTypeSetupID,
            string varCodeDescription,
            DateTime varTransactionDate, 
            bool varDeactivate,
            bool varShowAll,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mleavetypesetup_quicksearch";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentLeaveTypeSetupID", varParentLeaveTypeSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveTypeSetupID", varLeaveTypeSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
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

        public bool Check_HR_MLeaveTypeSetup_Parent_Deactivate(int varParentLeaveTypeSetupID, int varLeaveTypeSetupID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_mleavetypesetup_parent_deactivate](" + varParentLeaveTypeSetupID + "," + varLeaveTypeSetupID + ")";

                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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

    }
}

