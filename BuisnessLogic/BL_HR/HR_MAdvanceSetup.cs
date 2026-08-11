//Checked 24/07/2010
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;

namespace BL_HR
{
    public class HR_MAdvanceSetup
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
                int varParentAdvanceSetupID,
                byte varStatusID,
                byte varAmendmentNo,
                int varParentEligibilityAndRecoveryRuleID,
                decimal varMinimumNoOfPrincipalInstalments,
                decimal varMaximumNoOfPrincipalInstalments,
                int varDisbursementSalaryHeadID,
                int varPrincipalRecoverySalaryHeadID,
                string varComments,
                bool varAutomaticNumberingSystem,
                bool varActivate,
                bool varAmend,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varAdvanceSetupCode,
                out int varAdvanceSetupID,
                out int varOutPutParentAdvanceSetupID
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
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, varParentAdvanceSetupID, 0, varDescription, varComments, null);
                    varDescription = arr[0].ToString();
                    varComments = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MAdvanceSetup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@ParentAdvanceSetupID", varParentAdvanceSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumNoOfPrincipalInstalments", varMinimumNoOfPrincipalInstalments);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumNoOfPrincipalInstalments", varMaximumNoOfPrincipalInstalments);
                SQL_MyCommand.Parameters.AddWithValue("@DisbursementSalaryHeadID", varDisbursementSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@PrincipalRecoverySalaryHeadID", varPrincipalRecoverySalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AdvanceSetupCode", SqlDbType.VarChar, 15));
                SQL_MyCommand.Parameters["@AdvanceSetupCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AdvanceSetupID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@AdvanceSetupID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutParentAdvanceSetupID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@OutPutParentAdvanceSetupID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varAdvanceSetupCode = SQL_MyCommand.Parameters["@AdvanceSetupCode"].Value.ToString();
                varAdvanceSetupID = Convert.ToInt32(SQL_MyCommand.Parameters["@AdvanceSetupID"].Value);
                varOutPutParentAdvanceSetupID = Convert.ToInt32(SQL_MyCommand.Parameters["@OutPutParentAdvanceSetupID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description, varOutPutParentAdvanceSetupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran,SQL_MyCommand.Connection);
                //}
                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, 0, varAdvanceSetupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran,SQL_MyCommand.Connection);
                //}

                if (returnval == 0)
                {
                    if (returnval == 0 && varAmend == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, varAdvanceSetupID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend), varOutPutParentAdvanceSetupID, false, 0, SQL_MyTran,SQL_MyCommand.Connection) == 0)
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
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, varAdvanceSetupID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), varOutPutParentAdvanceSetupID, false, 0, SQL_MyTran,SQL_MyCommand.Connection) == 0)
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
                varAdvanceSetupCode = "";
                varAdvanceSetupID = 0;
                varOutPutParentAdvanceSetupID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varAdvanceSetupCode = "";
                varAdvanceSetupID = 0;
                varOutPutParentAdvanceSetupID = 0;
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
                int varAdvanceSetupID,
                int varParentAdvanceSetupID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentEligibilityAndRecoveryRuleID,
                decimal varMinimumNoOfPrincipalInstalments,
                decimal varMaximumNoOfPrincipalInstalments,
                int varDisbursementSalaryHeadID,
                int varPrincipalRecoverySalaryHeadID,
                string varComments,
                bool varAutomaticNumberingSystem,
                bool varActivate,
                DataSet SQL_MyDataSet_LanguageSetting_Information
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
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, varAdvanceSetupID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, varParentAdvanceSetupID, 0, varDescription, varComments, null);
                    varDescription = arr[0].ToString();
                    varComments = arr[2].ToString();
                }


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_madvancesetup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AdvanceSetupID", varAdvanceSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentAdvanceSetupID", varParentAdvanceSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumNoOfPrincipalInstalments", varMinimumNoOfPrincipalInstalments);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumNoOfPrincipalInstalments", varMaximumNoOfPrincipalInstalments);
                SQL_MyCommand.Parameters.AddWithValue("@DisbursementSalaryHeadID", varDisbursementSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@PrincipalRecoverySalaryHeadID", varPrincipalRecoverySalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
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
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description, varParentAdvanceSetupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran,SQL_MyCommand.Connection);
                //}
                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, 0, varAdvanceSetupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0 && varActivate == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, varAdvanceSetupID, varParentAdvanceSetupID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
            (int varAdvanceSetupID, int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_MAdvanceSetup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AdvanceSetupID", varAdvanceSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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
                int varAdvanceSetupID,
                int varParentAdvanceSetupID,
                string varCode,
                string varDescription,
                byte varAmendmentNo,
                bool varAmendmentWise,
                int varParentEligibilityAndRecoveryRuleID,
                int varDisbursementSalaryHeadID,
                int varPrincipalRecoverySalaryHeadID,
                string varComments,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_madvancesetup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdvanceSetupID", varAdvanceSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentAdvanceSetupID", varParentAdvanceSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentWise", varAmendmentWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentEligibilityAndRecoveryRuleID", varParentEligibilityAndRecoveryRuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisbursementSalaryHeadID", varDisbursementSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PrincipalRecoverySalaryHeadID", varPrincipalRecoverySalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Comments", varComments);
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
                returnDataAdapter = null;
                returnDataSet = null;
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
                int varParentAdvanceSetupID,
                int varAdvanceSetupID,
                string varCodeDescription,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_madvancesetup_QuickSearch";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentAdvanceSetupID", varParentAdvanceSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdvanceSetupID", varAdvanceSetupID);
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

        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session, 
                int varAdvanceSetupID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MAdvanceSetup_documentdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdvanceSetupID", varAdvanceSetupID);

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


        private int Save_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session, 
               int varAdvanceSetupID,
               bool varAmend,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection
              )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceSetupID"]) != 0) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MAdvanceSetup_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdvanceSetupID", varAdvanceSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupportedDocumentUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupportedDocumentUserDefineTypeID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection =SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceSetupID"]) == 0) || varAmend == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MAdvanceSetup_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdvanceSetupID", varAdvanceSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupportedDocumentUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupportedDocumentUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMandatory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsMandatory"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceSetupID"]) != 0) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_MAdvanceSetup_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdvanceSetupID", varAdvanceSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupportedDocumentUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupportedDocumentUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMandatory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsMandatory"]));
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
    }
}
