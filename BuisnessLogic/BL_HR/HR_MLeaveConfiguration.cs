using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_MLeaveConfiguration
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                    short varSoftwareSubComponentID,
                    byte varLoginLanguageID,
                    string varCode,
                    string varDescription,
                    byte varLeaveUnitDurationID,
                    DateTime varEffectiveFrom,
                    byte varGenderID,
                    bool varConfirmationRequired,
                    decimal varMaximumTimePerCalendar,
                    bool varPaid,
                    bool varSupportingDocument,
                    bool varHolidayInclusive,
                    bool varNegativeBalanceAllowed,
                    byte varLeaveAvailFromID,
                    byte varAvailLeaveAfterMonth,
                    byte varAvailLeaveAfterDay,
                    byte varMinimumLeaveUnit,
                    byte varMaximumLeaveUnit,
                    bool varCarryOver,
                    byte varCarryOverRoundTypeID,
                    bool varAllowedNegativeBalance,
                    int varCarryOverAsLeaveConfigurationID,
                    decimal varMinimumCarryOver,
                    decimal varMaximumCarryOver,
                    bool varEncashment,
                    byte varEncashmentRoundTypeID,
                    bool varEncashmentOnlyOnNotice,
                    decimal varMimimumBalanceRequired,
                    decimal varMaximumEncashment,
                    bool varAdjustment,
                    decimal varMimimumAdjustableUnit,
                    decimal varMaximumAdjustableUnit,
                    string varReasonForChange,
                    short varCreatedbyID,
                    short varModifyByID,
                    bool varAutomaticNumberingSystem,
                    DataSet SQL_MyDataSet_Detail_Information,
                    out string varLeaveConfigurationCode
            )
        {

            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MLeaveConfiguration";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveUnitDurationID", varLeaveUnitDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationRequired", varConfirmationRequired);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumTimePerCalendar", varMaximumTimePerCalendar);
                SQL_MyCommand.Parameters.AddWithValue("@Paid", varPaid);
                SQL_MyCommand.Parameters.AddWithValue("@SupportingDocument", varSupportingDocument);
                SQL_MyCommand.Parameters.AddWithValue("@HolidayInclusive", varHolidayInclusive);
                SQL_MyCommand.Parameters.AddWithValue("@NegativeBalanceAllowed", varNegativeBalanceAllowed);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveAvailFromID", varLeaveAvailFromID);
                SQL_MyCommand.Parameters.AddWithValue("@AvailLeaveAfterMonth", varAvailLeaveAfterMonth);
                SQL_MyCommand.Parameters.AddWithValue("@AvailLeaveAfterDay", varAvailLeaveAfterDay);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumLeaveUnit", varMinimumLeaveUnit);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumLeaveUnit", varMaximumLeaveUnit);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOver", varCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverRoundTypeID", varCarryOverRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@AllowedNegativeBalance", varAllowedNegativeBalance);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverAsLeaveConfigurationID", varCarryOverAsLeaveConfigurationID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumCarryOver", varMinimumCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumCarryOver", varMaximumCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@Encashment", varEncashment);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentRoundTypeID", varEncashmentRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentOnlyOnNotice", varEncashmentOnlyOnNotice);
                SQL_MyCommand.Parameters.AddWithValue("@MimimumBalanceRequired", varMimimumBalanceRequired);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumEncashment", varMaximumEncashment);
                SQL_MyCommand.Parameters.AddWithValue("@Adjustment", varAdjustment);
                SQL_MyCommand.Parameters.AddWithValue("@MimimumAdjustableUnit", varMimimumAdjustableUnit);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumAdjustableUnit", varMaximumAdjustableUnit);
                SQL_MyCommand.Parameters.AddWithValue("@ReasonForChange", varReasonForChange);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveConfigurationCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@LeaveConfigurationCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@LeaveConfigurationID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@LeaveConfigurationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varLeaveConfigurationCode = SQL_MyCommand.Parameters["@LeaveConfigurationCode"].Value.ToString();

                returnval = Save_HR_mleaveconfiguration_supportingdocument(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@LeaveConfigurationID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);
                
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
                varLeaveConfigurationCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varLeaveConfigurationCode = "";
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


        public int Update
            (short varSoftwareSubComponentID,
                int varLeaveConfigurationID,
                string varCode,
                string varDescription,
                byte varLeaveUnitDurationID,
                DateTime varEffectiveFrom,
                byte varGenderID,
                bool varConfirmationRequired,
                decimal varMaximumTimePerCalendar,
                bool varPaid,
                bool varSupportingDocument,
                bool varHolidayInclusive,
                bool varNegativeBalanceAllowed,
                byte varLeaveAvailFromID,
                byte varAvailLeaveAfterMonth,
                byte varAvailLeaveAfterDay,
                byte varMinimumLeaveUnit,
                byte varMaximumLeaveUnit,
                bool varCarryOver,
                byte varCarryOverRoundTypeID,
                bool varAllowedNegativeBalance,
                int varCarryOverAsLeaveConfigurationID,
                decimal varMinimumCarryOver,
                decimal varMaximumCarryOver,
                bool varEncashment,
                byte varEncashmentRoundTypeID,
                bool varEncashmentOnlyOnNotice,
                decimal varMimimumBalanceRequired,
                decimal varMaximumEncashment,
                bool varAdjustment,
                decimal varMimimumAdjustableUnit,
                decimal varMaximumAdjustableUnit,
                string varReasonForChange,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information
             )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_MLeaveConfiguration";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LeaveConfigurationID", varLeaveConfigurationID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveUnitDurationID", varLeaveUnitDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationRequired", varConfirmationRequired);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumTimePerCalendar", varMaximumTimePerCalendar);
                SQL_MyCommand.Parameters.AddWithValue("@Paid", varPaid);
                SQL_MyCommand.Parameters.AddWithValue("@SupportingDocument", varSupportingDocument);
                SQL_MyCommand.Parameters.AddWithValue("@HolidayInclusive", varHolidayInclusive);
                SQL_MyCommand.Parameters.AddWithValue("@NegativeBalanceAllowed", varNegativeBalanceAllowed);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveAvailFromID", varLeaveAvailFromID);
                SQL_MyCommand.Parameters.AddWithValue("@AvailLeaveAfterMonth", varAvailLeaveAfterMonth);
                SQL_MyCommand.Parameters.AddWithValue("@AvailLeaveAfterDay", varAvailLeaveAfterDay);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumLeaveUnit", varMinimumLeaveUnit);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumLeaveUnit", varMaximumLeaveUnit);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOver", varCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverRoundTypeID", varCarryOverRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@AllowedNegativeBalance", varAllowedNegativeBalance);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOverAsLeaveConfigurationID", varCarryOverAsLeaveConfigurationID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumCarryOver", varMinimumCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumCarryOver", varMaximumCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@Encashment", varEncashment);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentRoundTypeID", varEncashmentRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EncashmentOnlyOnNotice", varEncashmentOnlyOnNotice);
                SQL_MyCommand.Parameters.AddWithValue("@MimimumBalanceRequired", varMimimumBalanceRequired);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumEncashment", varMaximumEncashment);
                SQL_MyCommand.Parameters.AddWithValue("@Adjustment", varAdjustment);
                SQL_MyCommand.Parameters.AddWithValue("@MimimumAdjustableUnit", varMimimumAdjustableUnit);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumAdjustableUnit", varMaximumAdjustableUnit);
                SQL_MyCommand.Parameters.AddWithValue("@ReasonForChange", varReasonForChange);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;


                SQL_MyCommand.ExecuteNonQuery();

                returnVal = Save_HR_mleaveconfiguration_supportingdocument(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@LeaveConfigurationID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);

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
                SQL_MyCommand.Connection.Dispose();
            }
            return returnVal;
        }

        public int Delete
            (
                int varLeaveConfigurationID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_MLeaveConfiguration";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LeaveConfigurationID", varLeaveConfigurationID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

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
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }

        public DataSet Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLeaveConfigurationID,
                string varCode,
                string varDescription,
                byte varLeaveUnitDurationID,
                DateTime varEffectiveFrom,
                byte varGenderID,
                byte varLeaveAvailFromID,
                int varCarryOverAsLeaveConfigurationID,
                byte varCarryOverRoundTypeID,
                byte varEncashmentRoundTypeID,
                string varReasonForChange,
                bool varForQuickSearch,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MLeaveConfiguration";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveConfigurationID", varLeaveConfigurationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveUnitDurationID", varLeaveUnitDurationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveAvailFromID", varLeaveAvailFromID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CarryOverAsLeaveConfigurationID", varCarryOverAsLeaveConfigurationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CarryOverRoundTypeID", varCarryOverRoundTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EncashmentRoundTypeID", varEncashmentRoundTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReasonForChange", varReasonForChange);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {

            }
            finally
            {
                SQL_MyDataAdapter.SelectCommand.Connection.Close();
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public DataSet Search_Detail_Information
            (   byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varLeaveConfigurationID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mleaveconfiguration_supportingdocument";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveConfigurationID", varLeaveConfigurationID);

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

        public int Save_HR_mleaveconfiguration_supportingdocument
            (short varSoftwareSubComponentID,
                int varLeaveConfigurationID,
                short varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LeaveConfigurationID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mleaveconfiguration_supportingdocument";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupportingDocumentUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupportingDocumentUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LeaveConfigurationID", varLeaveConfigurationID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LeaveConfigurationID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mleaveconfiguration_supportingdocument";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupportingDocumentUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupportingDocumentUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LeaveConfigurationID", varLeaveConfigurationID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        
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
