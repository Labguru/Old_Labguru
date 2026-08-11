using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using BL_Common;

namespace BL_ProductionPlanning
{
    public class PP_MEmployee
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_Detail_Information;//New Code
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        public int Insert
              (short varSoftwareSubComponentID,
                 byte varLoginLanguageID,
                 int varModuleReferenceID,
                 string varCode,
                 string varDescription,
                 bool varHandlesDelResponsibility,
                 byte varGenderID,
                 DateTime varDateOfBirth,
                 byte varMaritalStatusID,
                 byte varNationalityCountryID,
                 byte varReligionID,
                 DateTime varDateOfJoining,
                 string varReferenceEntryNumber,
                 short varProbationPeriodUnit,
                 byte varProbationPeriodDurationID,
                 int varEmployeeTypeUserdefineTypeID1,
                 DateTime varConfirmationDate,
                 int varDesignationUserdefineTypeID,
                 DateTime varActualConfirmationDate,
                 string varOfficialEmailID,
                 string varPersonalEmailID,
                 bool varPurchasingGroupMember,
                 bool varAllowSystemLogin,
                 int varUserID,
                 DateTime varDateOfSeparation,
                 int varReasonOfSeparationUserdefineTypeID,
                 int varCreatedbyID,
                 int varModifyByID,
                 byte[] varEmployeePhoto,
                 bool varAutomaticNumberingSystem,
                 int varShiftID,
                 int varLocaionID,
                 int AirTicketID,
                 int BonusTypeID,
                 int Bonus,
                 int assetlocationid,
                 DateTime vacationstartdate,
                 DateTime vacationreentrydate,
                 bool employeeismanager,
                 bool employeeispartner,
                 int CostCenterID,
                 Byte Agreementfor,
                    int EOSCalculationTemplateID,
                    int BloodGroupID,
                    bool TicketMoneyApplicable,
                    bool SalaryDoesNotDependOnAttendance,
                    bool RaiseEmployeeDocumentExpiryAlert,
                    string ContactPerson,
                    string ContactNumber,
                    int RelationUserdefineTypeID,
                    int VacationAllowForDays1,
                    int VacationAllowForDays2,
                    int VacationAllowForDays3,
                    int VacationAllowForDays4,
                    int totalservicedays1,
                    int totalservicedays2,
                    int totalservicedays3,
                    int totalservicedays4,
                    int TotalLeaves,
                    byte EmployeeTypeID,
                    bool varAuthorizeRedoProcess,
                    bool varAuthorizeRequery,
                    string varPFno,
                    string varUANno,
                    byte varWorkLocationID,
                    decimal varGrossSalary,
                    byte varSalaryTypeID,
                    DateTime varEmployeeWorking,
                    string varBankName,
                    string varAccountNo,
                    byte varSalaryBaseOnID,
                    string varPANNo,
                    string varESICNo,
                    DateTime varBankAccActDate,
                    byte varHolidayMaster,
                    bool IsRepotingMang,
                    int varMangerRepotingEmpID,
                    bool ISPhysicallydisable,
                    int vardepartment,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_Address_Information,
                    DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    DataSet SQL_MyDataSet_Detail_Information_EmployeeGroup,
                    out string varEmployeeCode,
                    out int varEmployeeID,
                    bool varIsLeft,
                    int varState,
                    string varAadharcardNo,
                    string varIFSCcode,
                    int varGeneralLedgerAccountID,
                    bool varOptForPF,
                    bool varOptforESIC,
                    bool varSmeAsCurrAdd, int varOrganizationUnitID, bool varAttendanceBasedonShift,
                    bool varTDSApplicable, byte varAadharcarInfo, int varAdvanceACGroup, int varLoanAdvanceGroup,
                    int varLoginChartOfAccountID, int varLoginCompanyID, int varLocalCurrencyID, EmployeeOtherInfo EmployeeOtherInfo,
                    bool TranseferFalg,
                    string varMiddleName,
                    string varLastName,
                    string LocationCode,
                    string StateCode
            )
        {
            int returnval = 0;

            DataSet NewDataSet = new DataSet();
            if (SQL_MyDataSet_Address_Information != null)
            {
                NewDataSet = Same_As_Current_Adress(SQL_MyDataSet_Address_Information, varSmeAsCurrAdd);
            }
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_pp_memployee";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@HandlesDelResponsibility", varHandlesDelResponsibility);
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfBirth", varDateOfBirth);
                SQL_MyCommand.Parameters.AddWithValue("@MaritalStatusID", varMaritalStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NationalityCountryID", varNationalityCountryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReligionID", varReligionID); //10
                SQL_MyCommand.Parameters.AddWithValue("@DateOfJoining", varDateOfJoining);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodUnit", varProbationPeriodUnit);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodDurationID", varProbationPeriodDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeUserdefineTypeID", varEmployeeTypeUserdefineTypeID1);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationDate", varConfirmationDate);
                SQL_MyCommand.Parameters.AddWithValue("@DesignationUserdefineTypeID", varDesignationUserdefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ActualConfirmationDate", varActualConfirmationDate);
                SQL_MyCommand.Parameters.AddWithValue("@OfficialEmailID", varOfficialEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@PersonalEmailID", varPersonalEmailID);//20
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingGroupMember", varPurchasingGroupMember);
                SQL_MyCommand.Parameters.AddWithValue("@AllowSystemLogin", varAllowSystemLogin);
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfSeparation", varDateOfSeparation);
                SQL_MyCommand.Parameters.AddWithValue("@ReasonOfSeparationUserdefineTypeID", varReasonOfSeparationUserdefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ShiftID", varShiftID);
                SQL_MyCommand.Parameters.AddWithValue("@LocationID", varLocaionID);//30
                //---------Add Parameter-------//
                SQL_MyCommand.Parameters.AddWithValue("@AirTicketID", AirTicketID);
                SQL_MyCommand.Parameters.AddWithValue("@BonusTypeID", BonusTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Bonus", Bonus);
                SQL_MyCommand.Parameters.AddWithValue("@AssetLocationID", assetlocationid);
                SQL_MyCommand.Parameters.AddWithValue("@VacationStartDate", vacationstartdate);
                SQL_MyCommand.Parameters.AddWithValue("@VacationReentryDate", vacationreentrydate);

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsManager", employeeismanager);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsPartner", employeeispartner);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", CostCenterID);
                SQL_MyCommand.Parameters.AddWithValue("@Agreementfor", Agreementfor);//40
                //SQL_MyCommand.Parameters.AddWithValue("@VacationStartDate", vacationstartdate);
                SQL_MyCommand.Parameters.AddWithValue("@EOSCalculationTemplateID", EOSCalculationTemplateID);

                SQL_MyCommand.Parameters.AddWithValue("@BloodGroupID", BloodGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@TicketMoneyApplicable", TicketMoneyApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryDoesNotDependOnAttendance", SalaryDoesNotDependOnAttendance);
                SQL_MyCommand.Parameters.AddWithValue("@RaiseEmployeeDocumentExpiryAlert", RaiseEmployeeDocumentExpiryAlert);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", ContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", ContactNumber);

                SQL_MyCommand.Parameters.AddWithValue("@RelationUserdefineTypeID", RelationUserdefineTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@TicketMoneyApplicable", TicketMoneyApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays1", VacationAllowForDays1);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays2", VacationAllowForDays2);//50
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays3", VacationAllowForDays3);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays4", VacationAllowForDays4);

                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays1", totalservicedays1);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays2", totalservicedays2);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays3", totalservicedays3);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays4", totalservicedays4);
                SQL_MyCommand.Parameters.AddWithValue("@TotalLeaves", TotalLeaves);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeID", EmployeeTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays4", VacationAllowForDays4);
                //---------Add Parameter-------//
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizeRedoProcess", varAuthorizeRedoProcess);
                SQL_MyCommand.Parameters.AddWithValue("@PFno", varPFno); //60
                SQL_MyCommand.Parameters.AddWithValue("@UANno", varUANno);
                SQL_MyCommand.Parameters.AddWithValue("@location", varWorkLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@GrossSalary", varGrossSalary);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryType", varSalaryTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeWorking", varEmployeeWorking);
                SQL_MyCommand.Parameters.AddWithValue("@BankName", varBankName);
                SQL_MyCommand.Parameters.AddWithValue("@AccountNo", varAccountNo);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryBaseOn", varSalaryBaseOnID);
                SQL_MyCommand.Parameters.AddWithValue("@PANNo", varPANNo);
                SQL_MyCommand.Parameters.AddWithValue("@ESICNo", varESICNo); //70
                SQL_MyCommand.Parameters.AddWithValue("@BankAccActivationDate", varBankAccActDate);
                SQL_MyCommand.Parameters.AddWithValue("@HolidayMasterID", varHolidayMaster);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizeRequery", varAuthorizeRequery);
                SQL_MyCommand.Parameters.AddWithValue("@IsRepotingMang", IsRepotingMang);
                SQL_MyCommand.Parameters.AddWithValue("@MangerRepotingID", varMangerRepotingEmpID);
                SQL_MyCommand.Parameters.AddWithValue("@ISPhysicallydisable", ISPhysicallydisable);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", vardepartment);
                SQL_MyCommand.Parameters.AddWithValue("@IsLeft", varIsLeft);
                SQL_MyCommand.Parameters.AddWithValue("@StateID", varState);
                SQL_MyCommand.Parameters.AddWithValue("@AdharCardNo", varAadharcardNo);//80
                SQL_MyCommand.Parameters.AddWithValue("@IFSCcode", varIFSCcode);
                SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);

                SQL_MyCommand.Parameters.AddWithValue("@OptForPF", varOptForPF);
                SQL_MyCommand.Parameters.AddWithValue("@OptforESIC", varOptforESIC);
                SQL_MyCommand.Parameters.AddWithValue("@SmeAsCurrAdd", varSmeAsCurrAdd);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@AttendanceBasedonShift", varAttendanceBasedonShift);
                SQL_MyCommand.Parameters.AddWithValue("@TDSApplicable", varTDSApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@AadharcarInfo", varAadharcarInfo);
                SQL_MyCommand.Parameters.AddWithValue("@AdvanceACGroup", varAdvanceACGroup);//90
                SQL_MyCommand.Parameters.AddWithValue("@LoanAdvanceGroup", varLoanAdvanceGroup);
                SQL_MyCommand.Parameters.AddWithValue("@LoginChartOfAccountID", varLoginChartOfAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@ControlAccountTypeID", Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Employee));
                SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@LocalCurrencyID", varLocalCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@TranseferFalg", TranseferFalg);
                SQL_MyCommand.Parameters.AddWithValue("@MiddelName", varMiddleName);
                SQL_MyCommand.Parameters.AddWithValue("@LastName", varLastName);
                SQL_MyCommand.Parameters.AddWithValue("@LocationCode", LocationCode);
                SQL_MyCommand.Parameters.AddWithValue("@StateCode", StateCode);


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

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@EmployeeCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@EmployeeID"].Direction = ParameterDirection.Output;

                if (!TranseferFalg)
                {
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                }
                else if (TranseferFalg)
                {
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionStringTransfer);
                }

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
                if (returnval == 0)
                {
                    if (SQL_MyDataSet_Detail_Information != null)
                    {
                        returnval = SaveDetailInformation(varEmployeeID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                    }

                    if (SQL_MyDataSet_Detail_Information_EmployeeGroup != null)
                    {
                        returnval = SaveDetailInformation_EmployeeGroup(varEmployeeID, varCreatedbyID, SQL_MyDataSet_Detail_Information_EmployeeGroup, SQL_MyTran);
                    }
                }
                if (returnval == 0)
                {
                    if (EmployeeOtherInfo != null)
                    {
                        EmployeeOtherInfo.EmployeeID = varEmployeeID;
                        EMPLOYEEOTHERINFO(EmployeeOtherInfo, 0, SQL_MyTran);
                    }
                }

                if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    BL_Common.MultiLanguage.Save_Other_Language_Information(varSoftwareSubComponentID, varEmployeeID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
                }
                //if (returnval == 0)
                //{
                //    returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation(varSoftwareSubComponentID, varLoginLanguageID, varEmployeeID, 0, varCreatedbyID, SQL_MyDataSet_Address_Information, true, SQL_MyTran);
                //}
                //if (returnval == 0 && SQL_MyDataSet_ClassManagementLanguage_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information_AddressContact(Session, varSoftwareSubComponentID, varEmployeeID, 0, varModifyByID, varModifyByID, SQL_MyDataSet_ClassManagementLanguage_Information.Tables[0], SQL_MyTran);
                //}

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }

                //if (returnval == 0)
                //{
                //    returnval = Employee_New_Joinee(varEmployeeID, varOrganizationUnitID, varLoginLanguageID);
                //}

            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varEmployeeCode = "";
                varEmployeeID = 0;
            }
            catch
            {
                returnval = -1;
                varEmployeeCode = "";
                varEmployeeID = 0;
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
            (
                    System.Web.SessionState.HttpSessionState Session,
                    short varSoftwareSubComponentID,
                    byte varLoginLanguageID,
                    int varModuleReferenceID,
                    int varEmployeeID,
                    string varCode,
                    string varDescription,
                    bool varHandlesDelResponsibility,
                    byte varGenderID,
                    DateTime varDateOfBirth,
                    byte varMaritalStatusID,
                    byte varNationalityCountryID,
                    byte varReligionID,
                    DateTime varDateOfJoining,
                    string varReferenceEntryNumber,
                    short varProbationPeriodUnit,
                    byte varProbationPeriodDurationID,
                    int varEmployeeTypeUserdefineTypeID1,
                    DateTime varConfirmationDate,
                    int varDesignationUserdefineTypeID,
                    DateTime varActualConfirmationDate,
                    string varOfficialEmailID,
                    string varPersonalEmailID,
                    bool varAllowSystemLogin,
                    bool varPurchasingGroupMember,
                    int varUserID,
                    DateTime varDateOfSeparation,
                    int varReasonOfSeparationUserdefineTypeID,
                    int varModifyByID,
                    byte[] varEmployeePhoto,
                    bool varAutomaticNumberingSystem,
                    int varShiftID,
                    int varLocaionID,
                    int AirTicketID,
                    int BonusTypeID,
                    Decimal Bonus,
                    int assetlocationid,
                    DateTime vacationstartdate,
                    DateTime vacationreentrydate,
                    bool employeeismanager,
                    bool employeeispartner,
                    int CostCenterID,
                    Byte Agreementfor,
                    int EOSCalculationTemplateID,
                    int BloodGroupID,
                    bool TicketMoneyApplicable,
                    bool SalaryDoesNotDependOnAttendance,
                    bool RaiseEmployeeDocumentExpiryAlert,
                    string ContactPerson,
                    string ContactNumber,
                    int RelationUserdefineTypeID,
                    int VacationAllowForDays1,
                    int VacationAllowForDays2,
                    int VacationAllowForDays3,
                    int VacationAllowForDays4,
                    int totalservicedays1,
                    int totalservicedays2,
                    int totalservicedays3,
                    int totalservicedays4,
                    int TotalLeaves,
                    byte EmployeeTypeID,
                    bool varAuthorizeRedoProcess,
                    bool varAuthorizeRequery,
                    string varPFno,
                    string varUANno,
                    int varWorkLocationID,
                    decimal varGrossSalary,
                    byte varSalaryTypeID,
                    DateTime varEmployeeWorking,
                    string varBankName,
                    string varAccountNo,
                    byte varSalaryBaseOnID,
                    string varPANNo,
                    string varESICNo,
                    DateTime varBankAccActDate,
                    byte varHolidayMaster,
                    bool IsRepotingMang,
                    int varMangerRepotingEmpID,
                    bool ISPhysicallydisable,
                    int vardepartment,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_Address_Information,
                    DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    DataSet SQL_MyDataSet_Detail_Information_EmployeeGroup,
                    bool varIsLeft,
                    int varState,
                    string varAadharcardNo,
                    string varIFSCcode,
                    int varGeneralLedgerAccountID,
                    bool varOptForPF,
                    bool varOptforESIC,
                    bool varSmeAsCurrAdd, int varOrganizationUnitID,
                     bool varIsDeactivate,
            bool varAttendanceBasedonShift,
            string varFolderPath, string varVirtualPath, string varFolderPath_Other,
            string varVirtualPath_Other, bool varTDSApplicable, byte varAadharcarInfo, EmployeeOtherInfo EmployeeOtherInfo,
                    string varMiddleName,
                    string varLastName,string LocationCode,string StateCode)
        {
            int returnVal = 0;
            DataSet NewDataSet = new DataSet();
            NewDataSet = Same_As_Current_Adress(SQL_MyDataSet_Address_Information, varSmeAsCurrAdd);
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_pp_memployee";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@HandlesDelResponsibility", varHandlesDelResponsibility);
                SQL_MyCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfBirth", varDateOfBirth);
                SQL_MyCommand.Parameters.AddWithValue("@MaritalStatusID", varMaritalStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NationalityCountryID", varNationalityCountryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReligionID", varReligionID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfJoining", varDateOfJoining);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodUnit", varProbationPeriodUnit);
                SQL_MyCommand.Parameters.AddWithValue("@ProbationPeriodDurationID", varProbationPeriodDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeUserdefineTypeID", varEmployeeTypeUserdefineTypeID1);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmationDate", varConfirmationDate);
                SQL_MyCommand.Parameters.AddWithValue("@DesignationUserdefineTypeID", varDesignationUserdefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ActualConfirmationDate", varActualConfirmationDate);
                SQL_MyCommand.Parameters.AddWithValue("@OfficialEmailID", varOfficialEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@PersonalEmailID", varPersonalEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@AllowSystemLogin", varAllowSystemLogin);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingGroupMember", varPurchasingGroupMember);
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyCommand.Parameters.AddWithValue("@DateOfSeparation", varDateOfSeparation);
                SQL_MyCommand.Parameters.AddWithValue("@ReasonOfSeparationUserdefineTypeID", varReasonOfSeparationUserdefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ShiftID", varShiftID);
                SQL_MyCommand.Parameters.AddWithValue("@LocationID", varLocaionID);
                //---------Add Parameter-------//
                SQL_MyCommand.Parameters.AddWithValue("@AirTicketID", AirTicketID);
                SQL_MyCommand.Parameters.AddWithValue("@BonusTypeID", BonusTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Bonus", Bonus);
                SQL_MyCommand.Parameters.AddWithValue("@AssetLocationID", assetlocationid);
                SQL_MyCommand.Parameters.AddWithValue("@VacationStartDate", vacationstartdate);
                SQL_MyCommand.Parameters.AddWithValue("@VacationReentryDate", vacationreentrydate);

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsManager", employeeismanager);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIsPartner", employeeispartner);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", CostCenterID);
                SQL_MyCommand.Parameters.AddWithValue("@Agreementfor", Agreementfor);
                //SQL_MyCommand.Parameters.AddWithValue("@VacationStartDate", vacationstartdate);
                SQL_MyCommand.Parameters.AddWithValue("@EOSCalculationTemplateID", EOSCalculationTemplateID);

                SQL_MyCommand.Parameters.AddWithValue("@BloodGroupID", BloodGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@TicketMoneyApplicable", TicketMoneyApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryDoesNotDependOnAttendance", SalaryDoesNotDependOnAttendance);
                SQL_MyCommand.Parameters.AddWithValue("@RaiseEmployeeDocumentExpiryAlert", RaiseEmployeeDocumentExpiryAlert);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", ContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", ContactNumber);

                SQL_MyCommand.Parameters.AddWithValue("@RelationUserdefineTypeID", RelationUserdefineTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@TicketMoneyApplicable", TicketMoneyApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays1", VacationAllowForDays1);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays2", VacationAllowForDays2);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays3", VacationAllowForDays3);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays4", VacationAllowForDays4);

                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays1", totalservicedays1);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays2", totalservicedays2);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays3", totalservicedays3);
                SQL_MyCommand.Parameters.AddWithValue("@TotalServiceDays4", totalservicedays4);
                SQL_MyCommand.Parameters.AddWithValue("@TotalLeaves", TotalLeaves);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeTypeID", EmployeeTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@VacationAllowForDays4", VacationAllowForDays4);
                //---------Add Parameter-------//
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizeRedoProcess", varAuthorizeRedoProcess);
                SQL_MyCommand.Parameters.AddWithValue("@PFno", varPFno);
                SQL_MyCommand.Parameters.AddWithValue("@UANno", varUANno);
                SQL_MyCommand.Parameters.AddWithValue("@location", varWorkLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@GrossSalary", varGrossSalary);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryType", varSalaryTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeWorking", varEmployeeWorking);
                SQL_MyCommand.Parameters.AddWithValue("@BankName", varBankName);
                SQL_MyCommand.Parameters.AddWithValue("@AccountNo", varAccountNo);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryBaseOn", varSalaryBaseOnID);
                SQL_MyCommand.Parameters.AddWithValue("@PANNo", varPANNo);
                SQL_MyCommand.Parameters.AddWithValue("@ESICNo", varESICNo);
                SQL_MyCommand.Parameters.AddWithValue("@BankAccActivationDate", varBankAccActDate);
                SQL_MyCommand.Parameters.AddWithValue("@HolidayMasterID", varHolidayMaster);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizeRequery", varAuthorizeRequery);
                SQL_MyCommand.Parameters.AddWithValue("@IsRepotingMang", IsRepotingMang);
                SQL_MyCommand.Parameters.AddWithValue("@MangerRepotingID", varMangerRepotingEmpID);
                SQL_MyCommand.Parameters.AddWithValue("@ISPhysicallydisable", ISPhysicallydisable);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", vardepartment);
                SQL_MyCommand.Parameters.AddWithValue("@IsLeft", varIsLeft);
                SQL_MyCommand.Parameters.AddWithValue("@StateID", varState);
                SQL_MyCommand.Parameters.AddWithValue("@AdharCardNo", varAadharcardNo);
                SQL_MyCommand.Parameters.AddWithValue("@IFSCcode", varIFSCcode);
                SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@SmeAsCurrAdd", varSmeAsCurrAdd);
                SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", varIsDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@AttendanceBasedonShift", varAttendanceBasedonShift);
                SQL_MyCommand.Parameters.AddWithValue("@OptForPF", varOptForPF);
                SQL_MyCommand.Parameters.AddWithValue("@OptforESIC", varOptforESIC);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalFilePath", varFolderPath);
                SQL_MyCommand.Parameters.AddWithValue("@VirtualPath", varVirtualPath);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalFilePath_Other", varFolderPath_Other);
                SQL_MyCommand.Parameters.AddWithValue("@virtualpath_Other", varVirtualPath_Other);
                SQL_MyCommand.Parameters.AddWithValue("@TDSApplicable", varTDSApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@AadharcarInfo", varAadharcarInfo);

                SQL_MyCommand.Parameters.AddWithValue("@MiddelName", varMiddleName);
                SQL_MyCommand.Parameters.AddWithValue("@LastName", varLastName);
                SQL_MyCommand.Parameters.AddWithValue("@LocationCode", LocationCode);
                SQL_MyCommand.Parameters.AddWithValue("@StateCode", StateCode);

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

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //varCode = SQL_MyCommand.Parameters["@Code"].Value.ToString();
                if (returnVal == 0)
                {
                    returnVal = SaveDetailInformation(varEmployeeID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                    returnVal = SaveDetailInformation_EmployeeGroup(varEmployeeID, varModifyByID, SQL_MyDataSet_Detail_Information_EmployeeGroup, SQL_MyTran);
                }
                if (returnVal == 0)
                {
                    EmployeeOtherInfo.EmployeeID = varEmployeeID;
                    EMPLOYEEOTHERINFO(EmployeeOtherInfo, 1, SQL_MyTran);
                }

                if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(varSoftwareSubComponentID, varEmployeeID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
                }
                if (returnVal == 0)
                {
                    returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation(varSoftwareSubComponentID, varLoginLanguageID, varEmployeeID, 0, varModifyByID, NewDataSet, true, SQL_MyTran);
                }
                if (returnVal == 0 && SQL_MyDataSet_ClassManagementLanguage_Information != null)
                {
                    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information_AddressContact(Session, varSoftwareSubComponentID, varEmployeeID, 0, varModifyByID, varModifyByID, (SQL_MyDataSet_ClassManagementLanguage_Information == null ? NewDataSet.Tables[0] : SQL_MyDataSet_ClassManagementLanguage_Information.Tables[0]), SQL_MyTran);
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
            }
            catch
            {
                returnVal = -1;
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

        public int Delete
            (int varEmployeeID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_pp_memployee";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                //SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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


        public int Validate
            (string varUseCode, int varUserID, out string varMessage)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_validate_pp_memployee";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@UseCode", varUseCode);
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@Message", SqlDbType.NVarChar, 200));
                SQL_MyCommand.Parameters["@Message"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varMessage = SQL_MyCommand.Parameters["@Message"].Value.ToString();
            }
            //catch (SqlException ex)
            //{
            //    varMessage = "";
            //    returnval = 0;
            //}
            catch
            {
                varMessage = "";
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
            (short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             int varEmployeeID,
             string varCode,
             string varDescription,
             byte varGenderID,
             DateTime varDateOfBirth,
             byte varMaritalStatusID,
             byte varNationalityCountryID,
             byte varReligionID,
             DateTime varDateOfJoining,
             string varReferenceEntryNumber,
             int varEmployeeTypeUserdefineTypeID,
             DateTime varConfirmationDate,
             int varDesignationUserdefineTypeID,
             DateTime varActualConfirmationDate,
             string varOfficialEmailID,
             string varPersonalEmailID,
             int varUserID,
             DateTime varDateOfSeparation,
             int varReasonOfSeparationUserdefineTypeID,
             int varExcludeEmployeeID,
             bool varForQuickSearch, int varNumberingsystemID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter,
             int varEmployeeTypeID
            )
        {

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_memployee";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DateOfBirth", varDateOfBirth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaritalStatusID", varMaritalStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NationalityCountryID", varNationalityCountryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReligionID", varReligionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DateOfJoining", varDateOfJoining);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTypeUserdefineTypeID", varEmployeeTypeUserdefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConfirmationDate", varConfirmationDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DesignationUserdefineTypeID", varDesignationUserdefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ActualConfirmationDate", varActualConfirmationDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OfficialEmailID", varOfficialEmailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PersonalEmailID", varPersonalEmailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DateOfSeparation", varDateOfSeparation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReasonOfSeparationUserdefineTypeID", varReasonOfSeparationUserdefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeEmployeeID", varExcludeEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingSystemDetailID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTypeID", varEmployeeTypeID);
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
            }
        }
        //Added by sudhir
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MEmployee_QuickSearch
            (short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             int varEmployeeID,
             string varDescription,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter,
             int varEmployeeTypeID,
             int varExcludeEmployeeID,
             int varDepartmentID,
             int varOrganizationUnitID,
             int varLoginUserId,
             int varLoginCompanyId
            )
        {

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployee_Quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varEmployeeTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludedEmpID", varExcludeEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID); 
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyId);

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
            }
        }
        //End sudhir

        public int SaveDetailInformation
                (
                  int varEmployeeID,
                  int varCreatedByID,
                  DataSet SQL_MyDataSet_Detail_Information,
                  SqlTransaction SQL_MyTran
                 )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_PP_MEmployee_Department_Mapping";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DepartmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepartmentID"]));

                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"] == 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_PP_MEmployee_Department_Mapping";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DepartmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepartmentID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);

                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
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


        public int SaveDetailInformation_EmployeeGroup
                (
                  int varEmployeeID,
                  int varCreatedByID,
                  DataSet SQL_MyDataSet_Detail_Information,
                  SqlTransaction SQL_MyTran
                 )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_PP_MEmployee_EmployeeGroup_Mapping";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GroupID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupID"]));

                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"] == 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_PP_MEmployee_EmployeeGroup_Mapping";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GroupID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);

                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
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

        public DataSet Search_Detail_Information
             (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varEmployeeID,
                int varDepartmentID

            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployee_Department_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);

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


        public DataSet Search_Detail_Information_EmployeeGroup
             (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varEmployeeID,
                int varGroupID

            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MEmployee_EmployeeGroup_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupID", varGroupID);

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


        // employee Quick Search Required for Employee Loan Application

        public DataSet Employee_Department_QuickSearch
        (
            short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             string varCode,
             string varDescription,
            int varDepartmentID,
             bool varForQuickSearch)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_memployee_department_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {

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


        public DataSet Quick_Search
           (short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             short varLoginUserID,
             int varReferenceID,
             int varEmployeeID,
             string varCode,
             string varDescription,
             int varExcludeEmployeeID,
             DateTime varTransactionDate,
             bool varForQuickSearch)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_common_pp_memployee_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeEmployeeID", varExcludeEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {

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
        protected DataSet Same_As_Current_Adress(DataSet SQL_MyDataSet_Address_Information, bool varchkSmeAsCurrAdd)
        {
            if (SQL_MyDataSet_Address_Information.Tables[0].Rows.Count != 0 && varchkSmeAsCurrAdd == true)
            {
                for (int i = 0; i < SQL_MyDataSet_Address_Information.Tables[0].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Address_Information.Tables[0].Rows[i]["InfoTypeID"].ToString() == "1")
                    {
                        if (SQL_MyDataSet_Address_Information.Tables[0].Rows[i]["CharValue"].ToString() != "")
                        {
                            for (int j = 0; j < SQL_MyDataSet_Address_Information.Tables[0].Rows.Count; j++)
                            {
                                if (SQL_MyDataSet_Address_Information.Tables[0].Rows[i]["Code"].ToString() == SQL_MyDataSet_Address_Information.Tables[0].Rows[j]["Code"].ToString())
                                {
                                    SQL_MyDataSet_Address_Information.Tables[0].Rows[j]["CharValue"] = SQL_MyDataSet_Address_Information.Tables[0].Rows[i]["CharValue"].ToString();
                                }
                            }
                        }
                    }
                }
            }
            return SQL_MyDataSet_Address_Information;
        }

        #region
        public int HR_TEmployee_AccountRole_Definition
           (
               System.Web.SessionState.HttpSessionState Session,
               int varEmployeeID,
               int varCreatedbyID,
               int varModifyByID,
               DataSet SQL_MyDataSet_EmpAccount_Information
            )
        {
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int returnval = 0;
                try
                {
                    for (int i = 0; i < SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EmployeeAccountDefinationID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_HR_TEmployee_AccountRole_Definition";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@EmployeeAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EmployeeAccountDefinationID"]));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EmployeeAccountDefinationID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_insert_HR_TEmployee_AccountRole_Definition";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                            SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["ChartOfAccountID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["CurrencyID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["CreditDebitID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveTo"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveTo"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EmployeeAccountDefinationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {

                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_Update_HR_TEmployee_AccountRole_Definition";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                            SQL_MyCommand.Parameters.AddWithValue("@EmployeeAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EmployeeAccountDefinationID"]));
                            //SQL_MyCommand.Parameters.AddWithValue("@TCDAccountDefinationDetailID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["TCDAccountDefinationDetailID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", Convert.ToByte(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["ChartOfAccountID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["CurrencyID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["CreditDebitID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveTo"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveTo"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", varCreatedbyID);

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
                finally
                {
                    if (SQL_MyCommand != null)
                    {
                        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                        {
                            SQL_MyCommand.Connection.Dispose();
                        }
                    }
                }
                return returnval;
            }
        }
        public DataSet Search(int varEmployeeID, byte varLoginLanguageid)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployee_AccountRole_Definition";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);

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
        #endregion



        public string EMPLOYEEOTHERINFO(EmployeeOtherInfo EmployeeOtherInfo, int SituationID, SqlTransaction SQL_MyTran)
        {
            string returnval = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "HR_MEmployee_Additionalinfo_Insert_Updata";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", EmployeeOtherInfo.EmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@MiddelName", EmployeeOtherInfo.MiddelName);
                SQL_MyCommand.Parameters.AddWithValue("@LastName", EmployeeOtherInfo.LastName);
                SQL_MyCommand.Parameters.AddWithValue("@Address1", EmployeeOtherInfo.Address1);
                SQL_MyCommand.Parameters.AddWithValue("@Address2", EmployeeOtherInfo.Address2);
                SQL_MyCommand.Parameters.AddWithValue("@CityID", EmployeeOtherInfo.City);
                SQL_MyCommand.Parameters.AddWithValue("@Pincode", EmployeeOtherInfo.Pincode);
                SQL_MyCommand.Parameters.AddWithValue("@Parm_Address1", EmployeeOtherInfo.Parm_Address1);
                SQL_MyCommand.Parameters.AddWithValue("@Parm_Address2", EmployeeOtherInfo.Parm_Address2);
                SQL_MyCommand.Parameters.AddWithValue("@Parm_StateID", EmployeeOtherInfo.Parm_StateID);
                SQL_MyCommand.Parameters.AddWithValue("@Parm_CityID", EmployeeOtherInfo.Parm_CityID);
                SQL_MyCommand.Parameters.AddWithValue("@Parm_Pincode", EmployeeOtherInfo.Parm_Pincode);
                SQL_MyCommand.Parameters.AddWithValue("@MobileNo1", EmployeeOtherInfo.MobileNo1);
                SQL_MyCommand.Parameters.AddWithValue("@MobileNo2", EmployeeOtherInfo.MobileNo2);
                SQL_MyCommand.Parameters.AddWithValue("@LandlineNumber", EmployeeOtherInfo.LandlineNumber);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", SituationID);
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderForSalary", EmployeeOtherInfo.ConsiderForSalary);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", EmployeeOtherInfo.NumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@IsTransfer", EmployeeOtherInfo.IsTransfer);
                SQL_MyCommand.Parameters.AddWithValue("@IsTransferred", EmployeeOtherInfo.IsTransferred);
                SQL_MyCommand.Parameters.AddWithValue("@Applicable_For", EmployeeOtherInfo.Applicable_For);
                SQL_MyCommand.Parameters.AddWithValue("@CategoryID", EmployeeOtherInfo.CategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@IsHRManager", EmployeeOtherInfo.IsHRManager);
                SQL_MyCommand.Parameters.AddWithValue("@IsHRManagerID", EmployeeOtherInfo.IsHRManagerID);
                SQL_MyCommand.Parameters.AddWithValue("@Year", EmployeeOtherInfo.Year);
                SQL_MyCommand.Parameters.AddWithValue("@Month", EmployeeOtherInfo.Months);
                SQL_MyCommand.Parameters.AddWithValue("@ActivityInterest", EmployeeOtherInfo.ActivityInterest);
                SQL_MyCommand.Parameters.AddWithValue("@Brief", EmployeeOtherInfo.Brief);
                SQL_MyCommand.Parameters.AddWithValue("@WorkStateID", EmployeeOtherInfo.WorkStateID);
                SQL_MyCommand.Parameters.AddWithValue("@WorkCityID", EmployeeOtherInfo.WorkCityID);


                SQL_MyCommand.Parameters.AddWithValue("@PerformanceBonusApplicable", EmployeeOtherInfo.PerformanceBonusApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@PerformanceBonusRate", EmployeeOtherInfo.PerformanceBonusAmt);
                SQL_MyCommand.Parameters.AddWithValue("@SubCategoryID", EmployeeOtherInfo.SubcategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@QualificationID", EmployeeOtherInfo.QualificationID);
                SQL_MyCommand.Parameters.AddWithValue("@HasRejoin", EmployeeOtherInfo.HasRejoin);
                SQL_MyCommand.Parameters.AddWithValue("@IsTargetBased", EmployeeOtherInfo.IsTargetBased);
                SQL_MyCommand.Parameters.AddWithValue("@Name_AadhaarCard", EmployeeOtherInfo.AadhaarCard_Name);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessID", EmployeeOtherInfo.ProcessID);
                SQL_MyCommand.Parameters.AddWithValue("@SubCategory1ID", EmployeeOtherInfo.Subcategory1ID);
                SQL_MyCommand.Parameters.AddWithValue("@DiwaliBonusApplicable", EmployeeOtherInfo.DiwaliBonusApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveEncashmentApplicable", EmployeeOtherInfo.LeaveEncashmentApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@RegionalHeadID", EmployeeOtherInfo.RegionalHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@IsLeaveApplicable", EmployeeOtherInfo.IsLeaveApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@TransferFrom", EmployeeOtherInfo.TransferFrom);
                SQL_MyCommand.Parameters.AddWithValue("@CityCode", EmployeeOtherInfo.CityCode);
                SQL_MyCommand.Parameters.AddWithValue("@Parm_CityCode", EmployeeOtherInfo.Parm_CityCode);
                SQL_MyCommand.Parameters.AddWithValue("@Parm_StatCode", EmployeeOtherInfo.Parm_StateCode);
                SQL_MyCommand.Parameters.AddWithValue("@IsTransferFlag", EmployeeOtherInfo.IsTransferFlag);
                SQL_MyCommand.Parameters.AddWithValue("@Qualification", EmployeeOtherInfo.Qualification);




                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Connection = SQL_MyTran.Connection;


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
            catch
            {
                returnval = "";
            }
            return returnval;
        }

        public int Employee_New_Joinee
        (
          int varEmployeeID,
          int varOrganizationUnitID,
          int varLoginLanguageID,
          string varUserDescription,
          int varSituationID
        )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.CommandText = "Usp_Send_Mail_EmployeeNewJoinee";
                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LoginUserdescription", varUserDescription);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }

                SQL_MyCommand_Detail_Information.ExecuteNonQuery();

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
    }
}
