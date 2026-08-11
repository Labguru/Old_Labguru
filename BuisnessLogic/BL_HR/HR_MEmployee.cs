using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_MEmployee
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
             (
                System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                byte varGenderID,
                DateTime varDateOfBirth,
                byte varMaritalStatusID,
                byte varBloodGroupID,
                byte varNationalityCountryID,
                byte varReligionID,
                DateTime varDateOfJoining,
                DateTime varRenewalDate,
                string varReferenceEntryNumber,
                short varProbationPeriodUnit,
                byte varProbationPeriodDurationID,
                byte varEmployeeTypeID,
                DateTime varConfirmationDate,
                DateTime varActualConfirmationDate,
                string varOfficialEmailID,
                string varPersonalEmailID,
                bool varPurchasingGroupMember,
                bool varRaiseEmployeeDocumentExpiryAlert,
                int varUserID,
                string varContactPerson,
                string varContactNumber,
                int varRelationUserdefineTypeID,
                bool varSalaryDoesNotDependOnAttendance,
                bool varEmployeeIsPartner,
                bool varEmployeeIsManager,
                bool varTicketMoneyApplicable,
                byte varAgreementfor,
                int varAirTicketID,
                byte varBonusTypeID,
                decimal varBonus,
                byte[] varEmployeePhoto,
                int varAssetLocationID,
                int varCostCenterID,
                int varEOSCalculationTemplateID,
                DateTime varVacationReentryDate,
		        short varVacationAllowForDays1,
		        short varVacationAllowForDays2,
		        short varVacationAllowForDays3,
		        short varVacationAllowForDays4,
		        short varVacationAllowAfterDays1,
		        short varVacationAllowAfterDays2,
		        short varVacationAllowAfterDays3,
		        short varVacationAllowAfterDays4,
		        short varTotalServiceDays1,
		        short varTotalServiceDays2,
		        short varTotalServiceDays3,
		        short varTotalServiceDays4,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Address_Information,
                DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varEmployeeCode,
                out int varEmployeeID)
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0, varDescription, "", varReferenceEntryNumber, varContactPerson);
                    varDescription = arr[0].ToString();
                    varReferenceEntryNumber = arr[2].ToString();
                    varContactPerson = arr[3].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MEmployee";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfBirth", varDateOfBirth);
                SQL_MyCommand.Parameters.AddWithValue("@MaritalStatusID", varMaritalStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@BloodGroupID", varBloodGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@NationalityCountryID", varNationalityCountryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReligionID", varReligionID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfJoining", varDateOfJoining);
                SQL_MyCommand.Parameters.AddWithValue("@RenewalDate", varRenewalDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodUnit", varProbationPeriodUnit);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodDurationID", varProbationPeriodDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeID", varEmployeeTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationDate", varConfirmationDate);
                SQL_MyCommand.Parameters.AddWithValue("@ActualConfirmationDate", varActualConfirmationDate);
                SQL_MyCommand.Parameters.AddWithValue("@OfficialEmailID", varOfficialEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@PersonalEmailID", varPersonalEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingGroupMember", varPurchasingGroupMember);
                SQL_MyCommand.Parameters.AddWithValue("@RaiseEmployeeDocumentExpiryAlert", varRaiseEmployeeDocumentExpiryAlert);
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyCommand.Parameters.AddWithValue("@RelationUserdefineTypeID", varRelationUserdefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryDoesNotDependOnAttendance", varSalaryDoesNotDependOnAttendance);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsPartner", varEmployeeIsPartner);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsManager", varEmployeeIsManager);
                SQL_MyCommand.Parameters.AddWithValue("@TicketMoneyApplicable", varTicketMoneyApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@Agreementfor", varAgreementfor);
                SQL_MyCommand.Parameters.AddWithValue("@AirTicketID", varAirTicketID);
                SQL_MyCommand.Parameters.AddWithValue("@BonusTypeID", varBonusTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Bonus", varBonus);
                if (varEmployeePhoto == null)
                {
                    SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeePhoto", DBNull.Value));
                    SQL_MyCommand.Parameters["@EmployeePhoto"].DbType = DbType.Binary;
                    SQL_MyCommand.Parameters["@EmployeePhoto"].Value = DBNull.Value;
                }
                else
                {
                    SQL_MyCommand.Parameters.AddWithValue("@EmployeePhoto", varEmployeePhoto);
                }
                SQL_MyCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyCommand.Parameters.AddWithValue("@EOSCalculationTemplateID", varEOSCalculationTemplateID);
                SQL_MyCommand.Parameters.AddWithValue("@VacationReentryDate", varVacationReentryDate);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays1", varVacationAllowForDays1);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays2", varVacationAllowForDays2);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays3", varVacationAllowForDays3);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays4", varVacationAllowForDays4);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowAfterDays1", varVacationAllowAfterDays1);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowAfterDays2", varVacationAllowAfterDays2);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowAfterDays3", varVacationAllowAfterDays3);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowAfterDays4", varVacationAllowAfterDays4);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays1", varTotalServiceDays1);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays2", varTotalServiceDays2);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays3", varTotalServiceDays3);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays4", varTotalServiceDays4);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@EmployeeCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@EmployeeID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                //New Added Code//
                SQL_MyCommand.ExecuteNonQuery();

                varEmployeeCode = SQL_MyCommand.Parameters["@EmployeeCode"].Value.ToString();
                varEmployeeID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeeID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varEmployeeID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnval == 0)
                {
                    returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation_New(Session, varSoftwareSubComponentID, varEmployeeID, 0, SQL_MyDataSet_Address_Information, true, SQL_MyTran, SQL_MyCommand.Connection);
                }
                //if (returnval == 0 && SQL_MyDataSet_ClassManagementLanguage_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information_AddressContact(Session, varSoftwareSubComponentID, varEmployeeID, 0, SQL_MyDataSet_ClassManagementLanguage_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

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
                varEmployeeCode = "";
                varEmployeeID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varEmployeeCode = "";
                varEmployeeID = 0;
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
                    int varEmployeeID,
                    string varCode,
                    string varDescription,
                    byte varGenderID,
                    DateTime varDateOfBirth,
                    byte varMaritalStatusID,
                    byte varBloodGroupID,
                    byte varNationalityCountryID,
                    byte varReligionID,
                    DateTime varDateOfJoining,
                    DateTime varRenewalDate,
                    string varReferenceEntryNumber,
                    short varProbationPeriodUnit,
                    byte varProbationPeriodDurationID,
                    byte varEmployeeTypeID,
                    DateTime varConfirmationDate,
                    DateTime varActualConfirmationDate,
                    string varOfficialEmailID,
                    string varPersonalEmailID,
                    bool varPurchasingGroupMember,
                    bool varRaiseEmployeeDocumentExpiryAlert,
                    int varUserID,
                    string varContactPerson,
                    string varContactNumber,
                    int varRelationUserdefineTypeID,
                    bool varSalaryDoesNotDependOnAttendance,
                    bool varEmployeeIsPartner,
                    bool varEmployeeIsManager,
                    bool varTicketMoneyApplicable,
                    byte varAgreementfor,
                    int varAirTicketID,
                    byte varBonusTypeID,
                    decimal varBonus,
                    byte[] varEmployeePhoto,
                    int varAssetLocationID,
                    int varCostCenterID,
                    int varEOSCalculationTemplateID,
                    DateTime varVacationReentryDate,
                    short varVacationAllowForDays1,
                    short varVacationAllowForDays2,
                    short varVacationAllowForDays3,
                    short varVacationAllowForDays4,
                    short varVacationAllowAfterDays1,
                    short varVacationAllowAfterDays2,
                    short varVacationAllowAfterDays3,
                    short varVacationAllowAfterDays4,
                    short varTotalServiceDays1,
                    short varTotalServiceDays2,
                    short varTotalServiceDays3,
                    short varTotalServiceDays4,
                    int varModifyByID,
                    bool varAutomaticNumberingSystem,
                    DataSet SQL_MyDataSet_Address_Information,
                    DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varEmployeeID, 0, varDescription, "", varReferenceEntryNumber, varContactPerson);
                    varDescription = arr[0].ToString();
                    varReferenceEntryNumber = arr[2].ToString();
                    varContactPerson = arr[3].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_MEmployee";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfBirth", varDateOfBirth);
                SQL_MyCommand.Parameters.AddWithValue("@MaritalStatusID", varMaritalStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@BloodGroupID", varBloodGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@NationalityCountryID", varNationalityCountryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReligionID", varReligionID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfJoining", varDateOfJoining);
                SQL_MyCommand.Parameters.AddWithValue("@RenewalDate", varRenewalDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodUnit", varProbationPeriodUnit);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodDurationID", varProbationPeriodDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeID", varEmployeeTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationDate", varConfirmationDate);
                SQL_MyCommand.Parameters.AddWithValue("@ActualConfirmationDate", varActualConfirmationDate);
                SQL_MyCommand.Parameters.AddWithValue("@OfficialEmailID", varOfficialEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@PersonalEmailID", varPersonalEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingGroupMember", varPurchasingGroupMember);
                SQL_MyCommand.Parameters.AddWithValue("@RaiseEmployeeDocumentExpiryAlert", varRaiseEmployeeDocumentExpiryAlert);
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyCommand.Parameters.AddWithValue("@RelationUserdefineTypeID", varRelationUserdefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryDoesNotDependOnAttendance", varSalaryDoesNotDependOnAttendance);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsPartner", varEmployeeIsPartner);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsManager", varEmployeeIsManager);
                SQL_MyCommand.Parameters.AddWithValue("@TicketMoneyApplicable", varTicketMoneyApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@Agreementfor", varAgreementfor);
                SQL_MyCommand.Parameters.AddWithValue("@AirTicketID", varAirTicketID);
                SQL_MyCommand.Parameters.AddWithValue("@BonusTypeID", varBonusTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Bonus", varBonus);
                if (varEmployeePhoto == null)
                {
                    SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeePhoto", DBNull.Value));
                    SQL_MyCommand.Parameters["@EmployeePhoto"].DbType = DbType.Binary;
                    SQL_MyCommand.Parameters["@EmployeePhoto"].Value = DBNull.Value;
                }
                else
                {
                    SQL_MyCommand.Parameters.AddWithValue("@EmployeePhoto", varEmployeePhoto);
                }

                SQL_MyCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyCommand.Parameters.AddWithValue("@EOSCalculationTemplateID", varEOSCalculationTemplateID);
                SQL_MyCommand.Parameters.AddWithValue("@VacationReentryDate", varVacationReentryDate);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays1", varVacationAllowForDays1);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays2", varVacationAllowForDays2);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays3", varVacationAllowForDays3);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays4", varVacationAllowForDays4);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowAfterDays1", varVacationAllowAfterDays1);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowAfterDays2", varVacationAllowAfterDays2);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowAfterDays3", varVacationAllowAfterDays3);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowAfterDays4", varVacationAllowAfterDays4);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays1", varTotalServiceDays1);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays2", varTotalServiceDays2);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays3", varTotalServiceDays3);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays4", varTotalServiceDays4);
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
                varCode = SQL_MyCommand.Parameters["@Code"].Value.ToString();

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varEmployeeID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnVal == 0)
                {
                    returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation_New(Session, varSoftwareSubComponentID, varEmployeeID, 0, SQL_MyDataSet_Address_Information, true, SQL_MyTran, SQL_MyCommand.Connection);
                }
                //if (returnVal == 0 && SQL_MyDataSet_ClassManagementLanguage_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information_AddressContact(Session, varSoftwareSubComponentID, varEmployeeID, 0, (SQL_MyDataSet_ClassManagementLanguage_Information == null ? SQL_MyDataSet_Address_Information.Tables[0] : SQL_MyDataSet_ClassManagementLanguage_Information.Tables[0]), SQL_MyTran, SQL_MyCommand.Connection);
                //}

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
            (int varEmployeeID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_MEmployee";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                //SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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

        public DataSet Search
            (
             System.Web.SessionState.HttpSessionState Session,
             int varEmployeeID,
             string varCode,
             string varDescription,
             byte varGenderID,
             DateTime varDateOfBirth,
             byte varMaritalStatusID,
             byte varBloodGroupID,
             byte varNationalityCountryID,
             byte varReligionID,
             DateTime varDateOfJoining,
             DateTime varRenewalDate,
             string varReferenceEntryNumber,
             byte varEmployeeTypeID,
             DateTime varConfirmationDate,
             DateTime varActualConfirmationDate,
             string varOfficialEmailID,
             string varPersonalEmailID,
             short varUserID,
             DateTime varSeprationDate,
             int varEmpSepReasonUserDefineTypeID,
             string varContactPerson,
             string varContactNumber,
             int varRelationUserdefineTypeID,
             int varExcludeEmployeeID,
             int varAirTicketID,
             byte varBonusTypeID,
             int varAssetLocationID,
             int varCostCenterID,
             int varEOSCalculationTemplateID,
             DateTime varVacationStartDate,
             DateTime varVacationReentryDate,
             out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_memployee";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DateOfBirth", varDateOfBirth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaritalStatusID", varMaritalStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NationalityCountryID", varNationalityCountryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReligionID", varReligionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BloodGroupID", varBloodGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DateOfJoining", varDateOfJoining);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RenewalDate", varRenewalDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTypeID", varEmployeeTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConfirmationDate", varConfirmationDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ActualConfirmationDate", varActualConfirmationDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OfficialEmailID", varOfficialEmailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PersonalEmailID", varPersonalEmailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SeprationDate", varSeprationDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmpSepReasonUserDefineTypeID", varEmpSepReasonUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RelationUserdefineTypeID", varRelationUserdefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeEmployeeID", varExcludeEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AirTicketID", varAirTicketID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BonusTypeID", varBonusTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EOSCalculationTemplateID", varEOSCalculationTemplateID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VacationStartDate", varVacationStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VacationReentryDate", varVacationReentryDate);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
            //short varSoftwareSubComponentID,
            // byte varOrganizationLanguageID,
            // byte varLoginLanguageid,
            // short varLoginUserID,
                 int varReferenceID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                 int varEmployeeID,
                 string varCodeDescription,
                 byte varEmployeeTypeID,
                 int varExcludeEmployeeID,
                 DateTime varTransactionDate,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_memployee_quickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTypeID", varEmployeeTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeEmployeeID", varExcludeEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Report_QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                //short varSoftwareSubComponentID,
                // byte varOrganizationLanguageID,
                // byte varLoginLanguageid,
                // short varLoginUserID,
                int varReferenceID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varEmployeeID,
                string varCodeDescription,
                byte varEmployeeTypeID,
                int varExcludeEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployee_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTypeID", varEmployeeTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeEmployeeID", varExcludeEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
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

        // employee Quick Search Required for Employee Loan Application

        // ************** Commented By Tarun -->> This Query Can Be Used Within usp_Select_HR_memployee_quicksearch  *****

        //public DataSet Quick_Search
        //   (short varSoftwareSubComponentID,
        //     byte varOrganizationLanguageID,
        //     byte varLoginLanguageid,
        //     short varLoginUserID,
        //     int varReferenceID,
        //     int varEmployeeID,
        //     string varCodeDescription,
        //     byte varEmployeeTypeID,
        //     int varExcludeEmployeeID,
        //     DateTime varTransactionDate
        //     )
        //{
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_common_HR_memployee_quicksearch";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTypeID", varEmployeeTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeEmployeeID", varExcludeEmployeeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch
        //    {

        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }

        //    return returnDataSet;
        //}


        public bool Check_EmployeeMappedWithUser
            (
            int varUserID,
            int varExcludeEmployeeID)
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
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".fn_check_HR_MEmployee_Mapped_WithUser('" + varUserID + "'," + varExcludeEmployeeID + ")";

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

        public bool Check_Employee_PresidentExist
           (
           int varExcludeEmployeeID)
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
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".fn_check_HR_MEmployee_PresidentExist(" + varExcludeEmployeeID + ")";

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

        public bool Check_MEmployee_CostCenter_Exists(int varEmployeeID)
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MEmployee_CostCenter_Exists](" + varEmployeeID + ")";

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_HR_MEmployee_Valid
          (
              System.Web.SessionState.HttpSessionState Session,
              int varEmployeeID,
              int varCompanyID,
              int varOrganizationUnitID,
              int varWarehouseID,
              int varSalesOrganizationID,
              int varCustomerID,
              int varCustomerBranchID,
              DateTime varTransactionDate,
              byte varSituationID,
              out bool varValid,
              out byte varOutPutSituationID)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_HR_memployee";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);


                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value == DBNull.Value ? 0 : SQL_MyCommand.Parameters["@OutPutSituationID"].Value);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
