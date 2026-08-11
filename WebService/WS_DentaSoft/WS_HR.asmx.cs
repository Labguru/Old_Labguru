using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using BL_Common;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;

namespace WS_MetaCube
{
    /// <summary>
    /// Summary description for WS_HR
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_HR : System.Web.Services.WebService
    {
        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID, byte varLoginLanguageID, int varLoginUserID, byte varRoleTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();

            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varLoginUserID, varRoleTypeID);

            return Sql_MyDataSet;
        }

        #region HR_MPayScale

        [WebMethod]
        public int HR_MPayScale_Insert
            (
                int varPayscaleID,
            string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentPayScaleID,
                byte varStatusID,
                byte varCurrencyID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varVersion,
                bool varActive,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varPayScaleCode,
                out int varPayScaleID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.Insert(Session, varPayscaleID, varCode, varDescription, varDeactivate, varParentPayScaleID, varStatusID, varCurrencyID, varVersionNo, varEffectiveFrom, varEffectiveTo, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varVersion, varActive, SQL_MyDataSet_LanguageSetting_Information, out varPayScaleCode, out varPayScaleID);
        }

        [WebMethod]
        public int HR_MPayScale_Update
            (
                int varPayScaleID,
                int varParentPayScaleID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                byte varCurrencyID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varRemark,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAutomaticNumberingSystem,
                bool varActive
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.Update(Session, varPayScaleID, varParentPayScaleID, varCode, varDescription, varDeactivate, varCurrencyID, varEffectiveFrom, varEffectiveTo, varRemark, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAutomaticNumberingSystem, varActive);
        }

        [WebMethod]
        public int HR_MPayScale_Delete
            (int varPayScaleID, int varParentPayScaleID)
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.Delete(varPayScaleID, varParentPayScaleID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MPayScale_Search
            (
                byte varStatusID,
                int varParentPayScaleID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                byte varVersion,
                bool varIsLastVersion,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varRemark,
                bool varVersionWise,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.Search(Session, varStatusID, varParentPayScaleID, varCode, varDescription, varCurrencyID, varVersion, varIsLastVersion, varEffectiveFrom, varEffectiveTo, varRemark, varVersionWise, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MPayScale_QuickSearch
           (
                int varParentPayScaleID,
                int varPayScaleID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
           )
        {

            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.QuickSearch(Session, varParentPayScaleID, varPayScaleID, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public bool Check_HR_MPayScale_Deactivate
            (
               int varParentPayScaleID,
               int PayScaleID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.Check_HR_MPayScale_Parent_Deactivate(varParentPayScaleID, PayScaleID);
        }

        [WebMethod]
        public DataSet HR_MPayScale_Search_Detail_Information
            (
                int varPayScaleDetailID,
                int varPayScaleID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MPayScale.Search_Detail_Information(Session, varPayScaleDetailID, varPayScaleID);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MPayScale_MScaleValue

        [WebMethod]//done
        public int HR_MPayScale_MScaleValue_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varPayScaleID,
                byte varStatusID,
                byte varFrequencyID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                string varComments,
                short varCreatedbyID,
                short varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out int varPayScaleValueID,
                bool varAmend
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale_MScaleValue();
            return BL_HR.HR.ClsHR_MPayScale_MScaleValue.Insert(Session, (short)varSoftwareSubComponentID, varPayScaleID, varStatusID, varFrequencyID, varVersionNo, varEffectiveFrom, varComments, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information, varIsAuthorize, SQL_MyDataSet_LanguageSetting_Information, out varPayScaleValueID, varAmend);
        }

        [WebMethod]///done
        public int HR_MPayScale_MScaleValue_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varPayScaleValueID,
                byte varFrequencyID,
                DateTime varEffectiveFrom,
                string varComments,
                short varModifyByID,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale_MScaleValue();
            return BL_HR.HR.ClsHR_MPayScale_MScaleValue.Update(Session, (short)varSoftwareSubComponentID, varPayScaleValueID, varFrequencyID, varEffectiveFrom, varComments, varModifyByID, varIsAuthorize, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]//done
        public int HR_MPayScale_MScaleValue_Delete
        (int varPayScaleValueID, int varPayScaleID)
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale_MScaleValue();
            return BL_HR.HR.ClsHR_MPayScale_MScaleValue.Delete(varPayScaleValueID, varPayScaleID);
        }

        [WebMethod]//done
        public DataSet HR_MPayScale_MScaleValue_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                 byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varPayScaleValueID,
                int varPayScaleID,
                byte varVersionNo,
                bool varVersionNoWise,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MPayScale_MScaleValue();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MPayScale_MScaleValue.Search(Session, varOrganizationLanguageID, varLoginLanguageid, varPayScaleValueID, varPayScaleID, varVersionNo, varVersionNoWise, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]//done
        public DataSet HR_MPayScale_MScaleValue_Search_Detail_Information
            (
               BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varPayScaleValueDetailID,
                int varPayScaleValueID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MPayScale_MScaleValue();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MPayScale_MScaleValue.Search_Detail_Information(Session, (short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varPayScaleValueDetailID, varPayScaleValueID);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MEmployee

        [WebMethod]
        public int HR_MEmployee_Insert
            (string varCode,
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
                out int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee();

            return BL_HR.HR.ClsHR_MEmployee.Insert(Session,
            varCode, varDescription, varGenderID, varDateOfBirth, varMaritalStatusID, varBloodGroupID, varNationalityCountryID, varReligionID, varDateOfJoining, varRenewalDate, varReferenceEntryNumber, varProbationPeriodUnit, varProbationPeriodDurationID, varEmployeeTypeID, varConfirmationDate,
            varActualConfirmationDate, varOfficialEmailID, varPersonalEmailID, varPurchasingGroupMember, varRaiseEmployeeDocumentExpiryAlert, varUserID, varContactPerson, varContactNumber, varRelationUserdefineTypeID, varSalaryDoesNotDependOnAttendance, varEmployeeIsPartner, varEmployeeIsManager, varTicketMoneyApplicable, varAgreementfor, varAirTicketID,
            varBonusTypeID, varBonus, varEmployeePhoto, varAssetLocationID, varCostCenterID, varEOSCalculationTemplateID, varVacationReentryDate,
            varVacationAllowForDays1, varVacationAllowForDays2, varVacationAllowForDays3, varVacationAllowForDays4, varVacationAllowAfterDays1, varVacationAllowAfterDays2, varVacationAllowAfterDays3, varVacationAllowAfterDays4, varTotalServiceDays1, varTotalServiceDays2, varTotalServiceDays3, varTotalServiceDays4,
            varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Address_Information, SQL_MyDataSet_ClassManagementLanguage_Information, SQL_MyDataSet_LanguageSetting_Information, out varEmployeeCode, out varEmployeeID
            );
        }

        [WebMethod]
        public int HR_MEmployee_Update
            (int varEmployeeID,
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
                    DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            return BL_HR.HR.ClsHR_MEmployee.Update(Session,
            varEmployeeID, varCode, varDescription, varGenderID, varDateOfBirth, varMaritalStatusID, varBloodGroupID, varNationalityCountryID, varReligionID, varDateOfJoining, varRenewalDate, varReferenceEntryNumber, varProbationPeriodUnit, varProbationPeriodDurationID, varEmployeeTypeID, varConfirmationDate, varActualConfirmationDate,
            varOfficialEmailID, varPersonalEmailID, varPurchasingGroupMember, varRaiseEmployeeDocumentExpiryAlert, varUserID, varContactPerson, varContactNumber, varRelationUserdefineTypeID, varSalaryDoesNotDependOnAttendance, varEmployeeIsPartner, varEmployeeIsManager, varTicketMoneyApplicable, varAgreementfor, varAirTicketID, varBonusTypeID, varBonus,
            varEmployeePhoto, varAssetLocationID, varCostCenterID, varEOSCalculationTemplateID, varVacationReentryDate,
            varVacationAllowForDays1, varVacationAllowForDays2, varVacationAllowForDays3, varVacationAllowForDays4, varVacationAllowAfterDays1, varVacationAllowAfterDays2, varVacationAllowAfterDays3, varVacationAllowAfterDays4, varTotalServiceDays1, varTotalServiceDays2, varTotalServiceDays3, varTotalServiceDays4,
            varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Address_Information, SQL_MyDataSet_ClassManagementLanguage_Information, SQL_MyDataSet_LanguageSetting_Information
            );
        }

        [WebMethod]
        public int HR_MEmployee_Delete
            (int varEmployeeID)
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            return BL_HR.HR.ClsHR_MEmployee.Delete(varEmployeeID);
        }

        [WebMethod]
        public DataSet HR_MEmployee_Search(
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
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployee.Search(Session,
            varEmployeeID, varCode, varDescription, varGenderID, varDateOfBirth, varMaritalStatusID, varBloodGroupID, varNationalityCountryID, varReligionID, varDateOfJoining, varRenewalDate, varReferenceEntryNumber, varEmployeeTypeID, varConfirmationDate, varActualConfirmationDate,
            varOfficialEmailID, varPersonalEmailID, varUserID, varSeprationDate, varEmpSepReasonUserDefineTypeID, varContactPerson, varContactNumber, varRelationUserdefineTypeID, varExcludeEmployeeID, varAirTicketID, varBonusTypeID, varAssetLocationID, varCostCenterID,
            varEOSCalculationTemplateID, varVacationStartDate, varVacationReentryDate, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEmployee_QuickSearch
        (
                 //BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                 //     byte varOrganizationLanguageID,
                 //     byte varLoginLanguageid,
                 //     short varLoginUserID,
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
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            return BL_HR.HR.ClsHR_MEmployee.QuickSearch(Session, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varEmployeeID, varCodeDescription,
                varEmployeeTypeID, varExcludeEmployeeID, varTransactionDate, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEmployee_Report_QuickSearch
        (
                //BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                //     byte varOrganizationLanguageID,
                //     byte varLoginLanguageid,
                //     short varLoginUserID,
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
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            return BL_HR.HR.ClsHR_MEmployee.Employee_Report_QuickSearch(Session, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varEmployeeID, varCodeDescription,
                varEmployeeTypeID, varExcludeEmployeeID, varFromDate, varToDate, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte HR_MEmployee_SavingValidations
            (
               bool varScreenInEditMode,
               int varUserID,
               int varUserID_OLD,
               int varReasonForSeparationID,
               int varReasonForSeparationID_OLD,
               int varRelationID,
               int varRelationID_OLD
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();

            if (varScreenInEditMode == true)
            {
                if (varUserID != varUserID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MUser.Check_Admin_MUser_Deactivate(varUserID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
                    }
                }
                if (varReasonForSeparationID != varReasonForSeparationID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ReasonForSeparation), varReasonForSeparationID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                    }
                }
                if (varRelationID != varRelationID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation), varRelationID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                    }
                }
            }

            if (varScreenInEditMode == false)
            {
                if (BL_Admin.Admin.ClsAdmin_MUser.Check_Admin_MUser_Deactivate(varUserID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
                }
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ReasonForSeparation), varReasonForSeparationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation), varRelationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }
            return 0;
        }


        public bool HR_MEmployee_Check_EmployeeMappedWithUser
           (
               int varUserID,
               int varExcludeEmployeeID
           )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            return BL_HR.HR.ClsHR_MEmployee.Check_EmployeeMappedWithUser(varUserID, varExcludeEmployeeID);
        }

        public bool HR_MEmployee_Check_PresidentExist
           (
               int varExcludeEmployeeID
           )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            return BL_HR.HR.ClsHR_MEmployee.Check_Employee_PresidentExist(varExcludeEmployeeID);
        }

        [WebMethod]
        public bool Check_MEmployee_CostCenter_Exists
            (
               int varEmployeeID
            )
        {
            bool retValue;
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            retValue = BL_HR.HR.ClsHR_MEmployee.Check_MEmployee_CostCenter_Exists(varEmployeeID);
            return retValue;
        }


        //[WebMethod]
        //public DataSet PM_ACC_TSupplierDirectInvoice_Search_Detail_Information
        //    (
        //        int varEmployee
        //    )
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_HR.HR.Initialize_ClsPM_ACC_TSupplierDirectInvoice();
        //    Sql_MyDataSet = BL_HR.HR.ClsPM_ACC_TSupplierDirectInvoice.Search_Detail_Information(varEmployee);
        //    return Sql_MyDataSet;
        //}

        #endregion

        #region HR_MHolidaylist

        [WebMethod]
        public int HR_MHolidaylist_Insert
          (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            short varCreatedbyID,
            short varModifyByID,
            bool varAutomaticNumberingSystem,
            out string varGeneralHolidayCode,
            out int varGeneralHolidayID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
          )
        {
            BL_HR.HR.Initialize_ClsHR_MHolidayList();
            return BL_HR.HR.ClsHR_MHolidayList.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode,
            varDescription, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, out varGeneralHolidayCode,
            out varGeneralHolidayID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int HR_MHolidaylist_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varGeneralHolidayID,
            string varCode,
            string varDescription,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_HR.HR.Initialize_ClsHR_MHolidayList();
            return BL_HR.HR.ClsHR_MHolidayList.Update(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varGeneralHolidayID, varCode, varDescription, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int HR_MHolidaylist_Delete
            (int varHolidayListID)
        {
            BL_HR.HR.Initialize_ClsHR_MHolidayList();
            return BL_HR.HR.ClsHR_MHolidayList.Delete(varHolidayListID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MHolidaylist_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varGeneralHolidayID,
            string varCode,
            string varDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_HR.HR.Initialize_ClsHR_MHolidayList();
            return BL_HR.HR.ClsHR_MHolidayList.Search(Session, (short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varGeneralHolidayID, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet HR_MHolidaylist_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             int varGeneralHolidayDetailID,
             int varGeneralHolidayID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MHolidayList();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MHolidayList.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID,
            varLoginLanguageid, varGeneralHolidayDetailID, varGeneralHolidayID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MHolidaylist_QuickSearch
         (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            string varCodeDescription,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter

            )
        {
            BL_HR.HR.Initialize_ClsHR_MHolidayList();
            return BL_HR.HR.ClsHR_MHolidayList.QuickSearch(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }



        #endregion

        #region HR_MHoliday_New

        [WebMethod]
        public int HR_MHolidaylist_New_Insert
          (
            int varCompanyID,
            int varCalendarID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
          )
        {
            BL_HR.HR.Initialize_ClsHR_MHolidayList_New();
            return BL_HR.HR.ClsHR_MHolidayList_New.Save_Detail_Information(Session, varCompanyID, varCalendarID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int HR_MHolidayCityMapping_New_Insert
          (
            DataSet SQL_MyDataSet_Detail_Information,
            int varUSerID,
             int HolidayListID
          )
        {
            BL_HR.HR.Initialize_ClsHR_MHolidayList_New();
            return BL_HR.HR.ClsHR_MHolidayList_New.Save_Detail_Information_Insert(Session, SQL_MyDataSet_Detail_Information, varUSerID, HolidayListID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MHolodaylit_New_Search
        (int varHolidayListID,
            int varCompanyID,
            int varCalendarID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MHolidayList_New();
            return BL_HR.HR.ClsHR_MHolidayList_New.Search(Session, varHolidayListID, varCompanyID, varCalendarID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int HR_MHolidaylist_New_Delete
        (
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MHolidayList_New();
            return BL_HR.HR.ClsHR_MHolidayList_New.Delete(Session, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet HolidayCityMapping_Search(int varImpression, int Date)
        {
            DataSet SQL_MyDataSet;

            BL_HR.HR.Initialize_ClsHR_MHolidayList_New();
            SQL_MyDataSet = BL_HR.HR.ClsHR_MHolidayList_New.HolidayCityMapping_Search(varImpression, Date);
            return SQL_MyDataSet;
        }


        # endregion

        #region HR_MHrInformation

        [WebMethod]
        public int HR_MHrInformation_Insert
            (
              BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varEmployeeID,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MHrInformation();
            return BL_HR.HR.ClsHR_MHrInformation.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varEmployeeID, varRemark, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int HR_MHrInformation_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLanguageID,
                int varEmployeeID,
                string varRemark,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MHrInformation();
            return BL_HR.HR.ClsHR_MHrInformation.Update((short)varSoftwareSubComponentID, varLanguageID, varEmployeeID, varRemark, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int HR_MHrInformation_Delete
            (
            int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MHrInformation();
            return BL_HR.HR.ClsHR_MHrInformation.Delete(varEmployeeID);
        }

        [WebMethod]
        public DataSet HR_MHrInformation_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserid,
                int varEmployeeID,
                string varRemark,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MHrInformation();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MHrInformation.Search(
                (short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varEmployeeID, varRemark, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MHrInformation_Search_Detail_Information_Detail
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserid,
                int varEmployeeID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MHrInformation();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MHrInformation.Search_Detail_Information_Detail((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varEmployeeID);
            return Sql_MyDataSet;
        }


        #endregion

        #region HR_MLeaveConfiguration

        [WebMethod]
        public int HR_MLeaveConfiguration_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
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
                    bool varEncashmentOnlyOntice,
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
                    out string varLeaveConfigurationCode)
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveConfiguration();
            return BL_HR.HR.ClsHR_MLeaveConfiguration.Insert((short)varSoftwareSubComponentID, varLoginLanguageID,
            varCode, varDescription, varLeaveUnitDurationID, varEffectiveFrom, varGenderID, varConfirmationRequired,
            varMaximumTimePerCalendar, varPaid, varSupportingDocument, varHolidayInclusive, varNegativeBalanceAllowed, varLeaveAvailFromID, varAvailLeaveAfterMonth, varAvailLeaveAfterDay,
            varMinimumLeaveUnit, varMaximumLeaveUnit, varCarryOver, varCarryOverRoundTypeID, varAllowedNegativeBalance,
            varCarryOverAsLeaveConfigurationID, varMinimumCarryOver, varMaximumCarryOver, varEncashment, varEncashmentRoundTypeID,
            varEncashmentOnlyOntice, varMimimumBalanceRequired, varMaximumEncashment, varAdjustment, varMimimumAdjustableUnit,
            varMaximumAdjustableUnit, varReasonForChange, varCreatedbyID,
            varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varLeaveConfigurationCode);
        }

        [WebMethod]
        public int HR_MLeaveConfiguration_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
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
                bool varEncashmentOnlyOntice,
                decimal varMimimumBalanceRequired,
                decimal varMaximumEncashment,
                bool varAdjustment,
                decimal varMimimumAdjustableUnit,
                decimal varMaximumAdjustableUnit,
                string varReasonForChange,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveConfiguration();
            return BL_HR.HR.ClsHR_MLeaveConfiguration.Update((short)varSoftwareSubComponentID, varLeaveConfigurationID, varCode, varDescription,
            varLeaveUnitDurationID, varEffectiveFrom, varGenderID, varConfirmationRequired, varMaximumTimePerCalendar, varPaid, varSupportingDocument, varHolidayInclusive, varNegativeBalanceAllowed,
            varLeaveAvailFromID, varAvailLeaveAfterMonth, varAvailLeaveAfterDay, varMinimumLeaveUnit, varMaximumLeaveUnit,
            varCarryOver, varCarryOverRoundTypeID, varAllowedNegativeBalance, varCarryOverAsLeaveConfigurationID,
            varMinimumCarryOver, varMaximumCarryOver, varEncashment, varEncashmentRoundTypeID, varEncashmentOnlyOntice,
            varMimimumBalanceRequired, varMaximumEncashment, varAdjustment, varMimimumAdjustableUnit, varMaximumAdjustableUnit,
            varReasonForChange, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int HR_MLeaveConfiguration_Delete
            (
                int varLeaveConfigurationID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveConfiguration();
            return BL_HR.HR.ClsHR_MLeaveConfiguration.Delete(varLeaveConfigurationID);
        }

        [WebMethod]
        public DataSet HR_MLeaveConfiguration_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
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
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MLeaveConfiguration();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MLeaveConfiguration.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLeaveConfigurationID, varCode, varDescription, varLeaveUnitDurationID, varEffectiveFrom, varGenderID, varLeaveAvailFromID, varCarryOverAsLeaveConfigurationID, varCarryOverRoundTypeID, varEncashmentRoundTypeID, varReasonForChange, varForQuickSearch, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MLeaveConfiguration_Search_Detail_Information
            (byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varLeaveConfigurationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MLeaveConfiguration();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MLeaveConfiguration.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varLeaveConfigurationID);

            return Sql_MyDataSet;
        }
        #endregion

        #region HR_MLumpsumDefine

        [WebMethod]
        public int HR_MLumpsumDefine_Insert
            (
               BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               bool varIsGradeWise,
               int varGradeID,
               decimal varAmount,
               short varCreatedByID,
               short varModifyByID,
               bool varAutomaticNumberingSystem,
               out int varLumpsumDefineID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLumpsumDefine();
            return BL_HR.HR.ClsHR_MLumpsumDefine.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varIsGradeWise, varGradeID, varAmount, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varLumpsumDefineID);
        }

        [WebMethod]
        public int HR_MLumpsumDefine_Update
            (
               int varLumpsumDefineID,
               string varCode,
               string varDescription,
               bool varIsGradeWise,
               int varGradeID,
               decimal varAmount,
               short varModifyByID,
               bool varAutomaticNumberingSystem)
        {
            BL_HR.HR.Initialize_ClsHR_MLumpsumDefine();
            return BL_HR.HR.ClsHR_MLumpsumDefine.Update(varLumpsumDefineID, varCode, varDescription, varIsGradeWise, varGradeID, varAmount, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int HR_MLumpsumDefine_Delete
            (int varLumpsumDefineID)
        {
            BL_HR.HR.Initialize_ClsHR_MLumpsumDefine();
            return BL_HR.HR.ClsHR_MLumpsumDefine.Delete(varLumpsumDefineID);
        }

        [WebMethod]
        public DataSet HR_MLumpsumDefine_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varIsGradeWise,
                int varGradeID,
                decimal varAmount,
                bool varShowAll,
                bool varForQuickSearch,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MLumpsumDefine();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MLumpsumDefine.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varIsGradeWise, varGradeID, varAmount, varShowAll, varForQuickSearch, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MLeaveTypeSetup

        [WebMethod]
        public int HR_MLeaveTypeSetup_Insert
            (string varCode,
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
        bool varVersion)
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveTypeSetup();
            return BL_HR.HR.ClsHR_MLeaveTypeSetup.Insert(Session, varCode, varDescription, varDeactivate, varParentLeaveTypeSetupID,
                                varStatusID, varVersionNo, varEffectiveFrom, varEffectiveTo, varLeaveDurationID,
                                varEntitlementUnits, varMinimumServiceMonths, varMaximumTimesPerCalendar, varGenderID,
                                varPaid, varConfirmationRequired, varParentEligibilityAndRecoveryRuleID, varMinimumLeaveUnits,
                                varMaximumLeaveUnits, varNegativeBalanceAllowed, varSupportingDocuments, varHolidayInclusive, varCompOffID,
                                varCompOffAllowedInDays, varAvailingPeriodLimitID, varCarryOver, varRatioNum, varRatioDen, varRoundTypeID,
                                varCarryOverNegativeBalanceAllowed, varCarryOverParentLeaveTypeSetupID, varMinCarryOverUnits,
                                varMaxCarryOverUnits, varEncashment, varEncashmentRatioNum, varEncashmentRatioDen, varEncashmentRoundTypeID,
                                varEncashmentOnlyOnNotice, varMinimumBalanceRequired, varMaximumEncashment, varAdjustment, varMaximumAdjustableUnits,
                                varMinimumAdjustableUnits, varRemark, varAutomaticNumberingSystem,
                                out varLeaveTypeSetupCode, out varLeaveTypeSetupID, out varOutPutParentLeaveTypeSetupID,
                                SQL_MyDataSet_LanguageSetting_Information, varActivate, varVersion);
        }

        [WebMethod]
        public int HR_MLeaveTypeSetup_Update
            (int varLeaveTypeSetupID,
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
        bool varActive)
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveTypeSetup();
            return BL_HR.HR.ClsHR_MLeaveTypeSetup.Update(Session, varLeaveTypeSetupID, varParentLeaveTypeSetupID, varCode, varDescription,
                                varDeactivate, varEffectiveFrom, varLeaveDurationID, varEntitlementUnits, varMinimumServiceMonths,
                                varMaximumTimesPerCalendar, varGenderID, varPaid, varConfirmationRequired, varParentEligibilityAndRecoveryRuleID,
                                varMinimumLeaveUnits, varMaximumLeaveUnits, varNegativeBalanceAllowed, varSupportingDocuments,
                                varHolidayInclusive, varCompOffID, varCompOffAllowedInDays, varAvailingPeriodLimitID, varCarryOver,
                                varRatioNum, varRatioDen, varRoundTypeID, varCarryOverNegativeBalanceAllowed, varCarryOverParentLeaveTypeSetupID,
                                varMinCarryOverUnits, varMaxCarryOverUnits, varEncashment, varEncashmentRatioNum, varEncashmentRatioDen,
                                varEncashmentRoundTypeID, varEncashmentOnlyOnNotice, varMinimumBalanceRequired, varMaximumEncashment, varAdjustment, varMaximumAdjustableUnits,
                                varMinimumAdjustableUnits, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varActive);
        }

        [WebMethod]
        public int HR_MLeaveTypeSetup_Delete
            (
                int varLeaveTypeSetupID, int varParentLeaveTypeSetupID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveTypeSetup();
            return BL_HR.HR.ClsHR_MLeaveTypeSetup.Delete(varLeaveTypeSetupID, varParentLeaveTypeSetupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MLeaveTypeSetup_Search
            (byte varStatusID,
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
                out DataSet returnDataSet)
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveTypeSetup();
            return BL_HR.HR.ClsHR_MLeaveTypeSetup.Search(Session, varStatusID, varLeaveTypeSetupID, varParentLeaveTypeSetupID, varCode, varDescription,
                                varVersionNo, varIsLastVersion, varEffectiveFrom, varEffectiveTo, varGenderID,
                                varParentEligibilityAndRecoveryRuleID, varCarryOverParentLeaveTypeSetupID, varRemark,
                                varVersionWise, varDeactivate,
                varShowAll, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MLeaveTypeSetup_QuickSearch
        (
            int varParentLeaveTypeSetupID,
            int varLeaveTypeSetupID,
            string varCodeDescription,
            DateTime varTransactionDate,
            bool varDeactivate,
            bool varShowAll,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveTypeSetup();
            return BL_HR.HR.ClsHR_MLeaveTypeSetup.QuickSearch(Session, varParentLeaveTypeSetupID, varLeaveTypeSetupID, varCodeDescription, varTransactionDate, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool HR_MLeaveTypeSetup_Parent_Deactivate
            (
                int varParentLeaveTypeSetupID,
                int varLeaveTypeSetupID
            )
        {
            bool retValue;
            BL_HR.HR.Initialize_ClsHR_MLeaveTypeSetup();
            retValue = BL_HR.HR.ClsHR_MLeaveTypeSetup.Check_HR_MLeaveTypeSetup_Parent_Deactivate(varParentLeaveTypeSetupID, varLeaveTypeSetupID);
            return retValue;
        }

        #endregion

        #region HR_MLumpsumDefineSalaryStructurewise

        [WebMethod]
        public int HR_MLumpsumDefineSalaryStructurewise_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varSalaryStructureID,
                bool varIsGradeWise,
                int varGradeID,
                decimal varAmount,
                short varCreatedByID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                out int varLumpsumDefineSalaryStructureID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLumpsumDefineSalaryStructurewise();
            return BL_HR.HR.ClsHR_MLumpsumDefineSalaryStructurewise.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varSalaryStructureID, varIsGradeWise, varGradeID, varAmount, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varLumpsumDefineSalaryStructureID);
        }

        [WebMethod]
        public int HR_MLumpsumDefineSalaryStructurewise_Update
            (
               int varLumpsumDefineSalaryStructureID,
               string varCode,
               string varDescription,
               int varSalaryStructureID,
               bool varIsGradeWise,
               int varGradeID,
               decimal varAmount,
               short varModifyByID,
               bool varAutomaticNumberingSystem)
        {
            BL_HR.HR.Initialize_ClsHR_MLumpsumDefineSalaryStructurewise();
            return BL_HR.HR.ClsHR_MLumpsumDefineSalaryStructurewise.Update(varLumpsumDefineSalaryStructureID, varCode, varDescription, varSalaryStructureID, varIsGradeWise, varGradeID, varAmount, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int HR_MLumpsumDefineSalaryStructurewise_Delete
            (int varLumpsumDefineSalaryStructurewiseID)
        {
            BL_HR.HR.Initialize_ClsHR_MLumpsumDefineSalaryStructurewise();
            return BL_HR.HR.ClsHR_MLumpsumDefineSalaryStructurewise.Delete(varLumpsumDefineSalaryStructurewiseID);
        }

        [WebMethod]
        public DataSet HR_MLumpsumDefineSalaryStructurewise_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varSalaryStructureID,
                bool varIsGradeWise,
                int varGradeID,
                decimal varAmount,
                bool varShowAll,
                bool varForQuickSearch,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MLumpsumDefineSalaryStructurewise();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MLumpsumDefineSalaryStructurewise.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varSalaryStructureID, varIsGradeWise, varGradeID, varAmount, varShowAll, varForQuickSearch, out returnDataAdapter);
            return Sql_MyDataSet;
        }



        #endregion

        #region HR_MLeaveRegister

        [WebMethod]
        public int HR_MLeaveRegister_Insert
            (
                 BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varReferenceID,
               byte varLoginLanguageID,
               int varEmployeeID,
               int varLeavetypeID,
               DateTime varFromDate,
               DateTime varToDate,
               byte varLeaveForID,
               string varReason,
               short varCreatedByID,
               short varModifyByID,
               bool varAutomaticNumberingSystem,
               out int varLeaveRegisterID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveRegister();
            return BL_HR.HR.ClsHR_MLeaveRegister.Insert((short)varSoftwareSubComponentID, varReferenceID, varLoginLanguageID, varEmployeeID, varLeavetypeID, varFromDate, varToDate, varLeaveForID, varReason, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varLeaveRegisterID);
        }

        [WebMethod]
        public int HR_MLeaveRegister_Update
            (
            int varLeaveRegisterID,
           int varEmployeeID,
           int varLeavetypeID,
           DateTime varFromDate,
           DateTime varToDate,
           byte varLeaveForID,
           string varReason,
           short varModifyByID)
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveRegister();
            return BL_HR.HR.ClsHR_MLeaveRegister.Update(varLeaveRegisterID, varEmployeeID, varLeavetypeID, varFromDate, varToDate, varLeaveForID, varReason, varModifyByID);
        }

        [WebMethod]
        public int HR_MLeaveRegister_Delete
            (int varLeaveRegisterID)
        {
            BL_HR.HR.Initialize_ClsHR_MLeaveRegister();
            return BL_HR.HR.ClsHR_MLeaveRegister.Delete(varLeaveRegisterID);
        }

        [WebMethod]
        public DataSet HR_MLeaveRegister_Search
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varEmployeeID,
            int varLeavetypeID,
            byte varLeaveForID,
            string varReason,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MLeaveRegister();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MLeaveRegister.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varEmployeeID, varLeavetypeID, varLeaveForID, varReason, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MProfessionalTaxGroup

        [WebMethod]
        public int HR_MProfessionalTaxGroup_Insert
            (
               BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varReferenceID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               short varStateID,
               string varCertificateNo,
               byte varDurationId,
               short varCreatedByID,
               short varModifyByID,
               bool varAutomaticNumberingSystem,
               out string varProfessionTaxGroupCode
            )
        {
            BL_HR.HR.Initialize_ClsHR_MProfessionalTaxGroup();
            return BL_HR.HR.ClsHR_MProfessionalTaxGroup.Insert((short)varSoftwareSubComponentID, varReferenceID, varLoginLanguageID, varCode, varDescription, varStateID, varCertificateNo, varDurationId, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varProfessionTaxGroupCode);
        }

        [WebMethod]
        public int HR_MProfessionalTaxGroup_Update
            (
                int varProfessionTaxGroupID,
               string varCode,
               string varDescription,
               short varStateID,
               string varCertificateNo,
               byte varDurationId,
               short varModifyByID,
               bool varAutomaticNumberingSystem)
        {
            BL_HR.HR.Initialize_ClsHR_MProfessionalTaxGroup();
            return BL_HR.HR.ClsHR_MProfessionalTaxGroup.Update(varProfessionTaxGroupID, varCode, varDescription, varStateID, varCertificateNo, varDurationId, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int HR_MProfessionalTaxGroup_Delete
            (int varProfessionTaxGroupID)
        {
            BL_HR.HR.Initialize_ClsHR_MProfessionalTaxGroup();
            return BL_HR.HR.ClsHR_MProfessionalTaxGroup.Delete(varProfessionTaxGroupID);
        }

        [WebMethod]
        public DataSet HR_MProfessionalTaxGroup_Search
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            short varStateID,
            byte varDurationId,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MProfessionalTaxGroup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MProfessionalTaxGroup.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varDurationId, varStateID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MSalaryHead

        [WebMethod]
        public int HR_MSalaryHead_Insert
            (
                string varCode,
                string varDescription,
                string varPrintName,
                byte varCashflowpostingID,
                bool varIsBasicSalary,
                bool varEndOfService,
                bool varIsOpen,
                bool varIsCalculation,
                bool varDependent,
                int varSalaryheadClassificationUserDefineTypeID,
                byte varBasisID,
                decimal varValue,
                string varComment,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varSalaryHeadCode,
                out int varSalaryHeadID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();
            return BL_HR.HR.ClsHR_MSalaryHead.Insert(Session, varCode, varDescription, varPrintName, varCashflowpostingID, varIsBasicSalary, varEndOfService, varIsOpen, varIsCalculation, varDependent, varSalaryheadClassificationUserDefineTypeID, varBasisID, varValue, varComment, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information, out varSalaryHeadCode, out varSalaryHeadID);
        }

        [WebMethod]
        public int HR_MSalaryHead_Update
            (
                int varSalaryHeadID,
                string varCode,
                string varDescription,
                string varPrintName,
                byte varCashflowpostingID,
                bool varIsBasicSalary,
                bool varEndOfService,
                bool varIsOpen,
                bool varIsCalculation,
                bool varDependent,
                int varSalaryheadClassificationUserDefineTypeID,
                byte varBasisId,
                decimal varValue,
                string varComment,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();
            return BL_HR.HR.ClsHR_MSalaryHead.Update(Session, varSalaryHeadID, varCode, varDescription, varPrintName, varCashflowpostingID, varIsBasicSalary, varEndOfService, varIsOpen, varIsCalculation, varDependent, varSalaryheadClassificationUserDefineTypeID, varBasisId, varValue, varComment, SQL_MyDataSet_LanguageSetting_Information, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Save_Detail_Information(
            short varSoftwareSubComponentID,
            bool varAutomaticNumberingSystem,
            int varSalaryHeadID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            out int varCalculationValueID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();
            return BL_HR.HR.ClsHR_MSalaryHead.MSalaryHead_CalculationValues_Save_Detail_Information(varSoftwareSubComponentID, varAutomaticNumberingSystem, varSalaryHeadID, varCreatedByID, SQL_MyDataSet_Detail_Information, out varCalculationValueID);
        }

        [WebMethod]
        public DataSet Search_Detail_Information(
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varLoginOrganizationUnitID,
            byte varLoginLanguageID,
            int varSalaryHeadID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();
            return BL_HR.HR.ClsHR_MSalaryHead.MSalaryHead_CalculationValues_Search_Detail_Information(varSoftwareSubComponentID,
            varLoginOrganizationUnitID, varLoginLanguageID, varSalaryHeadID);
        }

        [WebMethod]
        public int HR_MSalaryHead_Delete
            (
                int varSalaryHeadID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();
            return BL_HR.HR.ClsHR_MSalaryHead.Delete(varSalaryHeadID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MSalaryHead_Search
         (
                int varSalaryHeadID,
                string varCode,
                string varDescription,
                string varPrintName,
                byte varCashflowpostingID,
                bool varIsBasicSalary,
                bool varEndOfService,
                bool varIsOpen,
                bool varIsCalculation,
                bool varDependent,
                int varSalaryheadClassificationUserDefineTypeID,
                byte varBasisID,
                decimal varValue,
                string varComment,
                bool varForQuickSearch,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet

            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();
            return BL_HR.HR.ClsHR_MSalaryHead.Search(Session, varSalaryHeadID, varCode, varDescription, varPrintName, varCashflowpostingID, varIsBasicSalary, varEndOfService, varIsOpen, varIsCalculation, varDependent, varSalaryheadClassificationUserDefineTypeID, varBasisID, varValue, varComment, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MSalaryHead_QuickSearch
         (
            string varCodeDescription,
            byte varCashflowpostingID,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
        )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();
            return BL_HR.HR.ClsHR_MSalaryHead.HR_SalaryHead_QuickSearch(Session, varCodeDescription, varCashflowpostingID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        public DataSet HR_MSalaryHead_Search_Detail_Information
          (
              byte varOrganizationLanguageID,
              byte varLoginLanguageid,
              int varSalaryHeadMappingID,
              int varSalaryHeadID,
              int varLogingChartOfAccountID
          )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MSalaryHead.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varSalaryHeadMappingID, varSalaryHeadID, varLogingChartOfAccountID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool HR_MSalaryHead_SavingValidations
         (
         int varSalaryHeadID,
         int varLoginUserID,
         int varSituationID
         )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();

            return BL_HR.HR.ClsHR_MSalaryHead.check_HR_MSalaryHead(varSalaryHeadID, varLoginUserID, varSituationID);
        }
        #endregion

        #region HR_MSalaryStructure

        [WebMethod]
        public int HR_MSalaryStructure_Insert
            (
                string varCode,
                string varDescription,
                int varCalendarID,
                byte varRoundTypeID,
                decimal varPayUnits,
                string varRemark,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varSalaryStructureCode,
                out int varSalaryStructureID,
                //DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryStructure();
            return BL_HR.HR.ClsHR_MSalaryStructure.Insert(Session, varCode, varDescription, varCalendarID, varRoundTypeID, varPayUnits, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, out varSalaryStructureCode, out varSalaryStructureID, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MSalaryStructure_Update
            (
                int varSalaryStructureID,
                string varCode,
                string varDescription,
                int varCalendarID,
                byte varRoundTypeID,
                decimal varPayUnits,
                string varRemark,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                //DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryStructure();
            return BL_HR.HR.ClsHR_MSalaryStructure.Update(Session, varSalaryStructureID, varCode, varDescription, varCalendarID, varRoundTypeID, varPayUnits, varRemark, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MSalaryStructure_Delete
            (int varSalaryStructureID)
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryStructure();
            return BL_HR.HR.ClsHR_MSalaryStructure.Delete(varSalaryStructureID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MSalaryStructure_Search
            (
                int varSalaryStructureID,
                string varCode,
                string varDescription,
                int varCalendarID,
                byte varRoundTypeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_HR.HR.Initialize_ClsHR_MSalaryStructure();
            return BL_HR.HR.ClsHR_MSalaryStructure.Search(Session, varSalaryStructureID, varCode, varDescription, varCalendarID, varRoundTypeID, varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MSalaryStructure_QuickSearch
            (
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryStructure();
            return BL_HR.HR.ClsHR_MSalaryStructure.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        //[WebMethod]
        //public DataSet HR_MSalaryStructure_Search_Detail
        //    (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
        //         byte varOrganizationLanguageID,
        //        byte varLoginLanguageID,
        //        int varSalaryStructureDetailID,
        //        int varSalaryStructureID
        //    )
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_HR.HR.Initialize_ClsHR_MSalaryStructure();
        //    Sql_MyDataSet = BL_HR.HR.ClsHR_MSalaryStructure.Search_Detail_Information((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varSalaryStructureDetailID, varSalaryStructureID);
        //    return Sql_MyDataSet;
        //}


        #endregion

        #region HR_MSlab

        [WebMethod]
        public int HR_MSlab_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varBasedOnFormula,
                int varFormulaID,
                string varComments,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varSlabCode)
        {
            BL_HR.HR.Initialize_ClsHR_MSlab();
            return BL_HR.HR.ClsHR_MSlab.Insert((short)varSoftwareSubComponentID, varLoginLanguageID,
                    varCode,
                    varDescription,
                    varBasedOnFormula,
                    varFormulaID,
                    varComments,
                    varCreatedbyID,
                    varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varSlabCode);
        }

        [WebMethod]
        public int HR_MSlab_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varSlabID,
                string varCode,
                string varDescription,
                bool varBasedOnFormula,
                int varFormulaID,
                string varComments,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_HR.HR.Initialize_ClsHR_MSlab();
            return BL_HR.HR.ClsHR_MSlab.Update((short)varSoftwareSubComponentID, varSlabID,
                 varCode,
                 varDescription,
                 varBasedOnFormula,
                 varFormulaID,
                 varComments,
                 varModifyByID,
                 varAutomaticNumberingSystem,
                 SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int HR_MSlab_Delete
            (int varSlabID)
        {
            BL_HR.HR.Initialize_ClsHR_MSlab();
            return BL_HR.HR.ClsHR_MSlab.Delete(varSlabID);
        }

        [WebMethod]
        public DataSet HR_MSlab_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varSlabID,
                string varCode,
                string varDescription,
                int varFormulaID,
                string varComments,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MSlab();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MSlab.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
                             varLoginLanguageid,
                             varSlabID,
                             varCode,
                             varDescription,
                             varFormulaID,
                             varComments,
                             out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MSlab_Search_Detail_Information
            (byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varSlabDetailID,
                int varSlabID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MSlab();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MSlab.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varSlabDetailID, varSlabID);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MAttendanceSetting

        [WebMethod]
        public int HR_MAttendanceSetting_Insert
            (
                string varCode,
                string varDescription,
                byte varSalaryCalculationID,
                byte varAttendanceTypeID,
                byte varOvertimeForDayAttendanceID,
                byte varAllotmentTypeID,
                byte varSalaryCalendarDaysID,
                bool varAutomaticNumberingSystem,
                out string varAttendanceSettingCode)
        {
            BL_HR.HR.Initialize_ClsHR_MAttendanceSetting();
            return BL_HR.HR.ClsHR_MAttendanceSetting.Insert(Session, varCode, varDescription, varSalaryCalculationID, varAttendanceTypeID,
                                                            varOvertimeForDayAttendanceID, varAllotmentTypeID, varSalaryCalendarDaysID, varAutomaticNumberingSystem, out varAttendanceSettingCode);
        }

        [WebMethod]
        public int HR_MAttendanceSetting_Update
             (int varAttendanceSettingID,
                string varCode,
                string varDescription,
                byte varSalaryCalculationID,
                byte varAttendanceTypeID,
                byte varOvertimeForDayAttendanceID,
                byte varAllotmentTypeID,
                byte varSalaryCalendarDaysID,
                bool varAutomaticNumberingSystem)
        {
            BL_HR.HR.Initialize_ClsHR_MAttendanceSetting();
            return BL_HR.HR.ClsHR_MAttendanceSetting.Update(Session, varAttendanceSettingID, varCode, varDescription, varSalaryCalculationID, varAttendanceTypeID,
                                                            varOvertimeForDayAttendanceID, varAllotmentTypeID, varSalaryCalendarDaysID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int HR_MAttendanceSetting_Delete
            (int varAttendanceSettingID)
        {
            BL_HR.HR.Initialize_ClsHR_MAttendanceSetting();
            return BL_HR.HR.ClsHR_MAttendanceSetting.Delete(varAttendanceSettingID);
        }

        [WebMethod]
        public DataSet HR_MAttendanceSetting_Search
            (
                string varCode,
                string varDescription,
                byte varSalaryCalculationID,
                byte varAttendanceTypeID,
                byte varOvertimeForDayAttendanceID,
                byte varAllotmentTypeID,
                byte varSalaryCalendarDaysID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAttendanceSetting();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAttendanceSetting.Search(Session, varCode, varDescription, varSalaryCalculationID, varAttendanceTypeID,
                                                            varOvertimeForDayAttendanceID, varAllotmentTypeID, varSalaryCalendarDaysID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MDefineESIGroup

        [WebMethod]
        public int HR_MDefineESIGroup_Insert
            (
                string varCode,
                string varDescription,
                string varESINo,
                bool varIndividualCalendarEmployeeESI,
                bool varLimitESIGroup,
                bool varAutomaticNumberingSystem,
                out string varESIGroupCode)
        {
            BL_HR.HR.Initialize_ClsHR_MDefineESIGroup();
            return BL_HR.HR.ClsHR_MDefineESIGroup.Insert(Session, varCode, varDescription, varESINo, varIndividualCalendarEmployeeESI, varLimitESIGroup, varAutomaticNumberingSystem, out varESIGroupCode);
        }

        [WebMethod]
        public int HR_MDefineESIGroup_Update
            (int varESIGroupID,
                string varCode,
                string varDescription,
                string varESINo,
                bool varIndividualCalendarEmployeeESI,
                bool varLimitESIGroup,
                bool varAutomaticNumberingSystem)
        {
            BL_HR.HR.Initialize_ClsHR_MDefineESIGroup();
            return BL_HR.HR.ClsHR_MDefineESIGroup.Update(Session, varESIGroupID, varCode, varDescription, varESINo,
                                                         varIndividualCalendarEmployeeESI, varLimitESIGroup, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int HR_MDefineESIGroup_Delete
            (int varESIGroupID)
        {
            BL_HR.HR.Initialize_ClsHR_MDefineESIGroup();
            return BL_HR.HR.ClsHR_MDefineESIGroup.Delete(varESIGroupID);
        }

        [WebMethod]
        public DataSet HR_MDefineESIGroup_Search
            (
                string varCode,
                string varDescription,
                string varESINo,
                bool varIndividualCalendarEmployeeESI,
                bool varLimitESIGroup,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MDefineESIGroup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MDefineESIGroup.Search(Session, varCode, varDescription, varESINo, varIndividualCalendarEmployeeESI,
                                                                    varLimitESIGroup, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MDefineProvidendFundGroup

        [WebMethod]
        public int HR_MDefineProvidendFundGroup_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                string varPFNo,
                short varCreatedByID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varPFGroupCode)
        {
            BL_HR.HR.Initialize_ClsHR_MDefineProvidendFundGroup();
            return BL_HR.HR.ClsHR_MDefineProvidendFundGroup.Insert((short)varSoftwareSubComponentID, varReferenceID, varLoginLanguageID, varCode, varDescription, varPFNo,
                                                         varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varPFGroupCode);
        }

        [WebMethod]
        public int HR_MDefineProvidendFundGroup_Update
            (int varPFGroupID,
                string varCode,
                string varDescription,
                string varPFNo,
                short varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_HR.HR.Initialize_ClsHR_MDefineProvidendFundGroup();
            return BL_HR.HR.ClsHR_MDefineProvidendFundGroup.Update(varPFGroupID, varCode, varDescription, varPFNo,
                                                                    varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int HR_MDefineProvidendFundGroup_Delete
            (int varPFGroupID)
        {
            BL_HR.HR.Initialize_ClsHR_MDefineProvidendFundGroup();
            return BL_HR.HR.ClsHR_MDefineProvidendFundGroup.Delete(varPFGroupID);
        }

        [WebMethod]
        public DataSet HR_MDefineProvidendFundGroup_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varReferenceID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                short varLoginUserID,
                string varCode,
                string varDescription,
                string varPFNo,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MDefineProvidendFundGroup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MDefineProvidendFundGroup.Search((short)varSoftwareSubcomponentID, varReferenceID, varOrganizationLanguageID,
                                                                    varLoginLanguageID, varLoginUserID, varCode, varDescription, varPFNo, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion


        #region HR_MEOSCalculationTemplate

        [WebMethod]
        public int HR_MEOSCalculationTemplate_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varEOSCalculationTemplateCode)
        {
            BL_HR.HR.Initialize_ClsHR_MEOSCalculationTemplate();
            return BL_HR.HR.ClsHR_MEOSCalculationTemplate.Insert(Session, varCode, varDescription,
                varAutomaticNumberingSystem,
                SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information, out varEOSCalculationTemplateCode);
        }

        [WebMethod]
        public int HR_MEOSCalculationTemplate_Update
            (

                int varEOSCalculationTemplateID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEOSCalculationTemplate();
            return BL_HR.HR.ClsHR_MEOSCalculationTemplate.Update(Session, varEOSCalculationTemplateID, varCode, varDescription,
                varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MEOSCalculationTemplate_Delete
           (int varEOSCalculationTemplateID)
        {
            BL_HR.HR.Initialize_ClsHR_MEOSCalculationTemplate();
            return BL_HR.HR.ClsHR_MEOSCalculationTemplate.Delete(varEOSCalculationTemplateID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEOSCalculationTemplate_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEOSCalculationTemplate();
            return BL_HR.HR.ClsHR_MEOSCalculationTemplate.HR_MEOSCalculationTemplate_Search(Session,
                varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEOSCalculationTemplate_QuickSearch
            (
                    string varCodeDescription,
                    int varEOSCalculationTemplateID,
                    Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEOSCalculationTemplate();
            return BL_HR.HR.ClsHR_MEOSCalculationTemplate.QuickSearch(Session, varCodeDescription, varEOSCalculationTemplateID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet HR_MEOSCalculationTemplate_Search_Detail_Information
            (
                int varEOSCalculationTemplateDetailID,
                int varEOSCalculationTemplateID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEOSCalculationTemplate();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEOSCalculationTemplate.Search_Detail_Information(Session, varEOSCalculationTemplateDetailID, varEOSCalculationTemplateID);
            return Sql_MyDataSet;
        }

        #endregion






        #region HR_MGrade

        [WebMethod]
        public int HR_MGrade_Insert
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentGradeID,
                byte varStatusID,
                int varParentPayScaleID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varGradeCode,
                out int varGradeID,
                out int varOutPutParentGradeID,
                bool varAmend,
                bool varAuthorize)
        {
            BL_HR.HR.Initialize_ClsHR_MGrade();
            return BL_HR.HR.ClsHR_MGrade.Insert(Session, varCode, varDescription, varDeactivate, varParentGradeID, varStatusID, varParentPayScaleID, varVersionNo,
                 varEffectiveFrom, varEffectiveTo, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varGradeCode,
                 out varGradeID, out varOutPutParentGradeID, varAmend, varAuthorize);
        }

        [WebMethod]
        public int HR_MGrade_Update
            (
                int varGradeID,
                int varParentGradeID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentPayScaleID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_HR.HR.Initialize_ClsHR_MGrade();
            return BL_HR.HR.ClsHR_MGrade.Update(Session, varGradeID, varParentGradeID, varCode, varDescription, varDeactivate, varParentPayScaleID, varEffectiveFrom, varEffectiveTo, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int HR_MGrade_Delete
           (int varGradeID, int varParentGradeID)
        {
            BL_HR.HR.Initialize_ClsHR_MGrade();
            return BL_HR.HR.ClsHR_MGrade.Delete(varGradeID, varParentGradeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MGrade_Search
            (
                byte varStatusID,
                int varParentGradeID,
                string varCode,
                string varDescription,
                int varParentPayScaleID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varVersionWise,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_HR.HR.Initialize_ClsHR_MGrade();
            return BL_HR.HR.ClsHR_MGrade.Search(Session, varStatusID, varParentGradeID, varCode, varDescription, varParentPayScaleID,
                 varVersionNo, varEffectiveFrom, varEffectiveTo, varVersionWise, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MGrade_QuickSearch
            (
                int varParentGradeID,
                int varGradeID,
                string varCodeDescription,
                DateTime varTransactionDate,
                int varJobID,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MGrade();
            return BL_HR.HR.ClsHR_MGrade.QuickSearch(Session, varParentGradeID, varGradeID, varCodeDescription, varTransactionDate, varJobID, varDeactivate, varShowAll, (byte)varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public bool HR_MGrade_Check_deactivate
            (
               int varParentGradeID,
                int varGradeID
            )
        {
            bool retValue;
            BL_HR.HR.Initialize_ClsHR_MGrade();
            retValue = BL_HR.HR.ClsHR_MGrade.Check_HR_mgrade_Parent_deactivate(varParentGradeID, varGradeID);
            return retValue;
        }

        #endregion

        #region HR_MDepartment

        [WebMethod]
        public int HR_MDepartment_Insert
            (
                string varCode,
                string varDescription,
                int varParentDepartmentID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varDepartmentCode
            )
        {
            BL_HR.HR.Initialize_ClsHR_MDepartment();
            return BL_HR.HR.ClsHR_MDepartment.Insert(Session, varCode, varDescription, varParentDepartmentID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varDepartmentCode);
        }

        [WebMethod]
        public int HR_MDepartment_Update
            (
                int varDepartmentID,
                string varCode,
                string varDescription,
                int varParentDepartmentID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MDepartment();
            return BL_HR.HR.ClsHR_MDepartment.Update(Session, varDepartmentID, varCode, varDescription, varParentDepartmentID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MDepartment_Delete
            (int varPayScaleID)
        {
            BL_HR.HR.Initialize_ClsHR_MDepartment();
            return BL_HR.HR.ClsHR_MDepartment.Delete(varPayScaleID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MDepartment_Search
            (
                int varDepartmentID,
                string varCode,
                string varDescription,
                int varParentDepartmentID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MDepartment();
            return BL_HR.HR.ClsHR_MDepartment.Search(Session, varDepartmentID, varCode, varDescription, varParentDepartmentID, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool HR_MDepartment_Check_Department_IsMapped
            (
               int varDepartmentID
            )
        {
            bool retValue;
            BL_HR.HR.Initialize_ClsHR_MDepartment();
            retValue = BL_HR.HR.ClsHR_MDepartment.Check_Department_IsMapped(varDepartmentID);
            return retValue;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MDepartment_QuickSearch
            (
                int varDepartmentID,
                string varCodeDescription,
                int varParentDepartmentID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MDepartment();
            return BL_HR.HR.ClsHR_MDepartment.HR_MDepartment_QuickSearch(Session, varDepartmentID, varCodeDescription, varParentDepartmentID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region HR_MEligibilityAndRecoveryRule

        [WebMethod]
        public int HR_MEligibilityAndRecoveryRule_Insert
            (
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
            BL_HR.HR.Initialize_ClsHR_MEligibilityAndRecoveryRule();
            return BL_HR.HR.ClsHR_MEligibilityAndRecoveryRule.Insert(Session, varCode, varDescription, varDeactivate, varParentEligibilityAndRecoveryRuleID, varStatusID, varVersionNo, varRuleForID, varEffectiveFrom, varEffectiveTo, varDepartmentID, varParentJobID, varParentGradeID, varParentPositionID, varProbationUnit, varDurationID, varRemainingYearOfService, varMaximumAmount, varMinimumAmount, varReasionForChangeUserDefineTypeID, varRemark, varAutomaticNumberingSystem, out varEligibilityAndRecoveryRuleCode, out varEligibilityAndRecoveryRuleID, out varOutPutParentEligibilityAndRecoveryRuleID, SQL_MyDataSet_Employee_Detail_Information, SQL_MyDataSet_SalaryHead_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Employee_Detail, SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail, varActivate, varVersion);
        }

        [WebMethod]
        public int HR_MEligibilityAndRecoveryRule_Update
            (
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
            BL_HR.HR.Initialize_ClsHR_MEligibilityAndRecoveryRule();
            return BL_HR.HR.ClsHR_MEligibilityAndRecoveryRule.Update(Session, varEligibilityAndRecoveryRuleID, varParentEligibilityAndRecoveryRuleID, varCode, varDescription, varDeactivate, varRuleForID, varEffectiveFrom, varEffectiveTo, varDepartmentID, varParentJobID, varParentGradeID, varParentPositionID, varProbationUnit, varDurationID, varRemainingYearOfService, varMaximumAmount, varMinimumAmount, varReasionForChangeUserDefineTypeID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Employee_Detail_Information, SQL_MyDataSet_SalaryHead_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Employee_Detail, SQL_MyDataSet_LanguageSetting_Information_SalaryHead_Detail, varActivate);
        }

        [WebMethod]
        public int HR_MEligibilityAndRecoveryRule_Delete
            (
                int varEligibilityAndRecoveryRuleID,
                int varParentEligibilityAndRecoveryRuleID

            )
        {
            BL_HR.HR.Initialize_ClsHR_MEligibilityAndRecoveryRule();
            return BL_HR.HR.ClsHR_MEligibilityAndRecoveryRule.Delete(varEligibilityAndRecoveryRuleID, varParentEligibilityAndRecoveryRuleID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEligibilityAndRecoveryRule_Search
            (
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
            BL_HR.HR.Initialize_ClsHR_MEligibilityAndRecoveryRule();
            return BL_HR.HR.ClsHR_MEligibilityAndRecoveryRule.Search(Session, varStatusID, varEligibilityAndRecoveryRuleID, varParentEligibilityAndRecoveryRuleID, varCode, varDescription, varRuleForID, varVersionNo, varVersionWise, varEffectiveFrom, varEffectiveTo, varDepartmentID, varParentJobID, varParentGradeID, varParentPositionID, varRemainingYearOfService, varReasionForChangeUserDefineTypeID, varRemark, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);

        }

        [WebMethod]
        public DataSet HR_MEligibilityAndRecoveryRule_Search_Detail_Information_Employee
            (
                int varEligibilityAndRecoveryRuleID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEligibilityAndRecoveryRule();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEligibilityAndRecoveryRule.Search_Detail_Information_Employee(Session, varEligibilityAndRecoveryRuleID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MEligibilityAndRecoveryRule_Search_Detail_Information_SalaryHead
            (
                int varEligibilityAndRecoveryRuleID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEligibilityAndRecoveryRule();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEligibilityAndRecoveryRule.Search_Detail_Information_SalaryHead(Session, varEligibilityAndRecoveryRuleID);

            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEligibilityAndRecoveryRule_QuickSearch
        (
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
            BL_HR.HR.Initialize_ClsHR_MEligibilityAndRecoveryRule();
            return BL_HR.HR.ClsHR_MEligibilityAndRecoveryRule.QuickSearch(Session, varParentEligibilityAndRecoveryRuleID, varEligibilityAndRecoveryRuleID, varRuleForID, varCodeDescription, varTransactionDate, varDeactivate, varShowAll, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public bool HR_MEligibilityAndRecoveryRule_Parent_Deactivate
            (
                int varParentEligibilityAndRecoveryRuleID,
                int varEligibilityAndRecoveryRuleID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEligibilityAndRecoveryRule();
            return BL_HR.HR.ClsHR_MEligibilityAndRecoveryRule.Check_HR_MEligibilityAndRecoveryRule_Parent_Deactivate(varParentEligibilityAndRecoveryRuleID, varEligibilityAndRecoveryRuleID);
        }

        [WebMethod]
        public byte HR_MEligibilityAndRecoveryRule_SavingValidations
            (
               int varPositionID,
               int varJobID,
               int varGradeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPosition();
            BL_HR.HR.Initialize_ClsHR_MJob();
            BL_HR.HR.Initialize_ClsHR_MGrade();

            if (varPositionID != 0)
            {
                //if (BL_HR.HR.ClsHR_MPosition.HR_MPosition_deactivate(varPositionID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                //}
            }
            if (varJobID != 0)
            {
                if (BL_HR.HR.ClsHR_MJob.Check_HR_mJob_Parent_deactivate(varJobID, 0) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                }
            }
            if (varGradeID != 0)
            {
                if (BL_HR.HR.ClsHR_MGrade.Check_HR_mgrade_Parent_deactivate(varGradeID, 0) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                }
            }
            return 0;
        }

        [WebMethod]
        public byte MM_TTransferRequest_SavingValidations_Detail
            (
               int varEmployeeID,
               int varSalaryHeadID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee();
            BL_HR.HR.Initialize_ClsHR_MSalaryHead();

            if (varEmployeeID != 0)
            {
                //if (BL_HR.HR.ClsHR_MEmployee.Check_HR_mJob_Parent_deactivate(varJobID, 0) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                //}
            }
            if (varSalaryHeadID != 0)
            {
                //if (BL_HR.HR.ClsHR_MSalaryHead.Check_HR_mgrade_Parent_deactivate(varGradeID, 0) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                //}
            }
            return 0;
        }




        #endregion

        #region HR_MPosition

        [WebMethod]
        public int HR_MPosition_Insert
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentPositionID,
                int varPositionID,
                byte varStatusID,
                byte varAmendmentNo,
                int varDepartmentID,
                int varJobID,
                string varParticulars,
                short varBondUnit,
                byte varBondDurationID,
                short varNoticePeriodUnit,
                byte varNoticePeriodDurationID,
                decimal varSecurityDeposit,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAmendment,
                bool varAuthorize,
                out string varPositionCode,
                out int varOutPositionID
            )
        {

            BL_HR.HR.Initialize_ClsHR_MPosition();
            return BL_HR.HR.ClsHR_MPosition.Insert(Session, varCode, varDescription, varDeactivate, varParentPositionID, varPositionID, varStatusID, varAmendmentNo, varDepartmentID, varJobID, varParticulars, varBondUnit, varBondDurationID, varNoticePeriodUnit, varNoticePeriodDurationID, varSecurityDeposit, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAmendment, varAuthorize, out varPositionCode, out varOutPositionID);
        }

        [WebMethod]
        public int HR_MPosition_Update
            (
                int varPositionID,
                int varParentPositionID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varDepartmentID,
                int varJobID,
                string varParticulars,
                short varBondUnit,
                byte varBondDurationID,
                short varNoticePeriodUnit,
                byte varNoticePeriodDurationID,
                decimal varSecurityDeposit,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                byte varAmendmentNo,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPosition();
            return BL_HR.HR.ClsHR_MPosition.Update(Session, varPositionID, varParentPositionID, varCode, varDescription, varDeactivate, varDepartmentID, varJobID, varParticulars, varBondUnit, varBondDurationID, varNoticePeriodUnit, varNoticePeriodDurationID, varSecurityDeposit, varModifyByID, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MPosition_Delete
            (
             int varParentPositionID,
             int varPositionID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPosition();
            return BL_HR.HR.ClsHR_MPosition.Delete(varParentPositionID, varPositionID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MPosition_Search
            (
                byte varStatusID,
                byte varAmendmentNo,
                string varCode,
                string varDescription,
                int varDepartmentID,
                int varParentJobID,
                string varParticulars,
                bool varAmendmentNoWise,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MPosition();
            return BL_HR.HR.ClsHR_MPosition.Search(Session, varStatusID, varAmendmentNo, varCode, varDescription, varDepartmentID, varParentJobID, varParticulars, varAmendmentNoWise, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);

        }


        [WebMethod]
        public DataSet HR_MPosition_Search_Detail
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varPositionDetailID,
                int varPositionID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MPosition();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MPosition.Search_Detail(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varPositionDetailID, varPositionID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MPosition_QuickSearch
            (
                int varParentPositionID,
                int varPositionID,
                string varCodeDescription,
                DateTime varTransactionDate,
                int varDepartmentID,
                int varParentJobID,
                int varJobID,
                int varJobResponsibilityID,
                bool varDeactivate,
                bool varShoAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_HR.HR.Initialize_ClsHR_MPosition();
            return BL_HR.HR.ClsHR_MPosition.QuickSearch(Session, varParentPositionID, varPositionID, varCodeDescription, varTransactionDate, varDepartmentID, varParentJobID, varJobID, varJobResponsibilityID, varDeactivate, varShoAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region HR_MAssignEmployeeToPurchasingGroup

        [WebMethod]
        public DataSet HR_MAssignEmployeeToPurchasingGroup_search
            (
               int varEmployeeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAssignEmployeeToPurchasingGroup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAssignEmployeeToPurchasingGroup.Search_Detail_Information(Session, varEmployeeID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int HR_MAssignEmployeeToPurchasingGroup_Delete
        (int varEmployeeID
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MAssignEmployeeToPurchasingGroup();
            returnVal = BL_HR.HR.ClsHR_MAssignEmployeeToPurchasingGroup.Delete(varEmployeeID);
            return returnVal;
        }

        [WebMethod]
        public int HR_MAssignEmployeeToPurchasingGroup_save
         (
            int varEmployeeID,
            DataSet SQL_MyDataSet_Detail_Information
         )
        {
            int returnVal; ;
            BL_HR.HR.Initialize_ClsHR_MAssignEmployeeToPurchasingGroup();
            returnVal = BL_HR.HR.ClsHR_MAssignEmployeeToPurchasingGroup.Save_Detail_Information(Session, varEmployeeID, SQL_MyDataSet_Detail_Information);
            return returnVal;

        }
        #endregion

        #region HR_MEmployee_FAMI_SPDate

        [WebMethod]
        public int HR_MEmployee_FAMI_SPDate_save
         (
            short varSoftwareSubComponentID,
            int varEmployeeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate

         )
        {
            int returnVal; ;
            BL_HR.HR.Initialize_ClsHR_MEmployee_FAMI_SPDate();
            returnVal = BL_HR.HR.ClsHR_MEmployee_FAMI_SPDate.Insert(Session, varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail, SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate);
            return returnVal;

        }

        [WebMethod]
        public DataSet HR_MEmployee_FAMI_SPDate_search
         (
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varFamilyDetailID,
            int varSpecialDateID,
            int varEmployeeID
         )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployee_FAMI_SPDate();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployee_FAMI_SPDate.Search(Session, varOrganizationLanguageID, varLoginLanguageid, varFamilyDetailID, varSpecialDateID, varEmployeeID);
            return Sql_MyDataSet;

        }

        [WebMethod]
        public int HR_MEmployee_FAMI_SPDate_Delete
        (int varEmployeeID
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployee_FAMI_SPDate();
            returnVal = BL_HR.HR.ClsHR_MEmployee_FAMI_SPDate.Delete(varEmployeeID);
            return returnVal;
        }

        [WebMethod]
        public byte HR_MEmployee_Family_SavingValidations_Detail
            (
               bool varScreenInEditMode,
               int varRelationUserDefineTypeID,
               int varRelationUserDefineTypeID_OLD
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();

            if (varScreenInEditMode == true)
            {
                if (varRelationUserDefineTypeID != varRelationUserDefineTypeID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation), varRelationUserDefineTypeID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                    }
                }
            }
            else
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation), varRelationUserDefineTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                }
            }
            return 0;
        }
        #endregion

        #region HR_MEmployee_ID_Lang

        [WebMethod]
        public int HR_MEmployee_ID_Lang_Save
         (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varEmployeeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
         )
        {
            int returnVal; ;
            BL_HR.HR.Initialize_ClsHR_MEmployee_ID_Lang();
            returnVal = BL_HR.HR.ClsHR_MEmployee_ID_Lang.Save(Session, (short)varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
            return returnVal;
        }

        [WebMethod]
        public int HR_MEmployee_ID_Lang_Delete
            (
                int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee_ID_Lang();
            return BL_HR.HR.ClsHR_MEmployee_ID_Lang.Delete(varEmployeeID);
        }

        [WebMethod]
        public DataSet HR_MEmployee_ID_Lang_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee_ID_Lang();
            return BL_HR.HR.ClsHR_MEmployee_ID_Lang.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varEmployeeID);
        }

        [WebMethod]
        public int Check_Employee_identificationdetail_DocumentNumber
            (int varIdentificationUserDefineTypeID,
            string varDocumentNumber,
            string varDocumentNumber1,
            int varExcludeEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee_ID_Lang();
            return BL_HR.HR.ClsHR_MEmployee_ID_Lang.Check_Employee_identificationdetail_DocumentNumber(varIdentificationUserDefineTypeID, varDocumentNumber, varDocumentNumber1, varExcludeEmployeeID);
        }

        [WebMethod]
        public byte HR_MEmployee_ID_SavingValidations_Detail
            (
               bool varScreenInEditMode,
               int varIdentificationUserDefineTypeID,
               int varIdentificationUserDefineTypeID_OLD
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();

            if (varScreenInEditMode == true)
            {
                if (varIdentificationUserDefineTypeID != varIdentificationUserDefineTypeID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification), varIdentificationUserDefineTypeID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                    }
                }
            }
            else
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification), varIdentificationUserDefineTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                }
            }
            return 0;
        }
        #endregion

        #region HR_MEmployeeReplacement

        [WebMethod]
        public int HR_MEmployeeReplacement_Save
         (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varEmployeeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
         )
        {
            int returnVal; ;
            BL_HR.HR.Initialize_ClsHR_MEmployeeReplacement();
            returnVal = BL_HR.HR.ClsHR_MEmployeeReplacement.Save(Session, (short)varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public int HR_MEmployeeReplacement_Delete
            (
                int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeReplacement();
            return BL_HR.HR.ClsHR_MEmployeeReplacement.Delete(varEmployeeID);
        }

        [WebMethod]
        public DataSet HR_MEmployeeReplacement_Search_Detail_Information
            (
                int varEmployeeID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varDepartmentID,
                int varGradeID,
                int varJobID,
                int varPositionID,
                bool varGetDetail
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeReplacement();
            return BL_HR.HR.ClsHR_MEmployeeReplacement.Search_Detail_Information(Session, varEmployeeID, varOrganizationUnitID,
            varWarehouseID, varDepartmentID, varGradeID, varJobID, varPositionID, varGetDetail);
        }



        [WebMethod]
        public int Hr_TEmployeeAdvance_Save_Information
            (
            int varLoginUserID,
            string varProcessNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            byte varPaymentReceiptRouteID,
            byte varReceiptModeID,
            int varCashDetailID,
            int varBankDetailID,
            string varInstrumentNumber,
            DateTime varInstrumentDate, decimal varAmount,
            DataSet SQL_MyDataSet_Detail_Information,
            string varDataBaseName,
            string varTableName,
            out string varTransactionNumber,
            out int varProcessAttendanceID,
            out int varReferenceID
            )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.Insert(Session, varLoginUserID, varProcessNumber, varTransactionDate, varReferenceEntryNumber,
                varEntryDate, varRemark, varAutomaticNumberingSystem, varPaymentReceiptRouteID, varReceiptModeID, varCashDetailID, varBankDetailID,
                varInstrumentNumber, varInstrumentDate, varAmount, SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, out varTransactionNumber, out varProcessAttendanceID, out varReferenceID);
        }
        [WebMethod]
        public int Hr_TEmployeeAdvance_Update_Information
            (int varAdvanceID, int varreferenceID,
            int varLoginUserID,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varRemark,
            byte varPaymentReceiptRouteID,
            byte varReceiptModeID,
            int varBankDetailID,
            int varCashDetailID,

            string varInstrumentNumber,
            DateTime varInstrumentDate, decimal varAmount,
            DataSet SQL_MyDataSet_Detail_Information,
            string varDataBaseName,
            string varTableName
            )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.Update(Session, varAdvanceID, varreferenceID, varLoginUserID, varTransactionDate, varReferenceEntryNumber,
                varEntryDate, varRemark, varPaymentReceiptRouteID, varReceiptModeID, varBankDetailID, varCashDetailID,
                varInstrumentNumber, varInstrumentDate, varAmount, SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName);
        }

        [WebMethod]
        public DataSet Search_Detail_Information_EmployeeAdvance_Portal
            (
                int EmployeeID)

        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            Sql_MyDataSet = BL_HR.HR.ClsHr_TEmployeeAdvance.Search_Detail_Information_EmployeeAdvance_Portal(EmployeeID);
            return Sql_MyDataSet;
        }
        //Start...Srinivas


        [WebMethod]
        public DataSet View_EmployeeAdvance_DeductionDetails
        (
              int employeeID,
              DateTime dtIssueDate,
              out DataSet SearchResult
           )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.View_EmployeeAdvance_DeductionDetails(employeeID, dtIssueDate, out SearchResult);
        }


        [WebMethod]
        public decimal Get_EligibilityAdvanceAmount
        (int varEmployeeID,
          DateTime dtIssueDate
        )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.Get_EligibilityAdvanceAmount(varEmployeeID, dtIssueDate);
        }


        [WebMethod]
        public decimal Get_HR_TGratuity_Amount
        (int TypeID, string Month, int Year
        )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.Get_HR_TGratuity_Amount(TypeID, Month, Year);
        }

        //Start...Srinivas
        public DataSet HR_TEmployeeAdvance_Import_Information
           (
               string varFileType,
               string varFilePath,
                int varSSCID,
                int varAccountdefinationusagetypeID,
            int varPageOrganizationUnitID
            , int varLoginCompanyId , int varLoginUserId
           )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();

            return BL_HR.HR.ClsHr_TEmployeeAdvance.Import_Information(varFileType, varFilePath,
                varSSCID, varAccountdefinationusagetypeID, Session, varPageOrganizationUnitID,varLoginCompanyId, varLoginUserId);
        }
        //End...Srinivas


        //Start...Srinivas
        public DataSet HR_TEmployeeLoan_Import_Information
           (
               string varFileType,
               string varFilePath,
                int varEmployeeSSCID,
                int varBankCashAccountDefinitionSSCID,
                int varLoanAccountdefinationusagetypeID,
                int varBankAccountdefinationusagetypeID,
                int varCashAccountdefinationusagetypeID,
                int varPageOrganizationUnitID
            , int varLoginCompanyId, int  varLoginUserId

           )
        {

            BL_HR.HR.Initialize_ClsHR_MLoanSetupNew();

            return BL_HR.HR.ClsHR_MLoanSetupNew.Import_Information(varFileType, varFilePath,
                varEmployeeSSCID, varBankCashAccountDefinitionSSCID, varLoanAccountdefinationusagetypeID, varBankAccountdefinationusagetypeID, varCashAccountdefinationusagetypeID, Session,
                varPageOrganizationUnitID,varLoginCompanyId, varLoginUserId);
        }
        //End...Srinivas
        [WebMethod]
        public byte Check_AdvanceAmount
       (int varEmployeeID,
        decimal varTransferAmt
       )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.Check_AdvanceAmount(varEmployeeID, varTransferAmt);
        }
        //End...Srinivas
        #endregion

        #region HR_MEmployee_Qual_Exp_Training

        [WebMethod]
        public int HR_MEmployee_Qual_Exp_Training_save
         (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                         int varEmployeeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_DetailInformation,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_Training
         )
        {
            int returnVal; ;
            BL_HR.HR.Initialize_ClsHR_MEmployee_Qual_Exp_Training();
            returnVal = BL_HR.HR.ClsHR_MEmployee_Qual_Exp_Training.Save(Session, (short)varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_DetailInformation,
                SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification, SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp, SQL_MyDataSet_LanguageSetting_Information_Detail_Training);
            return returnVal;

        }

        [WebMethod]
        public DataSet HR_MEmployee_Qual_Exp_Training_search
         (
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varQualificationID,
            int varWorkExperienceID,
            int varTrainingDetailID,
            int varEmployeeID
         )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployee_Qual_Exp_Training();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployee_Qual_Exp_Training.Search(Session, varOrganizationLanguageID, varLoginLanguageid, varQualificationID, varWorkExperienceID, varTrainingDetailID, varEmployeeID);
            return Sql_MyDataSet;

        }

        [WebMethod]
        public int HR_MEmployee_Qual_Exp_Training_Delete
            (
                int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee_Qual_Exp_Training();
            return BL_HR.HR.ClsHR_MEmployee_Qual_Exp_Training.Delete(varEmployeeID);
        }

        [WebMethod]
        public byte HR_MEmployee_Qual_SavingValidations_Detail
            (
               bool varScreenInEditMode,
               int varQualificationUserDefineTypeID,
               int varQualificationUserDefineTypeID_OLD,
               int varInstitutionUserDefineTypeID,
               int varInstitutionUserDefineTypeID_OLD
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();

            if (varScreenInEditMode == true)
            {
                if (varQualificationUserDefineTypeID != varQualificationUserDefineTypeID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification), varQualificationUserDefineTypeID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                    }
                }
                if (varInstitutionUserDefineTypeID != varInstitutionUserDefineTypeID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution), varInstitutionUserDefineTypeID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                    }
                }
            }
            else
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification), varQualificationUserDefineTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution), varInstitutionUserDefineTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                }
            }
            return 0;
        }

        [WebMethod]
        public byte HR_MEmployee_WorkExp_SavingValidations_Detail
            (
               bool varScreenInEditMode,
               int varIndustryTypeUserDefineTypeID,
               int varIndustryTypeUserDefineTypeID_OLD
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();

            if (varScreenInEditMode == true)
            {
                if (varIndustryTypeUserDefineTypeID != varIndustryTypeUserDefineTypeID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_IndustryType), varIndustryTypeUserDefineTypeID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                    }
                }
            }
            else
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_IndustryType), varIndustryTypeUserDefineTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                }
            }
            return 0;
        }
        #endregion

        #region HR_MJobResponsibility

        [WebMethod]
        public int HR_MJobResponsibility_Insert
            (
                string varCode,
                string varDescription,
                int varJobResponsibilityTypeUserdefineTypeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varJobResponsibilityCode
            )
        {
            BL_HR.HR.Initialize_ClsHR_MJobResponsibility();
            return BL_HR.HR.ClsHR_MJobResponsibility.Insert(Session, varCode, varDescription, varJobResponsibilityTypeUserdefineTypeID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varJobResponsibilityCode);
        }

        [WebMethod]
        public int HR_MJobResponsibility_Update
            (
                int varJobResponsibilityID,
                string varCode,
                string varDescription,
                int varJobResponsibilityTypeUserdefineTypeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_HR.HR.Initialize_ClsHR_MJobResponsibility();
            return BL_HR.HR.ClsHR_MJobResponsibility.Update(Session, varJobResponsibilityID, varCode, varDescription, varJobResponsibilityTypeUserdefineTypeID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MJobResponsibility_Delete
            (int varJobResponsibilityID)
        {
            BL_HR.HR.Initialize_ClsHR_MJobResponsibility();
            return BL_HR.HR.ClsHR_MJobResponsibility.Delete(varJobResponsibilityID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MJobResponsibility_Search
            (
                int varJobResponsibilityID,
                string varCode,
                string varDescription,
                int varJobResponsibilityTypeUserdefineTypeID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MJobResponsibility();
            return BL_HR.HR.ClsHR_MJobResponsibility.Search(Session, varJobResponsibilityID, varCode, varDescription, varJobResponsibilityTypeUserdefineTypeID, out returnDataAdapter, out returnDataSet);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MJobreponsiblity_QuickSearch
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varJobResponsibilityID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_HR.HR.Initialize_ClsHR_MJobResponsibility();
            return BL_HR.HR.ClsHR_MJobResponsibility.HR_MJobreponsiblity_QuickSearch(Session, varJobResponsibilityID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }





        #endregion

        #region HR_MEmployeeSeparation

        [WebMethod]
        public int HR_MEmployeeSeparation_Insert
            (
                int varOrganizationUnitID,
                int varEmployeeID,
                int varNumberingsystemID,
                string varTransactionNo,
                byte varStatusID,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                int varProcessInitiatedByEmployeeID,
                DateTime varRequestDate,
                DateTime varLastAvailableDate,
                int varEmpSepReasonUserDefineTypeID,
                DateTime varSeprationDate,
                int varEmployerReasonUserDefineTypeID,
                int varRejectionReasonUserDefineTypeID,
                bool varEligibleForRehire,
                bool varAbsconding,
                string varComments,
                decimal varBasicSalaryPerMonth,
                decimal varTotalSalaryPerMonth,
                DateTime varLastDateOfReentryAfterVacation,
                DateTime varExitReentryVisaDate,
                DateTime varExitStartBefore,
                DateTime varExpectedExitStartDate,
                decimal varVacationAllowance,
                decimal varAirTicketAllowance,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varSalaryOfPresentMonthTillExpectedLeaveDate,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                DateTime varBankDate,
                decimal varEarningAmount,
                decimal varDeductionAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
                decimal varSeperationAmount,
                decimal varNoOfDaysEmployed,
                decimal varNoOfDaysOfExtraLeave,
                bool varIsAuthorize,
                bool varAutomaticNumberingSystem,
                int varNumberingsystemForProcessID,
            int varCalendarID,
                int varCalendarDetailID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varSaleCommission,
                decimal varPenalty,
                decimal varNetAmount,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information,
                out string varTransactionNumber,
                out int varEmployeeSeparationID,
                out int varEmployeeSeparationReferenceID,
                   out string varprocessTransactionNumber
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeSeparation();
            return BL_HR.HR.ClsHR_MEmployeeSeparation.Insert(Session, varOrganizationUnitID, varEmployeeID, varNumberingsystemID, varTransactionNo, varStatusID, varReferenceEntryNo, varReferenceEntryDate, varProcessInitiatedByEmployeeID, varRequestDate, varLastAvailableDate, varEmpSepReasonUserDefineTypeID, varSeprationDate, varEmployerReasonUserDefineTypeID, varRejectionReasonUserDefineTypeID, varEligibleForRehire, varAbsconding, varComments, varBasicSalaryPerMonth, varTotalSalaryPerMonth, varLastDateOfReentryAfterVacation, varExitReentryVisaDate, varExitStartBefore, varExpectedExitStartDate, varVacationAllowance, varAirTicketAllowance, varCurrencyID, varExchangeRate, varSalaryOfPresentMonthTillExpectedLeaveDate, varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varInstrumentNumber, varInstrumentDate, varBankDate, varEarningAmount, varDeductionAmount, varExtraEarning, varExtraDeduction, varSeperationAmount, varNoOfDaysEmployed, varNoOfDaysOfExtraLeave, varIsAuthorize, varAutomaticNumberingSystem,
                 varNumberingsystemForProcessID, varCalendarID, varCalendarDetailID, varPresentDays, varAbsentDays, varShiftOT, varShiftDeduction, varSaleCommission, varPenalty, varNetAmount, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_EarningRelated_Information,
               SQL_MyDataSet_DeductionRelated_Information,
               SQL_MyDataSet_ShiftOTRelated_Information,
               SQL_MyDataSet_ShiftDeductionRelated_Information,
               SQL_MyDataSet_CommissionRelated_Information,
               SQL_MyDataSet_PenaltyRelated_Information, out varTransactionNumber, out varEmployeeSeparationID, out varEmployeeSeparationReferenceID, out varprocessTransactionNumber);
        }

        [WebMethod]
        public int HR_MEmployeeSeparation_Update
            (
                int varEmployeeSeparationID,
                int varReferenceID,
                string varTransactionNumber,
                int varProcessInitiatedByEmployeeID,
                DateTime varRequestDate,
                DateTime varLastAvailableDate,
                int varEmpSepReasonUserDefineTypeID,
                DateTime varSeprationDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                int varEmployerReasonUserDefineTypeID,
                int varRejectionReasonUserDefineTypeID,
                bool varEligibleForRehire,
                bool varAbsconding,
                string varComments,
                decimal varBasicSalaryPerMonth,
                decimal varTotalSalaryPerMonth,
                DateTime varLastDateOfReentryAfterVacation,
                DateTime varExitReentryVisaDate,
                DateTime varExitStartBefore,
                DateTime varExpectedExitStartDate,
                decimal varVacationAllowance,
                decimal varAirTicketAllowance,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varSalaryOfPresentMonthTillExpectedLeaveDate,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                DateTime varBankDate,
                decimal varEarningAmount,
                decimal varDeductionAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
                decimal varSeperationAmount,
                decimal varNoOfDaysEmployed,
                decimal varNoOfDaysOfExtraLeave,
                bool varIsAuthorize,
                bool varAutomaticNumberingSystem,
                int varCalendarID,
                int varCalendarDetailID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varSaleCommission,
                decimal varPenalty,

                int varRefDocID,
                int varRefDocReferenceID,
                decimal varNetAmount,
                int varEmployeeID,
                int varRefDocDetailID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeSeparation();
            return BL_HR.HR.ClsHR_MEmployeeSeparation.Update(Session, varEmployeeSeparationID, varReferenceID, varTransactionNumber, varProcessInitiatedByEmployeeID, varRequestDate, varLastAvailableDate, varEmpSepReasonUserDefineTypeID, varSeprationDate, varReferenceEntryNo, varReferenceEntryDate, varEmployerReasonUserDefineTypeID, varRejectionReasonUserDefineTypeID, varEligibleForRehire, varAbsconding, varComments, varBasicSalaryPerMonth, varTotalSalaryPerMonth, varLastDateOfReentryAfterVacation, varExitReentryVisaDate, varExitStartBefore, varExpectedExitStartDate, varVacationAllowance, varAirTicketAllowance, varCurrencyID, varExchangeRate, varSalaryOfPresentMonthTillExpectedLeaveDate, varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varInstrumentNumber, varInstrumentDate, varBankDate, varEarningAmount, varDeductionAmount, varExtraEarning, varExtraDeduction, varSeperationAmount, varNoOfDaysEmployed, varNoOfDaysOfExtraLeave, varIsAuthorize, varAutomaticNumberingSystem, varCalendarID, varCalendarDetailID, varPresentDays, varAbsentDays, varShiftOT, varShiftDeduction, varSaleCommission, varPenalty, varRefDocID, varRefDocReferenceID, varNetAmount, varEmployeeID, varRefDocDetailID,
               SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail,
               SQL_MyDataSet_EarningRelated_Information,
               SQL_MyDataSet_DeductionRelated_Information,
               SQL_MyDataSet_ShiftOTRelated_Information,
               SQL_MyDataSet_ShiftDeductionRelated_Information,
               SQL_MyDataSet_CommissionRelated_Information,
               SQL_MyDataSet_PenaltyRelated_Information);
        }

        [WebMethod]
        public int HR_MEmployeeSeparation_Delete
            (int varEmployeeID)
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeSeparation();
            return BL_HR.HR.ClsHR_MEmployeeSeparation.Delete(varEmployeeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEmployeeSeparation_Search
            (
                int varOrganizationUnitID,
                int varEmployeeSeparationID,
                int varEmployeeID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNo,
                int varProcessInitiatedByEmployeeID,
                DateTime varRequestDate,
                DateTime varLastAvailableDate,
                DateTime varSeprationDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                int varEmpSepReasonUserDefineTypeID,
                int varEmployerReasonUserDefineTypeID,
                int varRejectionReasonUserDefineTypeID,
                string varComments,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                int varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MEmployeeSeparation();
            return BL_HR.HR.ClsHR_MEmployeeSeparation.Search(Session, varOrganizationUnitID, varEmployeeSeparationID, varEmployeeID, varStatusID, varNumberingsystemID, varTransactionNo,
                varProcessInitiatedByEmployeeID, varRequestDate, varLastAvailableDate, varSeprationDate, varReferenceEntryNo, varReferenceEntryDate, varEmpSepReasonUserDefineTypeID, varEmployerReasonUserDefineTypeID, varRejectionReasonUserDefineTypeID, varComments, varCurrencyID, varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varInstrumentNumber, varInstrumentDate, out returnDataAdapter, out returnDataSet);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEmployeeSeparation_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varEmployeeSeparationID,
            byte varStatusID,
            int varEmployeeID,
            DateTime varTransactionDate,
            string varTransactionnumber,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet)
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeSeparation();
            return BL_HR.HR.ClsHR_MEmployeeSeparation.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varEmployeeSeparationID, varStatusID, varEmployeeID, varTransactionDate, varTransactionnumber, Convert.ToByte(varSituationID), out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public DataSet HR_MEmployeeSeparation_Search_Detail_Information
            (
                int varEmployeeSeparationID,
                int varReferenceID,
                int varEmployeeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeSeparation();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeSeparation.Search_Detail_Information(Session, varEmployeeSeparationID, varReferenceID, varEmployeeID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Check_HR_memployee_separationdate_valid
            (
                int varEmployeeID,
               DateTime varSeparationDate
            )
        {
            bool retValue;
            BL_HR.HR.Initialize_ClsHR_MEmployeeSeparation();
            retValue = BL_HR.HR.ClsHR_MEmployeeSeparation.Check_HR_memployee_separationdate_valid(varEmployeeID, varSeparationDate);
            return retValue;
        }


        [WebMethod]
        public byte HR_memployee_separationdate_SavingValidations

         (
               int varRejectionReasonID,
               int varEmployeereasonID,
               int varEmployerreasonID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();

            if (varRejectionReasonID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSeparation_RejectionReason, varRejectionReasonID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                }
            }

            if (varEmployeereasonID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_SeprationReason, varEmployeereasonID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                }
            }
            if (varEmployerreasonID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployer_SeprationReason, varEmployerreasonID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
                }
            }
            return 0;
        }

        #endregion

        #region HR_MEmployeeWorkProfile

        [WebMethod]
        public int HR_MEmployeeWorkProfile_Insert
            (
                int varParentWorkProfileID,
                int varWorkProfileID,
                byte varStatusID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                byte varAmendmentNo,
                bool varIsLastAmendment,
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
            BL_HR.HR.Initialize_ClsHR_MEmployeeWorkProfile();
            return BL_HR.HR.ClsHR_MEmployeeWorkProfile.Insert(Session, varParentWorkProfileID, varWorkProfileID, varStatusID, varCode, varDescription, varDeactivate,
                                varAmendmentNo, varIsLastAmendment, varNoOfWorkingHoursPerDay, varWorkingDaysInAYear, varOvertimeStartAfter, varOvertimeRate, varDeductiontimeRate, varOvertimeRateOnHoliday,
                                varAbsentRateWithPermission, varAbsentRateWithoutPermission, varToleranceMinutes, varConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff, varConsiderOvertimeGraceDurationAsDeduction, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
                                SQL_MyDataSet_Detail_Information_WeeklyOff, SQL_MyDataSet_LanguageSetting_Information, varActive, varVersion, varEffectiveFrom, varEffectiveTo, out varWorkProfileCode, out varOutPutWorkProfileID);
        }

        [WebMethod]
        public int HR_MEmployeeWorkProfile_Update
            (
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
            BL_HR.HR.Initialize_ClsHR_MEmployeeWorkProfile();
            return BL_HR.HR.ClsHR_MEmployeeWorkProfile.Update(Session, varWorkProfileID, varParentWorkProfileID, varCode, varDescription, varNoOfWorkingHoursPerDay,
                                varWorkingDaysInAYear, varOvertimeStartAfter, varOvertimeRate, varDeductiontimeRate, varOvertimeRateOnHoliday, varAbsentRateWithPermission,
                                varAbsentRateWithoutPermission, varToleranceMinutes, varConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff, varConsiderOvertimeGraceDurationAsDeduction, varAutomaticNumberingSystem, varActive,
                                varDeactivate, varEffectiveFrom, varEffectiveTo, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_WeeklyOff, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MEmployeeWorkProfile_Delete
            (int varEmployeeWorkProfileID, int varParentEmployeeWorkProfileID)
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeWorkProfile();
            return BL_HR.HR.ClsHR_MEmployeeWorkProfile.Delete(varEmployeeWorkProfileID, varParentEmployeeWorkProfileID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEmployeeWorkProfile_Search
            (
               byte varStatusID,
                int varParentWorkProfileID,
                string varCode,
                string varDescription,
                byte varAmendmentNo,
                bool varIsLastAmendment,
                short varNoOfWorkingHoursPerDay,
                short varWorkingDaysInAYear,
                short varOvertimeStartAfter,
                decimal varOvertimeRate,
                decimal varDeductiontimeRate,
                decimal varOvertimeRateOnHoliday,
                decimal varAbsentRateWithPermission,
                decimal varAbsentRateWithoutPermission,
                decimal varToleranceMinutes,
                bool varAmendmentWise,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MEmployeeWorkProfile();
            return BL_HR.HR.ClsHR_MEmployeeWorkProfile.Search(Session, varStatusID, varParentWorkProfileID, varCode, varDescription,
                                varAmendmentNo, varIsLastAmendment, varNoOfWorkingHoursPerDay, varWorkingDaysInAYear, varOvertimeStartAfter, varOvertimeRate, varDeductiontimeRate, varOvertimeRateOnHoliday,
                                varAbsentRateWithPermission, varAbsentRateWithoutPermission, varToleranceMinutes, varAmendmentWise,
                                varEffectiveFrom, varEffectiveTo, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEmployeeWorkProfile_QuickSearch
            (
                int varParentWorkProfileID,
                int varWorkProfileID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
             )
        {

            BL_HR.HR.Initialize_ClsHR_MEmployeeWorkProfile();
            return BL_HR.HR.ClsHR_MEmployeeWorkProfile.QuickSearch(Session, varParentWorkProfileID, varWorkProfileID, varCodeDescription,
                                varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet HR_MEmployeeWorkProfile_Search_Detail_Information
            (
                int varWorkProfileDetailID,
                int varWorkProfileID,
                decimal varSalaryDeduction
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeWorkProfile();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeWorkProfile.Search_Detail_Information(Session, varWorkProfileDetailID, varWorkProfileID, varSalaryDeduction);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Search_Detail_Information_WeeklyOff
            (
                int varWorkProfileID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeWorkProfile();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeWorkProfile.Search_Detail_Information_WeeklyOff(Session, varWorkProfileID);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MJob

        [WebMethod]
        public int HR_MJob_Insert
            (
                int varParentJobID,
                int varJobID,
                byte varStatusID,
                string varCode,
                string varDescription,
                byte varAmendmentNo,
                string varJobTitle,
                bool varIsLastAmendment,
                bool varDeactivate,
                int varJobLevelUserDefineTypeID,
                int varJobClassificationUserDefineTypeID,
                string varProfileDescription,
                string varComments,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varActive,
                bool varVersion,
                out string varJobCode,
                out int varOutputJobID

            )
        {
            BL_HR.HR.Initialize_ClsHR_MJob();
            return BL_HR.HR.ClsHR_MJob.Insert(Session, varParentJobID, varJobID, varStatusID, varCode, varDescription, varAmendmentNo, varJobTitle, varIsLastAmendment, varDeactivate, varJobLevelUserDefineTypeID, varJobClassificationUserDefineTypeID, varProfileDescription, varComments, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varActive, varVersion, out varJobCode, out varOutputJobID);
        }

        [WebMethod]
        public int HR_MJob_Update
            (
                int varJobID,
                int varParentJobID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                string varJobTitle,
                int varJobLevelUserDefineTypeID,
                int varJobClassificationUserDefineTypeID,
                string varProfileDescription,
                string varComments,
                bool varAutomaticNumberingSystem,
                bool varActive,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MJob();
            return BL_HR.HR.ClsHR_MJob.Update(Session, varJobID, varParentJobID, varCode, varDescription, varDeactivate, varJobTitle, varJobLevelUserDefineTypeID, varJobClassificationUserDefineTypeID, varProfileDescription, varComments, varAutomaticNumberingSystem, varActive, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MJob_Delete
            (int varJobID, int varParentJobID)
        {
            BL_HR.HR.Initialize_ClsHR_MJob();
            return BL_HR.HR.ClsHR_MJob.Delete(varJobID, varParentJobID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MJob_Search
            (
               byte varStatusID,
               int varParentJobID,
               string varCode,
               string varDescription,
               string varJobTitle,
               byte varAmendmentNo,
               bool varIsLastAmendment,
               int varJobLevelUserDefineTypeID,
               int varJobClassificationUserDefineTypeID,
               string varProfileDescription,
               string varComments,
               bool varAmendmentWise,
               bool varDeactivate,
               bool varShowAll,
               out SqlDataAdapter returnDataAdapter,
               out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MJob();
            return BL_HR.HR.ClsHR_MJob.Search(Session, varStatusID, varParentJobID, varCode, varDescription, varJobTitle, varAmendmentNo, varIsLastAmendment, varJobLevelUserDefineTypeID, varJobClassificationUserDefineTypeID, varProfileDescription, varComments, varAmendmentWise, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MJob_QuickSearch
            (
                int varParentJobID,
                int varJobID,
                string varCodeDescription,
                int varJobLevelUserDefineTypeID,
                int varJobClassificationUserDefineTypeID,
                int varParentGradeID,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
             )
        {

            BL_HR.HR.Initialize_ClsHR_MJob();
            return BL_HR.HR.ClsHR_MJob.QuickSearch(Session, varParentJobID, varJobID, varCodeDescription, varJobLevelUserDefineTypeID, varJobClassificationUserDefineTypeID, varParentGradeID, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet HR_MJob_Search_Detail_Information_Grade
            (
                int varJobGradeID,
                int varJobID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MJob();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MJob.Search_Detail_Information_Grade(Session, varJobGradeID, varJobID);

            return Sql_MyDataSet;
        }



        [WebMethod]
        public bool Check_HR_mJob_Parent_deactivate
            (
                int varParentJobID,
                int varJobID
            )
        {
            bool retValue;
            BL_HR.HR.Initialize_ClsHR_MJob();
            retValue = BL_HR.HR.ClsHR_MJob.Check_HR_mJob_Parent_deactivate(varParentJobID, varJobID);
            return retValue;
        }

        #endregion

        #region HR_MDependentSalaryHead

        [WebMethod]
        public int HR_MDependentSalaryHead_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varSalaryHeadID,
                byte varStatusID,
                DateTime varEffectiveFrom,
                bool varSlabAndAccumulator,
                byte varVersionNo,
                byte varRecorddetailID,
                byte varCountryID,
                byte varPTUnitDurationID,
                byte varDeducationFrequenceDurationID,
                short varMinimumEmploymentUnit,
                byte varEmploymentDurationID,
                byte varMinimumAgeLimit,
                byte varMaximumAgeLimit,
                short varCreatedbyID,
                short varModifyByID,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_Slab,
                out int varDependantSalaryHeadID,
                bool varAmend
            )
        {
            BL_HR.HR.Initialize_ClsHR_MDependentSalaryHead();
            return BL_HR.HR.ClsHR_MDependentSalaryHead.Insert(Session, (short)varSoftwareSubComponentID, varSalaryHeadID, varStatusID, varEffectiveFrom, varSlabAndAccumulator, varVersionNo, varRecorddetailID, varCountryID, varPTUnitDurationID, varDeducationFrequenceDurationID, varMinimumEmploymentUnit, varEmploymentDurationID, varMinimumAgeLimit, varMaximumAgeLimit, varCreatedbyID, varModifyByID, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_Slab, out varDependantSalaryHeadID, varAmend);
        }

        [WebMethod]
        public int HR_MDependentSalaryHead_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varDependantSalaryHeadID,
                int varSalaryHeadID,
                byte varStatusID,
                DateTime varEffectiveFrom,
                bool varSlabAndAccumulator,
                byte varRecorddetailID,
                byte varCountryID,
                byte varPTUnitDurationID,
                byte varDeducationFrequenceDurationID,
                short varMinimumEmploymentUnit,
                byte varEmploymentDurationID,
                byte varMinimumAgeLimit,
                byte varMaximumAgeLimit,
                short varModifyByID,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_Slab)
        {
            BL_HR.HR.Initialize_ClsHR_MDependentSalaryHead();
            return BL_HR.HR.ClsHR_MDependentSalaryHead.Update(Session, (short)varSoftwareSubComponentID, varDependantSalaryHeadID, varSalaryHeadID, varStatusID, varEffectiveFrom, varSlabAndAccumulator, varRecorddetailID, varCountryID, varPTUnitDurationID, varDeducationFrequenceDurationID, varMinimumEmploymentUnit, varEmploymentDurationID, varMinimumAgeLimit, varMaximumAgeLimit, varModifyByID, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_Slab);
        }

        //[WebMethod]
        //public int HR_MDependentSalaryHead_Delete
        //    (int varTransferRequestID, int varReferenceID)
        //{
        //    BL_HR.HR.Initialize_ClsHR_MDependentSalaryHead();
        //    return BL_HR.HR.ClsHR_MDependentSalaryHead.Delete(varTransferRequestID, varReferenceID);
        //}

        [WebMethod]
        public DataSet HR_MDependentSalaryHead_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDependantSalaryHeadID,
                int varSalaryHeadID,
                byte varStatusID,
                DateTime varEffectiveFrom,
                bool varSlabAndAccumulator,
                byte varVersionNo,
                bool varVersionNoWise,
                byte varRecorddetailID,
                byte varCountryID,
                byte varPTUnitDurationID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MDependentSalaryHead();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MDependentSalaryHead.Search(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varDependantSalaryHeadID, varSalaryHeadID, varStatusID, varEffectiveFrom, varSlabAndAccumulator, varVersionNo, varVersionNoWise, varRecorddetailID, varCountryID, varPTUnitDurationID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MDependentSalaryHead_Search_Detail_Information_Accumulator
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDependantSalaryHeadAccumulatorID,
                int varDependantSalaryHeadID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MDependentSalaryHead();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MDependentSalaryHead.Search_Detail_Information_Accumulator(Session, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varDependantSalaryHeadAccumulatorID, varDependantSalaryHeadID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MDependentSalaryHead_Search_Detail_Information_Slab
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDependantSalaryHeadSlabID,
                int varDependantSalaryHeadID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MDependentSalaryHead();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MDependentSalaryHead.Search_Detail_Information_Slab(Session, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varDependantSalaryHeadSlabID, varDependantSalaryHeadID);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MEmployeeAssignment

        [WebMethod]
        public int HR_MEmployeeAssignment_Insert
            (int varEmployeeID,
                short varAmendmentNo,
                byte varStatusID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varParentPositionID,
                int varDepartmentID,
                int varParentJobID,
                int varParentGradeID,
                byte varCountryID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varSupervisorEmployeeID,
                short varSupervisorAmendmentNo,
                int varCostCenterHierarchyChange_NumberingsystemID,
                int varParentCostCenterID,
                int varGeneralLedgerAccountID,
                int varReasonForChangeUserDefineTypeID,
                bool varIsSalesMan,
                bool varIsAuthorize,
                bool varAmend,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee_Assignment();
            return BL_HR.HR.ClsHR_MEmployee_Assignment.Insert(Session, varEmployeeID, varAmendmentNo, varStatusID,
                                        varEffectiveFrom, varEffectiveTo, varParentPositionID, varDepartmentID,
                                        varParentJobID, varParentGradeID, varCountryID, varCompanyID, varOrganizationUnitID,
                                        varWarehouseID, varSupervisorEmployeeID, varSupervisorAmendmentNo, varCostCenterHierarchyChange_NumberingsystemID, varParentCostCenterID, varGeneralLedgerAccountID,
                                        varReasonForChangeUserDefineTypeID, varIsSalesMan, varIsAuthorize, varAmend, SQL_MyDataSet_Detail_Information,
                                        SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MEmployeeAssignment_Update
            (
                int varEmployeeID,
                short varAmendmentNo,
                byte varStatusID,
                DateTime varEffectiveFrom,
                int varParentPositionID,
                int varDepartmentID,
                int varParentJobID,
                int varParentGradeID,
                byte varCountryID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varSupervisorEmployeeID,
                short varSupervisorAmendmentNo,
                int varCostCenterHierarchyChange_NumberingsystemID,
                int varParentCostCenterID,
                int varGeneralLedgerAccountID,
                int varReasonForChangeUserDefineTypeID,
                bool varIsSalesMan,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee_Assignment();
            return BL_HR.HR.ClsHR_MEmployee_Assignment.Update(Session, varEmployeeID, varAmendmentNo, varStatusID,
                                            varEffectiveFrom, varParentPositionID, varDepartmentID, varParentJobID,
                                            varParentGradeID, varCountryID, varCompanyID, varOrganizationUnitID,
                                            varWarehouseID, varSupervisorEmployeeID, varSupervisorAmendmentNo, varCostCenterHierarchyChange_NumberingsystemID,
                                            varParentCostCenterID, varGeneralLedgerAccountID, varReasonForChangeUserDefineTypeID, varIsSalesMan, varIsAuthorize, varUpdateReferenceData,
                                            SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MEmployeeAssignment_Delete
            (int varEmployeeID,
                 short varAmendmentNo)
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee_Assignment();
            return BL_HR.HR.ClsHR_MEmployee_Assignment.Delete(varEmployeeID, varAmendmentNo);
        }

        [WebMethod]
        public int HR_MEmployee_Assignment_SavingValidations
            (
               int varCompanyID,
               int varOUID,
               int varWarehouseID,
               int varJobID,
               int varGradeID,
               int varPositionID,
               int varGeneralLedgerAccountID,
               byte varCurrencyID,
               int varReferenceID,
               int varFinancialYearID,
               int varEmployeeID,
               int varParentEmployeeID,
                int varNewParentCostCenterID,
                int varCostCenterHierarchyChange_NumberingSystemID,
               DateTime varTransactionDate,
               DateTime varDateOfJoining
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            BL_HR.HR.Initialize_ClsHR_MGrade();
            BL_HR.HR.Initialize_ClsHR_MJob();
            BL_HR.HR.Initialize_ClsHR_MPosition();
            BL_HR.HR.Initialize_ClsHR_MEmployee_Assignment();


            if (varTransactionDate.Date < varDateOfJoining.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;

            }

            if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
            }

            if (varOUID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOUID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }

            //if (varWarehouseID != 0)
            //{
            //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }
            //}

            if (BL_HR.HR.ClsHR_MGrade.Check_HR_mgrade_Parent_deactivate(0, varGradeID) == true)
            {
                return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Grade;
            }

            if (BL_HR.HR.ClsHR_MJob.Check_HR_mJob_Parent_deactivate(0, varJobID) == true)
            {
                return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Job;
            }

            if (BL_HR.HR.ClsHR_MPosition.Check_HR_MPosition_Parent_deactivate(0, varPositionID) == true)
            {
                return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Position;
            }


            //if (BL_HR.HR.ClsHR_MEmployee_Assignment.Check_HR_MEmployeeassignment_Date_Valid(varEmployeeID, varTransactionDate) == false)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
            //}

            if (BL_HR.HR.ClsHR_MEmployee_Assignment.Check_HR_MEmployee_Available_As_Parent((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment, varEmployeeID, varParentEmployeeID) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            }

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            byte varOutPutSituationID;

            SearchResult = BL_HR.HR.ClsHR_MEmployee_Assignment.Check_HR_MEmployeeassignment(varEmployeeID, varCompanyID, varNewParentCostCenterID, varCostCenterHierarchyChange_NumberingSystemID, varTransactionDate, out varOutPutSituationID);
            switch (varOutPutSituationID)
            {
                case (byte)BL_Common.Common.Enum_SituationID.One:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Two:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Three:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Four:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Five:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Six:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Seven:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Eight:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Nine:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Ten:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Eleven:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Twelve:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Thirteen:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Forteen:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Fifteen:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo;
                    }
            }

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(varCompanyID, varGeneralLedgerAccountID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account;
            //}

            //byte return_val = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerAccountID, 0, 0, varReferenceID, varFinancialYearID, varCompanyID, 0, varOUID, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            //switch (return_val)
            //{
            //    case (byte)BL_Common.Common.Enum_SituationID.Two:
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights;
            //        }
            //    case (byte)BL_Common.Common.Enum_SituationID.Three:
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency;
            //        }
            //}

            return 0;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEmployee_Assignment_Search
            (int varEmployeeID,
             byte varAmendmentNo,
             bool varAmendmentWise,
             out SqlDataAdapter returnDataAdapter,
             out DataSet returnDataSet)
        {
            BL_HR.HR.Initialize_ClsHR_MEmployee_Assignment();
            return BL_HR.HR.ClsHR_MEmployee_Assignment.Search(Session, varEmployeeID,
                varAmendmentNo, varAmendmentWise, out returnDataAdapter, out returnDataSet);

        }

        [WebMethod]
        public DataSet Search_Detail_Information_JobResponsibility
            (int varEmployeeID,
                short varAmendmentNo,
                int varParentPositionID,
                int varPositionID
            )
        {
            DataSet Sql_MyDataSet;

            BL_HR.HR.Initialize_ClsHR_MEmployee_Assignment();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployee_Assignment.Search_Detail_Information_JobResponsibility(Session, varEmployeeID, varAmendmentNo, varParentPositionID, varPositionID);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MShift

        [WebMethod]
        public int HR_MShift_Insert
            (
                string varCode,
                string varDescription,
                DateTime varTimeIn,
                DateTime varTimeOut,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varShiftCode
            )
        {
            BL_HR.HR.Initialize_ClsHR_MShift();
            return BL_HR.HR.ClsHR_MShift.Insert(Session, varCode, varDescription, varTimeIn, varTimeOut, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varShiftCode);
        }

        [WebMethod]
        public int HR_MShift_Update
            (
                int varShiftID,
                string varCode,
                string varDescription,
                DateTime varTimeIn,
                DateTime varTimeOut,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                 DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MShift();
            return BL_HR.HR.ClsHR_MShift.Update(Session, varShiftID, varCode, varDescription, varTimeIn, varTimeOut, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MShift_Delete
            (int varShiftID)
        {
            BL_HR.HR.Initialize_ClsHR_MShift();
            return BL_HR.HR.ClsHR_MShift.Delete(varShiftID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MShift_Search
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_MShift();
            return BL_HR.HR.ClsHR_MShift.Search(Session, varCode, varDescription, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MShift_QuickSearch
            (
                    string varCodeDescription,
                    bool varDeactivate,
                    bool varShowAll,
                    Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MShift();
            return BL_HR.HR.ClsHR_MShift.QuickSearch(Session, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        #endregion


        #region HR_TDS_ReceiptNumber

        [WebMethod]
        public DataSet HR_TDS_ReceiptNumber_Search
            (
                 int varFinancialYearID,
                  int varEmployeeID
                )
        {
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            return BL_HR.HR.ClsHR_TDS_ReceiptNumber.HR_TDS_ReceiptNumber_GetDetails(varFinancialYearID, varEmployeeID);

        }


        [WebMethod]
        public int Save_Detail_Information_HR_TDS_ReceiptNumberDetails(int varFinancialYearID, int varCreatedByID, int varModifyByID,
          DataSet SQL_MyDataSet_Detail_Information
          )
        {
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            return BL_HR.HR.ClsHR_TDS_ReceiptNumber.Save_Information_HR_TDS_ReceiptNumberDetails(
                  varFinancialYearID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Save_Detail_Information_Declaration_Form(int varFinancialYearID, int varEmployeeID,
                    int varCreatedByID,
                    decimal varLifeInsurancPremium,
                    decimal varPubilcProvidentFund,
                    decimal varOtherSectionsunderChapterVIA, decimal varConveyanceallowance,
                    decimal varMedicalAllowance, decimal varLeaveTravelallowance,
                    decimal varStandardallowance, decimal varIncomefromhouseproperty,
                    decimal varIncomefrombusinessandprofession, decimal varIncomefromcapitalgain,
                    decimal varIncomefromothersource,
                    decimal varHousingLoanPrincipal,
                    decimal varTuitionFee,
                    decimal varOtherInvestment80C,
                    decimal varMedicalInsurancePremiumPaid,
                    decimal varHRAExemption
          )
        {
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            return BL_HR.HR.ClsHR_TDS_ReceiptNumber.Save_Detail_Information_Declaration_Form(
                  varFinancialYearID, varEmployeeID, varCreatedByID, varLifeInsurancPremium,
                 varPubilcProvidentFund, varOtherSectionsunderChapterVIA, varConveyanceallowance, varMedicalAllowance, varLeaveTravelallowance,
                 varStandardallowance, varIncomefromhouseproperty, varIncomefrombusinessandprofession, varIncomefromcapitalgain,
                 varIncomefromothersource, varHousingLoanPrincipal, varTuitionFee, varOtherInvestment80C, varMedicalInsurancePremiumPaid, varHRAExemption);
        }

        [WebMethod]
        public int Update_Detail_Information_Declaration_Form(
                        int varFinancialYearID, int varEmployeeID,
                        int varCreatedByID,
                        decimal varLifeInsurancPremium,
                        decimal varPubilcProvidentFund,
                        decimal varOtherSectionsunderChapterVIA, decimal varConveyanceallowance,
                        decimal varMedicalAllowance, decimal varLeaveTravelallowance,
                        decimal varStandardallowance, decimal varIncomefromhouseproperty,
                        decimal varIncomefrombusinessandprofession, decimal varIncomefromcapitalgain,
                        decimal varIncomefromothersource,
                        decimal varHousingLoanPrincipal,
                        decimal varTuitionFee,
                        decimal varOtherInvestment80C,
                        decimal varMedicalInsurancePremiumPaid,
                        decimal varHRAExemption
          )
        {
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            return BL_HR.HR.ClsHR_TDS_ReceiptNumber.Update_Detail_Information_Declaration_Form(
                  varFinancialYearID, varEmployeeID, varCreatedByID, varLifeInsurancPremium,
                 varPubilcProvidentFund, varOtherSectionsunderChapterVIA, varConveyanceallowance, varMedicalAllowance, varLeaveTravelallowance,
                 varStandardallowance, varIncomefromhouseproperty, varIncomefrombusinessandprofession, varIncomefromcapitalgain,
                 varIncomefromothersource, varHousingLoanPrincipal, varTuitionFee, varOtherInvestment80C, varMedicalInsurancePremiumPaid, varHRAExemption);
        }
        [WebMethod]
        public DataSet Search(int varEmployeeID, int varCalendarID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TDS_ReceiptNumber.Search_Detail_Information_PerformanceBonus(Session, varEmployeeID, varCalendarID);
            return Sql_MyDataSet;
        }
        #endregion

        [WebMethod]
        public DataSet HR_TIncomeTax_Slab(int varITSlabID, int varcalenderID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TDS_ReceiptNumber.HR_TIncomeTax_Slab(Session, varITSlabID, varcalenderID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet HR_TIncomeTax_Slab_Header(int varCalendarID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TDS_ReceiptNumber.HR_TIncomeTax_Slab_Header(Session, varCalendarID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int HR_TIncomeTax_Slab_Save_Information(System.Web.SessionState.HttpSessionState Session,
            int varCalendarID, string Description, string Remarks, decimal Health_Edu_Cess,
            int varCreatedByID, string varAuthSignName, string varAuthSignFatherName, string varDesignation,
           DataSet SQL_MyDataSet_Detail_Information
           )
        {
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            return BL_HR.HR.ClsHR_TDS_ReceiptNumber.IncomeTax_Insert(Session, varCalendarID, Description, Remarks, Health_Edu_Cess
                , varCreatedByID, varAuthSignName, varAuthSignFatherName, varDesignation, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int HR_TIncomeTax_Slab_Update_Information(System.Web.SessionState.HttpSessionState Session,
            int cmbCalendar,
                string Remarks,
                decimal Health_Edu_Cess,
                int ITSlabID, int LoginUserID,
               string varAuthSignName, string varAuthSignFatherName, string varDesignation,
           DataSet SQL_MyDataSet_Detail_Information
           )
        {
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            return BL_HR.HR.ClsHR_TDS_ReceiptNumber.IncomeTax_Update(Session, cmbCalendar, Remarks, Health_Edu_Cess, ITSlabID, LoginUserID, varAuthSignName, varAuthSignFatherName, varDesignation, SQL_MyDataSet_Detail_Information);
        }

        #region HR_MAssignHeadToSalaryStructure

        [WebMethod]
        public int HR_MAssignHeadToSalaryStructure_Insert
            (
                int varSalaryStructureID,
                int varSalaryHeadID,
                byte varStatusID,
                byte varVersionNo,
                string varPrintName,
                DateTime varValidFrom,
                DateTime varValidTo,
                byte varCalculatorBasisID,
                byte varCalculatorTypeID,
                int varReferenceCalculatorID,
                bool varMapToExitPayRoll,
                bool varCarryOver,
                bool varTaxable,
                bool varTaxProjection,
                decimal varNonTaxableUpTo,
                byte varNonTaxableUpToDurationID,
                byte varRoundTypeID,
                string varComments,
                out int varAssignHeadToSalryStructureID,
                bool varFromAuthorized
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure();
            return BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure.Insert(Session, varSalaryStructureID, varSalaryHeadID, varStatusID, varVersionNo, varPrintName, varValidFrom, varValidTo,
                varCalculatorBasisID, varCalculatorTypeID, varReferenceCalculatorID, varMapToExitPayRoll, varCarryOver, varTaxable, varTaxProjection, varNonTaxableUpTo, varNonTaxableUpToDurationID, varRoundTypeID,
                varComments, out varAssignHeadToSalryStructureID, varFromAuthorized);
        }

        [WebMethod]
        public int HR_MAssignHeadToSalaryStructure_Update
            (
                int varAssignHeadToSalaryStructureID,
                int varSalaryStructureID,
                int varSalaryHeadID,
                byte varStatusID,
                string varPrintName,
                DateTime varValidFrom,
                DateTime varValidTo,
                byte varCalculatorBasisID,
                byte varCalculatorTypeID,
                int varReferenceCalculatorID,
                bool varMapToExitPayRoll,
                bool varCarryOver,
                bool varTaxable,
                bool varTaxProjection,
                decimal varNonTaxableUpTo,
                byte varNonTaxableUpToDurationID,
                byte varRoundTypeID,
                string varComments,
                bool varFromAuthorized
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure();
            return BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure.Update(Session, varAssignHeadToSalaryStructureID, varSalaryStructureID, varSalaryHeadID, varStatusID, varPrintName, varValidFrom, varValidTo, varCalculatorBasisID,
                varCalculatorTypeID, varReferenceCalculatorID, varMapToExitPayRoll, varCarryOver, varTaxable, varTaxProjection, varNonTaxableUpTo, varNonTaxableUpToDurationID, varRoundTypeID, varComments, varFromAuthorized);
        }

        [WebMethod]
        public int HR_MAssignHeadToSalaryStructure_Delete
            (
                int varAssignHeadToSalaryStructureID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure();
            return BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure.Delete(varAssignHeadToSalaryStructureID);
        }

        [WebMethod]
        public DataSet HR_MAssignHeadToSalaryStructure_Search
            (
                int varAssignHeadToSalryStructureID,
                int varSalaryStructureID,
                int varSalaryHeadID,
                byte varStatusID,
                byte varVersionNo,
                bool varVersionNoWise,
                string varPrintName,
                DateTime varValidFrom,
                DateTime varValidTo,
                byte varCalculatorBasisID,
                byte varCalculatorTypeID,
                int varReferenceCalculatorID,
                byte varRoundTypeID,
                string varComments,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure.Search(Session, varAssignHeadToSalryStructureID, varSalaryStructureID,
                varSalaryHeadID, varStatusID, varVersionNo, varVersionNoWise, varPrintName, varValidFrom, varValidTo, varCalculatorBasisID, varCalculatorTypeID, varReferenceCalculatorID, varRoundTypeID, varComments, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MSalaryHeadValue

        [WebMethod]
        public int HR_MSalaryHeadValue_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                int varSalaryStructureID,
                short varCreatedbyID,
                short varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHeadValue();
            return BL_HR.HR.ClsHR_MSalaryHeadValue.Insert((short)varSoftwareSubComponentID, varReferenceID, varSalaryStructureID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public DataSet HR_MSalaryHeadValue_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varSalaryHeadValueID,
                int varReferenceID,
                int varSalaryStructureID,
                int varSalaryHeadID,
                int varEmployeeID,
                DateTime varFromProcessPeriod,
                DateTime varToProcessPeriod,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MSalaryHeadValue();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MSalaryHeadValue.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varSalaryHeadValueID, varReferenceID, varSalaryStructureID, varSalaryHeadID, varEmployeeID, varFromProcessPeriod, varToProcessPeriod, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_TEmployeeAttendance

        [WebMethod]
        public int HR_TEmployeeAttendance_Insert
          (
            byte varStatusID,
            int varNumberingsystemID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            bool varAuthorize,
            out string varEmployeeAttendanceTransactionNumber
          )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();
            return BL_HR.HR.ClsHR_TEmployeeAttendance.Insert(Session, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varEmployeeAttendanceTransactionNumber);
        }

        [WebMethod]
        public int HR_TEmployeeAttendance_Update
            (
                int varEmployeeAttendanceID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();
            return BL_HR.HR.ClsHR_TEmployeeAttendance.Update(Session, varEmployeeAttendanceID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_TEmployeeAttendance_Delete
            (
                int varEmployeeAttendanceID,
                int varReferenceID)
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();
            return BL_HR.HR.ClsHR_TEmployeeAttendance.Delete(varEmployeeAttendanceID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TemployeeAttendance_Search
            (
                int varEmployeeAttendanceID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();
            return BL_HR.HR.ClsHR_TEmployeeAttendance.HR_TemployeeAttendance_Search(Session, varEmployeeAttendanceID, varReferenceID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet HR_TEmployeeAttendance_Search_Detail_Information
        (
            int varEmployeeAttendanceDetailID,
            int varReferenceID,
            int varEmployeeAttendanceID,
            DateTime varTransactionDate,
            int varLoginCompanyID,
            int varOrganizationUnitID,
            int varEmployeeID,
            int varWarehouseID,
            int varParentDepartmentID,
            int varParentJobID,
            int varParentGradeID,
            int varParentPositionID,
            byte varSituationID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TEmployeeAttendance.Search_Detail_Information(Session, varEmployeeAttendanceDetailID, varReferenceID, varEmployeeAttendanceID, varTransactionDate, varLoginCompanyID, varOrganizationUnitID, varEmployeeID, varWarehouseID, varParentDepartmentID, varParentJobID, varParentGradeID, varParentPositionID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool HR_TEmployeeAttendance_SavingValidations
            (
               DateTime varTransactionDate
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();

            if (BL_HR.HR.ClsHR_TEmployeeAttendance.Check_HolidayOnTransactionDate_exist(varTransactionDate) == true)
            {
                return true;
            }

            return false;
        }


        [WebMethod]
        public byte HR_TEmployeeAttendance_SavingValidations_Detail
            (
               DateTime varTransactionDate,
                int varCompanyID,
               int varEmployeeID,
               int varShiftID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MShift();
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();

            if (varShiftID != 0)
            {
                if (BL_HR.HR.ClsHR_MShift.Check_HR_MShift_Deactivate(Session, varShiftID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                }
            }
            byte varOutputSituationID = 0;
            if (varEmployeeID != 0)
            {
                varOutputSituationID = BL_HR.HR.ClsHR_TEmployeeAttendance.Check_HR_tEmployeeAttendance(varTransactionDate, varCompanyID, varEmployeeID, varShiftID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                if (varOutputSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                }
                if (varOutputSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                }
            }

            return 0;
        }

        [WebMethod]
        public byte HR_TEmployeeAttendance_Biomatrix_SavingValidations_Detail
            (
               DateTime varTransactionDate,
                int varCompanyID,
               int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MShift();
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();

            byte varOutputSituationID = 0;
            if (varEmployeeID != 0)
            {
                varOutputSituationID = BL_HR.HR.ClsHR_TEmployeeAttendance.Check_HR_tEmployeeAttendance(varTransactionDate, varCompanyID, varEmployeeID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                if (varOutputSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                }
                if (varOutputSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                }
            }

            return 0;
        }

        [WebMethod]
        public byte HR_TEmployeeAttendance_SavingValidations_Detail_Reverse
            (
               DateTime varTransactionDate,
                int varCompanyID,
               int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();

            if (varEmployeeID != 0)
            {
                if (BL_HR.HR.ClsHR_TEmployeeAttendance.Check_HR_tEmployeeAttendance(varTransactionDate, varCompanyID, varEmployeeID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                }
            }

            return 0;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TEmployeeAttendence_QuickSearch
            (
                int varCompanyID,
                int varEmployeeAttendanceID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance();
            return BL_HR.HR.ClsHR_TEmployeeAttendance.QuickSearch(Session, varCompanyID, varEmployeeAttendanceID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region HR_TEmployeeAttendance_Biometrics

        [WebMethod]
        public int HR_TEmployeeAttendance_Biometrics_Insert
          (
            byte varStatusID,
            int varNumberingsystemID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            bool varAuthorize,
            short varUploadByID,
            out string varEmployeeAttendanceTransactionNumber
          )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance_Biometrics();
            return BL_HR.HR.ClsHR_TEmployeeAttendance_Biometrics.Insert(Session, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, varUploadByID, out varEmployeeAttendanceTransactionNumber);
        }

        [WebMethod]
        public int HR_TEmployeeAttendance_Biometrics_Update
            (
                int varEmployeeAttendanceID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance_Biometrics();
            return BL_HR.HR.ClsHR_TEmployeeAttendance_Biometrics.Update(Session, varEmployeeAttendanceID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TemployeeAttendance_Biometrics_Search
            (
                int varEmployeeAttendanceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance_Biometrics();
            return BL_HR.HR.ClsHR_TEmployeeAttendance_Biometrics.HR_TemployeeAttendance_Search(Session, varEmployeeAttendanceID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet HR_TEmployeeAttendance_Biometrics_Search_Detail_Information
        (
            int varEmployeeAttendanceDetailID,
            int varReferenceID,
            int varEmployeeAttendanceID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance_Biometrics();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TEmployeeAttendance_Biometrics.Search_Detail_Information(Session, varEmployeeAttendanceDetailID, varReferenceID, varEmployeeAttendanceID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool HR_TEmployeeAttendance_Biometrics_SavingValidations
            (
               DateTime varTransactionDate
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance_Biometrics();

            if (BL_HR.HR.ClsHR_TEmployeeAttendance_Biometrics.Check_HolidayOnTransactionDate_exist(varTransactionDate) == true)
            {
                return true;
            }

            return false;
        }


        [WebMethod]
        public byte HR_TEmployeeAttendance_Biometrics_SavingValidations_Detail
            (
               DateTime varTransactionDate,
                int varCompanyID,
               int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance_Biometrics();

            byte varOutputSituationID = 0;
            if (varEmployeeID != 0)
            {
                varOutputSituationID = BL_HR.HR.ClsHR_TEmployeeAttendance_Biometrics.Check_HR_tEmployeeAttendance(varTransactionDate, varCompanyID, varEmployeeID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                if (varOutputSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                }
                if (varOutputSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                }
            }

            return 0;
        }

        [WebMethod]
        public byte HR_TEmployeeAttendance_Biometrics_SavingValidations_Detail_Reverse
            (
               DateTime varTransactionDate,
                int varCompanyID,
               int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance_Biometrics();

            if (varEmployeeID != 0)
            {
                if (BL_HR.HR.ClsHR_TEmployeeAttendance_Biometrics.Check_HR_tEmployeeAttendance(varTransactionDate, varCompanyID, varEmployeeID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                }
            }

            return 0;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TEmployeeAttendence_Biometrics_QuickSearch
            (
                int varCompanyID,
                int varEmployeeAttendanceID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_HR.HR.Initialize_ClsHR_TEmployeeAttendance_Biometrics();
            return BL_HR.HR.ClsHR_TEmployeeAttendance_Biometrics.QuickSearch(Session, varCompanyID, varEmployeeAttendanceID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }



        #endregion

        #region HR_MLoanSetup

        [WebMethod]
        public int HR_MLoanSetup_Insert
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentLoanSetupID,
                byte varStatusID,
                byte varAmendmentNo,
                int varParentEligibilityAndRecoveryRuleID,
                decimal varInterestRate,
                byte varDurationID,
                decimal varMinimumNoOfPrincipalInstalments,
                decimal varMinimumNoOfInterestInstalments,
                decimal varMaximumNoOfPrincipalInstalments,
                decimal varMaximumNoOfInterestInstalments,
                int varDisbursementSalaryHeadID,
                int varPrincipalRecoverySalaryHeadID,
                int varInterestRecoverySalaryHeadID,
                int varPanelInterestRecoverySalaryHeadID,
                string varComments,
                bool varAutomaticNumberingSystem,
                bool varActivate,
                bool varAmend,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varLoanSetupCode,
                out int varLoanSetupID,
                out int varOutPutParentLoanSetupID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLoanSetup();
            return BL_HR.HR.ClsHR_MLoanSetup.Insert(Session, varCode, varDescription, varDeactivate,
                    varParentLoanSetupID, varStatusID, varAmendmentNo, varParentEligibilityAndRecoveryRuleID,
                    varInterestRate, varDurationID, varMinimumNoOfPrincipalInstalments, varMinimumNoOfInterestInstalments,
                    varMaximumNoOfPrincipalInstalments, varMaximumNoOfInterestInstalments, varDisbursementSalaryHeadID,
                    varPrincipalRecoverySalaryHeadID, varInterestRecoverySalaryHeadID, varPanelInterestRecoverySalaryHeadID,
                    varComments, varAutomaticNumberingSystem, varActivate, varAmend,
                    SQL_MyDataSet_LanguageSetting_Information, out varLoanSetupCode, out varLoanSetupID,
                    out varOutPutParentLoanSetupID);
        }

        [WebMethod]
        public int HR_MLoanSetup_Update
            (
                int varLoanSetupID,
                int varParentLoanSetupID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentEligibilityAndRecoveryRuleID,
                decimal varInterestRate,
                byte varDurationID,
                decimal varMinimumNoOfPrincipalInstalments,
                decimal varMinimumNoOfInterestInstalments,
                decimal varMaximumNoOfPrincipalInstalments,
                decimal varMaximumNoOfInterestInstalments,
                int varDisbursementSalaryHeadID,
                int varPrincipalRecoverySalaryHeadID,
                int varInterestRecoverySalaryHeadID,
                int varPanelInterestRecoverySalaryHeadID,
                string varComments,
                bool varAutomaticNumberingSystem,
                bool varActivate,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_HR.HR.Initialize_ClsHR_MLoanSetup();
            return BL_HR.HR.ClsHR_MLoanSetup.Update(Session, varLoanSetupID, varParentLoanSetupID,
                varCode, varDescription, varDeactivate, varParentEligibilityAndRecoveryRuleID, varInterestRate,
                varDurationID, varMinimumNoOfPrincipalInstalments, varMinimumNoOfInterestInstalments,
                varMaximumNoOfPrincipalInstalments, varMaximumNoOfInterestInstalments,
                varDisbursementSalaryHeadID, varPrincipalRecoverySalaryHeadID, varInterestRecoverySalaryHeadID,
                varPanelInterestRecoverySalaryHeadID, varComments, varAutomaticNumberingSystem,
                varActivate, SQL_MyDataSet_LanguageSetting_Information);
        }

        //[WebMethod]
        //public int HR_MLoanSetup_Delete
        //    (int varTransferRequestID, int varReferenceID)
        //{
        //    BL_HR.HR.Initialize_ClsHR_MLoanSetup();
        //    return BL_HR.HR.ClsHR_MLoanSetup.Delete(varTransferRequestID, varReferenceID);
        //}

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MLoanSetup_Search
            (
                byte varStatusID,
                int varLoanSetupID,
                int varParentLoanSetupID,
                string varCode,
                string varDescription,
                byte varAmendmentNo,
                bool varAmendmentWise,
                int varParentEligibilityAndRecoveryRuleID,
                byte varDurationID,
                int varDisbursementSalaryHeadID,
                int varPrincipalRecoverySalaryHeadID,
                int varInterestRecoverySalaryHeadID,
                int varPanelInterestRecoverySalaryHeadID,
                string varComments,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_HR.HR.Initialize_ClsHR_MLoanSetup();
            return BL_HR.HR.ClsHR_MLoanSetup.Search(Session, varStatusID,
                    varLoanSetupID, varParentLoanSetupID, varCode, varDescription, varAmendmentNo, varAmendmentWise,
                    varParentEligibilityAndRecoveryRuleID, varDurationID, varDisbursementSalaryHeadID,
                    varPrincipalRecoverySalaryHeadID, varInterestRecoverySalaryHeadID,
                    varPanelInterestRecoverySalaryHeadID, varComments, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MLoanSetup_Quicksearch
            (
                int varParentLoanSetupID,
                int varLoanSetupID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLoanSetup();
            return BL_HR.HR.ClsHR_MLoanSetup.QuickSearch(Session, varParentLoanSetupID,
                varLoanSetupID, varCodeDescription, varDeactivate, varShowAll, varSituationID,
                out returnDataSet, out returnDataAdapter);
        }


        //[WebMethod]
        //public bool HR_MGrade_Check_deactivate
        //    (
        //       int varParentGradeID,
        //        int varGradeID
        //    )
        //{
        //    bool retValue;
        //    BL_HR.HR.Initialize_ClsHR_MGrade();
        //    retValue = BL_HR.HR.ClsHR_MGrade.Check_HR_mgrade_Parent_deactivate(varParentGradeID, varGradeID);
        //    return retValue;
        //}


        //[WebMethod]
        public DataSet HR_MLoanSetup_Search_Detail_Information
            (int varLoanSetupID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MLoanSetup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MLoanSetup.Search_Detail_Information(Session, varLoanSetupID);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_TDS_ReceiptNumber

        [WebMethod]
        public DataSet Search_Detail_Information_HR_TDS_ReceiptNumber(
        int varFinancialYearID,
        int varEmployeeID
        )
        {
            BL_HR.HR.Initialize_ClsHR_TDS_ReceiptNumber();
            return BL_HR.HR.ClsHR_TDS_ReceiptNumber.HR_TDS_ReceiptNumber_GetDetails(varFinancialYearID, varEmployeeID);
        }

        #endregion

        #region HR_MSupportingDocumentDetail

        [WebMethod]
        public int HR_MSupportingDocumentDetail_SaveDetail
            (
                short varSoftwaresubcomponentID,
                int varModuleID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSupportingDocumentDetail();
            return BL_HR.HR.ClsHR_MSupportingDocumentDetail.SaveDetailInformation
                (Session, varSoftwaresubcomponentID, varModuleID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet HR_MSupportingDocumentDetail_Search
            (
                short varSoftwaresubcomponentID,
                int varModuleID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MSupportingDocumentDetail();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MSupportingDocumentDetail.Search_Detail_Information
                (Session, varSoftwaresubcomponentID, varModuleID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int HR_MSupportingDocumentDetail_Delete
            (
                short varSoftwareSubComponentID,
                int varModuleID,
                int varSupportedDocumentUserDefineTypeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MSupportingDocumentDetail();
            return BL_HR.HR.ClsHR_MSupportingDocumentDetail.Delete
                (varSoftwareSubComponentID, varModuleID,
                    varSupportedDocumentUserDefineTypeID);
        }

        #endregion

        #region HR_MAdvanceSetup

        [WebMethod]
        public int HR_MAdvanceSetup_Insert
            (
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
            BL_HR.HR.Initialize_ClsHR_MAdvanceSetup();
            return BL_HR.HR.ClsHR_MAdvanceSetup.Insert(Session,
                varCode, varDescription, varDeactivate, varParentAdvanceSetupID,
                varStatusID, varAmendmentNo, varParentEligibilityAndRecoveryRuleID, varMinimumNoOfPrincipalInstalments,
                varMaximumNoOfPrincipalInstalments, varDisbursementSalaryHeadID, varPrincipalRecoverySalaryHeadID,
                varComments, varAutomaticNumberingSystem, varActivate, varAmend,
                SQL_MyDataSet_LanguageSetting_Information, out varAdvanceSetupCode, out varAdvanceSetupID,
                out varOutPutParentAdvanceSetupID);
        }

        [WebMethod]
        public int HR_MAdvanceSetup_Update
            (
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
            BL_HR.HR.Initialize_ClsHR_MAdvanceSetup();
            return BL_HR.HR.ClsHR_MAdvanceSetup.Update(Session,
                varAdvanceSetupID, varParentAdvanceSetupID,
                varCode, varDescription, varDeactivate, varParentEligibilityAndRecoveryRuleID,
                varMinimumNoOfPrincipalInstalments, varMaximumNoOfPrincipalInstalments, varDisbursementSalaryHeadID,
                varPrincipalRecoverySalaryHeadID, varComments, varAutomaticNumberingSystem,
                varActivate, SQL_MyDataSet_LanguageSetting_Information);
        }

        //[WebMethod]
        //public int HR_MAdvanceSetup_Delete
        //    (int varTransferRequestID, int varReferenceID)
        //{
        //    BL_HR.HR.Initialize_ClsHR_MAdvanceSetup();
        //    return BL_HR.HR.ClsHR_MAdvanceSetup.Delete(varTransferRequestID, varReferenceID);
        //}

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAdvanceSetup_Search
            (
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
                out DataSet returnDataSet
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAdvanceSetup();
            return BL_HR.HR.ClsHR_MAdvanceSetup.Search(Session,
                varStatusID, varAdvanceSetupID, varParentAdvanceSetupID, varCode, varDescription, varAmendmentNo,
                varAmendmentWise, varParentEligibilityAndRecoveryRuleID, varDisbursementSalaryHeadID,
                varPrincipalRecoverySalaryHeadID, varComments, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAdvanceSetup_Quicksearch
            (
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
            BL_HR.HR.Initialize_ClsHR_MAdvanceSetup();
            return BL_HR.HR.ClsHR_MAdvanceSetup.QuickSearch(Session,
                varParentAdvanceSetupID, varAdvanceSetupID, varCodeDescription, varDeactivate,
                varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        //[WebMethod]
        public DataSet HR_MAdvanceSetup_Search_Detail_Information
            (int varAdvanceSetupID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAdvanceSetup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAdvanceSetup.Search_Detail_Information(Session, varAdvanceSetupID);
            return Sql_MyDataSet;
        }

        #endregion


        #region HR_TEmployeeLoanApplication

        [WebMethod]
        public int HR_TEmployeeLoanApplication_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                 int varReferenceID,
                byte varLanguageID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varLoanSetupID,
                int varEmployeeID,
                decimal varAmount,
                byte varDurationID,
                decimal varPrincipalInstallmentAmount,
                decimal varNoOfPrincipalInstallment,
                decimal varInterestInstallmentAmount,
                decimal varNoOfInterestInstallment,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                decimal varSanctionAmount,
                bool varException,
                decimal varInterestRate,
                byte varInterestCalculationID,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                decimal varRecoveryPrincipalInstallmentAmount,
                decimal varRecoveryNoOfPrincipalInstallment,
                decimal varRecoveryInterestInstallmentAmount,
                decimal varRecoveryNoOfInterestInstallment,
                decimal varPanelInterestRate,
                DateTime varPanelInterestEffectiveFrom,
                DateTime varPanelInterestEffectiveTo,
                string varComments,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varFromAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
            out string varLoanApplicationTransactionNumber,
            out int varLoanApplicationID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeLoanApplication();
            return BL_HR.HR.ClsHR_TEmployeeLoanApplication.Insert(Session, (short)varSoftwareSubComponentID, varReferenceID, varLanguageID, varNumberingsystemID, varStatusID, varTransactionnumber, varTransactiondate,
                 varReferenceEntryNumber, varEntryDate, varLoanSetupID, varEmployeeID, varAmount, varDurationID, varPrincipalInstallmentAmount, varNoOfPrincipalInstallment,
                 varInterestInstallmentAmount, varNoOfInterestInstallment, varRejectionReasonUserDefineTypeID, varSanctionDate, varSanctionAmount, varException,
                  varInterestRate, varInterestCalculationID, varRecoveryEffectiveFrom, varRecoveryEffectiveTo, varRecoveryPrincipalInstallmentAmount,
                   varRecoveryNoOfPrincipalInstallment, varRecoveryInterestInstallmentAmount, varRecoveryNoOfInterestInstallment, varPanelInterestRate,
                    varPanelInterestEffectiveFrom, varPanelInterestEffectiveTo, varComments, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, varFromAuthorize, SQL_MyDataSet_Detail_Information,
                    out varLoanApplicationTransactionNumber, out varLoanApplicationID);
        }

        [WebMethod]
        public int HR_TEmployeeLoanApplication_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varLoanApplicationID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varLoanSetupID,
                int varEmployeeID,
                decimal varAmount,
                byte varDurationID,
                decimal varPrincipalInstallmentAmount,
                decimal varNoOfPrincipalInstallment,
                decimal varInterestInstallmentAmount,
                decimal varNoOfInterestInstallment,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                decimal varSanctionAmount,
                bool varException,
                decimal varInterestRate,
                byte varInterestCalculationID,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                decimal varRecoveryPrincipalInstallmentAmount,
                decimal varRecoveryNoOfPrincipalInstallment,
                decimal varRecoveryInterestInstallmentAmount,
                decimal varRecoveryNoOfInterestInstallment,
                decimal varPanelInterestRate,
                DateTime varPanelInterestEffectiveFrom,
                DateTime varPanelInterestEffectiveTo,
                string varComments,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varFromAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                 DataSet SQL_MyDataSet_Document_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeLoanApplication();
            return BL_HR.HR.ClsHR_TEmployeeLoanApplication.Update(Session, (short)varSoftwareSubComponentID, varLoanApplicationID, varReferenceID, varStatusID, varTransactionnumber, varTransactiondate,
                 varReferenceEntryNumber, varEntryDate, varLoanSetupID, varEmployeeID, varAmount, varDurationID, varPrincipalInstallmentAmount, varNoOfPrincipalInstallment,
                  varInterestInstallmentAmount, varNoOfInterestInstallment, varRejectionReasonUserDefineTypeID, varSanctionDate, varSanctionAmount, varException,
                   varInterestRate, varInterestCalculationID, varRecoveryEffectiveFrom, varRecoveryEffectiveTo, varRecoveryPrincipalInstallmentAmount,
                     varRecoveryNoOfPrincipalInstallment, varRecoveryInterestInstallmentAmount, varRecoveryNoOfInterestInstallment, varPanelInterestRate,
                      varPanelInterestEffectiveFrom, varPanelInterestEffectiveTo, varComments, varModifyByID, varAutomaticNumberingSystem, varFromAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Document_Detail_Information);
        }

        [WebMethod]
        public int HR_TEmployeeLoanApplication_Delete
            (int varLoanApplicationID,
            int varReferenceID)
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeLoanApplication();
            return BL_HR.HR.ClsHR_TEmployeeLoanApplication.Delete(
                varLoanApplicationID,
                varReferenceID);
        }

        [WebMethod]
        public DataSet HR_TEmployeeLoanApplication_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
              byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varLoanApplicationID,
                int varReferenceID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varLoanSetupID,
                int varEmployeeID,
                byte varDurationID,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                byte varInterestCalculationID,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                DateTime varPanelInterestEffectiveFrom,
                DateTime varPanelInterestEffectiveTo,
                string varComments,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TEmployeeLoanApplication();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TEmployeeLoanApplication.Search(Session, (short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid,
                 varLoanApplicationID, varReferenceID, varNumberingsystemID, varStatusID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber,
                  varEntryDate, varLoanSetupID, varEmployeeID, varDurationID, varRejectionReasonUserDefineTypeID, varSanctionDate, varInterestCalculationID,
                   varRecoveryEffectiveFrom, varRecoveryEffectiveTo, varPanelInterestEffectiveFrom, varPanelInterestEffectiveTo, varComments, out returnDataAdapter);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet HR_TEmployeeLoanApplication_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varLoanApplicationDetailID,
                int varReferenceID,
                int varLoanApplicationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TEmployeeLoanApplication();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TEmployeeLoanApplication.Search_Detail_Information(Session, (short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid,
                 varLoanApplicationDetailID, varReferenceID, varLoanApplicationID);
            return Sql_MyDataSet;
        }
        #endregion

        #region HR_TLeaveApplication

        [WebMethod]
        public int HR_TLeaveApplication_Detail_Insert
            (DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TLeaveApplication();
            return BL_HR.HR.ClsHR_TLeaveApplication.SaveDetailInformation(SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int HR_TLeaveApplication_Insert
            (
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
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TLeaveApplication();
            return BL_HR.HR.ClsHR_TLeaveApplication.Insert(Session, varStatusID, varWorkLocationID, varTransactionnumber, varTransactiondate, varReferenceEntrynumber, varEntrydate, varAmendmentNo, varEmployeeID, varLeaveStatusID, varLeaveTypeSetupID, varAppliedFrom, varAppliedTo, varWorkedOnHolidayCount, varRequestedUnit, varLeaveReasonUserDefineTypeID, varAuthorizedUnit, varAuthorizedFrom, varAuthorizedTo, varRemark,
                    varAutomaticNumberingSystem, varPrevLeaveApplicationID, varAuthorize, out varLeaveApplicationTransactionNumber, out varLeaveApplicationID, out varLeaveApplicationReferenceID, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_TLeaveApplication_Update
            (int varLeaveApplicationID,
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
            bool varAuthorize,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TLeaveApplication();
            return BL_HR.HR.ClsHR_TLeaveApplication.Update(Session, varLeaveApplicationID, varReferenceID, varStatusID, varTransactionnumber, varTransactiondate, varReferenceEntrynumber, varEntrydate, varEmployeeID, varLeaveStatusID, varLeaveTypeSetupID, varAppliedFrom, varAppliedTo, varWorkedOnHolidayCount, varRequestedUnit, varLeaveReasonUserDefineTypeID, varAuthorizedUnit, varAuthorizedFrom, varAuthorizedTo, varRemark, varAuthorize, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TLeaveApplication_Search
            (int varLeaveApplicationID,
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
             out DataSet returnDataSet)
        {

            BL_HR.HR.Initialize_ClsHR_TLeaveApplication();
            return BL_HR.HR.ClsHR_TLeaveApplication.Search(Session, varLeaveApplicationID, varStatusID, varWorkLocationID, varTransactionnumber, varTransactiondate, varReferenceEntrynumber, varEntrydate, varEmployeeID, varLeaveStatusID, varLeaveTypeSetupID, varLeaveReasonUserDefineTypeID, varRemark, varForLeaveProcess, varSupervisorEmployeeID, varParentPositionID, varParentJobID, varDepartmentID, varParentGradeID, varFromDate, varToDate, out returnDataAdapter, out returnDataSet);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TLeaveApplication_Quick_Search
            (
                int varLeaveApplicationID,
                byte varStatusID,
                string varTransactionnumber,
                byte varLeaveStatusID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_HR.HR.Initialize_ClsHR_TLeaveApplication();
            return BL_HR.HR.ClsHR_TLeaveApplication.Quick_Search(Session, varLeaveApplicationID, varStatusID, varTransactionnumber, varLeaveStatusID, varSituationID, out returnDataAdapter, out returnDataSet);
        }


        #endregion

        #region HR_TOtherIncomeLoss

        [WebMethod]
        public int HR_TOtherIncomeLoss_Save
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varTaxYearID,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TOtherIncomeLoss();
            return BL_HR.HR.ClsHR_TOtherIncomeLoss.Save((short)varSoftwareSubComponentID, varTaxYearID,
                    varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }



        [WebMethod]
        public DataSet HR_TOtherIncomeLoss_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varOtherIncomeLossID,
                int varTaxYearID,
                int varEmployeeID,
                 out SqlDataAdapter returnDataAdapter
                )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TOtherIncomeLoss();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TOtherIncomeLoss.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varOtherIncomeLossID,
                            varTaxYearID, varEmployeeID, out returnDataAdapter);
            return Sql_MyDataSet;
        }
        #endregion

        #region hr_TEmployeeDeductionDetail
        //Grid New Code
        [WebMethod]
        public DataSet hr_TEmployeeDeductionDetail_Search_Detail_Information
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varDeductionID,
            int varTaxYearID,
            int varEmployeeID,
            out SqlDataAdapter SQL_MyDataAdapter
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_Clshr_TEmployeeDeductionDetail();
            Sql_MyDataSet = BL_HR.HR.Clshr_TEmployeeDeductionDetail.Search_Detail_Information((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varDeductionID, varTaxYearID, varEmployeeID, out SQL_MyDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int hr_TEmployeeDeductionDetail_Save_Detail_Information
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
           int varTaxYearID,
           short varCreatedbyID,
           DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal; ;
            BL_HR.HR.Initialize_Clshr_TEmployeeDeductionDetail();
            returnVal = BL_HR.HR.Clshr_TEmployeeDeductionDetail.Save_Detail_Information((short)varSoftwareSubcomponentID, varTaxYearID,
            varCreatedbyID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }
        //Grid New Code


        #endregion

        #region HR_TSetOpeningBalance

        [WebMethod]
        public int HR_TSetOpeningBalance_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                byte varStatusID,
                short varCreatedByID,
                bool varFromAuthorized,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TSetOpeningBalance();
            return BL_HR.HR.ClsHR_TSetOpeningBalance.Insert(Session, (short)varSoftwareSubComponentID, varReferenceID,
               varStatusID, varCreatedByID, varFromAuthorized, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int HR_TSetOpeningBalance_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                short varCreatedByID,
                bool varFromAuthorized,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TSetOpeningBalance();
            return BL_HR.HR.ClsHR_TSetOpeningBalance.Update(Session, (short)varSoftwareSubComponentID, varReferenceID,
              varCreatedByID, varFromAuthorized, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet HR_TSetOpeningBalance_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varReferenceID,
                out SqlDataAdapter SQL_MyDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_TSetOpeningBalance();
            return BL_HR.HR.ClsHR_TSetOpeningBalance.Search(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varReferenceID, out SQL_MyDataAdapter);
        }

        [WebMethod]
        public DataSet HR_TSetOpeningBalance_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageid,
                byte varOrganizationLanguageID,
                short varLoginUserID,
                int varReferenceID,
                int varEmployeeID,
                int varLeaveConfigurationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TSetOpeningBalance();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TSetOpeningBalance.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varLoginLanguageid, varOrganizationLanguageID, varLoginUserID, varReferenceID, varEmployeeID, varLeaveConfigurationID);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_TEmployeeHouseRent
        //Grid New Code
        [WebMethod]
        public DataSet HR_TEmployeeHouseRent_Search_Detail_Information
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varDeductionID,
            int varTaxYearID,
            int varEmployeeID,
            out SqlDataAdapter SQL_MyDataAdapter
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TEmployeeHouseRent();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TEmployeeHouseRent.Search_Detail_Information((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varDeductionID, varTaxYearID, varEmployeeID, out SQL_MyDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int HR_TEmployeeHouseRent_Save_Detail_Information
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
           int varTaxYearID,
           short varCreatedbyID,
           DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal; ;
            BL_HR.HR.Initialize_ClsHR_TEmployeeHouseRent();
            returnVal = BL_HR.HR.ClsHR_TEmployeeHouseRent.Save_Detail_Information((short)varSoftwareSubcomponentID, varTaxYearID,
            varCreatedbyID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }
        //Grid New Code


        #endregion

        #region HR_TPreviousEmploymentIncome

        [WebMethod]
        public int HR_TPreviousEmploymentIncome_Save
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varTaxYearID,
                short varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TPreviousEmploymentIncome();
            return BL_HR.HR.ClsHR_TPreviousEmploymentIncome.Save((short)varSoftwareSubComponentID, varTaxYearID,
                    varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int HR_TPreviousEmploymentIncome_Check_for_exist
            (

               DataSet SQL_MyDataSet_Detail_Information,
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                out string varModuleCodeInvoiceNo,//blank
                out int varEmployeeID,
                out int varModuleReferenceID,//zero
                out DateTime varEffectiveFrom,
                out DateTime varEffectiveTo,
                out bool varIsCrashed
)
        {
            BL_HR.HR.Initialize_ClsHR_TPreviousEmploymentIncome();
            return BL_HR.HR.ClsHR_TPreviousEmploymentIncome.Check_for_exist(SQL_MyDataSet_Detail_Information, (short)varSoftwareSubComponentID, out varModuleCodeInvoiceNo,
                   out varEmployeeID, out varModuleReferenceID, out varEffectiveFrom, out varEffectiveTo, out varIsCrashed);
        }

        [WebMethod]
        public DataSet HR_TPreviousEmploymentIncome_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varOtherIncomeLossID,
                int varTaxYearID,
                int varEmployeeID,
                 out SqlDataAdapter returnDataAdapter
                )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TPreviousEmploymentIncome();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TPreviousEmploymentIncome.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varOtherIncomeLossID,
                            varTaxYearID, varEmployeeID, out returnDataAdapter);
            return Sql_MyDataSet;
        }
        #endregion

        #region HR_MReimbursementSetup

        [WebMethod]
        public int HR_MReimbursementSetup_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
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
                DataSet SQL_MyDataSet_Detail_Information_AssignSalaryHeads,
                out string varReimbursementSetupCode,
                out int varReimbursementSetupID,
                bool varFromAmendment
            )
        {
            BL_HR.HR.Initialize_ClsHR_MReimbursementSetup();
            return BL_HR.HR.ClsHR_MReimbursementSetup.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varStatusID, varAmendmentNo, varEffectiveFrom, varSalaryHeadID, varClaimOnID, varAllotmentTypeID, varRestrictClaimAmountToTillDateAllotedAmount, varAutoClaimWhileCreatingNewMonth, varConsiderSalaryCalculationPerDOLWhileAllotting, varEligibilityAndRecoveryRuleID, varClaimForBalanceID, varIsBalanceTaxable, varCarryOver, varCarryOverLowerLimit, varCarryOverUpperLimit, varComments, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_AssignSalaryHeads, out varReimbursementSetupCode, out varReimbursementSetupID, varFromAmendment);
        }

        [WebMethod]
        public int HR_MReimbursementSetup_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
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
                DataSet SQL_MyDataSet_Detail_Information_AssignSalaryHeads,
                bool varAutomaticNumberingSystem
                )
        {
            BL_HR.HR.Initialize_ClsHR_MReimbursementSetup();
            return BL_HR.HR.ClsHR_MReimbursementSetup.Update(Session, (short)varSoftwareSubComponentID, varReimbursementSetupID, varCode, varDescription, varStatusID, varEffectiveFrom, varSalaryHeadID, varClaimOnID, varAllotmentTypeID, varRestrictClaimAmountToTillDateAllotedAmount, varAutoClaimWhileCreatingNewMonth, varConsiderSalaryCalculationPerDOLWhileAllotting, varEligibilityAndRecoveryRuleID, varClaimForBalanceID, varIsBalanceTaxable, varCarryOver, varCarryOverLowerLimit, varCarryOverUpperLimit, varComments, varModifyByID, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_AssignSalaryHeads, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public DataSet HR_MReimbursementSetup_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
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
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MReimbursementSetup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MReimbursementSetup.Search(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varReimbursementSetupID, varCode, varDescription, varStatusID, varAmendmentNo, varAmendmentNoWise, varSalaryHeadID, varClaimOnID, varAllotmentTypeID, varEligibilityAndRecoveryRuleID, varClaimForBalanceID, varComments, varForQuickSearch, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MReimbursementSetup_Search_Detail_Information_AvailmentSetup
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varAvailmentSetupID,
                int varReimbursementSetupID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MReimbursementSetup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MReimbursementSetup.Search_Detail_Information_AvailmentSetup(Session, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varAvailmentSetupID, varReimbursementSetupID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MReimbursementSetup_Search_Detail_Information_SupportingDocument
            (byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varReimbursementSetupID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MReimbursementSetup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MReimbursementSetup.Search_Detail_Information_SupportingDocument(Session, varOrganizationLanguageID, varLoginLanguageid, varReimbursementSetupID);
            return Sql_MyDataSet;
        }


        #endregion

        #region HR_TEmployeeAdvanceApplication

        [WebMethod]
        public int HR_TEmployeeAdvanceApplication_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                  int varReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemID,
                int varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varAdvanceSetupID,
                int varEmployeeID,
                decimal varAmount,
                byte varDurationID,
                decimal varPrincipalInstallmentAmount,
                decimal varNoOfPrincipalInstallment,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                decimal varSanctionAmount,
                bool varException,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                decimal varRecoveryPrincipalInstallmentAmount,
                decimal varRecoveryNoOfPrincipalInstallment,
                string varComments,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varFromAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
            out string varAdvanceApplicationTransactionNumber,
            out int varAdvanceApplicationID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAdvanceApplication();
            return BL_HR.HR.ClsHR_TEmployeeAdvanceApplication.Insert(Session, (short)varSoftwareSubComponentID, varReferenceID, varLoginLanguageID, varNumberingsystemID, varStatusID, varTransactionnumber, varTransactiondate,
                 varReferenceEntryNumber, varEntryDate, varAdvanceSetupID, varEmployeeID, varAmount, varDurationID, varPrincipalInstallmentAmount, varNoOfPrincipalInstallment,
                 varRejectionReasonUserDefineTypeID, varSanctionDate, varSanctionAmount, varException, varRecoveryEffectiveFrom, varRecoveryEffectiveTo,
                 varRecoveryPrincipalInstallmentAmount, varRecoveryNoOfPrincipalInstallment, varComments, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, varFromAuthorize, SQL_MyDataSet_Detail_Information,
                    out varAdvanceApplicationTransactionNumber, out varAdvanceApplicationID);
        }

        [WebMethod]
        public int HR_TEmployeeAdvanceApplication_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varAdvanceApplicationID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varAdvanceSetupID,
                int varEmployeeID,
                decimal varAmount,
                byte varDurationID,
                decimal varPrincipalInstallmentAmount,
                decimal varNoOfPrincipalInstallment,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                decimal varSanctionAmount,
                bool varException,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                decimal varRecoveryPrincipalInstallmentAmount,
                decimal varRecoveryNoOfPrincipalInstallment,
                string varComments,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varFromAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Document_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAdvanceApplication();
            return BL_HR.HR.ClsHR_TEmployeeAdvanceApplication.Update(Session, (short)varSoftwareSubComponentID, varAdvanceApplicationID, varReferenceID, varStatusID, varTransactionnumber, varTransactiondate,
                 varReferenceEntryNumber, varEntryDate, varAdvanceSetupID, varEmployeeID, varAmount, varDurationID, varPrincipalInstallmentAmount, varNoOfPrincipalInstallment,
                 varRejectionReasonUserDefineTypeID, varSanctionDate, varSanctionAmount, varException, varRecoveryEffectiveFrom,
                 varRecoveryEffectiveTo, varRecoveryPrincipalInstallmentAmount, varRecoveryNoOfPrincipalInstallment, varComments, varModifyByID, varAutomaticNumberingSystem, varFromAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Document_Detail_Information);
        }

        [WebMethod]
        public int HR_TEmployeeAdvanceApplication_Delete
            (int varAdvanceApplicationID,
            int varReferenceID)
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeAdvanceApplication();
            return BL_HR.HR.ClsHR_TEmployeeAdvanceApplication.Delete(
                varAdvanceApplicationID,
                varReferenceID);
        }

        [WebMethod]
        public DataSet HR_TEmployeeAdvanceApplication_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
              byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varAdvanceApplicationID,
                int varReferenceID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varAdvanceSetupID,
                int varEmployeeID,
                byte varDurationID,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                string varComments,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TEmployeeAdvanceApplication();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TEmployeeAdvanceApplication.Search(Session, (short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid,
                 varAdvanceApplicationID, varReferenceID, varNumberingsystemID, varStatusID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber,
                  varEntryDate, varAdvanceSetupID, varEmployeeID, varDurationID, varRejectionReasonUserDefineTypeID, varSanctionDate,
                   varRecoveryEffectiveFrom, varRecoveryEffectiveTo, varComments, out returnDataAdapter);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet HR_TEmployeeAdvanceApplication_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varAdvanceApplicationDetailID,
                int varReferenceID,
                int varAdvanceApplicationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TEmployeeAdvanceApplication();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TEmployeeAdvanceApplication.Search_Detail_Information(Session, (short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid,
                 varAdvanceApplicationDetailID, varReferenceID, varAdvanceApplicationID);
            return Sql_MyDataSet;
        }
        #endregion

        #region HR_TEmployeeLoanApplication_RequiredDocuments

        [WebMethod]
        public int HR_TEmployeeLoanApplication_RequiredDocuments_Save_Detail_Information
            (int varLoanApplicationID,
            short varCreatedbyID,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments();
            return BL_HR.HR.ClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments.Save_Detail_Information(varLoanApplicationID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet HR_TEmployeeLoanAdvanceApplication_RequiredDocuments_Search_Detail_Information
            (
                 byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoanAdvanceApplicationSSCID,
                int varLoanAdvanceApplicationID,
                int varLoanAdvanceApplicationReferenceID,
                short varLoanAdvanceSetupSSCID,
                int varLoanAdvanceSetupID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments();
            Sql_MyDataSet = BL_HR.HR.ClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varLoanAdvanceApplicationSSCID,
                 varLoanAdvanceApplicationID, varLoanAdvanceApplicationReferenceID, varLoanAdvanceSetupSSCID, varLoanAdvanceSetupID);
            return Sql_MyDataSet;
        }
        #endregion

        #region HR_MEmployeeSalesCommission_HierarchyConfirgation



        [WebMethod]
        public int HR_MEmployeeSalesCommission_HierarchyConfirgation_Insert
            (
                int varEmployeeID,
                byte varStatusID,
                short varAmendmentNo,
                bool varIsLastAmendment,
                decimal varNetSaleCommissionPercentage,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varActive,
                bool varAmend

            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeSalesCommission_HierarchyConfirgation();
            return BL_HR.HR.ClsHR_MEmployeeSalesCommission_HierarchyConfirgation.Insert(Session, varEmployeeID, varStatusID, varAmendmentNo, varIsLastAmendment, varNetSaleCommissionPercentage, SQL_MyDataSet_Detail_Information, varActive, varAmend);
        }

        [WebMethod]
        public int HR_MEmployeeSalesCommission_HierarchyConfirgation_Update
            (
                int varEmployeeID,
                short varAmendmentNo,
                decimal varNetSaleCommissionPercentage,
                bool varActive,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeSalesCommission_HierarchyConfirgation();
            return BL_HR.HR.ClsHR_MEmployeeSalesCommission_HierarchyConfirgation.Update(Session, varEmployeeID, varAmendmentNo, varNetSaleCommissionPercentage, varActive, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int HR_MEmployeeSalesCommission_HierarchyConfirgation_Delete
            (int varEmployeeID, short varAmedmentNo)
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeSalesCommission_HierarchyConfirgation();
            return BL_HR.HR.ClsHR_MEmployeeSalesCommission_HierarchyConfirgation.Delete(varEmployeeID, varAmedmentNo);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MEmployeeSalesCommission_HierarchyConfirgation_Search
            (
               int varEmployeeID,
               short varAmendmentNo,
               bool varAmendmentWise,
               out SqlDataAdapter returnDataAdapter,
               out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MEmployeeSalesCommission_HierarchyConfirgation();
            return BL_HR.HR.ClsHR_MEmployeeSalesCommission_HierarchyConfirgation.Search(Session, varEmployeeID, varAmendmentNo, varAmendmentWise, out returnDataAdapter, out returnDataSet);
        }


        [WebMethod]
        public DataSet HR_MEmployeeSalesCommission_HierarchyConfirgation_Search_Detail_Information
            (
                int varHierarchyConfigurationDetailID,
                int varEmployeeID,
                short varAmendmentNo
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeSalesCommission_HierarchyConfirgation();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeSalesCommission_HierarchyConfirgation.Search_Detail_Information(Session, varHierarchyConfigurationDetailID, varEmployeeID, varAmendmentNo);

            return Sql_MyDataSet;
        }
        #endregion

        #region HR_MAssignHeadToSalaryStructure_New

        [WebMethod]
        public int HR_MAssignHeadToSalaryStructure_New_Insert
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentSalaryStructureID,
                byte varStatusID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Earning_Information,
                DataSet SQL_MyDataSet_Detail_Deduction_Information,
                bool varVersion,
                bool varActive,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                out string varSalaryStructureCode,
                out int varSalaryStructureID,
                out int varOutPutParentSalaryStructureID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure_New();
            return BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure_New.Insert(Session, varCode,
                 varDescription,
                 varDeactivate,
                 varParentSalaryStructureID,
                 varStatusID,
                 varVersionNo,
                 varEffectiveFrom,
                 varEffectiveTo,
                 varAutomaticNumberingSystem,
                 SQL_MyDataSet_Detail_Earning_Information,
                 SQL_MyDataSet_Detail_Deduction_Information,
                 varVersion,
                 varActive,
                 SQL_MyDataSet_LanguageSetting_Information_Detail,
                 out varSalaryStructureCode,
                 out varSalaryStructureID,
                 out varOutPutParentSalaryStructureID);
        }

        [WebMethod]
        public int HR_MAssignHeadToSalaryStructure_New_Update
            (
                int varSalaryStructureID,
                int varParentSalaryStructureID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                byte varStatusID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varAutomaticNumberingSystem,
                bool varActive,
                DataSet SQL_MyDataSet_Detail_Earning_Information,
                DataSet SQL_MyDataSet_Detail_Deduction_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure_New();
            return BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure_New.Update(Session, varSalaryStructureID,
                 varParentSalaryStructureID,
                 varCode,
                 varDescription,
                 varDeactivate,
                 varStatusID,
                 varVersionNo,
                 varEffectiveFrom,
                 varEffectiveTo,
                 varAutomaticNumberingSystem,
                 varActive,
                 SQL_MyDataSet_Detail_Earning_Information,
                 SQL_MyDataSet_Detail_Deduction_Information,
                 SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int HR_MAssignHeadToSalaryStructure_New_Delete
            (int varAccomodationTypeID)
        {
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure_New();
            return BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure_New.Delete(varAccomodationTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAssignHeadToSalaryStructure_New_Search
            (
                int varParentSalaryStructureID,
                string varCode,
                string varDescription,
                byte varStatusID,
                byte varVersionNo,
                bool varVersionWise,
                bool varDeactivate,
                bool varShowAll,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure_New();
            return BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure_New.HR_massignheadtosalarystructure_New_Search(Session, varParentSalaryStructureID, varCode, varDescription, varStatusID, varVersionNo, varVersionWise, varDeactivate, varShowAll, varEffectiveFrom, varEffectiveTo, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAssignHeadToSalaryStructure_New_QuickSearch
            (
                int varSalaryStructureID,
                DateTime varTransactionDate,
                bool varDeactivate,
                bool varShowAll,
                string varCodeDescription,
                Byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure_New();
            return BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure_New.QuickSearch(Session, varSalaryStructureID,
                     varTransactionDate,
                     varDeactivate,
                     varShowAll,
                     varCodeDescription,
                     varSituationID,
                    out returnDataSet,
                    out returnDataAdapter);
        }

        [WebMethod]
        public DataSet HR_MAssignHeadToSalaryStructure_Search_Earning_Detail_Information
            (
                int varAssignHeadToSalaryStructureID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure_New();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure_New.Search_Earning_Detail_Information(Session, varAssignHeadToSalaryStructureID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MAssignHeadToSalaryStructure_Search_Deduction_Detail_Information
            (
               int varAssignHeadToSalaryStructureID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAssignHeadToSalaryStructure_New();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAssignHeadToSalaryStructure_New.Search_Deduction_Detail_Information(Session, varAssignHeadToSalaryStructureID);
            return Sql_MyDataSet;
        }

        #endregion


        #region HR_MAssignSalaryStructureToEmployee

        [WebMethod]
        public int HR_MAssignSalaryStructureToEmployee_Insert
            (
                int varEmployeeID,
                int varSalaryStructureID,
                byte varStatusID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                DataSet SQL_MyDataSet_Detail_Earning_Information,
                DataSet SQL_MyDataSet_Detail_Deduction_Information,
                bool varVersion,
                bool varActive,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAssignSalaryStructureToEmployee();
            return BL_HR.HR.ClsHR_MAssignSalaryStructureToEmployee.Insert(Session, varEmployeeID,
                varSalaryStructureID,
                varStatusID,
                varVersionNo,
                varEffectiveFrom,
                varEffectiveTo,
                SQL_MyDataSet_Detail_Earning_Information,
                SQL_MyDataSet_Detail_Deduction_Information,
                varVersion,
                varActive,
                varUpdateReferenceData,
                SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int HR_MAssignSalaryStructureToEmployee_Update
            (
                int varEmployeeID,
                int varSalaryStructureID,
                byte varStatusID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varActive,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Earning_Information,
                DataSet SQL_MyDataSet_Detail_Deduction_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAssignSalaryStructureToEmployee();
            return BL_HR.HR.ClsHR_MAssignSalaryStructureToEmployee.Update(Session, varEmployeeID, varSalaryStructureID, varStatusID,
                                varVersionNo, varEffectiveFrom, varEffectiveTo, varActive, varUpdateReferenceData, SQL_MyDataSet_Detail_Earning_Information,
                                SQL_MyDataSet_Detail_Deduction_Information,
                                SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int HR_MAssignSalaryStructureToEmployee_Delete
            (int varAccomodationTypeID)
        {
            BL_HR.HR.Initialize_ClsHR_MAssignSalaryStructureToEmployee();
            return BL_HR.HR.ClsHR_MAssignSalaryStructureToEmployee.Delete(varAccomodationTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAssignSalaryStructureToEmployee_Search
            (
                int varEmployeeID,
                int varSalaryStructureID,
                byte varStatusID,
                byte varVersionNo,
                bool varVersionWise,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_MAssignSalaryStructureToEmployee();
            return BL_HR.HR.ClsHR_MAssignSalaryStructureToEmployee.HR_MAssignSalaryStructureToEmployee_Search(Session, varEmployeeID, varSalaryStructureID, varStatusID, varVersionNo, varVersionWise, varEffectiveFrom, varEffectiveTo, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAssignSalaryStructureToEmployee_QuickSearch
            (
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHR_MAssignSalaryStructureToEmployee();
            return BL_HR.HR.ClsHR_MAssignSalaryStructureToEmployee.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet HR_MAssignSalaryStructureToEmployee_Search_Earning_Detail_Information
            (
               int varEmployeeID,
               int varSalaryStructureID,
               byte varVersionNo
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAssignSalaryStructureToEmployee();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAssignSalaryStructureToEmployee.Search_Earning_Detail_Information(Session, varEmployeeID,
               varSalaryStructureID,
               varVersionNo);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MAssignSalaryStructureToEmployee_Search_Deduction_Detail_Information
            (
               int varEmployeeID,
               int varSalaryStructureID,
               byte varVersionNo
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAssignSalaryStructureToEmployee();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAssignSalaryStructureToEmployee.Search_Deduction_Detail_Information(Session, varEmployeeID,
               varSalaryStructureID,
               varVersionNo);
            return Sql_MyDataSet;
        }

        #endregion

        #region HR_MAirTicket

        [WebMethod]
        public int HR_MAirTicket_Insert
            (
                string varCode,
                string varDescription,
                decimal varAirFare,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varAirTicketCode
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAirTicket();
            return BL_HR.HR.ClsHR_MAirTicket.Insert(Session, varCode, varDescription, varAirFare, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varAirTicketCode);
        }

        [WebMethod]
        public int HR_MAirTicket_Update
            (
                int varAirTicketID,
                string varCode,
                string varDescription,
                decimal varAirFare,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAirTicket();
            return BL_HR.HR.ClsHR_MAirTicket.Update(Session, varAirTicketID, varCode, varDescription, varAirFare, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int HR_MAirTicket_Delete
            (int varAirTicketID)
        {
            BL_HR.HR.Initialize_ClsHR_MAirTicket();
            return BL_HR.HR.ClsHR_MAirTicket.Delete(varAirTicketID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAirTicket_Search
            (
                int varAirTicketID,
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAirTicket();
            return BL_HR.HR.ClsHR_MAirTicket.Search(Session, varAirTicketID, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAirTicket_QuickSearch
            (
                int varAirTicketID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MAirTicket();
            return BL_HR.HR.ClsHR_MAirTicket.HR_MAirTicket_QuickSearch(Session, varAirTicketID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        [WebMethod]
        public int HR_MTimeTable_Insert
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentTimeTableID,
                byte varStatusID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varVersion,
                bool varActive,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varTimeTableCode,
                out int varTimeTableID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MTimeTable();
            return BL_HR.HR.ClsHR_MTimeTable.Insert(Session, varCode, varDescription, varDeactivate, varParentTimeTableID, varStatusID, varVersionNo, varEffectiveFrom, varEffectiveTo, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varVersion, varActive, SQL_MyDataSet_LanguageSetting_Information, out varTimeTableCode, out varTimeTableID);
        }

        [WebMethod]
        public int HR_MTimeTable_Update
            (
                int varTimeTableID,
                int varParentTimeTableID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varActive
            )
        {
            BL_HR.HR.Initialize_ClsHR_MTimeTable();
            return BL_HR.HR.ClsHR_MTimeTable.Update(Session, varTimeTableID, varParentTimeTableID, varCode, varDescription, varDeactivate, varEffectiveFrom, varEffectiveTo, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varActive);
        }

        [WebMethod]
        public int HR_MTimeTable_Delete
            (int varTimeTableID, int varParentTimeTableID)
        {
            BL_HR.HR.Initialize_ClsHR_MTimeTable();
            return BL_HR.HR.ClsHR_MTimeTable.Delete(varTimeTableID, varParentTimeTableID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MTimeTable_Search
            (
                byte varStatusID,
                int varParentTimeTableID,
                string varCode,
                string varDescription,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varVersionWise,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MTimeTable();
            return BL_HR.HR.ClsHR_MTimeTable.HR_MTimeTable_Search(Session, varStatusID, varParentTimeTableID, varCode, varDescription, varVersionNo, varEffectiveFrom, varEffectiveTo, varVersionWise, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MTimeTable_QuickSearch
           (
                int varParentTimeTableID,
                int varTimeTableID,
                string varCodeDescription,
                DateTime varTransactionDate,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
           )
        {

            BL_HR.HR.Initialize_ClsHR_MTimeTable();
            return BL_HR.HR.ClsHR_MTimeTable.QuickSearch(Session, varParentTimeTableID, varTimeTableID, varCodeDescription, varTransactionDate, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet HR_MTimeTable_Search_Detail_Information
            (
                int varTimeTableID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MTimeTable();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MTimeTable.Search_Detail_Information(Session, varTimeTableID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Search_Detail_Information_EmployeeDetail
            (
                int EmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
                int varAuthorize,
                decimal varMaxAmount,
                decimal varMinAmount
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            Sql_MyDataSet = BL_HR.HR.ClsHr_TEmployeeAdvance.Search_Detail_Information_EmployeeDetail(EmployeeID, varFromDate, varToDate, varAuthorize, varMaxAmount, varMinAmount);
            return Sql_MyDataSet;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_TEmployeeAdvance_Header
            (
                string varProcessNumber,
                string varReferenceEntryNumber,
                DateTime varTransactionDate,
                DateTime varEntryDate,
                int varBankID,
                int varCashID,
                byte varPaymentReceiptRouteID,
                byte varReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
             )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.Search_TEmployeeAdvance_Header(Session, varProcessNumber, varReferenceEntryNumber, varTransactionDate, varEntryDate, varBankID, varCashID, varPaymentReceiptRouteID, varReceiptModeID, varInstrumentNumber, varInstrumentDate, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TEmployeebenefits_Search
        (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int varJournalVoucherID,
                int varReferenceID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.HR_TEmployeebenefits_Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJournalVoucherID, varReferenceID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, out returnDataSet, out returnDataAdapter);
        }



        [WebMethod]
        public int HR_TEmployeebenefits_Update
            (System.Web.SessionState.HttpSessionState Session,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varJournalVoucherID,
            int varReferenceID,
            string varJournalVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            short varVoucherTypeSoftwareSubComponentID,
             string Month,
               int Year,
               decimal Amount)
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.HR_TEmployeebenefits_Update(Session, (short)varSoftwareSubComponentID, varJournalVoucherID, varReferenceID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varModifyByID, varAutomaticNumberingSystem, varVoucherTypeSoftwareSubComponentID, Month,
               Year,
               Amount);
        }


        [WebMethod]
        public int HR_TEmployeebenefits_Insert
           (System.Web.SessionState.HttpSessionState Session,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varReferenceID,
            byte varLoginLanguageID,
            short varVoucherTypeSoftwareSubComponentID,
            int varNumberingsystemDetailID,
            string varVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            int varCreatedByID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varJournalVoucherNo,
            out int varJournalvoucherID,
            out int varJournalvoucherReferenceID,
            string Month,
               int Year,
               decimal Amount)
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.HR_TEmployeebenefits_Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varReferenceID, varLoginLanguageID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJournalVoucherNo, out varJournalvoucherID, out varJournalvoucherReferenceID, Month,
                Year, Amount);
        }


        [WebMethod]
        public int HR_TEmployeebenefits_Delete
           (int varJournalvoucherID,
            int varJournalvoucherReferenceID,
            int SSCID)
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.HR_TEmployeebenefits_Delete(varJournalvoucherID, varJournalvoucherReferenceID, SSCID);
        }


        //rupesh start
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Select_HR_MAttendanceRule_Data
       (
           string vartype,
           string varrule,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter

         )
        {
            BL_HR.HR.Initialize_ClsHR_MAttendanceRule();
            return BL_HR.HR.ClsHR_MAttendanceRule.Select_HR_MAttendanceRule_Data(Session, vartype, varrule, out returnDataSet, out returnDataAdapter);

        }



        [WebMethod]
        public int HR_MAttendanceRule_Save_Detail_Information
      (
             string varruletype,
          DataSet SQL_MyDataSet_Detail_Information


      )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MAttendanceRule();
            returnVal = BL_HR.HR.ClsHR_MAttendanceRule.Save_Detail_Information(Session, varruletype, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }




        public DataSet Select_PP_MProcess_Process_Sequence
    (
         int varDepartmentID,
         int varSituationID,
        int varProcessID,
        int varProductionSequence

      )
        {
            BL_HR.HR.Initialize_ClsHR_MAttendanceRule();
            return BL_HR.HR.ClsHR_MAttendanceRule.Select_PP_MProcess_Process_Sequence(Session, varDepartmentID, varSituationID, varProcessID, varProductionSequence);

        }


        [WebMethod]
        public int Department_Process_Sequence_save(int varDepartmentID,
         int varSituationID,
        int varProcessID,
        int varProductionSequence,
         DataSet varDataset
        )
        {
            BL_HR.HR.Initialize_ClsHR_MAttendanceRule();
            return BL_HR.HR.ClsHR_MAttendanceRule.Department_Process_Sequence_Update(Session, varDepartmentID, varSituationID, varProcessID, varProductionSequence, varDataset);
        }


        //rupesh end


        public int Delete_TEmployeeAdvance(int varProcessAttendanceID, int varreferenceID)
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.Delete_TEmployeeAdvance(varProcessAttendanceID, varreferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_TEmployeeAdvance
            (int VarAdvanceID,
            int varReferenceID, //string varvoucherNo,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
             )
        {
            BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
            return BL_HR.HR.ClsHr_TEmployeeAdvance.Search_TEmployeeAdvance(Session, VarAdvanceID, varReferenceID, out returnDataSet, out returnDataAdapter);
        }

        #region Employee WorkPattern

        [WebMethod]
        public int HR_MWorkPattern_Insert
            (
                int varWorkPatternID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentWorkPatternID,
                byte varStatusID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                byte varWorkPatternTypeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varVersion,
                bool varActive,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varWorkPatternCode,
                out int varOutPutParentWorkPatternID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MWorkPattern();
            return BL_HR.HR.ClsHR_MWorkPattern.Insert(Session, varWorkPatternID, varCode, varDescription, varDeactivate, varParentWorkPatternID, varStatusID, varVersionNo, varEffectiveFrom, varEffectiveTo, varWorkPatternTypeID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varVersion, varActive, SQL_MyDataSet_LanguageSetting_Information, out varWorkPatternCode, out varOutPutParentWorkPatternID);
        }

        [WebMethod]
        public int HR_MWorkPattern_Update
            (
                int varWorkPatternID,
                int varParentWorkPatternID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                byte varWorkPatternTypeID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varActive
            )
        {
            BL_HR.HR.Initialize_ClsHR_MWorkPattern();
            return BL_HR.HR.ClsHR_MWorkPattern.Update(Session, varWorkPatternID, varParentWorkPatternID, varCode, varDescription, varDeactivate, varEffectiveFrom, varEffectiveTo,
                                varWorkPatternTypeID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAutomaticNumberingSystem, varUpdateReferenceData, varActive);
        }

        [WebMethod]
        public int HR_MWorkPattern_Delete
            (int varPayScaleID, int varParentPayScaleID)
        {
            BL_HR.HR.Initialize_ClsHR_MWorkPattern();
            return BL_HR.HR.ClsHR_MWorkPattern.Delete(varPayScaleID, varParentPayScaleID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MWorkPattern_Search
            (
                byte varStatusID,
                int varParentWorkPatternID,
                string varCode,
                string varDescription,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                byte varWorkPatternTypeID,
                bool varVersionWise,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MWorkPattern();
            return BL_HR.HR.ClsHR_MWorkPattern.Search(Session, varStatusID, varParentWorkPatternID, varCode, varDescription, varVersionNo, varEffectiveFrom, varEffectiveTo, varWorkPatternTypeID, varVersionWise, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public DataSet HR_MWorkPattern_Search_Detail_Information
            (
                int varWorkPatternDetailID,
                int varWorkPatternID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MWorkPattern();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MWorkPattern.Search_Detail_Information(Session, varWorkPatternDetailID, varWorkPatternID);
            return Sql_MyDataSet;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MWorkPattern_QuickSearch
           (
                int varParentWorkPatternID,
                int varWorkPatternID,
                string varCodeDescription,
                DateTime varTransactionDate,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
           )
        {

            BL_HR.HR.Initialize_ClsHR_MWorkPattern();
            return BL_HR.HR.ClsHR_MWorkPattern.QuickSearch(Session, varParentWorkPatternID, varWorkPatternID, varCodeDescription, varTransactionDate, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        #endregion

        #region Edit Employee Attendance
        [WebMethod]
        public DataSet Search_Edit_Attendance(
            int varEmployeeID,
            DateTime vardate,
            int varDepartmentID
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search(varEmployeeID, vardate, varDepartmentID);
        }
        [WebMethod]
        public DataSet Search_Attendance_Adjus(
            int varEmployeeID,
            string varMonth,
            int varYear,
            int varOrganizationUnitID,
            DateTime Date, int AttendanceType
            , int varLoginUserID
            , int VarLoginCompanyID
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_Attendance_Adjus(varEmployeeID, varMonth,
            varYear, varOrganizationUnitID, Date, AttendanceType,varLoginUserID,VarLoginCompanyID);
        }

        [WebMethod]
        public DataSet Search_Attendance_Adjus_Bulk(int varAttendanceType, int varShiftID, DateTime varDate)
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_Attendance_Adjus_Bulk(varAttendanceType, varShiftID, varDate);
        }

        [WebMethod]
        public DataSet Search_Allownace_Applicable(
            int varEmployeeID,
              int varOrganizationUnitID,
              string varForMonth,
              int varForYear,
              DateTime varDate,
              int varStatusID,
              bool varExportSummary
            , int varLoginUserID
            , int VarLoginCompanyID
            )
        {
            BL_HR.HR.Initialize_ClsHR_HR_TAllowanceApplicable();
            return BL_HR.HR.ClsHR_HR_TAllowanceApplicable.Search_Allowance_Applicable(varEmployeeID, varOrganizationUnitID, varForMonth, 
                varForYear, varDate, varStatusID, varExportSummary,varLoginUserID,VarLoginCompanyID);
        }
        //rupesh
        [WebMethod]
        public DataSet Search_Allowance_Adjus(
           int varEmployeeID,
           string varMonth,
           int varYear,
           int varOrganizationUnitID,
           DateTime Date
            , int varLoginUserID
            , int VarLoginCompanyID
           )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_Allowance_Adjus(varEmployeeID, varMonth,
            varYear, varOrganizationUnitID, Date,varLoginUserID,VarLoginCompanyID);
        }



        [WebMethod]
        public DataSet Search_Edit_Calendar(
           int varEmployeeID,
               int Month,
               int Year
           )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_Calendar(varEmployeeID, Month, Year);
        }
        [WebMethod]
        public int Edit_Attendance_Insert
            (System.Web.SessionState.HttpSessionState Session,
            DataSet varDataset,
            int varModifybyID,
               int varEmployeeID,
               DateTime varDate,
               bool varIsAbsent,
               string varRemarks,
               bool varIsHoliday
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_EmployeeAdvance_Information(Session, varDataset, varModifybyID, varEmployeeID,
                varDate, varIsAbsent, varRemarks, varIsHoliday);
        }



        [WebMethod]
        public int Save_CompOffAdjustment_Information
            (
               int varModifyByID,
               int varEmployeeID,
               DateTime varDate,
               bool varIsCompOffAdjustment,
               string varRemarks,
               DateTime varCompOffAdjustmentDate,
               DateTime varTimeIn,
               DateTime varTimeOut,
               DateTime varTotalTime,
               out string Transactionnumber,
               out int CompOffAdjustmentID,
               int updateCompOffAdjustmentID,
               string CompOffAdjustmentNo
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_CompOffAdjustment_Information(
                varModifyByID, varEmployeeID, varDate, varIsCompOffAdjustment, varRemarks, varCompOffAdjustmentDate, varTimeIn,
                             varTimeOut, varTotalTime, out Transactionnumber, out CompOffAdjustmentID,
                              updateCompOffAdjustmentID, CompOffAdjustmentNo);
        }

        [WebMethod]
        public DataSet Search_HR_TCompOffAdjustment
            (
               DateTime varDate,
               int varEmployeeID
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_HR_TCompOffAdjustment(
                varDate, varEmployeeID);
        }

        public bool Check_IsVerifiedAttendance
        (
        int EmployeeID,
        DateTime dtAttendanceDate
        )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Check_IsVerifiedAttendance(EmployeeID, dtAttendanceDate);
        }

        [WebMethod]
        public int Save_AttendanceAdjustment_Information(System.Web.SessionState.HttpSessionState Session,
            DataSet varDataset,
            int varModifybyID
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_AttendanceAdjustment_Information(Session, varDataset, varModifybyID);
        }
        //rupesh

        [WebMethod]
        public int Save_AttendanceAdjustment_Bulk_Insert(System.Web.SessionState.HttpSessionState Session,
           int varCreatedbyID,
              DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_AttendanceAdjustment_Bulk_Insert(Session, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public bool Check_IsAllowanceApplicableInAttendanceRule(
             int varForYear,
           string varForMonth

         )
        {
            BL_HR.HR.Initialize_ClsHR_HR_TAllowanceApplicable();
            return BL_HR.HR.ClsHR_HR_TAllowanceApplicable.Check_IsAllowanceApplicableInAttendanceRule(varForYear, varForMonth);
        }

        [WebMethod]
        public bool Check_IsAllowanceApplicableFromPage(
           int varEmployeeID,
         DateTime varAttendanceDate

       )
        {
            BL_HR.HR.Initialize_ClsHR_HR_TAllowanceApplicable();
            return BL_HR.HR.ClsHR_HR_TAllowanceApplicable.Check_IsAllowanceApplicableFromPage(varEmployeeID, varAttendanceDate);
        }

        [WebMethod]
        public string Check_ShortfallAdjustment(
          int varEmployeeID,
        DateTime varAttendanceDate

      )
        {
            BL_HR.HR.Initialize_ClsHR_HR_TAllowanceApplicable();
            return BL_HR.HR.ClsHR_HR_TAllowanceApplicable.Check_ShortfallAdjustment(varEmployeeID, varAttendanceDate);
        }

        [WebMethod]
        public int Save_AllowanceApplicable_Insert(System.Web.SessionState.HttpSessionState Session,
          int varCreatedbyID,
             DataSet SQL_MyDataSet_Detail_Information
           )
        {
            BL_HR.HR.Initialize_ClsHR_HR_TAllowanceApplicable();
            return BL_HR.HR.ClsHR_HR_TAllowanceApplicable.Save_AllowanceApplicable_Insert(Session, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int Save_AllowanceAdjustment_Information(System.Web.SessionState.HttpSessionState Session,
           DataSet varDataset,
           int varModifybyID
           )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_AllowanceAdjustment_Information(Session, varDataset, varModifybyID);
        }
        public string Edit_Attendance_Insert_Monthly
            (
            System.Web.SessionState.HttpSessionState Session,
            int varMonth,
            int varYear,
            int varModifybyID,
               int varEmployeeID,
               List<DateTime> varDate,
               bool varIsAbsent,
               string varRemarks
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_Attendance_Insert_Monthly(Session, varMonth, varYear, varModifybyID, varEmployeeID,
                varDate, varIsAbsent, varRemarks);
        }

        public string Save_Saturday_Attendance_Monthly()
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_Saturday_Attendance_Monthly();
        }

        

        public string Edit_Attendance_Delete_Monthly
       (System.Web.SessionState.HttpSessionState Session,
       int varMonth,
       int varYear,
       int varModifybyID,
          int varEmployeeID,
          List<DateTime> varDate,
          bool varIsAbsent,
          string varRemarks
       )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_Attendance_Delete_Monthly(Session, varMonth, varYear, varModifybyID, varEmployeeID,
                varDate, varIsAbsent, varRemarks);
        }
        #endregion
        #region
        [WebMethod]
        public DataSet Search_Process_Attendance_GetDetail(
            int varEmployeeID,
            int varDepartmentID,
            string varSelectedMonth,
            string varSelectedYear,
            int varOrganizationUnitID,
             int varProcessAttendanceID,
             int varReferenceID,
             int varSituationID,
             out string varErrorMsg, int varLoginUserID
            , int VarLoginCompanyID,
             int varCategory
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_Process_Attendance_GetDetail(varEmployeeID, varDepartmentID, varSelectedMonth, varSelectedYear, varOrganizationUnitID, varProcessAttendanceID, varReferenceID, varSituationID, out varErrorMsg,varLoginUserID,VarLoginCompanyID, varCategory);
        }


        [WebMethod]
        public DataSet Search_ProcessTargetUnits_GetDetail(
                int varOrganizationUnitID,
                int varDepartmentID,
                int varEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
                int varProcessTargetUnitsID,
                int varProcessTargetUnitReferenceID,
                int varSituationID,
                out string varErrorMsg
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_ProcessTargetUnits_GetDetail(varOrganizationUnitID, varDepartmentID, varEmployeeID, varFromDate, varToDate, varProcessTargetUnitsID, varProcessTargetUnitReferenceID, varSituationID, out varErrorMsg);
        }

        [WebMethod]
        public DataSet Check_Process_Attendance_Detail(
             DataSet SQL_MyDataSet_Detail_Information,
                string varDataBaseName,
                string varTableName,
                int varLoginUserID,
                 int varSituationID,
                out string varErrorMsg
           )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Check_Process_Attendance_Detail(SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID, varSituationID, out varErrorMsg);
        }

        public DataSet Process_Attendance_Employee_Search
           (
                    int varEmployeeID,
                    int varProcessAttendanceID,
                    int varReferenceID,
                    int varSituationID,
                    decimal varESICAmount

                     )
        {
            DataSet Sql_MyDataSet;
            Sql_MyDataSet = BL_HR.HR.ClsHR_Edit_Attendance.Process_Attendance_Employee_Search(Session, varEmployeeID, varProcessAttendanceID, varReferenceID, varSituationID, varESICAmount);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int Update_ESIC
            (int varEmployeeID,
                    int varProcessAttendanceID,
                    int varReferenceID,
                    int varSituationID,
                    decimal varESICAmount)
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Update_ESIC(Session, varEmployeeID, varProcessAttendanceID, varReferenceID, varSituationID, varESICAmount);
        }
        [WebMethod]
        public int Save_Process_Attendance
            (
            string varProcessNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varRemark, bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                string varDataBaseName,
                string varTableName,
                int varLoginUserID,
            out int varProcessAttendanceID,
            out int varProcessAttendanceReferenceID,
            out string varTransactionNumber
            )
        {

            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Insert(Session, varProcessNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem,
                SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID, out varProcessAttendanceID, out varProcessAttendanceReferenceID,
                out varTransactionNumber);
        }

        public int Save_HR_TProcessTargetUnit
           (
           string varProcessNumber,
           DateTime varTransactionDate,
           string varReferenceEntryNumber,
           DateTime varEntryDate,
           string varRemark, bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               string varDataBaseName,
               string varTableName,
               int varLoginUserID,
            DateTime varFromDate,
            DateTime varToDate,
           out int varProcessTargetUnitID,
           out int varProcessTargetUnitReferenceID,
           out string varProcessTransactionNumber
           )
        {

            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_HR_TProcessTargetUnit(Session, varProcessNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem,
                SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID, varFromDate, varToDate, out varProcessTargetUnitID, out varProcessTargetUnitReferenceID,
                out varProcessTransactionNumber);
        }










        [WebMethod]
        public int Save_Process_Attendance_Update
            (
            int varProcessAttendanceID,
            int varReferenceID,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varRemark,
                DataSet SQL_MyDataSet_Detail_Information,
                string varDataBaseName,
                string varTableName,
                int varLoginUserID

            )
        {

            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Update(Session, varProcessAttendanceID, varReferenceID, varTransactionDate, varReferenceEntryNumber, varEntryDate, varRemark,
                SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Process_Attendance_Detail
            (

                string varSelectedMonth,
                string varSelectedYear,
                string varProcessNumber,
                string varReferenceEntryNumber,
                DateTime varTransactionDate,
                DateTime varEntryDate, int varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varEmployeeID
             )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_Process_Attendance_Detail(Session, varSelectedMonth, varSelectedYear, varProcessNumber, varReferenceEntryNumber, varTransactionDate, varEntryDate, varSituationID, out returnDataSet, out returnDataAdapter, varEmployeeID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_HR_TProcessTargetUnit_Detail
         (


             string varProcessNumber,
             string varReferenceEntryNumber,
             DateTime varTransactionDate,
             DateTime varEntryDate,
             int varSituationID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter
          )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_HR_TProcessTargetUnit_Detail(Session, varProcessNumber, varReferenceEntryNumber, varTransactionDate, varEntryDate, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Process_Attendance_Header
            (
                string varProcessNumber,
                string varReferenceEntryNumber,
                DateTime varTransactionDate,
                DateTime varEntryDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter, int varLoginUserID
            , int VarLoginCompanyID,int varOUID

             )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_Process_Attendance_Header(Session, varProcessNumber, varReferenceEntryNumber, varTransactionDate, varEntryDate, out returnDataSet, out returnDataAdapter,varLoginUserID,VarLoginCompanyID, varOUID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_ProcessTargetUnits_Header
           (
               string varProcessNumber,
               string varReferenceEntryNumber,
               DateTime varTransactionDate,
               DateTime varEntryDate,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter

            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_ProcessTargetUnits_Header(Session, varProcessNumber, varReferenceEntryNumber, varTransactionDate, varEntryDate, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet Earning_Deduction_Deatil(
            int varEmployeeID,
            string varSelectedMonth,
            string varSelectedYear,
            byte varSituationID
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_Earning_Deduction_Deatil(varEmployeeID, varSelectedMonth, varSelectedYear, varSituationID);
        }

        public int Delete_TProcessAttendance
           (
               int varProcessAttendanceID, int varDeletedReferenceID
           )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.DeletedProcessAttendance(varProcessAttendanceID, varDeletedReferenceID);
        }

        public int Delete_HR_TProcessTargetUnit
        (
            int varProcessTargetUnitID, int varProcessTargetUnitReferenceID
        )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Delete_HR_TProcessTargetUnit(varProcessTargetUnitID, varProcessTargetUnitReferenceID);
        }

        #endregion
        #region HR_MEmployeeShiftMapping

        [WebMethod]
        public DataSet HR_MEmployeeShiftMapping_Search_Detail_Information
        (
           int varEmployeeID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varParentDepartmentID,
            int varParentJobID,
            int varParentGradeID,
            int varParentPositionID,
            int varParentTimeTableID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Search_Detail_Information(Session, varEmployeeID, varCompanyID, varOrganizationUnitID, varWarehouseID, varParentDepartmentID, varParentJobID, varParentGradeID, varParentPositionID, varParentTimeTableID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Search_Detail_Information_Tranfer
        (
           int varEmployeeID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Search_Detail_Information_Tranfer(Session, varEmployeeID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet GetChartOfAccountIdAndCompanyId(int OrganizationUnitId)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeShiftMapping.GetChartOfAccountIdAndCompanyId(Session,OrganizationUnitId);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int HR_MEmployeeShiftMapping_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information

        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }
        [WebMethod]
        public int HR_EmployeeTransfer_AttendanceTransfer(string EmployeeCode,string DatabaseName,int LoginUserId)
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.HR_EmployeeTransfer_AttendanceTransfer(Session,EmployeeCode,DatabaseName,LoginUserId);
            return returnVal;
        }

        [WebMethod]
        public int Save_Detail_Information_Transfer
       (
            int varEmployeeID,
           DataSet SQL_MyDataSet_Detail_Information

       )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Save_Detail_Information_Transfer(Session, varEmployeeID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        public int HR_SyncAttendance_Save_Detail_Information
        (
            DateTime dtFromDate,
            DateTime dtToDate,
            string varEmployeeCode

        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.HR_SyncAttendance_Save_Detail_Information(Session, dtFromDate, dtToDate, varEmployeeCode);
            return returnVal;
        }



        public DataSet HR_SyncAttendance_Check_Detail_Information
      (
          DateTime dtFromDate,
            DateTime dtToDate,
            string varEmployeeCode
      )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeShiftMapping.HR_SyncAttendance_Check_Detail_Information(Session, dtFromDate, dtToDate, varEmployeeCode);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public bool fn_check_AttendenceProcess
            (
            int varEmployeeID,
            DateTime varFromDate,
            DateTime varToDate
            )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            return BL_HR.HR.ClsHR_MEmployeeShiftMapping.fn_check_AttendenceProcess(varEmployeeID, varFromDate, varToDate);
        }

        [WebMethod]
        public int HR_MEmployeeIncrement_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information,
            int varCalendarID
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            returnVal = BL_HR.HR.ClsHR_MEmployeeIncrement.Save_Detail_Information_salary_detail(Session, SQL_MyDataSet_Detail_Information, varCalendarID);
            return returnVal;
        }


        [WebMethod]
        public int Hr_MEmployeePerformanceBonus_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information,
            int varCalendarID
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            returnVal = BL_HR.HR.ClsHR_MEmployeeIncrement.Hr_MEmployeePerformanceBonus_Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, varCalendarID);
            return returnVal;
        }

        [WebMethod]
        public int Hr_MEmployeePerformanceBonus_Insert
        (
            int varEmployeeID, string varPerformanceBonusAmout)
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            returnVal = BL_HR.HR.ClsHR_MEmployeeIncrement.Hr_MEmployeePerformanceBonus_Insert(Session, varEmployeeID,
               varPerformanceBonusAmout);
            return returnVal;
        }

        [WebMethod]
        public DataSet HR_MEmployeeIncrement_Search_Detail_Information
        (
           int varEmployeeID,
            int varParentDepartmentID,
            int varCalendarID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeIncrement.Search_Detail_Information_SalaryDetail(Session, varEmployeeID, varParentDepartmentID, varCalendarID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_MEmployeeIncrementSlip_Search_Detail_Information
       (
          int varEmployeeID,
           int varSituationID
       )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeIncrement.Search_Detail_Information_IncrementSlip(Session, varEmployeeID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public ReportDocument EmployeeIncrementSlipDetail
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varEmployeeID,
           int varSituationID,
           out bool varHasRecords
           )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.EmployeeIncrementSlipDetail(Session, page, myReportDocument, varEmployeeID, varSituationID, out varHasRecords);
        }

        public int EmployeeIncrementSlip_Export
          (

          int varEmployeeID,
          string varYear,
          string varServerFolderPath,
          string varPassword,
           int varCreatedByID
          )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            return BL_HR.HR.ClsHR_MEmployeeIncrement.EmployeeIncrementSlip_Export(
             varEmployeeID, varYear,
             varServerFolderPath,
             varPassword, varCreatedByID);
        }

        [WebMethod]
        public DataSet hr_MEmployeePerformanceBonus_Search_Detail_Information
(
   int varEmployeeID,
    int varParentDepartmentID,
    int varCalendarID
)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeIncrement.Search_Detail_Information_PerformanceBonus(Session, varEmployeeID, varParentDepartmentID, varCalendarID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Check_HR_MEmployeeIncrement_Date
       (
            int varEmployeeIncrementID,
            int varEmployeeID,
            int varFromYear,
            int varFromMonth,
            int varToYear,
            int varToMonth,
            int varSituationID
       )
        {
            bool varIsExists;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            varIsExists = BL_HR.HR.ClsHR_MEmployeeIncrement.Check_HR_MEmployeeIncrement_Date(varEmployeeIncrementID, varEmployeeID, varFromYear, varFromMonth, varToYear, varToMonth, varSituationID);

            return varIsExists;
        }


        [WebMethod]
        public bool Check_calendar_Date
       (
            int varCalendarID,
            DateTime Date
       )
        {
            bool varIsExists;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            varIsExists = BL_HR.HR.ClsHR_MEmployeeIncrement.Check_calendar_Date(varCalendarID, Date);
                        return varIsExists;
        }

        [WebMethod]
        public int hr_MEmployee_SalaryDetail_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Save_Detail_Information_salary_detail(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        [WebMethod]
        public byte HR_MEmployeeShiftMapping_SavingValidations
            (
              int varEmployeeID,
              DateTime varEffectiveFrom,
              DateTime varNewEffectiveFrom
            )
        {
            byte returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();

            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.check_HR_MEmployeeShiftMapping(varEmployeeID, varNewEffectiveFrom, (byte)BL_Common.Common.Enum_SituationID.One);
            if (returnVal != 0)
            {
                if (returnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four;
                }
                else if (returnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five;
                }

            }


            if (varEffectiveFrom.Date > varNewEffectiveFrom.Date)
            {
                // effective from must not be greater than new effective from

                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven;
            }

            // commented as in check function , situation id is not in reference,,,,

            //returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.check_HR_MEmployeeShiftMapping(varEmployeeID, varNewEffectiveFrom, (byte)BL_Common.Common.Enum_SituationID.Two);
            //if (returnVal != 0)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five;
            //}

            return 0;
        }


        [WebMethod]
        public string Validation_HR_MEmployeeShiftMapping
          (
             int varEmployeeID,
            int varShiftID,
            int varSituationID
          )
        {
            string returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();

            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Validation_HR_MEmployeeShiftMapping(varEmployeeID, varShiftID, varSituationID);

            return returnVal;
        }
        #endregion

        [WebMethod]
        public DataSet HR_MEmployeeShiftMapping_Search_SalaryDetail_Information
        (
           int varEmployeeID,
           int varParentDepartmentID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Search_Detail_Information_SalaryDetail(Session, varEmployeeID, varParentDepartmentID);
            return Sql_MyDataSet;
        }


        #region HR_MAssignWorkProfileToEmployee

        [WebMethod]
        public DataSet HR_MAssignWorkProfileToEmployee_Search_Detail_Information
        (
           int varEmployeeID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varParentDepartmentID,
            int varParentJobID,
            int varParentGradeID,
            int varParentPositionID,
            int varParentWorkProfileID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MAssignWorkProfileToEmployee();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MAssignWorkProfileToEmployee.Search_Detail_Information(Session, varEmployeeID, varCompanyID, varOrganizationUnitID, varWarehouseID, varParentDepartmentID, varParentJobID, varParentGradeID, varParentPositionID, varParentWorkProfileID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int HR_MAssignWorkProfileToEmployee_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MAssignWorkProfileToEmployee();
            returnVal = BL_HR.HR.ClsHR_MAssignWorkProfileToEmployee.Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public byte HR_MAssignWorkProfileToEmployee_SavingValidations
            (
              int varEmployeeID,
              DateTime varEffectiveFrom,
              DateTime varNewEffectiveFrom
            )
        {
            byte returnVal;
            BL_HR.HR.Initialize_ClsHR_MAssignWorkProfileToEmployee();

            returnVal = BL_HR.HR.ClsHR_MAssignWorkProfileToEmployee.check_HR_MAssignWorkProfileToEmployee(varEmployeeID, varNewEffectiveFrom, (byte)BL_Common.Common.Enum_SituationID.One);
            if (returnVal != 0)
            {
                if (returnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four;
                }
                else if (returnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five;
                }

            }


            if (varEffectiveFrom.Date > varNewEffectiveFrom.Date)
            {
                // effective from must not be greater than new effective from

                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven;
            }

            // commented as in check function , situation id is not in reference,,,,

            //returnVal = BL_HR.HR.ClsHR_MAssignWorkProfileToEmployee.check_HR_MAssignWorkProfileToEmployee(varEmployeeID, varNewEffectiveFrom, (byte)BL_Common.Common.Enum_SituationID.Two);
            //if (returnVal != 0)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five;
            //}

            return 0;
        }
        #endregion

        #region HR_TVacation

        [WebMethod]
        public int HR_TVacation_Insert
            (
            int varNumberingsystemID,
            int varNumberingsystemForProcessID,
            int varOrganizationUnitID,
            string varTransactionNo,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            int varEmployeeID,
            byte varStatusID,
            decimal varBasicSalaryPerMonth,
            decimal varTotalSalaryPerMonth,
            decimal varVacationAllowed_Num,
            decimal varVacationAllowed_Deno,
            bool varVacationAllowanceBasedOnBasicSalary,
            decimal varVacationAllowanceFraction,
            DateTime varRenewalDate,
            DateTime varExitReentryVisaDate,
            DateTime varVacationShouldStartBefore,
            decimal varExitReentryDays,
            decimal varVisaExpiryDuration,
            DateTime varExpectedLeaveStartDate,
            DateTime varLastDateOfReentry,
            DateTime varLastDateOfReentryAfterVacation,
            DateTime varExpectedReturnDate,
            decimal varVacationDays,
            decimal varVacationAllowance,
            decimal varAirTicketAllowance,
            decimal varSalaryOfPresentMonthTillExpectedLeaveDate,
            decimal varEarningAmount,
            decimal varDeductionAmount,
            decimal varExtraEarning,
            decimal varExtraDeduction,
            decimal varPendingDeductionAgainstAdvance,

            byte varPaymentReceiptRouteID,
            byte varPaymentReceiptModeID,
            int varBankDetailID,
            int varCashDetailID,
            string varInstrumentNumber,
            DateTime varInstrumentDate,
            byte varCurrencyID,
            decimal varExchangeRate,

            int varCalendarID,
            int varCalendarDetailID,
            decimal varPresentDays,
            decimal varAbsentDays,
            decimal varShiftOT,
            decimal varShiftDeduction,
            decimal varSaleCommission,
            decimal varPenalty,

            string varRemark,
            decimal varNetAmount,
            bool varAutomaticNumberingSystem,
            bool varIsAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_EarningRelated_Information,
            DataSet SQL_MyDataSet_DeductionRelated_Information,
            DataSet SQL_MyDataSet_ShiftOTRelated_Information,
            DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
            DataSet SQL_MyDataSet_CommissionRelated_Information,
            DataSet SQL_MyDataSet_PenaltyRelated_Information,
            out string varVacationTransactionNumber,
           out string varprocessTransactionNumber
            )
        {
            BL_HR.HR.Initialize_ClsHR_TVacation();
            return BL_HR.HR.ClsHR_TVacation.Insert(Session, varNumberingsystemID, varNumberingsystemForProcessID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate,
            varEmployeeID, varStatusID, varBasicSalaryPerMonth, varTotalSalaryPerMonth, varVacationAllowed_Num, varVacationAllowed_Deno, varVacationAllowanceBasedOnBasicSalary, varVacationAllowanceFraction, varRenewalDate,
            varExitReentryVisaDate, varVacationShouldStartBefore, varExitReentryDays, varVisaExpiryDuration, varExpectedLeaveStartDate,
            varLastDateOfReentry, varLastDateOfReentryAfterVacation, varExpectedReturnDate, varVacationDays, varVacationAllowance, varAirTicketAllowance, varSalaryOfPresentMonthTillExpectedLeaveDate,
            varEarningAmount, varDeductionAmount, varExtraEarning, varExtraDeduction, varPendingDeductionAgainstAdvance,
            varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate,
            varCalendarID, varCalendarDetailID, varPresentDays, varAbsentDays, varShiftOT, varShiftDeduction, varSaleCommission, varPenalty,
            varRemark, varNetAmount, varAutomaticNumberingSystem, varIsAuthorize,
            SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information,
            SQL_MyDataSet_EarningRelated_Information,
            SQL_MyDataSet_DeductionRelated_Information,
            SQL_MyDataSet_ShiftOTRelated_Information,
            SQL_MyDataSet_ShiftDeductionRelated_Information,
            SQL_MyDataSet_CommissionRelated_Information,
            SQL_MyDataSet_PenaltyRelated_Information, out varVacationTransactionNumber, out varprocessTransactionNumber);
        }

        [WebMethod]
        public int HR_TVacation_Update
            (
                int varVacationID,
                int varReferenceID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                int varEmployeeID,
                decimal varBasicSalaryPerMonth,
                decimal varTotalSalaryPerMonth,
                decimal varVacationAllowed_Num,
                decimal varVacationAllowed_Deno,
                bool varVacationAllowanceBasedOnBasicSalary,
                decimal varVacationAllowanceFraction,
                DateTime varRenewalDate,
                DateTime varExitReentryVisaDate,
                DateTime varVacationShouldStartBefore,
                decimal varExitReentryDays,
                decimal varVisaExpiryDuration,
                DateTime varExpectedLeaveStartDate,
                DateTime varLastDateOfReentry,
                DateTime varLastDateOfReentryAfterVacation,
                DateTime varExpectedReturnDate,
                decimal varVacationDays,
                decimal varVacationAllowance,
                decimal varAirTicketAllowance,
                decimal varSalaryOfPresentMonthTillExpectedLeaveDate,
                decimal varEarningAmount,
                decimal varDeductionAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
            decimal varPendingDeductionAgainstAdvance,
                  byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,

                int varCalendarID,
                int varCalendarDetailID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varSaleCommission,
                decimal varPenalty,

                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                decimal varNetAmount,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                int varRefDocDetailID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_TVacation();
            return BL_HR.HR.ClsHR_TVacation.Update(Session, varVacationID, varReferenceID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varEmployeeID,
            varBasicSalaryPerMonth, varTotalSalaryPerMonth, varVacationAllowed_Num, varVacationAllowed_Deno, varVacationAllowanceBasedOnBasicSalary, varVacationAllowanceFraction, varRenewalDate,
            varExitReentryVisaDate, varVacationShouldStartBefore, varExitReentryDays, varVisaExpiryDuration, varExpectedLeaveStartDate,
            varLastDateOfReentry, varLastDateOfReentryAfterVacation, varExpectedReturnDate, varVacationDays, varVacationAllowance, varAirTicketAllowance, varSalaryOfPresentMonthTillExpectedLeaveDate,
            varEarningAmount, varDeductionAmount, varExtraEarning, varExtraDeduction, varPendingDeductionAgainstAdvance, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID,
            varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate,
            varCalendarID, varCalendarDetailID, varPresentDays, varAbsentDays, varShiftOT, varShiftDeduction, varSaleCommission, varPenalty,
            varRefDocID,
            varRefDocReferenceID,
            varRemark, varNetAmount, varAutomaticNumberingSystem, varIsAuthorize,
            varUpdateReferenceData, varRefDocDetailID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information,
            SQL_MyDataSet_EarningRelated_Information,
            SQL_MyDataSet_DeductionRelated_Information,
            SQL_MyDataSet_ShiftOTRelated_Information,
            SQL_MyDataSet_ShiftDeductionRelated_Information,
            SQL_MyDataSet_CommissionRelated_Information,
            SQL_MyDataSet_PenaltyRelated_Information);
        }

        [WebMethod]
        public int HR_TVacation_Delete
            (
                 int varVacationID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TVacation();
            return BL_HR.HR.ClsHR_TVacation.Delete(varVacationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TVacation_Search
         (
                int varVacationID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varEmployeeID,
                byte varStatusID,
                DateTime varExitReentryVisaDate,
                DateTime varVacationStartBefore,
                DateTime varExpectedLeaveStartDate,
                DateTime varLastDateOfReentry,
                DateTime varLastDateOfReentryAfterVacation,
                DateTime varExpectedReturnDate,

                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter

            )
        {
            BL_HR.HR.Initialize_ClsHR_TVacation();
            return BL_HR.HR.ClsHR_TVacation.Search(Session, varVacationID, varNumberingsystemID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate,
             varEmployeeID, varStatusID, varExitReentryVisaDate, varVacationStartBefore, varExpectedLeaveStartDate, varLastDateOfReentry, varLastDateOfReentryAfterVacation, varExpectedReturnDate,
             varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varRemark, varReversalRemark,
            out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet HR_TVacation_Search_Detail_Information
            (
                int varVacationID,
                int varReferenceID,
                int varEmployeeID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TVacation();
            return BL_HR.HR.ClsHR_TVacation.Search_Detail_Information(Session, varVacationID, varReferenceID, varEmployeeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TVacation_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varVacationID,
            byte varStatusID,
            string varTransactionnumber,
            int varEmployeeID,
            DateTime varLeaveDate,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
        )
        {
            BL_HR.HR.Initialize_ClsHR_TVacation();
            return BL_HR.HR.ClsHR_TVacation.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varVacationID, varStatusID, varTransactionnumber, varEmployeeID, varLeaveDate, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte HR_TVacation_SavingValidations
            (
               int varVacationID,
               int varReferenceID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varEmployeeID,
               DateTime varTransactionDate,
               byte varCurrencyID,
               DateTime varExpectedReturnDate
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_HR.HR.Initialize_ClsHR_TVacation();
            BL_HR.HR.Initialize_ClsHR_MEmployee();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            bool varValid = true;
            byte varOutPutSituationID = 0;

            if (BL_HR.HR.ClsHR_MEmployee.Check_HR_MEmployee_Valid(Session, varEmployeeID, 0, 0, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varValid, out varOutPutSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                }
            }

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }

            if (BL_HR.HR.ClsHR_TVacation.HR_TVacation_CheckForDocumentExipry(Session, varEmployeeID, varExpectedReturnDate) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
            }

            if (BL_HR.HR.ClsHR_TVacation.HR_TVacation_Employee_Occupied(varEmployeeID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
            }

            return 0;
        }

        #endregion

        //Start...Srinivas
        #region HR_MLoanSetupNew

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
             (
                  string varTransactionNo,
                  int varSituationID,
                    out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
             )
        {

            BL_HR.HR.Initialize_ClsHR_MLoanSetupNew();
            return BL_HR.HR.ClsHR_MLoanSetupNew.Search(varTransactionNo, varSituationID, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public DataSet Search_Detail_Information_LoanSetupNew
       (
           int EmployeeID,
           DateTime varFromDate,
           DateTime varToDate,
           int varAuthorize,
           decimal varMaxAmount,
           decimal varMinAmount,
            string varTransactionNo
            , int varLoginUserID
            , int VarLoginCompanyID
       )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MLoanSetupNew();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MLoanSetupNew.Search_Detail_Information_EmployeeDetail(EmployeeID, varFromDate, varToDate, varAuthorize, varMaxAmount, varMinAmount, varTransactionNo,varLoginUserID,VarLoginCompanyID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public DataSet Search_Guarantor_Detail
            (
            int varLoanID,
            int varEmployeeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MLoanSetupNew();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MLoanSetupNew.SearchGuarantor(varLoanID, varEmployeeID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public int Save_Guarantor_Detail_Insert(
             int varProductID,
            int varUserID,
            DataSet SQL_MyDataSet_Product_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLoanSetupNew();
            return BL_HR.HR.ClsHR_MLoanSetupNew.Guarantor_Details_Insert(varProductID, varUserID, SQL_MyDataSet_Product_Information);
        }

        [WebMethod]
        public int Hr_MLoanSetupNew_Save_Information(System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information, bool varAuthorize
            )
        {
            BL_HR.HR.Initialize_ClsHR_MLoanSetupNew();
            return BL_HR.HR.ClsHR_MLoanSetupNew.Hr_MLoanSetupNew_Save_EmployeeLoan_Information(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information, varAuthorize);
        }


        [WebMethod]
        public DataSet View_MLoanSetupNew_DeductionDetails
        (
              int employeeID,
              DateTime dtIssueDate,
              out DataSet SearchResult
           )
        {
            BL_HR.HR.Initialize_ClsHR_MLoanSetupNew();
            return BL_HR.HR.ClsHR_MLoanSetupNew.View_LoanSetupNew_DeductionDetails(employeeID, dtIssueDate, out SearchResult);
        }
        #endregion

        #region HR_MSalaryHeadSetup

        [WebMethod]
        public DataSet Search_Detail_Information_SalaryHeadSetup()
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MSalaryHeadSetup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MSalaryHeadSetup.Search_Detail_Information_SalaryHeadSetup();
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Hr_MSalaryHeadSetup_Save_Information(System.Web.SessionState.HttpSessionState Session, int varModifyByID, DataSet SQL_MyDataSet_Detail_Information
           )
        {
            BL_HR.HR.Initialize_ClsHR_MSalaryHeadSetup();
            return BL_HR.HR.ClsHR_MSalaryHeadSetup.Hr_MSalaryHeadSetup_Save_Information(Session, varModifyByID, SQL_MyDataSet_Detail_Information);
        }



        //salarysetup 
        [WebMethod]
        public DataSet Search_Detail_Information_SalarySetup(int varChartOfAccountID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_SalarySetup();
            Sql_MyDataSet = BL_HR.HR.ClsHR_SalarySetup.Search_Detail_Information_SalarySetup(varChartOfAccountID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Hr_MSalarySetup_Save_Information(System.Web.SessionState.HttpSessionState Session, int varModifyByID, DataSet SQL_MyDataSet_Detail_Information
          )
        {
            BL_HR.HR.Initialize_ClsHR_SalarySetup();
            return BL_HR.HR.ClsHR_SalarySetup.Hr_MSalarySetup_Save_Information(Session, varModifyByID, SQL_MyDataSet_Detail_Information);
        }





        #endregion

        #region HR_tTDS

        [WebMethod]
        public DataSet Search_Detail_Information_TDS
       (
           int EmployeeID, int varmonth, int varyear, int varOrganizationUnitID, int varLoginUserID
            , int VarLoginCompanyID
       )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_tTDS();
            Sql_MyDataSet = BL_HR.HR.ClsHR_tTDS.Search_Detail_Information_TDS(EmployeeID, varmonth, varyear, varOrganizationUnitID,varLoginUserID,VarLoginCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Hr_tTDS_Save_Information(System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_tTDS();
            return BL_HR.HR.ClsHR_tTDS.Hr_tTDS_Save_EmployeeLoan_Information(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public void Hr_tTDS_IsCodeExist
       (
           int varEmployeeID,
           int varMonth,
           int varYear,
           out bool varIsExist)
        {
            BL_HR.HR.Initialize_ClsHR_tTDS();
            BL_HR.HR.ClsHR_tTDS.IsCodeExist(varEmployeeID, varMonth, varYear, out varIsExist);
        }
        #endregion
        //End...Srinivas

        #region Incentive

        [WebMethod]
        public DataSet Search_Detail_Information_Incentive
       (
           int EmployeeID, int varOrganizationUnitID, int varMonth, int varYear, int varLoginUserID
            , int VarLoginCompanyID
       )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            Sql_MyDataSet = BL_HR.HR.ClsHR_tIncentive.Search_Detail_Information_Incentive(EmployeeID, varOrganizationUnitID, varMonth, varYear,varLoginUserID,VarLoginCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int HR_tIncentive_Save_Information(System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            return BL_HR.HR.ClsHR_tIncentive.HR_tIncentive_Save_EmployeeLoan_Information(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        public DataSet HR_TEmployeeIncentive_Import_Information
          (
              string varFileType,
              string varFilePath,
               int varSSCID,
               int varAccountdefinationusagetypeID,
            int varLoginUserId, int varLoginCompanyId, int varOrganizationUnitId
          )
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();

            return BL_HR.HR.ClsHR_tIncentive.Import_Information(varFileType, varFilePath,
                varSSCID, varAccountdefinationusagetypeID, Session,varLoginUserId,varLoginCompanyId,varOrganizationUnitId);
        }
        [WebMethod]
        public void HR_tIncentive_IsCodeExist
       (
           int varEmployeeID,
           int varMonth,
           int varYear,
           out bool varIsExist)
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            BL_HR.HR.ClsHR_tIncentive.IsCodeExist(varEmployeeID, varMonth, varYear, out varIsExist);
        }





        [WebMethod]
        public DataSet Search_Detail_Information_Other_E_D
       (
           int EmployeeID, int varou, int varmonth, int varyear, int varSalaryHead, int varLoginUserID
            , int VarLoginCompanyID
       )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            Sql_MyDataSet = BL_HR.HR.ClsHR_tIncentive.Search_Detail_Information_Other_E_D(EmployeeID, varou, varmonth, varyear, varSalaryHead,varLoginUserID,VarLoginCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int HR_tOther_E_D_Save_Information(System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            return BL_HR.HR.ClsHR_tIncentive.HR_tOther_E_D_Save_EmployeeLoan_Information(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public void HR_tOther_E_D_IsCodeExist
       (
           int varEmployeeID,
           int varMonth,
           int varYear,
           out bool varIsExist)
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            BL_HR.HR.ClsHR_tIncentive.IsCodeExist_Other_E_D(varEmployeeID, varMonth, varYear, out varIsExist);
        }


        public DataSet Other_E_D_Import_Information
   (
       string varFileType,
       string varFilePath,
        int varSSCID,
        int varAccountdefinationusagetypeID,
        int varLoginUserId,int varLoginCompanyId,int varOrganizationUnitId

   )
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();

            return BL_HR.HR.ClsHR_tIncentive.Import_Information_Other_E_D(varFileType, varFilePath,
                varSSCID, varAccountdefinationusagetypeID, Session,varLoginUserId,varLoginCompanyId,varOrganizationUnitId);
        }


        public DataSet Import_Dentee_Sales
(
   string varFileType,
   string varFilePath,
    int varSSCID

)
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();

            return BL_HR.HR.ClsHR_tIncentive.Import_Dentee_Sales(varFileType, varFilePath,
                varSSCID, Session);
        }


        public DataSet Import_Dentee_Receipt
           (
           string varFileType,
           string varFilePath,
           int varSSCID
           )
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            return BL_HR.HR.ClsHR_tIncentive.Import_Dentee_Receipt(varFileType, varFilePath,
                varSSCID, Session);
        }


        public DataSet Dentee_Sales_Receipt
            (
                DateTime varFromDate,
                DateTime varToDate,
                int varSituationID
            )
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            return BL_HR.HR.ClsHR_tIncentive.Dentee_Sales_Receipt(varFromDate,
                varToDate, varSituationID);
        }
        #endregion
        [WebMethod]
        public int Dentee_Sales_Receipt_Delete
            (

                 DateTime varFromDate,
                DateTime varToDate,
                int varSituationID
            )
        {
            BL_HR.HR.Initialize_ClsHR_tIncentive();
            return BL_HR.HR.ClsHR_tIncentive.Dentee_Sales_Receipt_Delete(varFromDate, varToDate, varSituationID);
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_TOTForm
         (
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
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.Search_TOTForm(Session, varCode, varDate, varEmployeeID, varOTType, varSituationID, 
                out returnDataSet, out returnDataAdapter,varLoginUserID,VarLoginCompanyID,varOrganizationUnitID);
        }

        public int Insert_TOTForm
            (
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
                int varCreatedbyID,
                int varModifyByID,
                out string varOTNo,
                 DateTime varExtrahrs,
                  string varRemark,
                int varReasonID,
                  out string varErrorMsg,
                  string varApplicable_For

            )
        {
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.Insert(Session, varSoftwareSubComponentID, varAutomaticNumberingSystem, varDate, varEmployeeID, varOTType,
                varTimeIn, varTimeOut, varTotalTime, varTotalUnit, varTotalUnitOT, varOThrs, varIsApproveRM, varRMID, varIsApproveHR, varHRID,
                varSource, varCreatedbyID, varModifyByID, out varOTNo, varExtrahrs, varRemark, varReasonID, out varErrorMsg, varApplicable_For);
        }

        public int Update_TOTForm
            (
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
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.Update(Session, varOTID, varDate, varEmployeeID, varOTType, varModifyByID,
                 varTimeIn, varTimeOut, varTotalTime, varTotalUnit, varTotalUnitOT, varOThrs, varIsApproveRM, varRMID, varIsApproveHR, varHRID, varExtrahrs, varRemark, varReasonID, varApplicable_For);
        }
        public int Delete_TOTForm
            (
                int varOTID,
                int varModifyByID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.Delete(varOTID, varModifyByID);
        }
        public int Insert_TLeaveForm
            (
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
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.Insert_LeaveForm(Session, varSoftwareSubComponentID, varAutomaticNumberingSystem, varEmployeeID, varTypeOfLeave, varEmailID, varPhoneno, varFromDate, varToDate, varReportingType, varEntryDate, varTotalLeave, varRemark, varSource, varIsApprove, varCreatedByID, varModifyByID, varApproveBy, out varLeaveNo);
        }
        public int Update_TLeaveForm
            (int varLeaveID,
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
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.Update_LeaveForm(varLeaveID, varTypeOfLeave, varEmailID, varPhoneno, varFromDate, varToDate, varEntryDate, varReportingType, varTotalLeave, varRemark, varIsApprove, varModifyByID, varApproveBy);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_TLeaveForm
         (string varCode,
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
            , int varOrganizationUnitID
         )
        {
            BL_HR.HR.Initialize_ClsHR_TOTForm();

            return BL_HR.HR.ClsHR_TOTForm.Search_TLeaveForm(Session, varCode, varEmployeeID, varTypeOfLeave, varEmailID, varPhoneno, varFromDate, varToDate, varReportingType, varEntryDate, varTotalLeave, varRemark, varsituationID, out returnDataSet, out returnDataAdapter,varLoginUserID,VarLoginCompanyID,varOrganizationUnitID);
        }
        public int Delete_TLeaveform
            (
                int varLeaveID
            )
        {
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.Delete_TLeaveform(varLeaveID);
        }


        public int Delete_TCompOffAdjustment
            (
                int varCompOffAdjustmentID,
                string varTransactionnumber
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Delete_TCompOff(varCompOffAdjustmentID, varTransactionnumber);
        }

        #region Employee OU Mapping

        [WebMethod]
        public int HR_MEmployeeOUMapping_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeOUMapping.Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        public DataSet HR_MEmployeeOUMapping_Search_Detail_Information
        (
           int varEmployeeID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varParentDepartmentID,
            int varParentJobID,
            int varParentGradeID,
            int varParentPositionID,
            int varParentTimeTableID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeOUMapping.Search_Detail_Information(Session, varEmployeeID, varCompanyID, varOrganizationUnitID, varWarehouseID, varParentDepartmentID, varParentJobID, varParentGradeID, varParentPositionID, varParentTimeTableID);
            return Sql_MyDataSet;
        }

        //COST CENTER

        public DataSet HR_MEmployeeCSMapping_Search_Detail_Information
  (
     int varEmployeeID,
      int varCompanyID,
      int varOrganizationUnitID,
      int varWarehouseID,
      int varParentDepartmentID,
      int varParentJobID,
      int varParentGradeID,
      int varParentPositionID,
      int varParentTimeTableID
  )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeCSMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeCSMapping.Search_Detail_Information(Session, varEmployeeID, varCompanyID, varOrganizationUnitID, varWarehouseID, varParentDepartmentID, varParentJobID, varParentGradeID, varParentPositionID, varParentTimeTableID);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public int HR_MEmployeeCSMapping_Save_Detail_Information
       (
           DataSet SQL_MyDataSet_Detail_Information
       )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeCSMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeCSMapping.Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }





        [WebMethod]
        public int HR_MEmployeeDesignationMapping_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeOUMapping.EmployeeDesignationMapping_Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public int hr_MEmployeeRejoin_Save_Detail_Information
(
            int varEmployeeRejoinID,
   int varEmployeeID,
        int varOldEmployeeID,
        string Reason
)
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeOUMapping.EmployeeRejoin_Save_Detail_Information(Session, varEmployeeRejoinID, varEmployeeID,
         varOldEmployeeID,
        Reason);
            return returnVal;
        }

        public DataSet EmployeeDesignationMapping_Search_Detail_Information
        (
           int varEmployeeID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeOUMapping.EmployeeDesignationMapping_Search_Detail_Information(Session, varEmployeeID);
            return Sql_MyDataSet;
        }

        public DataSet EmployeeRejoin_Search_Detail_Information
(
   int varEmployeeID
)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeOUMapping.EmployeeRejoin_Search_Detail_Information(Session, varEmployeeID);
            return Sql_MyDataSet;
        }



        #endregion


        #region Process Salary Transfer
        [WebMethod]
        public DataSet Search_ProcessSalaryTransfer(
          DateTime varTransferDate,
          int varProcessEmployeePaymentReceiptID,
          int varReferenceID,
          string varRemark,
          int varCreatedbyID,
          int varSituationID,
          int varLoginLanguageID,
          string vatMonth,
          int varYear
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_ProcessSalaryTransfer();
            return BL_HR.HR.ClsHR_ProcessSalaryTransfer.Get_TProcessSalaryTransfer(varTransferDate, varProcessEmployeePaymentReceiptID, varReferenceID,
                varRemark, varCreatedbyID, varSituationID, varLoginLanguageID, vatMonth, varYear);

        }


        [WebMethod]
        public DataSet Search_ProcessIncentiveTransfer(
         DateTime varTransferDate,
         int varProcessEmployeePaymentReceiptID,
         int varReferenceID,
         string varRemark,
         int varCreatedbyID,
         int varSituationID,
         int varLoginLanguageID,
         string vatMonth,
         int varYear,
         int ParenttypeID,
         int IncentivetypeID,
         DateTime Fromdate,
         DateTime Todate
           )
        {
            BL_HR.HR.InitializeHR_ClsHR_ProcessSalaryTransfer();
            return BL_HR.HR.ClsHR_ProcessSalaryTransfer.Get_TProcessIncentiveTransfer(varTransferDate, varProcessEmployeePaymentReceiptID, varReferenceID,
                varRemark, varCreatedbyID, varSituationID, varLoginLanguageID, vatMonth, varYear, ParenttypeID, IncentivetypeID, Fromdate, Todate);

        }


        public int Save_TProcessSalaryTransfer
        (System.Web.SessionState.HttpSessionState Session,
        DataSet varDataset

        )
        {
            BL_HR.HR.InitializeHR_ClsHR_ProcessSalaryTransfer();
            return BL_HR.HR.ClsHR_ProcessSalaryTransfer.Save_TProcessSalaryTransfer(Session, varDataset);
        }


        public int Save_TProcessIncentiveTransfer
        (System.Web.SessionState.HttpSessionState Session,
        DataSet varDataset

        )
        {
            BL_HR.HR.InitializeHR_ClsHR_ProcessSalaryTransfer();
            return BL_HR.HR.ClsHR_ProcessSalaryTransfer.Save_TProcessIncentiveTransfer(Session, varDataset);
        }
        #endregion

        #region  Department Mapping
        [WebMethod]
        public DataSet HR_MEmployeeDepartmentMapping_Search_Detail_Information(int varEmployeeID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Department_Search_Detail_Information(Session, varEmployeeID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int HR_MEmployeeDepartmentMapping_Save_Detail_Information(DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.Department_Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        [WebMethod]
        public int HR_MEmployee_IncentiveTemplate_Mapping_Save_Detail_Information(DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.IncentiveTemplate_Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public DataSet HR_MEmployee_IncentiveTemplate_Mapping_Search_Detail_Information(int varEmployeeID, int varLoginUserID, int VarLoginCompanyID,int varOUID)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeShiftMapping.IncentiveTemplate_Search_Detail_Information(Session, varEmployeeID,varLoginUserID,VarLoginCompanyID,varOUID);
            return Sql_MyDataSet;
        }

        #endregion

        [WebMethod]
        public int PP_MEmployee_Transfer_Insert(
            int OrgUnitCodeID,
            int EmployeeID,
            string EmployeeCode,
            string Employee,
            int DepartmentID,
            int ShiftID,
            int DesignationID,
            int EmployeeTypeID,
            int WorkLocationID,
            int AdvanceACGroupID,
            int LoanACGroupID,
            int StateID,
            int CityID,
            DataSet DataSet_transfer
            )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.PP_MEmployee_Transfer_Insert(Session,
            OrgUnitCodeID, EmployeeID, EmployeeCode, Employee, DepartmentID, ShiftID, DesignationID, EmployeeTypeID, WorkLocationID, AdvanceACGroupID,
            LoanACGroupID, StateID, CityID, DataSet_transfer);
            return returnVal;
        }


        [WebMethod]
        public int PP_MEmployeeTransferDetail_Insert(
        int OrgUnitCodeID,
        int EmployeeID,
        int DepartmentID,
        int ShiftID,
        int DesignationID,
        int EmployeeTypeID,
        int WorkLocationID,
        int AdvanceACGroupID,
        int LoanACGroupID,
        int StateID,
        int CityID,
        int varCostCenter
            ,string DatabaseName
        )
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeShiftMapping.PP_MEmployeeTransferDetail_Insert(Session,
            OrgUnitCodeID, EmployeeID, DepartmentID, ShiftID, DesignationID, EmployeeTypeID, WorkLocationID, AdvanceACGroupID,
            LoanACGroupID, StateID, CityID, varCostCenter, DatabaseName);
            return returnVal;
        }


        [WebMethod]
        public bool Check_Employee_Exists
        (
            string EmployeeCode,
            string Employee
        )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeShiftMapping();
            return BL_HR.HR.ClsHR_MEmployeeShiftMapping.Check_Employee_Exists(EmployeeCode, Employee);
        }


        [WebMethod]
        public DataSet Search_TOTForm_Bulk(DateTime varDate, byte varOTType, string varEmpCode, int varLocation, int varOUId, string varEmployeeCode_Split, int varSituationID, int varMonth, int varYear, int varLoginUserID, int VarLoginCompanyID)
        {
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.Search_TOTForm_Bulk(varDate, varOTType, varEmpCode, varLocation, varOUId, varEmployeeCode_Split, varSituationID, varMonth, varYear,varLoginUserID,VarLoginCompanyID);
        }


        [WebMethod]
        public int Save_TOTForm_Bulk(
            DateTime varDate, byte varOTType,
        bool varIsApproveRM,
        int varRMID,
        bool varIsApproveHR,
        int varHRID, bool varAutomaticNumberingSystem, int varCreatedbyID,
        DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_HR.HR.Initialize_ClsHR_TOTForm();
            return BL_HR.HR.ClsHR_TOTForm.OTBulk_Insert(Session, varDate, varOTType, varIsApproveRM, varRMID, varIsApproveHR, varHRID, varAutomaticNumberingSystem, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public DataSet Search_SalaryHold(int varEmployeeID, string varMonth, int varYear, int varOrganizationUnitID, int varLoginUserID, int VarLoginCompanyID)
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_SalaryHold(varEmployeeID, varMonth, varYear, varOrganizationUnitID,varLoginUserID,VarLoginCompanyID);
        }

        [WebMethod]
        public int Insert_SalaryHold_DetailInforamtion(System.Web.SessionState.HttpSessionState Session,
       DataSet varDataset,
      int varModifybyID
       )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Insert_SalaryHold_DetailInforamtion(Session, varDataset, varModifybyID);
        }

        public DataSet HR_TEmployeeTDS_Import_Information
          (
              string varFileType,
              string varFilePath,
               int varSSCID,
               int varAccountdefinationusagetypeID,
            int varLoginUserId, int varLoginCompanyId, int varOrganizationUnitId
          )
        {
            BL_HR.HR.Initialize_ClsHR_tTDS();

            return BL_HR.HR.ClsHR_tTDS.Import_Information(varFileType, varFilePath,
                varSSCID, varAccountdefinationusagetypeID, Session,varLoginUserId,varLoginCompanyId,varOrganizationUnitId);
        }





        [WebMethod]
        public int PerformanceBonus_Percentage_Slab_Insert
            (
                int varPayscaleID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentPayScaleID,
                byte varStatusID,
                byte varCurrencyID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varVersion,
                bool varActive,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varPayScaleCode,
                out int varPayScaleID
            )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.PerformanceBonus_Percentage_Slab_Insert(Session, varPayscaleID, varCode, varDescription, varDeactivate, varParentPayScaleID, varStatusID, varCurrencyID, varVersionNo, varEffectiveFrom, varEffectiveTo, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varVersion, varActive, SQL_MyDataSet_LanguageSetting_Information, out varPayScaleCode, out varPayScaleID);
        }
        [WebMethod]
        public int PerformanceBonus_Percentage_Slab_Update
           (
               int varPayScaleID,
               int varParentPayScaleID,
               string varCode,
               string varDescription,
               bool varDeactivate,
               byte varCurrencyID,
               DateTime varEffectiveFrom,
               DateTime varEffectiveTo,
               string varRemark,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information,
               bool varAutomaticNumberingSystem,
               bool varActive
           )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.PerformanceBonus_Percentage_Slab_Update(Session, varPayScaleID, varParentPayScaleID, varCode, varDescription, varDeactivate, varCurrencyID, varEffectiveFrom, varEffectiveTo, varRemark, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAutomaticNumberingSystem, varActive);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PerformanceBonus_Percentage_Slab_Search
            (
                byte varStatusID,
                int varParentPayScaleID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                byte varVersion,
                bool varIsLastVersion,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varRemark,
                bool varVersionWise,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {

            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.PerformanceBonus_Percentage_Slab_Search(Session, varStatusID, varParentPayScaleID, varCode, varDescription, varCurrencyID, varVersion, varIsLastVersion, varEffectiveFrom, varEffectiveTo, varRemark, varVersionWise, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PerformanceBonus_Percentage_Slab_QuickSearch
           (
                int varParentPayScaleID,
                int varPayScaleID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
           )
        {

            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.PerformanceBonus_Percentage_Slab_QuickSearch(Session, varParentPayScaleID, varPayScaleID, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public DataSet HR_MPerformanceBonus_Percentage_Slabdetail_Search_Detail_Information
            (
                int varPayScaleDetailID,
                int varPayScaleID
            )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MPayScale.HR_MPerformanceBonus_Percentage_Slabdetail_Search_Detail_Information(Session, varPayScaleDetailID, varPayScaleID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public int HR_MPerformanceBonus_Percentage_Slab_Delete
           (int varPayScaleID, int varParentPayScaleID)
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.HR_MPerformanceBonus_Percentage_Slab_Delete(varPayScaleID, varParentPayScaleID);
        }

        #region
        [WebMethod]
        public int HR_MPerformanceBonus_ExtraUnit_Rate
           (int varPayScaleID, int varParentPayScaleID)
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.HR_MPerformanceBonus_ExtraUnit_Rate_Delete(varPayScaleID, varParentPayScaleID);
        }




        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MPerformanceBonus_ExtraUnit_Rate_Search
           (
               byte varStatusID,
               int varParentPayScaleID,
               string varCode,
               string varDescription,
               byte varCurrencyID,
               byte varVersion,
               bool varIsLastVersion,
               DateTime varEffectiveFrom,
               DateTime varEffectiveTo,
               string varRemark,
               bool varVersionWise,
               bool varDeactivate,
               bool varShowAll,
               out SqlDataAdapter returnDataAdapter,
               out DataSet returnDataSet
           )
        {

            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.HR_MPerformanceBonus_ExtraUnit_Rate_Search(Session, varStatusID, varParentPayScaleID, varCode, varDescription, varCurrencyID, varVersion, varIsLastVersion, varEffectiveFrom, varEffectiveTo, varRemark, varVersionWise, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public int HR_MPerformanceBonus_ExtraUnit_Rate_Update
         (
             int varPayScaleID,
             int varParentPayScaleID,
             string varCode,
             string varDescription,
             bool varDeactivate,
             byte varCurrencyID,
             DateTime varEffectiveFrom,
             DateTime varEffectiveTo,
             string varRemark,
             DataSet SQL_MyDataSet_Detail_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information,
             bool varAutomaticNumberingSystem,
             bool varActive
         )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.HR_MPerformanceBonus_ExtraUnit_Rate_Update(Session, varPayScaleID, varParentPayScaleID, varCode, varDescription, varDeactivate, varCurrencyID, varEffectiveFrom, varEffectiveTo, varRemark, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAutomaticNumberingSystem, varActive);
        }
        [WebMethod]
        public int HR_MPerformanceBonus_ExtraUnit_Rate_Insert
                   (
                       int varPayscaleID,
                       string varCode,
                       string varDescription,
                       bool varDeactivate,
                       int varParentPayScaleID,
                       byte varStatusID,
                       byte varCurrencyID,
                       byte varVersionNo,
                       DateTime varEffectiveFrom,
                       DateTime varEffectiveTo,
                       string varRemark,
                       bool varAutomaticNumberingSystem,
                       DataSet SQL_MyDataSet_Detail_Information,
                       bool varVersion,
                       bool varActive,
                       DataSet SQL_MyDataSet_LanguageSetting_Information,
                       out string varPayScaleCode,
                       out int varPayScaleID
                   )
        {
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.HR_MPerformanceBonus_ExtraUnit_Rate_Insert(Session, varPayscaleID, varCode, varDescription, varDeactivate, varParentPayScaleID, varStatusID, varCurrencyID, varVersionNo, varEffectiveFrom, varEffectiveTo, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varVersion, varActive, SQL_MyDataSet_LanguageSetting_Information, out varPayScaleCode, out varPayScaleID);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MPerformanceBonus_ExtraUnit_Rate_QuickSearch
           (
                int varParentPayScaleID,
                int varPayScaleID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
           )
        {

            BL_HR.HR.Initialize_ClsHR_MPayScale();
            return BL_HR.HR.ClsHR_MPayScale.HR_MPerformanceBonus_ExtraUnit_Rate_QuickSearch(Session, varParentPayScaleID, varPayScaleID, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet HR_MPerformanceBonus_ExtraUnit_Rate_Search_Detail_Information
           (
               int varPayScaleDetailID,
               int varPayScaleID
           )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MPayScale();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MPayScale.HR_MPerformanceBonus_ExtraUnit_Rate_Search_Detail_Information(Session, varPayScaleDetailID, varPayScaleID);
            return Sql_MyDataSet;
        }
        #endregion

        #region HR_TAbsentAdjustment  
        // add by rupesh 11 july 2019
        [WebMethod]
        public int Save_AbsentAdjustment_Information(System.Web.SessionState.HttpSessionState Session,
          DataSet varDataset,
          int varModifybyID
          )
        {
            BL_HR.HR.Initialize_ClsHR_TAbsentAdjustment();
            return BL_HR.HR.ClsHR_TAbsentAdjustment.Save_AbsentAdjustment_Information(Session, varDataset, varModifybyID);
        }
        [WebMethod]
        public DataSet Search_Absent_Adjus(
           int varEmployeeID,
           string varMonth,
           int varYear,
           int varOrganizationUnitID,
           DateTime Date, int AttendanceType
            , int varLoginUserID
            , int VarLoginCompanyID
           )
        {
            BL_HR.HR.Initialize_ClsHR_TAbsentAdjustment();
            return BL_HR.HR.ClsHR_TAbsentAdjustment.Search_Absent_Adjus(varEmployeeID, varMonth,
            varYear, varOrganizationUnitID, Date, AttendanceType,varLoginUserID,VarLoginCompanyID);
        }
        #endregion

        #region HR_TPointsAdjustment_WithOutProcess
        [WebMethod]
        public int Save_PointsAdjustment_WithOutProcess_Information(System.Web.SessionState.HttpSessionState Session,
        DataSet varDataset,
        int varModifybyID
        )
        {
            BL_HR.HR.Initialize_ClsHR_TPointsAdjustment_WithOutProcess();
            return BL_HR.HR.ClsHR_TPointsAdjustment_WithOutProcess.Save_PointsAdjustment_WithOutProcess_Information(Session, varDataset, varModifybyID);
        }

        [WebMethod]
        public int Save_PointsAdjustment_WithProcess_Information(System.Web.SessionState.HttpSessionState Session,
        DataSet varDataset,
        int varModifybyID
        )
        {
            BL_HR.HR.Initialize_ClsHR_TPointsAdjustment_WithOutProcess();
            return BL_HR.HR.ClsHR_TPointsAdjustment_WithOutProcess.Save_PointsAdjustment_WithProcess_Information(Session, varDataset, varModifybyID);
        }

        [WebMethod]
        public DataSet Search_TPointsAdjustment_WithOutProcess(
          string varType,
          DateTime varDate
          )
        {
            BL_HR.HR.Initialize_ClsHR_TPointsAdjustment_WithOutProcess();
            return BL_HR.HR.ClsHR_TPointsAdjustment_WithOutProcess.Search_PointsAdjustment_WithOutProcess(varType, varDate);
        }

        [WebMethod]
        public DataSet Search_TPointsAdjustment_WithProcess(
         string varType,
         DateTime varDate
         )
        {
            BL_HR.HR.Initialize_ClsHR_TPointsAdjustment_WithOutProcess();
            return BL_HR.HR.ClsHR_TPointsAdjustment_WithOutProcess.Search_PointsAdjustment_WithProcess(varType, varDate);
        }

        [WebMethod]
        public DataSet Get_Bonus
(
  int varEmployeeID,
   int varCalendarID,
   int varTypeID, string varMonth, int varYear, int varLoginUserID, int VarLoginCompanyID,int OUID
)
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeIncrement.Get_Bonus(Session, varEmployeeID, varCalendarID, varTypeID,
                 varMonth, varYear,varLoginUserID,VarLoginCompanyID,OUID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Bonus_salary_Update(DataSet SQL_MyDataSet_Detail_Information, int varType)
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            returnVal = BL_HR.HR.ClsHR_MEmployeeIncrement.Bonus_salary_Update(Session, SQL_MyDataSet_Detail_Information, varType);
            return returnVal;
        }

        [WebMethod]
        public DataSet Gratuity_Import(
           string varFileType,
           string varFilePath, int varCalendarID,
            int varLoginUserId, int varLoginCompanyId, int varOrganizationUnitId
           )
        {
            BL_HR.HR.Initialize_ClsHR_MEmployeeIncrement();
            return BL_HR.HR.ClsHR_MEmployeeIncrement.Gratuity_Import(varFileType, varFilePath, varCalendarID,varLoginUserId,varLoginCompanyId,varOrganizationUnitId);

        }

        #endregion


        [WebMethod]
        public int EmployeeConfiguration(int varConfigurationID, int varEmployeeID, int varDeliveryZoneID, string varTechOrNonTech,
            string varTargetOrNotTarget,string varSaturdayOff, int varSalesLevelID)
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeOUMapping.EmployeeConfiguration(Session, varConfigurationID, varEmployeeID, varDeliveryZoneID, varTechOrNonTech, varTargetOrNotTarget, varSaturdayOff, varSalesLevelID);
            return returnVal;
        }

        public int HR_Insert_EmployeeLeave(int varYear, string varMonth, bool varIsManualInsert, string varEmployeeCode,string varRemark)
        {
            int returnVal;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            returnVal = BL_HR.HR.ClsHR_MEmployeeOUMapping.EmployeeLeave(Session, varYear, varMonth, varIsManualInsert, varEmployeeCode, varRemark);
            return returnVal;
        }


        public DataSet Employee_Config
        (
        int varEmployeeID
        )
        {
            DataSet Sql_MyDataSet;
            BL_HR.HR.Initialize_ClsHR_MEmployeeOUMapping();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MEmployeeOUMapping.Employee_Config(Session, varEmployeeID);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public int List_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int ParentIncentiveTemplateID,
                int varIncentiveTypeID,
                string varCode,
                string varDescription,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varModifyByID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varAuthorize, byte varStatusID, byte varVersionno
            )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Update(Session, varIncentiveTypeID, ParentIncentiveTemplateID, varIncentiveTypeID, varCode, varDescription, varEffectiveFrom, varEffectiveTo, varModifyByID, varRemark, varAutomaticNumberingSystem,
                SQL_MyDataSet_Detail_Information, varAuthorize, varStatusID, varVersionno);

        }


        [WebMethod]
        public int Incentive_Insert
           (
               BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,

               int varParentPriceList,
               byte varStatusID,
               int varIncentiveTypeID,
               string varCode,
               string varDescription,
               byte varVersionno,
               DateTime varEffectiveFrom,
               DateTime varEffectiveTo,
               int varCreatedbyID,
               int varModifyByID,
               string varRemark,
               DataSet SQL_MyDataSet_Detail_Information,
              out int varIncentiveID, bool varAmend, bool varAuthorize
           )
        {

            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Insert(Session, (short)varSoftwareSubComponentID, varParentPriceList, varStatusID,
             varIncentiveTypeID, varCode, varDescription, varVersionno, varEffectiveFrom, varEffectiveTo,
            varCreatedbyID, varModifyByID, varRemark, SQL_MyDataSet_Detail_Information, out varIncentiveID, varAmend, varAuthorize);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Incentive_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,

                byte varStatusID,
                byte varIncentiveTypeID,
                string varCode,
                string varDescription,
                byte varVersionNo,

                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varVersionWise,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Search((short)varSoftwareSubcomponentID,
             varStatusID, varIncentiveTypeID, varCode, varDescription,
            varVersionNo, varEffectiveFrom, varEffectiveTo, varVersionWise, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Search_Detail_Information
           (
              int varIncentiveTemplateID)
        {
            DataSet Sql_MyDataSet;
            //BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            Sql_MyDataSet = BL_HR.HR.ClsHR_MIncentive_Template.Search_Detail_Information(varIncentiveTemplateID);
            return Sql_MyDataSet;
        }

        #region  verify incentive

        [WebMethod]
        public DataSet Search_Verify_Incentive_GetDetail(

               int varIncentiveTypeParentID,
               int varIncentiveTypeID,
               int varOrganizationUnitID,
               int varEmployeeID,
               DateTime varFromDate,
               DateTime varToDate,
               int varSituationID, int varLoginUserID
            , int VarLoginCompanyID,int varOUID
           )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Search_Verify_Incentive_GetDetail(
                  varIncentiveTypeParentID,
                 varIncentiveTypeID,
                 varOrganizationUnitID,
                 varEmployeeID,
                 varFromDate,
                 varToDate,
                 varSituationID,varLoginUserID,VarLoginCompanyID,varOUID);
        }

        [WebMethod]
        public int Save_Verify_Incentive(

             DataSet SQL_MyDataSet_Detail_Information,
                int varIncentiveTypeParentID,
               int varIncentiveTypeID,
               int varLoginUserID,
                int varSituationID,
                DateTime varFromDate,
             DateTime varToDate
          )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Save_Verify_Incentive(Session, SQL_MyDataSet_Detail_Information,
                 varIncentiveTypeParentID,
                 varIncentiveTypeID,
                 varLoginUserID,
                 varSituationID, varFromDate, varToDate);
        }
        #endregion

        #region    incentive Payment

        [WebMethod]
        public DataSet Search_Payment_Incentive_GetDetail(

               int varIncentiveTypeParentID,
               int varIncentiveTypeID,
               int varOrganizationUnitID,
               int varEmployeeID,
               DateTime varFromDate,
               DateTime varToDate,
               int varSituationID,
                 int varEmployeeIncentivePaymentID,
               int varReferenceID, int varLoginUserID
            , int VarLoginCompanyID
           )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Search_Payment_Incentive_GetDetail(
                  varIncentiveTypeParentID,
                 varIncentiveTypeID,
                 varOrganizationUnitID,
                 varEmployeeID,
                 varFromDate,
                 varToDate,
                 varSituationID, varEmployeeIncentivePaymentID, varReferenceID,varLoginUserID,VarLoginCompanyID);
        }

        [WebMethod]
        public int Save_Payment_Incentive(
                int varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                DataSet SQL_MyDataSet_Detail_Information,
                int varIncentiveTypeParentID,
                int varIncentiveTypeID,
                int varLoginUserID,
                int varSituationID,
                DateTime varFromDate,
                DateTime varToDate,

                out string varProcessEmployeePaymentReceiptTransactionNumber,
                out int varProcessEmployeePaymentReceiptID,
                out int varProcessEmployeePaymentReceiptReferenceID
          )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Save_Payment_Incentive(Session,
                varSoftwareSubComponentID,
                  varOrganizationUnitID,
                  varStatusID,
                  varNumberingsystemID,
                  varTransactionNumber,
                  varTransactionDate,
                  varReferenceEntryNumber,
                  varEntryDate,
                  varAmount,
                  varRemark,
                  varAutomaticNumberingSystem,
                  varAuthorize,
                  varPaymentReceiptRouteID,
                  varPaymentReceiptModeID,
                  varBankDetailID,
                  varCashDetailID,
                  varInstrumentNumber,
                  varInstrumentDate,
                  varCurrencyID,
                  varExchangeRate,
                  SQL_MyDataSet_Detail_Information,
                  varIncentiveTypeParentID,
                  varIncentiveTypeID,
                  varLoginUserID,
                  varSituationID,
                  varFromDate,
                  varToDate,
                out varProcessEmployeePaymentReceiptTransactionNumber,
                out varProcessEmployeePaymentReceiptID,
                out varProcessEmployeePaymentReceiptReferenceID);
        }



        [WebMethod]
        public int Update_Payment_Incentive(
                int varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                DataSet SQL_MyDataSet_Detail_Information,
                int varIncentiveTypeParentID,
                int varIncentiveTypeID,
                int varLoginUserID,
                int varSituationID,
                DateTime varFromDate,
                DateTime varToDate,

                 int varProcessEmployeePaymentReceiptID,
                 int varProcessEmployeePaymentReceiptReferenceID
          )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Update_Payment_Incentive(Session,
                varSoftwareSubComponentID,
                  varOrganizationUnitID,
                  varStatusID,
                  varNumberingsystemID,
                  varTransactionNumber,
                  varTransactionDate,
                  varReferenceEntryNumber,
                  varEntryDate,
                  varAmount,
                  varRemark,
                  varAutomaticNumberingSystem,
                  varAuthorize,
                  varPaymentReceiptRouteID,
                  varPaymentReceiptModeID,
                  varBankDetailID,
                  varCashDetailID,
                  varInstrumentNumber,
                  varInstrumentDate,
                  varCurrencyID,
                  varExchangeRate,
                  SQL_MyDataSet_Detail_Information,
                  varIncentiveTypeParentID,
                  varIncentiveTypeID,
                  varLoginUserID,
                  varSituationID,
                  varFromDate,
                  varToDate,

                 varProcessEmployeePaymentReceiptID,
                 varProcessEmployeePaymentReceiptReferenceID);
        }
        #endregion

        #region  Adhoc incentive

        [WebMethod]
        public DataSet Search_Adhoc_Incentive_GetDetail(

               int varIncentiveTypeParentID,
               int varIncentiveTypeID,
               int varEmployeeID,
               DateTime varFromDate,
               DateTime varToDate
            , int varLoginUserID
            , int VarLoginCompanyID,int varOUID
           )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Search_Adhoc_Incentive_GetDetail(
                  varIncentiveTypeParentID,
                 varIncentiveTypeID,
                 varEmployeeID,
                 varFromDate,
                 varToDate,varLoginUserID,VarLoginCompanyID,varOUID);
        }

        [WebMethod]
        public int Save_Adhoc_Incentive(

             DataSet SQL_MyDataSet_Detail_Information,
               int varLoginUserID
          )
        {
            BL_HR.HR.Initialize_ClsHR_MIncentive_Template();
            return BL_HR.HR.ClsHR_MIncentive_Template.Save_Adhoc_Incentive(Session, SQL_MyDataSet_Detail_Information,
                 varLoginUserID);
        }
        #endregion


        #region CfOtAndLeaveAdjustment
        [WebMethod]
        public int Save_CfOtAndLeaveAdjustment(System.Web.SessionState.HttpSessionState Session,
           DataSet varDataset,
           int varTypeID,
           int varModifybyID,
            int varAttendanceTypeID
           )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Save_CfOtAndLeaveAdjustment(Session, varDataset, varTypeID, varModifybyID, varAttendanceTypeID);
        }

        [WebMethod]
        public DataSet Search_CfOtAndLeaveAdjustment(
            int varEmployeeID,
            int varOrganizationUnitID,
            int varYear,
            string varMonth,
            int varTypeID,
            int varAttendanceTypeID
            )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Search_CfOtAndLeaveAdjustment(varEmployeeID, varOrganizationUnitID,
            varYear, varMonth, varTypeID, varAttendanceTypeID);
        }

        [WebMethod]
        public DataSet Get_CfOtAndLeaveAdjustment_Balance(
           int varEmployeeID,
           int varTypeID,
           int varAttendanceTypeID,
           int varSituationID
           )
        {
            BL_HR.HR.InitializeHR_ClsHR_Edit_Attendance();
            return BL_HR.HR.ClsHR_Edit_Attendance.Get_CfOtAndLeaveAdjustment_Balance(varEmployeeID, varTypeID, varAttendanceTypeID, varSituationID);
        }
        #endregion

    }
}