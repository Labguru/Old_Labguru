//Checked 24/07/2010
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BL_HR
{
    public class HR_MReimbursementSetup
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varStatusID,
                byte varAmendmentNo,
                DateTime varEffectiveFrom,
                int varSalaryHeadID,
                byte varClaimOnID,
                byte varAllotmentTypeID,
                bool varRestrictClaimAmountToTillDateAllotedAmount,
                bool varAutoClaimWhileCreatingNewMonth,
                bool varConsiderSalaryCalculationPerDOLWhileAllotting,
                int varEligibilityAndRecoveryRuleID,
                byte varClaimForBalanceID,
                bool varIsBalanceTaxable,
                bool varCarryOver,
                decimal varCarryOverLowerLimit,
                decimal varCarryOverUpperLimit,
                string varComments,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_SupportingDocument,
                out string varReimbursementSetupCode,
                out int varReimbursementSetupID,
                bool varAmend
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MReimbursementSetup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@ClaimOnID", varClaimOnID);
                SQL_MyCommand.Parameters.AddWithValue("@AllotmentTypeID", varAllotmentTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@RestrictClaimAmountToTillDateAllotedAmount", varRestrictClaimAmountToTillDateAllotedAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AutoClaimWhileCreatingNewMonth", varAutoClaimWhileCreatingNewMonth);
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderSalaryCalculationPerDOLWhileAllotting", varConsiderSalaryCalculationPerDOLWhileAllotting);
                SQL_MyCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ClaimForBalanceID", varClaimForBalanceID);
                SQL_MyCommand.Parameters.AddWithValue("@IsBalanceTaxable", varIsBalanceTaxable);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOver", varCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverLowerLimit", varCarryOverLowerLimit);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverUpperLimit", varCarryOverUpperLimit);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ReimbursementSetupCode", SqlDbType.VarChar, 15));
                SQL_MyCommand.Parameters["@ReimbursementSetupCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ReimbursementSetupID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ReimbursementSetupID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varReimbursementSetupCode = SQL_MyCommand.Parameters["@ReimbursementSetupCode"].Value.ToString();
                varReimbursementSetupID = Convert.ToInt32(SQL_MyCommand.Parameters["@ReimbursementSetupID"].Value);

                returnval = Save_Detail_Information_AvailmentSetup(Session, varSoftwareSubComponentID, varReimbursementSetupID, varAmend, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_SupportingDocument, SQL_MyTran,SQL_MyCommand.Connection);

                if (varIsAuthorize == true && returnval==0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, varReimbursementSetupID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varReimbursementSetupCode = "";
                varReimbursementSetupID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varReimbursementSetupCode = ""; 
                varReimbursementSetupID = 0;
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
                short varSoftwareSubComponentID,
                int varReimbursementSetupID,
                string varCode,
                string varDescription,
                byte varStatusID,
                DateTime varEffectiveFrom,
                int varSalaryHeadID,
                byte varClaimOnID,
                byte varAllotmentTypeID,
                bool varRestrictClaimAmountToTillDateAllotedAmount,
                bool varAutoClaimWhileCreatingNewMonth,
                bool varConsiderSalaryCalculationPerDOLWhileAllotting,
                int varEligibilityAndRecoveryRuleID,
                byte varClaimForBalanceID,
                bool varIsBalanceTaxable,
                bool varCarryOver,
                decimal varCarryOverLowerLimit,
                decimal varCarryOverUpperLimit,
                string varComments,
                int varModifyByID,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_SupportingDocument,
                bool varAutomaticNumberingSystem
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_MReimbursementSetup";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@ClaimOnID", varClaimOnID);
                SQL_MyCommand.Parameters.AddWithValue("@AllotmentTypeID", varAllotmentTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@RestrictClaimAmountToTillDateAllotedAmount", varRestrictClaimAmountToTillDateAllotedAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AutoClaimWhileCreatingNewMonth", varAutoClaimWhileCreatingNewMonth);
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderSalaryCalculationPerDOLWhileAllotting", varConsiderSalaryCalculationPerDOLWhileAllotting);
                SQL_MyCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ClaimForBalanceID", varClaimForBalanceID);
                SQL_MyCommand.Parameters.AddWithValue("@IsBalanceTaxable", varIsBalanceTaxable);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOver", varCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverLowerLimit", varCarryOverLowerLimit);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverUpperLimit", varCarryOverUpperLimit);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                returnVal = Save_Detail_Information_AvailmentSetup(Session, varSoftwareSubComponentID, varReimbursementSetupID, false, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_SupportingDocument, SQL_MyTran, SQL_MyCommand.Connection);

                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, varReimbursementSetupID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0)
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

        public DataSet Search
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varReimbursementSetupID,
                string varCode,
                string varDescription,
                byte varStatusID,
                byte varAmendmentNo,
                bool varAmendmentNoWise,
                int varSalaryHeadID,
                byte varClaimOnID,
                byte varAllotmentTypeID,
                int varEligibilityAndRecoveryRuleID,
                byte varClaimForBalanceID,
                string varComments,
                bool varForQuickSearch,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MReimbursementSetup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }

                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNoWise", varAmendmentNoWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClaimOnID", varClaimOnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AllotmentTypeID", varAllotmentTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClaimForBalanceID", varClaimForBalanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

                returnDataAdapter = SQL_MyDataAdapter;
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public DataSet Search_Detail_Information_AvailmentSetup
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varAvailmentSetupID,
                int varReimbursementSetupID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mreimbursementsetup_availmentsetup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AvailmentSetupID", varAvailmentSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);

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

      
        public int Save_Detail_Information_AvailmentSetup
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varReimbursementSetupID,
                bool varAmend,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_SupportingDocument,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            int varAvailmentSetupID;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AvailmentSetupID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varAmend == false)
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mreimbursementsetup_availmentsetup";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AvailmentSetupID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AvailmentSetupID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AvailmentSetupID"].ToString()) == 0) || varAmend == true)
                             && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AvailmentSetupID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mreimbursementsetup_availmentsetup";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClaimForID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClaimForID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerClaimLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerClaimLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RepeatClaimInDays", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RepeatClaimInDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Documents", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Documents"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@AvailmentSetupID", SqlDbType.VarChar, 15));
                        SQL_MyCommand_DetailInformation.Parameters["@AvailmentSetupID"].Direction = ParameterDirection.Output;

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varAvailmentSetupID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@AvailmentSetupID"].Value.ToString());

                        returnVal = Save_Detail_Information_SupportingDocument(Session, varReimbursementSetupID, varCreatedByID, false, varAvailmentSetupID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), SQL_MyDataSet_Detail_Information_SupportingDocument, SQL_MyTran,SQL_MyCommand_DetailInformation.Connection);
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AvailmentSetupID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_MReimbursementSetup_AvailmentSetup";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AvailmentSetupID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AvailmentSetupID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClaimForID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClaimForID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerClaimLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerClaimLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RepeatClaimInDays", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RepeatClaimInDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Documents", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Documents"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        returnVal = Save_Detail_Information_SupportingDocument(Session, varReimbursementSetupID, varCreatedByID, false, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AvailmentSetupID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), SQL_MyDataSet_Detail_Information_SupportingDocument, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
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


        public DataSet Search_Detail_Information_SupportingDocument
            (
                System.Web.SessionState.HttpSessionState Session,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varReimbursementSetupID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mavailmentsetup_documentdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);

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


        private int Save_Detail_Information_SupportingDocument
           (
               System.Web.SessionState.HttpSessionState Session,
               int varReimbursementSetupID,
               int varCreatedByID,
               bool varAmend,
               int varAvailmentSetupID,
               int varModuleSerialNo, 
               DataSet SQL_MyDataSet_Detail_Information_SupportingDocument,
               SqlTransaction SQL_MyTran,
               SqlConnection SQL_MyConnection
              )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow[] My_DataRow;

                My_DataRow = SQL_MyDataSet_Detail_Information_SupportingDocument.Tables[0].Select("AvailmentSetupSerialNo = " + varModuleSerialNo);

                for (int i = 0; i < My_DataRow.Length; i++)
                { //$$$ Check case for delete 
                    if ((Convert.ToInt32(My_DataRow[i]["AvailmentSetupID"].ToString()) != 0) && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == true) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mavailmentsetup_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AvailmentSetupID", varAvailmentSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDocumentUserDefineTypeID", Convert.ToInt32(My_DataRow[i]["RequiredDocumentUserDefineTypeID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((Convert.ToInt32(My_DataRow[i]["AvailmentSetupID"].ToString()) == 0) || varAmend == true)
                             && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mavailmentsetup_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AvailmentSetupID", varAvailmentSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDocumentUserDefineTypeID", Convert.ToInt32(My_DataRow[i]["RequiredDocumentUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMandatory", Convert.ToBoolean(My_DataRow[i]["IsMandatory"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(My_DataRow[i]["AvailmentSetupID"].ToString()) != 0) && (Convert.ToBoolean(My_DataRow[i]["Edit"]) == true) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mavailmentsetup_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReimbursementSetupID", varReimbursementSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AvailmentSetupID", varAvailmentSetupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDocumentUserDefineTypeID", Convert.ToInt32(My_DataRow[i]["RequiredDocumentUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMandatory", Convert.ToBoolean(My_DataRow[i]["IsMandatory"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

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
