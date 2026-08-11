using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_MEligibilityAndRecoveryRule
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentEligibilityAndRecoveryRuleID,
                byte varStatusID,
                byte varVersionNo,
                byte varRuleForID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varDepartmentID,
                int varParentJobID,
                int varParentGradeID,
                int varParentPositionID,
                short varProbationUnit,
                byte varDurationID,
                byte varRemainingYearOfService,
                decimal varMaximumAmount,
                decimal varMinimumAmount,
                int varReasionForChangeUserDefineTypeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                out string varEligibilityAndRecoveryRuleCode,
                out int varEligibilityAndRecoveryRuleID,
                out int varOutPutParentEligibilityAndRecoveryRuleID,
                DataSet SQL_MyDataSet_Employee_Detail_Information,
                DataSet SQL_MyDataSet_SalaryHead_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Employee_Detail,
                DataSet SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail,
                bool varActivate,                
                bool varVersion
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, varParentEligibilityAndRecoveryRuleID, 0, varDescription, varRemark, null);
                    varDescription = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MEligibilityAndRecoveryRule";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyCommand.Parameters.AddWithValue("@RuleForID", varRuleForID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPositionID", varParentPositionID);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationUnit", varProbationUnit);
                SQL_MyCommand.Parameters.AddWithValue("@DurationID", varDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@RemainingYearOfService", varRemainingYearOfService);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumAmount", varMaximumAmount);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumAmount", varMinimumAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ReasionForChangeUserDefineTypeID", varReasionForChangeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EligibilityAndRecoveryRuleCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@EligibilityAndRecoveryRuleCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EligibilityAndRecoveryRuleID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@EligibilityAndRecoveryRuleID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutParentEligibilityAndRecoveryRuleID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@OutPutParentEligibilityAndRecoveryRuleID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;                

                SQL_MyCommand.ExecuteNonQuery();

                varEligibilityAndRecoveryRuleCode = SQL_MyCommand.Parameters["@EligibilityAndRecoveryRuleCode"].Value.ToString();
                varEligibilityAndRecoveryRuleID = Convert.ToInt32(SQL_MyCommand.Parameters["@EligibilityAndRecoveryRuleID"].Value);
                varOutPutParentEligibilityAndRecoveryRuleID = Convert.ToInt32(SQL_MyCommand.Parameters["@OutPutParentEligibilityAndRecoveryRuleID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description, varOutPutParentEligibilityAndRecoveryRuleID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran,SQL_MyCommand.Connection);
                //}                
                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, 0, varOutPutParentEligibilityAndRecoveryRuleID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information_Employee(Session, varEligibilityAndRecoveryRuleID, SQL_MyDataSet_Employee_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Employee_Detail, SQL_MyTran, varVersion, SQL_MyCommand.Connection);
                }

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information_SalaryHead(Session, varEligibilityAndRecoveryRuleID, SQL_MyDataSet_SalaryHead_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail, SQL_MyTran, varVersion, SQL_MyCommand.Connection);
                }

                if (returnval == 0 && varVersion == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, varEligibilityAndRecoveryRuleID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned), varOutPutParentEligibilityAndRecoveryRuleID, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, varEligibilityAndRecoveryRuleID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), varOutPutParentEligibilityAndRecoveryRuleID, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnval = 0;
                    }
                    else
                    {
                        returnval = -1;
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
                varEligibilityAndRecoveryRuleCode = "";
                varEligibilityAndRecoveryRuleID = 0;
                varOutPutParentEligibilityAndRecoveryRuleID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varEligibilityAndRecoveryRuleCode = "";
                varEligibilityAndRecoveryRuleID = 0;
                varOutPutParentEligibilityAndRecoveryRuleID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnval;
        }


        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEligibilityAndRecoveryRuleID,
                int varParentEligibilityAndRecoveryRuleID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                byte varRuleForID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varDepartmentID,
                int varParentJobID,
                int varParentGradeID,
                int varParentPositionID,
                short varProbationUnit,
                byte varDurationID,
                byte varRemainingYearOfService,
                decimal varMaximumAmount,
                decimal varMinimumAmount,
                int varReasionForChangeUserDefineTypeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Employee_Detail_Information,
                DataSet SQL_MyDataSet_SalaryHead_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Employee_Detail,
                DataSet SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail,
                bool varActivate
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
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, varEligibilityAndRecoveryRuleID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, varEligibilityAndRecoveryRuleID, 0, varDescription, varRemark, null);
                    varDescription = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_MEligibilityAndRecoveryRule";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@RuleForID", varRuleForID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPositionID", varParentPositionID);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationUnit", varProbationUnit);
                SQL_MyCommand.Parameters.AddWithValue("@DurationID", varDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@RemainingYearOfService", varRemainingYearOfService);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumAmount", varMaximumAmount);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumAmount", varMinimumAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ReasionForChangeUserDefineTypeID", varReasionForChangeUserDefineTypeID);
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

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description), varEligibilityAndRecoveryRuleID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran,SQL_MyCommand.Connection);
                //}
                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, 0, varEligibilityAndRecoveryRuleID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran,SQL_MyCommand.Connection);
                //}
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_Employee(Session, varEligibilityAndRecoveryRuleID, SQL_MyDataSet_Employee_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Employee_Detail, SQL_MyTran, false,SQL_MyCommand.Connection);
                }

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_SalaryHead(Session, varEligibilityAndRecoveryRuleID, SQL_MyDataSet_SalaryHead_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail, SQL_MyTran, false,SQL_MyCommand.Connection);
                }

                if (returnVal == 0 && varActivate == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, varEligibilityAndRecoveryRuleID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), varParentEligibilityAndRecoveryRuleID, false, 0, SQL_MyTran,SQL_MyCommand.Connection) == 0)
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

        public int Delete
            (
                int varEligibilityAndRecoveryRuleID,
                int varParentEligibilityAndRecoveryRuleID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_MEligibilityAndRecoveryRule";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                
                SQL_MyCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);

                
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
                int varEligibilityAndRecoveryRuleID,
                int varParentEligibilityAndRecoveryRuleID,
                string varCode,
                string varDescription,
                byte varRuleForID,
                byte varVersionNo,
                bool varVersionWise,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varDepartmentID,
                int varParentJobID,
                int varParentGradeID,
                int varParentPositionID,                
                byte varRemainingYearOfService,
                int varReasionForChangeUserDefineTypeID,
                string varRemark,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MEligibilityAndRecoveryRule";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RuleForID", varRuleForID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionWise", varVersionWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varParentPositionID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DurationID", varDurationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RemainingYearOfService", varRemainingYearOfService);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReasionForChangeUserDefineTypeID", varReasionForChangeUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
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


        public DataSet Search_Detail_Information_Employee
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEligibilityAndRecoveryRuleID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MEligibilityAndRecoveryRule_Employee";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);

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

        public DataSet Search_Detail_Information_SalaryHead
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEligibilityAndRecoveryRuleID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_hr_meligibilityandrecoveryrule_salaryhead";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);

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


        public int Save_Detail_Information_Employee
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEligibilityAndRecoveryRuleID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Employee_Detail,                
                SqlTransaction SQL_MyTran,
                bool varVersion,
                SqlConnection  SQL_MyConnection
                )
        {
            int returnVal = 0;
            int varEligibilityAndRecoveryRuleEmployeeID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleEmployeeID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varVersion == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MEligibilityAndRecoveryRule_Employee";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleEmployeeID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 

                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleEmployeeID"].ToString()) == 0) || varVersion == true)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))                    
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MEligibilityAndRecoveryRule_Employee";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@EligibilityAndRecoveryRuleEmployeeID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@EligibilityAndRecoveryRuleEmployeeID"].Direction = ParameterDirection.Output;

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varEligibilityAndRecoveryRuleEmployeeID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@EligibilityAndRecoveryRuleEmployeeID"].Value);
                        //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information_Employee_Detail != null)
                        //{
                        //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee), varEligibilityAndRecoveryRuleEmployeeID, 0, false, SQL_MyDataSet_LanguageSetting_Information_Employee_Detail.Tables[0], SQL_MyTran,SQL_MyCommand_DetailInformation.Connection);
                        //}
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleEmployeeID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && varVersion == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_MEligibilityAndRecoveryRule_Employee";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);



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

        public int Save_Detail_Information_SalaryHead
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEligibilityAndRecoveryRuleID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail,
                SqlTransaction SQL_MyTran,
                bool varVersion,
                SqlConnection  SQL_MyConnection
            )
        {
            int returnVal = 0;
            int varEligibilityAndRecoveryRuleSalaryHeadID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete                     
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleSalaryHeadID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varVersion == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MEligibilityAndRecoveryRule_SalaryHead";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleSalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleSalaryHeadID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 

                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleSalaryHeadID"].ToString()) == 0) || varVersion == true)&&
                                (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))                    
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MEligibilityAndRecoveryRule_SalaryHead";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RelationalOperationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RelationalOperationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PercentageOfSalaryHeadValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PercentageOfSalaryHeadValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@EligibilityAndRecoveryRuleSalaryHeadID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@EligibilityAndRecoveryRuleSalaryHeadID"].Direction = ParameterDirection.Output;

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varEligibilityAndRecoveryRuleSalaryHeadID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@EligibilityAndRecoveryRuleSalaryHeadID"].Value);
                        //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail != null)
                        //{
                        //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead), varEligibilityAndRecoveryRuleSalaryHeadID, 0, false, SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail.Tables[0], SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
                    }

                    //$$$ Check case for update                   

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleSalaryHeadID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && varVersion == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_MEligibilityAndRecoveryRule_Employee";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleSalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleSalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RelationalOperationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RelationalOperationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PercentageOfSalaryHeadValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PercentageOfSalaryHeadValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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
                int varParentEligibilityAndRecoveryRuleID,
                int varEligibilityAndRecoveryRuleID,
                byte varRuleForID,
                string varCodeDescription,
                DateTime varTransactionDate,
                bool varDeactivate,                
                bool varShowAll,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_meligibilityandrecoveryrule_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RuleForID", varRuleForID);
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

        public bool Check_HR_MEligibilityAndRecoveryRule_Parent_Deactivate(int varParentEligibilityAndRecoveryRuleID, int varEligibilityAndRecoveryRuleID)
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_hr_meligibilityandrecoveryrule_parent_deactivate](" + varParentEligibilityAndRecoveryRuleID + "," + varEligibilityAndRecoveryRuleID + ")";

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
