using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_hr_HR : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Admin objWS_Admin;

        const byte pconstDataSet_Table_Employee_EmployeeEarning = 0;
        const byte pconstDataSet_Table_Employee_EmployeeEarning_Detail = 0;

        const byte pconstDataSet_Table_EmployeeEarningAccount = 0;
        const byte pconstDataSet_Table_EmployeeEarningAccount_Detail = 0;

        const byte pconstDataSet_Table_Employee_EmployeeDeduction = 0;
        const byte pconstDataSet_Table_Employee_EmployeeDeduction_Detail = 0;

        const byte pconstDataSet_Table_EmployeeDeductionAccount = 0;
        const byte pconstDataSet_Table_EmployeeDeductionAccount_Detail = 0;

        const byte pconstDataSet_Table_Employee_EmployeeAttendance_PaySlip = 0;
        const byte pconstDataSet_Table_Employee_EmployeeAttendance_PaySlip_Detail = 0;

        const byte pconstDataSet_Table_PayScale = 0;
        const byte pconstDataSet_Table_PayScale_Detail = 0;

        const byte pconstDataSet_Table_Identification = 0;
        const byte pconstDataSet_Table_Identification_Detail = 0;

        const string pconst_grdEmployeeInformation_EmployeeEarning_Select = "Select";
        const string pconst_grdEmployeeInformation_EmployeeEarning_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeInformation_EmployeeEarning_EmployeeCode = "Code";
        const string pconst_grdEmployeeInformation_EmployeeEarning_Employee = "Description";
        const string pconst_grdEmployeeInformation_EmployeeEarning_Employee1 = "Description1";

        const int pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_Select = 0;
        const int pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_EmployeeID = 1;
        const int pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_EmployeeCode = 2;
        const int pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_Employee = 3;
        const int pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_Employee1 = 4;

        const string pconst_grdEmployeeEarningAccountInformation_Select = "Select";
        const string pconst_grdEmployeeEarningAccountInformation_EmployeeEarningAccountDefinationID = "EmployeeEarningAccountDefinationID";
        const string pconst_grdEmployeeEarningAccountInformation_EmployeeEarningAccountCode = "Code";
        const string pconst_grdEmployeeEarningAccountInformation_EmployeeEarningAccount = "Description";
        const string pconst_grdEmployeeEarningAccountInformation_EmployeeEarningAccount1 = "Description1";

        //PayScale
        const int pconst_grdPayScale_ColIndex_Select = 0;
        const int pconst_grdPayScale_ColIndex_PayScaleID = 1;
        const int pconst_grdPayScale_ColIndex_PayScaleCode = 2;
        const int pconst_grdPayScale_ColIndex_PayScale = 3;
        const int pconst_grdPayScale_ColIndex_PayScale1 = 4;

        const string pconst_grdPayScale_Select = "Select";
        const string pconst_grdPayScale_ParentPayScaleID = "ParentPayScaleID";
        const string pconst_grdPayScale_PayScaleCode = "Code";
        const string pconst_grdPayScale_PayScale = "Description";
        const string pconst_grdPayScale_PayScale1 = "Description1";
        //PayScale

        const int pconst_grdEmployeeEarningAccountInformation_ColIndex_Select = 0;
        const int pconst_grdEmployeeEarningAccountInformation_ColIndex_EmployeeEarningAccountDefinationID = 1;
        const int pconst_grdEmployeeEarningAccountInformation_ColIndex_EmployeeEarningAccountCode = 2;
        const int pconst_grdEmployeeEarningAccountInformation_ColIndex_EmployeeEarningAccount = 3;
        const int pconst_grdEmployeeEarningAccountInformation_ColIndex_EmployeeEarningAccount1 = 4;

        const string pconst_grdEmployeeInformation_EmployeeDeduction_Select = "Select";
        const string pconst_grdEmployeeInformation_EmployeeDeduction_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeInformation_EmployeeDeduction_EmployeeCode = "Code";
        const string pconst_grdEmployeeInformation_EmployeeDeduction_Employee = "Description";
        const string pconst_grdEmployeeInformation_EmployeeDeduction_Employee1 = "Description1";

        const int pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_Select = 0;
        const int pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_EmployeeID = 1;
        const int pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_EmployeeCode = 2;
        const int pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_Employee = 3;
        const int pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_Employee1 = 4;

        const string pconst_grdEmployeeDeductionAccountInformation_Select = "Select";
        const string pconst_grdEmployeeDeductionAccountInformation_EmployeeDeductionAccountDefinationID = "EmployeeDeductionAccountDefinationID";
        const string pconst_grdEmployeeDeductionAccountInformation_EmployeeDeductionAccountCode = "Code";
        const string pconst_grdEmployeeDeductionAccountInformation_EmployeeDeductionAccount = "Description";
        const string pconst_grdEmployeeDeductionAccountInformation_EmployeeDeductionAccount1 = "Description1";

        const int pconst_grdEmployeeDeductionAccountInformation_ColIndex_Select = 0;
        const int pconst_grdEmployeeDeductionAccountInformation_ColIndex_EmployeeDeductionAccountDefinationID = 1;
        const int pconst_grdEmployeeDeductionAccountInformation_ColIndex_EmployeeDeductionAccountCode = 2;
        const int pconst_grdEmployeeDeductionAccountInformation_ColIndex_EmployeeDeductionAccount = 3;
        const int pconst_grdEmployeeDeductionAccountInformation_ColIndex_EmployeeDeductionAccount1 = 4;

        const string pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_Select = "Select";
        const string pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_EmployeeCode = "Code";
        const string pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_Employee = "Description";
        const string pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_Employee1 = "Description1";

        const int pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_Select = 0;
        const int pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_EmployeeID = 1;
        const int pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_EmployeeCode = 2;
        const int pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_Employee = 3;
        const int pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_Employee1 = 4;

        const string pconst_grdIdentificationInformation_Select = "Select";
        const string pconst_grdIdentificationInformation_IdentificationID = "UserDefineTypeID";
        const string pconst_grdIdentificationInformation_IdentificationCode = "Code";
        const string pconst_grdIdentificationInformation_Identification = "Description";
        const string pconst_grdIdentificationInformation_Identification1 = "Description1";

        const int pconst_grdIdentificationInformation_ColIndex_Select = 0;
        const int pconst_grdIdentificationInformation_ColIndex_IdentificationID = 1;
        const int pconst_grdIdentificationInformation_ColIndex_IdentificationCode = 2;
        const int pconst_grdIdentificationInformation_ColIndex_Identification = 3;
        const int pconst_grdIdentificationInformation_ColIndex_Identification1 = 4;

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode, txtPositionCode.ID, imgbtnPosition.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale, txtPayScaleCode, txtPayScaleCode.ID, imgbtnPayScale.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale, txtPayScaleCodeWithSelectionType, txtPayScaleCodeWithSelectionType.ID, imgbtnPayScaleWithSelectionType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode, txtJobCode.ID, imgbtnJob.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartment.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCodePosition, txtJobCodePosition.ID, imgbtnJobPosition.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCodePosition, txtDepartmentCodePosition.ID, imgbtnDepartmentPosition.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentPosition.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");



            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode_EmployeeEarning, txtEmployeeCode_EmployeeEarning.ID, imgbtnEmployeeCode_EmployeeEarning.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode_EmployeeDeduction, txtEmployeeCode_EmployeeDeduction.ID, imgbtnEmployeeCode_EmployeeDeduction.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode_EmployeeAttendance_PaySlip, txtEmployeeCode_EmployeeAttendance_PaySlip.ID, imgbtnEmployeeCode_EmployeeAttendance_PaySlip.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode_EmployeeLeaveStatement, txtEmployeeCode_EmployeeLeaveStatement.ID, imgbtnEmployeeCode_EmployeeLeaveStatement.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail, txtCalendarPeriodCode, txtCalendarPeriodCode.ID, imgbtnCalendarPeriodCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtIdentificationCode, txtIdentificationCode.ID, imgbtnIdentificationCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode, txtGradeCode.ID, imgbtnGrade.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeEarningAccountDefination, txtEmployeeEarningAccountCode, txtEmployeeEarningAccountCode.ID, imgbtnEmployeeEarningAccountCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, txtEmployeeDeductionAccountCode, txtEmployeeDeductionAccountCode.ID, imgbtnEmployeeDeductionAccountCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtJobLevelCode, txtJobLevelCode.ID, imgbtnJobLevelCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobLevel);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtJobClassificationCode, txtJobClassificationCode.ID, imgbtnJobClassificationCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobClassification);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartOfAccountCode, txtChartOfAccountCode.ID, imgbtnChartOfAccount.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtQualificationCode, txtQualificationCode.ID, imgbtnQualification.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtSalaryHeadCode, txtSalaryHeadCode.ID, imgbtnSalaryHead.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtESSalaryHeadCode, txtESSalaryHeadCode.ID, imgbtnESSalaryHead.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MTimeTable, txtTimeTableCode, txtTimeTableCode.ID, imgbtnTimeTable.ID, "", 0, "");
        }

        #endregion

        #region Fill Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReport, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwaresubcomponent_usage_user_wise, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.HR_Reports), objLogin_Information.RoleTypeID, objLogin_Information.LoginRoleID, objLogin_Information.LoginUserID, false, true);
            BL_Common.Form_Common_Method.Fill_TreeView(Session, (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport"), BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwaresubcomponent_usage_user_wise, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.HR_Reports), objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginRoleID, objLogin_Information.LoginUserID, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNatureOfBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_NatureOfBusiness, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, objLogin_Information.LoginLanguageID, true);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeEmployeeEarningAccount, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeEmployee_EmployeeEarning, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeEmployeeDeductionAccount, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypePayScale, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeEmployee_EmployeeDeduction, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeDocumentExpiry, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBondDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNoticeDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbnationality, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Country, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAsymmetricAttendanceType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_AsymmetricAttendanceType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAsymmetricAttendanceType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_attendancetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTimeInTimeOut, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TimeInTimeOut, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            //Positon//BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition), objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentstatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaint), objLogin_Information.LoginLanguageID, false);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentstatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Grade), objLogin_Information.LoginLanguageID, false);
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvReport.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvEmployeeCode_EmployeeEarning.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvEmployeeEarningAccountCode.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvEmployeeCode_EmployeeDeduction.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvEmployeeDeductionAccountCode.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEmployeeCode_EmployeeAttendance_PaySlip.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvEmployeeCode_EmployeeLeaveStatement.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvLeaveDate.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvIdentificationCode.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvFromMonth.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                //cvFromToDate.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvPayScale.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvExEmployeeInfo.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvAsOnDate.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvAccountGroup.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvReportType.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                rqfvChartOfAccount.ErrorMessage = (Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Panel_Default_Visibility

        protected void Set_Panel_Default_Visibility()
        {
            pnlSearchCriteria.Visible = false;
            pnlEmployeeSalary.Visible = false;
            pnlnationalityQualification.Visible = false;
            pnlEmployeeLeaveStatement.Visible = false;
            pnlEmployeeEarning.Visible = false;
            pnlEmployeeDeduction.Visible = false;
            pnlEmployeeAttendance_PaySlip.Visible = false;
            pnlEmployeeLeaveStatement.Visible = false;
            pnlDocumentExpiry.Visible = false;
            pnlLanguage.Visible = false;
            pnlDuration.Visible = false;
            pnlFromMonth.Visible = false;
            pnlIncludeZeroBalanceInformation.Visible = false;
            pnlIncludePayslipdetail.Visible = false;
            pnlIndividualPages.Visible = false;
            pnlDisplayOnlyAsymmetrical.Visible = false;
            pnlAsOnDate.Visible = false;
            pnlCurrency.Visible = false;
            pnlPayScale.Visible = false;
            pnlDocumentstatus.Visible = false;
            //pnlJobClassification.Visible = false;
            pnlJobLevel.Visible = false;
            //pnlSalaryHead.Visible = false;
            //pnlTimeTable.Visible = false;
            pnlPayScaleWithSelectionType.Visible = false;
            //pnlNoticePeriod.Visible = false;
            pnlBond.Visible = false;
            pnlIncludeSaleRelatedInfo.Visible = false;
            //pnlSecurityDeposit.Visible = false;
            pnlJobDepartment.Visible = false;
            pnlExEmployeeInfo.Visible = false;
            pnlEmployeeProfile.Visible = false;
            pnlPrintAsPerSystemConfig.Visible = false;
            pnlDisplayAsPerSalaryStructure.Visible = false;
            pnlAccountGroupInfo.Visible = false;
            pnlReportType.Visible = false;
        }

        #endregion

        #region Employee Earning(Grid)

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Employee_EmployeeEarning(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeInformation_EmployeeEarning);
                    Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning.Copy();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    if (pnlDuration.Visible == true)
                    {
                        SearchResult = objWS_HR.HR_MEmployee_Report_QuickSearch(0, 0, 0, 0, 0, "", 0, 0, Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning, out SQL_My_DataAdapter);
                    }
                    else
                    {
                        SearchResult = objWS_HR.HR_MEmployee_Report_QuickSearch(0, 0, 0, 0, 0, "", 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning, out SQL_My_DataAdapter);
                    }
                    Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning = null;
            }
            return returnVal;
        }

        private void Set_Grid_Value_From_DataSet_Employee_EmployeeEarning(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Employee_EmployeeEarning(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeInformation_EmployeeEarning.DataSource = (Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Employee_EmployeeEarning_Detail];
                    grdEmployeeInformation_EmployeeEarning.DataBind();
                    ViewState["grdEmployeeInformation_EmployeeEarning_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_EmployeeEarningAccount(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_EmployeeEarningAccount = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_EmployeeEarningAccount = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeEarningAccountInformation);
                    Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_EmployeeEarningAccount.Copy();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.FI_ACC_MEmployeeEarningAccountDefination_QuickSearch(0, "", false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out SQL_MyDataSet_Detail_Information_EmployeeEarningAccount, out SQL_My_DataAdapter);
                    Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_EmployeeEarningAccount;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_EmployeeEarningAccount = null;
            }
            return returnVal;
        }

        private void Set_Grid_Value_From_DataSet_EmployeeEarningAccount(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_EmployeeEarningAccount(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeEarningAccountInformation.DataSource = (Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_EmployeeEarningAccount_Detail];
                    grdEmployeeEarningAccountInformation.DataBind();
                    ViewState["grdEmployeeEarningAccountInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Employee Deduction(Grid)

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Employee_EmployeeDeduction(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeInformation_EmployeeDeduction);
                    Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction.Copy();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    if (pnlDuration.Visible == true)
                    {
                        SearchResult = objWS_HR.HR_MEmployee_Report_QuickSearch(0, 0, 0, 0, 0, "", 0, 0, Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction, out SQL_My_DataAdapter);
                    }
                    else
                    {
                        SearchResult = objWS_HR.HR_MEmployee_Report_QuickSearch(0, 0, 0, 0, 0, "", 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction, out SQL_My_DataAdapter);
                    }
                    Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction;

                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = null;
            }
            return returnVal;
        }

        private void Set_Grid_Value_From_DataSet_Employee_EmployeeDeduction(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Employee_EmployeeDeduction(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeInformation_EmployeeDeduction.DataSource = (Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Employee_EmployeeDeduction_Detail];
                    grdEmployeeInformation_EmployeeDeduction.DataBind();
                    ViewState["grdEmployeeInformation_EmployeeDeduction_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_EmployeeDeductionAccount(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeDeductionAccountInformation);
                    Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount.Copy();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.FI_ACC_MEmployeeDeductionAccountDefination_QuickSearch(0, "", Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount, out SQL_My_DataAdapter);
                    Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount = null;
            }
            return returnVal;
        }

        private void Set_Grid_Value_From_DataSet_EmployeeDeductionAccount(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_EmployeeDeductionAccount(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeDeductionAccountInformation.DataSource = (Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_EmployeeDeductionAccount_Detail];
                    grdEmployeeDeductionAccountInformation.DataBind();
                    ViewState["grdEmployeeDeductionAccountInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Employee Attendance And PaySlip(Grid)

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Employee_EmployeeAttendance_PaySlip(bool varFromPageLoad)
        {
            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeInformation_EmployeeAttendance_PaySlip);
                    Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip.Copy();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeSalaryInformation))
                    {
                        SearchResult = objWS_HR.HR_MEmployee_Report_QuickSearch(0, 0, 0, 0, 0, "", 0, 0, objLogin_Information.NullDate, Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)),
                            Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip, out SQL_My_DataAdapter);
                    }
                    else if (pnlDuration.Visible == true)
                    {
                        SearchResult = objWS_HR.HR_MEmployee_Report_QuickSearch(0, 0, 0, 0, 0, "", 0, 0, Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                            Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip, out SQL_My_DataAdapter);
                    }
                    else
                    {
                        SearchResult = objWS_HR.HR_MEmployee_Report_QuickSearch(0, 0, 0, 0, 0, "", 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip, out SQL_My_DataAdapter);
                    }
                    Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip;

                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip = null;
            }
            return returnVal;
        }

        private void Set_Grid_Value_From_DataSet_Employee_EmployeeAttendance_PaySlip(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Employee_EmployeeAttendance_PaySlip(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeInformation_EmployeeAttendance_PaySlip.DataSource = (Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Employee_EmployeeAttendance_PaySlip_Detail];
                    grdEmployeeInformation_EmployeeAttendance_PaySlip.DataBind();
                    ViewState["grdEmployeeInformation_EmployeeAttendance_PaySlip_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region PayScale(Grid)

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_PayScale(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_PayScale = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_PayScale = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPayScale);
                    Session["HR_MPayScale_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_PayScale.Copy();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    //SearchResult = objWS_HR.HR_MEmployee_QuickSearch(0, 0, 0, 0, 0, "", 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_PayScale, out SQL_My_DataAdapter);
                    SearchResult = objWS_HR.HR_MPayScale_QuickSearch(0, 0, "", false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_PayScale, out SQL_My_DataAdapter);
                    Session["HR_MPayScale_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_PayScale;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_PayScale = null;
            }
            return returnVal;
        }

        private void Set_Grid_Value_From_DataSet_PayScale(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_PayScale(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPayScale.DataSource = (Session["HR_MPayScale_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayScale_Detail];
                    grdPayScale.DataBind();
                    ViewState["grdPayScale_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Document Expiry (Grid)

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_DocumentExpiry(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Identification = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_Identification = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdIdentificationInformation);
                    Session["Admin_MIdentification_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Identification.Copy();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification, "", false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out SQL_My_DataAdapter, out SQL_MyDataSet_Detail_Information_Identification);
                    Session["Admin_MIdentification_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Identification;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Identification = null;
            }
            return returnVal;
        }

        private void Set_Grid_Value_From_DataSet_DocumentExpiry(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_DocumentExpiry(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdIdentificationInformation.DataSource = (Session["Admin_MIdentification_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Identification_Detail];
                    grdIdentificationInformation.DataBind();
                    ViewState["grdIdentificationInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region ajxmngr_AjaxRequest

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #endregion

        #region Set_Default_Values_To_Controls

        protected void Set_Default_Values_To_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
            cmbSelectionTypePayScale.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeEmployee_EmployeeEarning.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeEmployee_EmployeeDeduction.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeEmployeeEarningAccount.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeEmployeeDeductionAccount.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeDocumentExpiry.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbLanguage.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            dtpLeaveDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpLeaveDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            DisplayOnlyAsymmetrical_Change();
            cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Report = new WS_DentaSoft.WS_Reports();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_Report.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports);
                    Session["RPT_HR_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmhrHR);
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Panel_Default_Visibility();
                    Set_Default_Values_To_Controls();

                    Set_Duration_Default_Value();
                    Set_Duration_Information(true);

                    //Set_Validator_Error_Message();

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdEmployeeEarningAccountInformation.Columns[pconst_grdEmployeeEarningAccountInformation_ColIndex_EmployeeEarningAccount1].Visible = true;
                            grdEmployeeDeductionAccountInformation.Columns[pconst_grdEmployeeDeductionAccountInformation_ColIndex_EmployeeDeductionAccount1].Visible = true;
                            grdEmployeeInformation_EmployeeDeduction.Columns[pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_Employee1].Visible = true;
                            grdEmployeeInformation_EmployeeEarning.Columns[pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_Employee1].Visible = true;
                            grdEmployeeInformation_EmployeeAttendance_PaySlip.Columns[pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_Employee1].Visible = true;
                            grdPayScale.Columns[pconst_grdPayScale_ColIndex_PayScale1].Visible = true;
                            grdIdentificationInformation.Columns[pconst_grdIdentificationInformation_ColIndex_Identification1].Visible = true;
                        }
                        else
                        {
                            grdEmployeeEarningAccountInformation.Columns[pconst_grdEmployeeEarningAccountInformation_ColIndex_EmployeeEarningAccount1].Visible = false;
                            grdEmployeeDeductionAccountInformation.Columns[pconst_grdEmployeeDeductionAccountInformation_ColIndex_EmployeeDeductionAccount1].Visible = false;
                            grdEmployeeInformation_EmployeeDeduction.Columns[pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_Employee1].Visible = false;
                            grdEmployeeInformation_EmployeeEarning.Columns[pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_Employee1].Visible = false;
                            grdEmployeeInformation_EmployeeAttendance_PaySlip.Columns[pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_Employee1].Visible = false;
                            grdPayScale.Columns[pconst_grdPayScale_ColIndex_PayScale1].Visible = false;
                            grdIdentificationInformation.Columns[pconst_grdIdentificationInformation_ColIndex_Identification1].Visible = false;
                        }
                    }
                    else
                    {
                        //grdEmployeeEarningAccountInformation.Columns[pconst_grdEmployeeEarningAccountInformation_ColIndex_EmployeeEarningAccountCode].Visible = false;
                        //grdEmployeeDeductionAccountInformation.Columns[pconst_grdEmployeeDeductionAccountInformation_ColIndex_EmployeeDeductionAccountCode].Visible = false;
                        //grdEmployeeInformation_EmployeeDeduction.Columns[pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_EmployeeCode].Visible = false;
                        //grdEmployeeInformation_EmployeeEarning.Columns[pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_EmployeeCode].Visible = false;
                        //grdEmployeeInformation_EmployeeAttendance_PaySlip.Columns[pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_EmployeeCode].Visible = false;
                        //grdIdentificationInformation.Columns[pconst_grdIdentificationInformation_ColIndex_IdentificationCode].Visible = false;

                        grdEmployeeEarningAccountInformation.Columns[pconst_grdEmployeeEarningAccountInformation_ColIndex_EmployeeEarningAccount1].Visible = false;
                        grdEmployeeDeductionAccountInformation.Columns[pconst_grdEmployeeDeductionAccountInformation_ColIndex_EmployeeDeductionAccount1].Visible = false;
                        grdEmployeeInformation_EmployeeDeduction.Columns[pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_Employee1].Visible = false;
                        grdEmployeeInformation_EmployeeEarning.Columns[pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_Employee1].Visible = false;
                        grdEmployeeInformation_EmployeeAttendance_PaySlip.Columns[pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_Employee1].Visible = false;
                        grdPayScale.Columns[pconst_grdPayScale_ColIndex_PayScale1].Visible = false;
                        grdIdentificationInformation.Columns[pconst_grdIdentificationInformation_ColIndex_Identification1].Visible = false;
                    }

                    if (Request["SoftwareSubComponentID"] != null)
                    {
                        if ((cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString()) != null)
                        {
                            cmbReport.SelectedItem.Text = Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString();

                            (cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString()).ExpandParentNodes();
                            (cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString()).Selected = true;

                            RadTreeNodeEventArgs tre = new RadTreeNodeEventArgs((cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString()));
                            cmbReport_Click((cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView), tre);
                            chkPrintAsPerSystemConfig.Checked = true;
                            setDocumentExpiryControl();

                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Report_NoRightForViewReport]["Description"].ToString());
                        }
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    if (chkPrintAsPerSystemConfig.Checked)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                    else
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                }
                finally
                {
                    objWS_Report = null;
                }
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_EmployeeEarningAccount = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Identification = new DataSet();
            DataSet SQL_MyDataSet_Detail_PayScale = new DataSet();

            try
            {
                if (grdEmployeeInformation_EmployeeEarning.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = (DataSet)Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"];
                    for (int i = 0; i < grdEmployeeInformation_EmployeeEarning.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction.Tables[pconstDataSet_Table_Employee_EmployeeEarning_Detail].Rows[i][pconst_grdEmployeeInformation_EmployeeEarning_Select] = (grdEmployeeInformation_EmployeeEarning.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction;
                }
                if (grdEmployeeInformation_EmployeeDeduction.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = (DataSet)Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"];
                    for (int i = 0; i < grdEmployeeInformation_EmployeeDeduction.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction.Tables[pconstDataSet_Table_Employee_EmployeeDeduction_Detail].Rows[i][pconst_grdEmployeeInformation_EmployeeDeduction_Select] = (grdEmployeeInformation_EmployeeDeduction.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction;
                }
                if (grdEmployeeInformation_EmployeeAttendance_PaySlip.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = (DataSet)Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"];
                    for (int i = 0; i < grdEmployeeInformation_EmployeeAttendance_PaySlip.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction.Tables[pconstDataSet_Table_Employee_EmployeeAttendance_PaySlip_Detail].Rows[i][pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_Select] = (grdEmployeeInformation_EmployeeAttendance_PaySlip.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction;
                }
                if (grdEmployeeEarningAccountInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_EmployeeEarningAccount = (DataSet)Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"];
                    for (int i = 0; i < grdEmployeeEarningAccountInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_EmployeeEarningAccount.Tables[pconstDataSet_Table_EmployeeEarningAccount_Detail].Rows[i][pconst_grdEmployeeEarningAccountInformation_Select] = (grdEmployeeEarningAccountInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_EmployeeEarningAccount;
                }
                if (grdEmployeeDeductionAccountInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount = (DataSet)Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"];
                    for (int i = 0; i < grdEmployeeDeductionAccountInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount.Tables[pconstDataSet_Table_EmployeeDeductionAccount_Detail].Rows[i][pconst_grdEmployeeDeductionAccountInformation_Select] = (grdEmployeeDeductionAccountInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount;
                }
                if (grdIdentificationInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Identification = (DataSet)Session["Admin_MIdentification_Detail_DataSet"];
                    for (int i = 0; i < grdIdentificationInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Identification.Tables[pconstDataSet_Table_Identification_Detail].Rows[i][pconst_grdIdentificationInformation_Select] = (grdIdentificationInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["Admin_MIdentification_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Identification;
                }
                if (grdPayScale.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_PayScale = (DataSet)Session["HR_MPayScale_Detail_DataSet"];
                    for (int i = 0; i < grdPayScale.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_PayScale.Tables[pconstDataSet_Table_PayScale_Detail].Rows[i][pconst_grdPayScale_Select] = (grdPayScale.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["HR_MPayScale_Detail_DataSet"] = SQL_MyDataSet_Detail_PayScale;
                }

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning = null;
                SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = null;
                SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip = null;
                SQL_MyDataSet_Detail_Information_EmployeeEarningAccount = null;
                SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount = null;
                SQL_MyDataSet_Detail_Information_Identification = null;
            }

            return returnVal;
        }

        #endregion

        #region Employee Earning(Get Detail)

        protected void btnGetDetailEmployee_EmployeeEarning_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Employee_EmployeeEarning(false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeEarning);
            }
        }

        protected void btnGetDetailEmployeeEarningAccount_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_EmployeeEarningAccount(false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployeeEarningAccount);
            }
        }

        #endregion

        #region Employee Deduction(Get Detail)

        protected void btnGetDetailEmployee_EmployeeDeduction_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Employee_EmployeeDeduction(false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeDeduction);
            }
        }

        protected void btnGetDetailEmployeeDeductionAccount_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_EmployeeDeductionAccount(false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployeeDeductionAccount);
            }
        }

        #endregion

        #region Employee Attendance And PaySlip(Get Detail)

        protected void btnGetDetailEmployee_EmployeeAttendance_PaySlip_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Employee_EmployeeAttendance_PaySlip(false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip);
            }
        }

        #endregion

        #region PayScale(Get Detail)

        protected void btnGetDetailPayScale_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_PayScale(false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypePayScale);
            }
        }

        #endregion

        #region Document Expiry(Get Detail)

        protected void btnGetDetailIdentification_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_DocumentExpiry(false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeDocumentExpiry);
            }
        }

        #endregion



        protected void cmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            Language_changed();
        }

        protected void Language_changed()
        {
            //if (Convert.ToByte(cmbLanguage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLanguage.SelectedValue) != 0)
            //{
            //    if (Convert.ToByte(cmbLanguage.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.English))
            //    {
            //        txtStartingDate.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
            //        txtEndingDate.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
            //    }
            //    else if (Convert.ToByte(cmbLanguage.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.Arabic))
            //    {
            //        txtStartingDate.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
            //        txtEndingDate.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
            //    }

            //    txtStartingDate.AutoPostBack = true;
            //    txtStartingDate.DateInput.DateFormat = "dd/MM/yyyy";

            //    txtEndingDate.AutoPostBack = true;
            //    txtEndingDate.DateInput.DateFormat = "dd/MM/yyyy";
            //}
        }

        protected void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

            if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement))
            {
                if (Convert.ToByte(cmbReportType.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_MM_ReportType.Earning_Deduction))
                {
                    chkIncludeZeroBalanceInformation.Checked = false;
                    chkIncludeSaleRelatedInfo.Checked = false;
                    pnlIncludeZeroBalanceInformation.Visible = false;
                    pnlIncludeSaleRelatedInfo.Visible = false;
                }
                else
                {
                    pnlIncludeZeroBalanceInformation.Visible = true;
                    pnlIncludeSaleRelatedInfo.Visible = true;
                }
            }
        }


        protected void cmbReport_Click(object sender, RadTreeNodeEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadTreeNodeCollection nextNode = e.Node.Nodes;
            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

            if (nextNode.Count == 0)
            {
                cmbReport.SelectedItem.Text = e.Node.Text;
                cmbReport.SelectedItem.Value = e.Node.Value;
            }
            else
            {
                cmbReport.SelectedItem.Text = "";
                cmbReport.SelectedItem.Value = "";
            }

            clear_Position_Control();
            cmbAsymmetricAttendanceType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            cmbAsymmetricAttendanceType.Enabled = false;
            chkExEmployeeInfo.Checked = false;
            chkDisplayOnlyAsymmetrical.Checked = false;
            chkEmployeeWalkOut.Checked = false;
            chkIncludeZeroBalanceInformation.Checked = false;
            chkDisplayAsPerSalaryStructure.Checked = false;
            chkIncludeSaleRelatedInfo.Checked = false;
            chkIndividualPages.Checked = false;
            chkLedgerGroup.Checked = false;
            chkIncludeGroupCompanyInfo.Checked = false;
            chkViewConsolidated.Checked = false;
            pnlEmployeeEarning.Visible = false;
            pnlSearchCriteria.Visible = false;
            pnlEmployeeSalary.Visible = false;
            pnlCompanyChartOfAccountSelection.Visible = false;
            rqfvChartOfAccount.Enabled = false;
            pnlnationalityQualification.Visible = false;
            pnlEmployeeDeduction.Visible = false;
            pnlEmployeeAttendance_PaySlip.Visible = false;
            pnlEmployeeLeaveStatement.Visible = false;
            pnlDocumentExpiry.Visible = false;
            pnlAsOnDate.Visible = false;
            rqfvAsOnDate.Enabled = false;
            cmbLanguage.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.English).ToString();
            pnlReportType.Visible = false;
            rqfvReportType.Enabled = false;
            Language_changed();
            pnlLanguage.Visible = false;
            pnlDisplayAsPerSalaryStructure.Visible = false;
            pnlDocumentstatus.Visible = false;
            pnlCurrency.Visible = false;
            pnlPayScale.Visible = false;
            pnlAccountGroupInfo.Visible = false;
            pnlPayScaleWithSelectionType.Visible = false;
            //pnlSecurityDeposit.Visible = false;
            //pnlNoticePeriod.Visible = false;
            pnlBond.Visible = false;
            pnlJobDepartment.Visible = false;
            rqfvcmbMonth.Enabled = true;
            //pnlSalaryHead.Visible = false;
            //pnlTimeTable.Visible = false;
            pnlExEmployeeInfo.Visible = false;
            pnlEmployeeProfile.Visible = false;
            pnlPrintAsPerSystemConfig.Visible = false;
            pnlIncludeSaleRelatedInfo.Visible = false;
            pnlDuration.Visible = false;
            pnlFromMonth.Visible = false;
            pnlIncludeZeroBalanceInformation.Visible = false;
            pnlIncludePayslipdetail.Visible = false;
            pnlIndividualPages.Visible = false;
            pnlDisplayOnlyAsymmetrical.Visible = false;
            pnlJobLevel.Visible = false;
            //pnlJobClassification.Visible = false;
            chkPrintAsPerSystemConfig.Checked = false;
            rqfvEmployeeCode_EmployeeEarning.Enabled = false;
            rqfvEmployeeCode_EmployeeDeduction.Enabled = false;
            rqfvEmployeeCode_EmployeeAttendance_PaySlip.Enabled = false;
            rqfvEmployeeEarningAccountCode.Enabled = false;
            rqfvEmployeeDeductionAccountCode.Enabled = false;
            rqfvEmployeeCode_EmployeeLeaveStatement.Enabled = false;
            rqfvLeaveDate.Enabled = false;
            rqfvIdentificationCode.Enabled = false;
            rqfvExEmployeeInfo.Enabled = false;
            rqfvFromMonth.Enabled = false;
            rqfvPayScale.Enabled = false;
            rqfvAccountGroup.Enabled = false;
            cmbSelectionTypePayScale.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);

            Set_Grid_Value_From_DataSet_Employee_EmployeeEarning(true);
            Set_Grid_Value_From_DataSet_EmployeeEarningAccount(true);

            Set_Grid_Value_From_DataSet_Employee_EmployeeDeduction(true);
            Set_Grid_Value_From_DataSet_EmployeeDeductionAccount(true);

            Set_Grid_Value_From_DataSet_Employee_EmployeeAttendance_PaySlip(true);
            Set_Grid_Value_From_DataSet_PayScale(true);


            if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry))
            {
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry, objLogin_Information.LoginLanguageID, true);
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeIncrement))
            {
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeIncrement, objLogin_Information.LoginLanguageID, true);
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeIncrement, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                Set_Duration_Default_Value();
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, objLogin_Information.LoginLanguageID, true);
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
            }

            Set_Grid_Value_From_DataSet_DocumentExpiry(true);

            if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeDeduction))
            {
                pnlEmployeeEarning.Visible = false;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = true;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = true;
                pnlFromMonth.Visible = false;
                pnlMonth.Visible = false; ;
                pnlIncludeZeroBalanceInformation.Visible = true;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlDocumentstatus.Visible = false;
                rqfvcmbMonth.Enabled = false;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Cost_Center_Statement))
            {
                pnlEmployeeEarning.Visible = false;
                pnlSearchCriteria.Visible = false;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = true;
                pnlFromMonth.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlIncludeZeroBalanceInformation.Visible = true;
                pnlCompanyChartOfAccountSelection.Visible = true;
                rqfvChartOfAccount.Enabled = true;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = true;
                pnlAccountGroupInfo.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
                cmbNatureOfBusiness.SelectedValue = Convert.ToString(objLogin_Information.LoginCompanyNatureID);
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtChartOfAccountCode.Text = objLogin_Information.LoginCompanyChartOfAccountCode;
                txtChartOfAccount.Text = objLogin_Information.LoginCompanyChartOfAccount;
                hdfChartOfAccountID.Value = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee_Document_Information))
            {
                pnlEmployeeEarning.Visible = false;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = true;
                rqfvcmbMonth.Enabled = true;
                cmbSelectionTypeDocumentExpiry.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeAttendance))
            {
                pnlEmployeeEarning.Visible = false;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = true;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = true;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                pnlMonth.Visible = true;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement, objLogin_Information.LoginLanguageID, false);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(e.Node.Value), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

                pnlReportType.Visible = true;
                rqfvReportType.Enabled = true;
                pnlMonth.Visible = true;
                pnlEmployeeEarning.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = true;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = true;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = true;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
                //setContolAsPerLedgerGroup();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeAttendance_PaySlip);
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeIncrement))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = true;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = true;
                rqfvAsOnDate.Enabled = true;
                pnlMonth.Visible = true;
                dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                //Set_Calendar_Property(dtpAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeSalaryInformation))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = true;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlAsOnDate.Visible = true;
                pnlMonth.Visible = true;
                rqfvAsOnDate.Enabled = true;
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                //pnlJobClassification.Visible = false;
                //Set_Calendar_Property(dtpAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                pnlJobLevel.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlDisplayAsPerSalaryStructure.Visible = true;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;

            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeEarning))
            {
                pnlEmployeeEarning.Visible = true;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = true;
                pnlFromMonth.Visible = false;
                pnlMonth.Visible = true;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = true;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = true;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                rqfvFromMonth.Enabled = false;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlMonth.Visible = true;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeLeaveStatement))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = true;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                rqfvEmployeeCode_EmployeeLeaveStatement.Enabled = true;
                rqfvLeaveDate.Enabled = true;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlJobLevel.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
                pnlMonth.Visible = true;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlSearchCriteria.Visible = false;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = true;
                cmbSelectionTypeDocumentExpiry.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                pnlLanguage.Visible = false;
                pnlDuration.Visible = true;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlPayScale.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = true;
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_PayScale))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                pnlSearchCriteria.Visible = false;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = true;
                rqfvAsOnDate.Enabled = true;
                dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                //Set_Calendar_Property(dtpAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = true;
                pnlDocumentstatus.Visible = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentstatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_PayScale), objLogin_Information.LoginLanguageID, true);
                cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }

            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Job))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                pnlSearchCriteria.Visible = false;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlAsOnDate.Visible = true;
                rqfvAsOnDate.Enabled = true;
                dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                //Set_Calendar_Property(dtpAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                pnlPayScale.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = true;
                pnlIncludeSaleRelatedInfo.Visible = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentstatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Job), objLogin_Information.LoginLanguageID, true);
                cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                //pnlJobClassification.Visible = true;
                pnlJobLevel.Visible = true;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = true;
                rqfvcmbMonth.Enabled = true;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlAsOnDate.Visible = true;
                pnlMonth.Visible = true;
                rqfvAsOnDate.Enabled = true;
                dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                // Set_Calendar_Property(dtpAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                pnlPayScale.Visible = true;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = true;
                //pnlTimeTable.Visible = true;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeProfile))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = true;
                pnlEmployeeDeduction.Visible = false;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlAsOnDate.Visible = true;
                rqfvAsOnDate.Enabled = true;
                pnlMonth.Visible = true;
                dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                //Set_Calendar_Property(dtpAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

                pnlPayScale.Visible = true;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlJobClassification.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = true;
                //pnlTimeTable.Visible = true;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = true;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Grade))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                pnlSearchCriteria.Visible = false;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = true;
                rqfvAsOnDate.Enabled = true;
                dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                //Set_Calendar_Property(dtpAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                pnlPayScale.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentstatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Grade), objLogin_Information.LoginLanguageID, true);
                cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlPayScaleWithSelectionType.Visible = true;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = false;
                //pnlNoticePeriod.Visible = false;
                pnlBond.Visible = false;
                pnlJobDepartment.Visible = false;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Position))
            {
                pnlEmployeeEarning.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                pnlSearchCriteria.Visible = false;
                pnlEmployeeSalary.Visible = false;
                pnlnationalityQualification.Visible = false;
                pnlEmployeeDeduction.Visible = false;
                rqfvcmbMonth.Enabled = true;
                pnlEmployeeLeaveStatement.Visible = false;
                pnlDocumentExpiry.Visible = false;
                pnlLanguage.Visible = false;
                pnlDuration.Visible = false;
                pnlFromMonth.Visible = false;
                pnlAccountGroupInfo.Visible = false;
                pnlIncludeZeroBalanceInformation.Visible = false;
                pnlIncludePayslipdetail.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlDisplayOnlyAsymmetrical.Visible = false;
                pnlAsOnDate.Visible = false;
                rqfvAsOnDate.Enabled = false;
                //txtAsOnDate.Text = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                pnlPayScale.Visible = false;
                pnlIncludeSaleRelatedInfo.Visible = false;
                pnlCurrency.Visible = false;
                pnlDocumentstatus.Visible = true;
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentstatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Grade), objLogin_Information.LoginLanguageID, false);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentstatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Position), objLogin_Information.LoginLanguageID, true);
                cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                //pnlJobClassification.Visible = false;
                pnlJobLevel.Visible = false;
                //pnlSalaryHead.Visible = false;
                //pnlTimeTable.Visible = false;
                pnlBond.Visible = true;
                //pnlNoticePeriod.Visible = true;
                pnlPayScaleWithSelectionType.Visible = false;
                pnlPrintAsPerSystemConfig.Visible = false;
                //pnlSecurityDeposit.Visible = true;
                pnlJobDepartment.Visible = true;
                pnlExEmployeeInfo.Visible = false;
                pnlEmployeeProfile.Visible = false;

            }
            setDocumentExpiryControl();
            clear_Search_Criteria();
            setExEmployeeInfo();
            cmbSelectionTypeEmployee_EmployeeEarning_SelectedIndexChanged(sender, null);
            cmbSelectionTypeEmployee_EmployeeDeduction_SelectedIndexChanged(sender, null);
            cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip_SelectedIndexChanged(sender, null);

            cmbSelectionTypePayScale_SelectedIndexChanged(sender, null);
            cmbSelectionTypeEmployeeEarningAccount_SelectedIndexChanged(sender, null);
            cmbSelectionTypeEmployeeDeductionAccount_SelectedIndexChanged(sender, null);

            cmbSelectionTypeDocumentExpiry_SelectedIndexChanged(sender, null);
        }

        protected void cmbSelectionTypeEmployee_EmployeeEarning_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfEmployeeID_EmployeeEarning.Value = "";
            txtEmployeeCode_EmployeeEarning.Text = "";
            txtEmployee_EmployeeEarning.Text = "";

            Set_Grid_Value_From_DataSet_Employee_EmployeeEarning(true);

            if (pnlEmployeeEarning.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeEarning.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblEmployee_EmployeeEarning.Font.Bold = true;
                    rqfvEmployeeCode_EmployeeEarning.Enabled = true;
                    txtEmployeeCode_EmployeeEarning.ReadOnly = false;
                    imgbtnEmployeeCode_EmployeeEarning.Enabled = true;
                    grdEmployeeInformation_EmployeeEarning.Enabled = false;
                    btnGetDetailEmployee_EmployeeEarning.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeEarning);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeEarning.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblEmployee_EmployeeEarning.Font.Bold = false;
                    rqfvEmployeeCode_EmployeeEarning.Enabled = false;
                    txtEmployeeCode_EmployeeEarning.ReadOnly = true;
                    imgbtnEmployeeCode_EmployeeEarning.Enabled = false;
                    grdEmployeeInformation_EmployeeEarning.Enabled = false;
                    btnGetDetailEmployee_EmployeeEarning.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeEarning);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeEarning.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblEmployee_EmployeeEarning.Font.Bold = false;
                    rqfvEmployeeCode_EmployeeEarning.Enabled = false;
                    txtEmployeeCode_EmployeeEarning.ReadOnly = true;
                    imgbtnEmployeeCode_EmployeeEarning.Enabled = false;
                    grdEmployeeInformation_EmployeeEarning.Enabled = true;
                    btnGetDetailEmployee_EmployeeEarning.Enabled = true;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailEmployee_EmployeeEarning);
                }
            }
        }

        protected void chkDisplayOnlyAsymmetrical_OnCheckedChanged(object sender, EventArgs e)
        {
            DisplayOnlyAsymmetrical_Change();
        }

        protected void DisplayOnlyAsymmetrical_Change()
        {
            if (chkDisplayOnlyAsymmetrical.Checked == true)
            {
                optTimeInTimeOut.Enabled = true;
                optLeaveType.Enabled = true;
                optLeaveType.Checked = true;
                cmbTimeInTimeOut.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbTimeInTimeOut.Enabled = false;
                cmbAsymmetricAttendanceType.Enabled = true;
            }
            else
            {
                optLeaveType.Checked = true;
                optTimeInTimeOut.Checked = false;
                cmbTimeInTimeOut.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAsymmetricAttendanceType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbTimeInTimeOut.Enabled = false;
                cmbAsymmetricAttendanceType.Enabled = false;
                optTimeInTimeOut.Enabled = false;
                optLeaveType.Enabled = false;
            }
        }

        protected void optLeaveType_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as RadioButton).ID == optLeaveType.ID)
            {
                cmbTimeInTimeOut.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbTimeInTimeOut.Enabled = false;
                cmbAsymmetricAttendanceType.Enabled = true;
            }
            else
            {
                cmbAsymmetricAttendanceType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAsymmetricAttendanceType.Enabled = false;
                cmbTimeInTimeOut.Enabled = true;
            }
        }


        protected void chkLedgerGroup_CheckedChanged(object sender, EventArgs e)
        {
            setContolAsPerLedgerGroup();
            if (chkLedgerGroup.Checked)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            else
            {
                if (Convert.ToByte(cmbSelectionTypePayScale.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailPayScale);
                }
                else if (Convert.ToByte(cmbSelectionTypePayScale.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeAttendance_PaySlip);
                }
            }
        }

        private void setContolAsPerLedgerGroup()
        {
            if (chkLedgerGroup.Checked)
            {
                chkIncludeGroupCompanyInfo.Enabled = true;
                chkViewConsolidated.Enabled = true;
                txtGeneralLedgerAccountCode.Enabled = true;
                imgbtnGeneralLedgerAccount.Enabled = true;

                lblGeneralLedgerAccount.Font.Bold = true;
                rqfvAccountGroup.Enabled = true;

                pnlSearchCriteria.Visible = false;
                pnlEmployeeSalary.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = false;
                pnlDuration.Visible = true;
            }
            else
            {
                lblGeneralLedgerAccount.Font.Bold = false;
                rqfvAccountGroup.Enabled = false;

                chkIncludeGroupCompanyInfo.Checked = false;
                chkIncludeGroupCompanyInfo.Enabled = false;
                chkViewConsolidated.Checked = false;
                chkViewConsolidated.Enabled = false;
                hdfGeneralLedgerAccountID.Value = "";
                txtGeneralLedgerAccountCode.Enabled = false;
                txtGeneralLedgerAccountCode.Text = "";
                txtGeneralLedgerAccount.Text = "";
                imgbtnGeneralLedgerAccount.Enabled = false;
                pnlSearchCriteria.Visible = true;
                pnlEmployeeSalary.Visible = false;
                pnlEmployeeAttendance_PaySlip.Visible = true;
                pnlDuration.Visible = true;
            }
        }

        protected void cmbSelectionTypeEmployeeEarningAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfEmployeeEarningAccountCodeID.Value = "";
            txtEmployeeEarningAccountCode.Text = "";
            txtEmployeeEarningAccount.Text = "";

            Set_Grid_Value_From_DataSet_EmployeeEarningAccount(true);

            if (pnlEmployeeEarning.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeEmployeeEarningAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblEmployeeEarningAccount.Font.Bold = true;
                    rqfvEmployeeEarningAccountCode.Enabled = true;
                    txtEmployeeEarningAccountCode.ReadOnly = false;
                    imgbtnEmployeeEarningAccountCode.Enabled = true;
                    grdEmployeeEarningAccountInformation.Enabled = false;
                    btnGetDetailEmployeeEarningAccount.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningAccountCode);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployeeEarningAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblEmployeeEarningAccount.Font.Bold = false;
                    rqfvEmployeeEarningAccountCode.Enabled = false;
                    txtEmployeeEarningAccountCode.ReadOnly = true;
                    imgbtnEmployeeEarningAccountCode.Enabled = false;
                    grdEmployeeEarningAccountInformation.Enabled = false;
                    btnGetDetailEmployeeEarningAccount.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployeeEarningAccount);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployeeEarningAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblEmployeeEarningAccount.Font.Bold = false;
                    rqfvEmployeeEarningAccountCode.Enabled = false;
                    txtEmployeeEarningAccountCode.ReadOnly = true;
                    imgbtnEmployeeEarningAccountCode.Enabled = false;
                    grdEmployeeEarningAccountInformation.Enabled = true;
                    btnGetDetailEmployeeEarningAccount.Enabled = true;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailEmployeeEarningAccount);
                }
            }
        }

        protected void cmbSelectionTypeEmployee_EmployeeDeduction_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfEmployeeID_EmployeeDeduction.Value = "";
            txtEmployeeCode_EmployeeDeduction.Text = "";
            txtEmployee_EmployeeDeduction.Text = "";

            Set_Grid_Value_From_DataSet_Employee_EmployeeDeduction(true);

            if (pnlEmployeeDeduction.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeDeduction.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblEmployee_EmployeeDeduction.Font.Bold = true;
                    rqfvEmployeeCode_EmployeeDeduction.Enabled = true;
                    txtEmployeeCode_EmployeeDeduction.ReadOnly = false;
                    imgbtnEmployeeCode_EmployeeDeduction.Enabled = true;
                    grdEmployeeInformation_EmployeeDeduction.Enabled = false;
                    btnGetDetailEmployee_EmployeeDeduction.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeDeduction);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeDeduction.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblEmployee_EmployeeDeduction.Font.Bold = false;
                    rqfvEmployeeCode_EmployeeDeduction.Enabled = false;
                    txtEmployeeCode_EmployeeDeduction.ReadOnly = true;
                    imgbtnEmployeeCode_EmployeeDeduction.Enabled = false;
                    grdEmployeeInformation_EmployeeDeduction.Enabled = false;
                    btnGetDetailEmployee_EmployeeDeduction.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeDeduction);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeDeduction.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblEmployee_EmployeeDeduction.Font.Bold = false;
                    rqfvEmployeeCode_EmployeeDeduction.Enabled = false;
                    txtEmployeeCode_EmployeeDeduction.ReadOnly = true;
                    imgbtnEmployeeCode_EmployeeDeduction.Enabled = false;
                    grdEmployeeInformation_EmployeeDeduction.Enabled = true;
                    btnGetDetailEmployee_EmployeeDeduction.Enabled = true;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailEmployee_EmployeeDeduction);
                }
            }
        }

        protected void cmbSelectionTypeEmployeeDeductionAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfEmployeeDeductionAccountCodeID.Value = "";
            txtEmployeeDeductionAccountCode.Text = "";
            txtEmployeeDeductionAccount.Text = "";

            Set_Grid_Value_From_DataSet_EmployeeDeductionAccount(true);

            if (pnlEmployeeDeduction.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeEmployeeDeductionAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblEmployeeDeductionAccount.Font.Bold = true;
                    rqfvEmployeeDeductionAccountCode.Enabled = true;
                    txtEmployeeDeductionAccountCode.ReadOnly = false;
                    imgbtnEmployeeDeductionAccountCode.Enabled = true;
                    grdEmployeeDeductionAccountInformation.Enabled = false;
                    btnGetDetailEmployeeDeductionAccount.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountCode);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployeeDeductionAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblEmployeeDeductionAccount.Font.Bold = false;
                    rqfvEmployeeDeductionAccountCode.Enabled = false;
                    txtEmployeeDeductionAccountCode.ReadOnly = true;
                    imgbtnEmployeeDeductionAccountCode.Enabled = false;
                    grdEmployeeDeductionAccountInformation.Enabled = false;
                    btnGetDetailEmployeeDeductionAccount.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployeeDeductionAccount);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployeeDeductionAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblEmployeeDeductionAccount.Font.Bold = false;
                    rqfvEmployeeDeductionAccountCode.Enabled = false;
                    txtEmployeeDeductionAccountCode.ReadOnly = true;
                    imgbtnEmployeeDeductionAccountCode.Enabled = false;
                    grdEmployeeDeductionAccountInformation.Enabled = true;
                    btnGetDetailEmployeeDeductionAccount.Enabled = true;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailEmployeeDeductionAccount);
                }
            }
        }

        protected void chkExEmployeeInfo_CheckedChanged(object sender, EventArgs e)
        {
            setExEmployeeInfo();
            if (chkExEmployeeInfo.Checked)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMonth);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkExEmployeeInfo);
            }
        }

        protected void chkPrintAsPerSystemConfig_CheckChanged(object sender, EventArgs e)
        {
            setDocumentExpiryControl();
            //Set_Grid_Value_From_DataSet_DocumentExpiry(true);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);

        }

        private void setDocumentExpiryControl()
        {
            if (pnlDocumentExpiry.Visible)
            {
                txtIdentificationCode.Text = "";
                txtIdentification.Text = "";
                hdfIdentificationID.Value = "";
                if (chkPrintAsPerSystemConfig.Checked)
                {
                    txtIdentificationCode.Enabled = false;
                    txtIdentification.Enabled = false;
                    imgbtnIdentificationCode.Enabled = false;
                    grdIdentificationInformation.Enabled = false;
                    btnGetDetailIdentification.Enabled = false;
                    cmbLanguage.Enabled = false;
                    rqfvIdentificationCode.Enabled = false;
                    lblIdentification.Font.Bold = false;
                    optDuration.Enabled = false;
                    optCustomRange.Enabled = false;
                    //cmbDuration.Enabled = false;
                    dtpStartingDate.Enabled = false;
                    dtpEndingDate.Enabled = false;
                    //Set_Duration_Default_Value();
                    cmbSelectionTypeDocumentExpiry.Enabled = false;
                    Set_Duration_Default_Value();
                    Set_Duration_Information(true);
                    cmbDuration.Enabled = false;
                    cmbSelectionTypeDocumentExpiry.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All).ToString();
                    Set_Grid_Value_From_DataSet_DocumentExpiry(true);
                }
                else
                {
                    txtIdentificationCode.Enabled = true;
                    txtIdentification.Enabled = true;
                    imgbtnIdentificationCode.Enabled = true;
                    grdIdentificationInformation.Enabled = true;
                    btnGetDetailIdentification.Enabled = true;
                    cmbLanguage.Enabled = true;
                    rqfvIdentificationCode.Enabled = true;
                    //lblIdentification.Font.Bold = true;
                    optDuration.Enabled = true;
                    optCustomRange.Enabled = true;
                    cmbDuration.Enabled = true;
                    dtpStartingDate.Enabled = true;
                    dtpEndingDate.Enabled = true;
                    cmbSelectionTypeDocumentExpiry.Enabled = true;
                    //Set_Duration_Default_Value();
                    Set_Duration_Information(true);
                    cmbSelectionTypeDocumentExpiry_SelectedIndexChanged(null, null);
                }
            }
            //Set_Grid_Value_From_DataSet_DocumentExpiry(true);
            //cmbSelectionTypeDocumentExpiry.SelectedValue

        }

        protected void setExEmployeeInfo()
        {
            txtMonth.Text = "";
            if (chkExEmployeeInfo.Checked)
            {
                txtMonth.Enabled = true;
                rqfvExEmployeeInfo.Enabled = true;
            }
            else
            {
                txtMonth.Enabled = false;
                rqfvExEmployeeInfo.Enabled = false;
            }

        }

        protected void cmbSelectionTypePayScale_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfPayScaleIDWithSeletionType.Value = "";
            txtPayScaleCodeWithSelectionType.Text = "";
            txtPayScaleWithSelectionType.Text = "";

            Set_Grid_Value_From_DataSet_PayScale(true);

            if (pnlPayScaleWithSelectionType.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypePayScale.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblPayScaleWithSelectionType.Font.Bold = true;
                    rqfvPayScale.Enabled = true;
                    txtPayScaleCodeWithSelectionType.ReadOnly = false;
                    imgbtnPayScaleWithSelectionType.Enabled = true;
                    grdPayScale.Enabled = false;
                    btnGetDetailPayScale.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCodeWithSelectionType);
                }
                else if (Convert.ToByte(cmbSelectionTypePayScale.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblPayScaleWithSelectionType.Font.Bold = false;
                    //rqfvEmployeeCode_EmployeeAttendance_PaySlip.Enabled = false;
                    rqfvPayScale.Enabled = false;
                    txtPayScaleCodeWithSelectionType.ReadOnly = true;
                    imgbtnPayScaleWithSelectionType.Enabled = false;
                    grdPayScale.Enabled = false;
                    btnGetDetailPayScale.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypePayScale);
                }
                else if (Convert.ToByte(cmbSelectionTypePayScale.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblPayScaleWithSelectionType.Font.Bold = false;
                    //rqfvEmployeeCode_EmployeeAttendance_PaySlip.Enabled = false;
                    rqfvPayScale.Enabled = false;
                    txtPayScaleCodeWithSelectionType.ReadOnly = true;
                    imgbtnPayScaleWithSelectionType.Enabled = false;
                    grdPayScale.Enabled = true;
                    btnGetDetailPayScale.Enabled = true;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailPayScale);
                }
            }
        }

        protected void cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfEmployeeID_EmployeeAttendance_PaySlip.Value = "";
            txtEmployeeCode_EmployeeAttendance_PaySlip.Text = "";
            txtEmployee_EmployeeAttendance_PaySlip.Text = "";

            Set_Grid_Value_From_DataSet_Employee_EmployeeAttendance_PaySlip(true);

            if (pnlEmployeeAttendance_PaySlip.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblEmployee_EmployeeAttendance_PaySlip.Font.Bold = true;
                    rqfvEmployeeCode_EmployeeAttendance_PaySlip.Enabled = true;
                    txtEmployeeCode_EmployeeAttendance_PaySlip.ReadOnly = false;
                    imgbtnEmployeeCode_EmployeeAttendance_PaySlip.Enabled = true;
                    grdEmployeeInformation_EmployeeAttendance_PaySlip.Enabled = false;
                    btnGetDetailEmployee_EmployeeAttendance_PaySlip.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeAttendance_PaySlip);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblEmployee_EmployeeAttendance_PaySlip.Font.Bold = false;
                    rqfvEmployeeCode_EmployeeAttendance_PaySlip.Enabled = false;
                    txtEmployeeCode_EmployeeAttendance_PaySlip.ReadOnly = true;
                    imgbtnEmployeeCode_EmployeeAttendance_PaySlip.Enabled = false;
                    grdEmployeeInformation_EmployeeAttendance_PaySlip.Enabled = false;
                    btnGetDetailEmployee_EmployeeAttendance_PaySlip.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip);
                }
                else if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblEmployee_EmployeeAttendance_PaySlip.Font.Bold = false;
                    rqfvEmployeeCode_EmployeeAttendance_PaySlip.Enabled = false;
                    txtEmployeeCode_EmployeeAttendance_PaySlip.ReadOnly = true;
                    imgbtnEmployeeCode_EmployeeAttendance_PaySlip.Enabled = false;
                    grdEmployeeInformation_EmployeeAttendance_PaySlip.Enabled = true;
                    btnGetDetailEmployee_EmployeeAttendance_PaySlip.Enabled = true;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailEmployee_EmployeeAttendance_PaySlip);
                }
            }
        }

        protected void cmbSelectionTypeDocumentExpiry_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfIdentificationID.Value = "";
            txtIdentificationCode.Text = "";
            txtIdentification.Text = "";

            Set_Grid_Value_From_DataSet_DocumentExpiry(true);

            if (pnlDocumentExpiry.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeDocumentExpiry.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblIdentification.Font.Bold = true;
                    rqfvIdentificationCode.Enabled = true;
                    txtIdentificationCode.ReadOnly = false;
                    imgbtnIdentificationCode.Enabled = true;
                    grdIdentificationInformation.Enabled = false;
                    btnGetDetailIdentification.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIdentificationCode);

                }
                else if (Convert.ToByte(cmbSelectionTypeDocumentExpiry.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblIdentification.Font.Bold = false;
                    rqfvIdentificationCode.Enabled = false;
                    txtIdentificationCode.ReadOnly = true;
                    imgbtnIdentificationCode.Enabled = false;
                    grdIdentificationInformation.Enabled = false;
                    btnGetDetailIdentification.Enabled = false;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeDocumentExpiry);

                }
                else if (Convert.ToByte(cmbSelectionTypeDocumentExpiry.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblIdentification.Font.Bold = false;
                    rqfvIdentificationCode.Enabled = false;
                    txtIdentificationCode.ReadOnly = true;
                    imgbtnIdentificationCode.Enabled = false;
                    grdIdentificationInformation.Enabled = true;
                    btnGetDetailIdentification.Enabled = true;
                    if (e != null)
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailIdentification);

                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_Validation(BL_Common.Common.Enum_SoftwareSubComponent enum_SoftwareSubcomponentID)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                switch (enum_SoftwareSubcomponentID)
                {
                    case BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement:
                        {
                            if (objWS_Admin.Check_Systemconfiguration_MPhase(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt16(BL_Common.Common.Enum_SituationID.None)) == false)
                            {
                                ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        break;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_Admin = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            objWS_Report = new WS_DentaSoft.WS_Reports();

                            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

                            ReportDocument myReportDocument = new ReportDocument();

                            string varSelectedMonth = "", varSelectedYear = "";
                            varSelectedMonth = cmbMonth.SelectedItem.Text;
                            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
                            switch (Convert.ToInt16(treeViewNumberingSystem.SelectedValue))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Cost_Center_Statement:
                                    {
                                        if (Print_Validation(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_hr_Cost_Center_Statement.rpt"));
                                            if (objWS_Report.HR_Cost_Center_Statement(Session, this, myReportDocument, 0,
                                                Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                                Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), txtCostCenterCode.Text.Trim(), txtCostCenter.Text.Trim(),
                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                                false, true, chkIncludeZeroBalanceInformation.Checked, chkIndividualPages.Checked, varSelectedMonth, varSelectedYear) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
                                                return;
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeEarning:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_Employee_earning.rpt"));
                                        if (objWS_Report.EmployeeEarning(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                            Convert.ToByte(cmbSelectionTypeEmployee_EmployeeEarning.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeEarning.SelectedValue),
                                            Convert.ToByte(cmbSelectionTypeEmployeeEarningAccount.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployeeEarningAccount.SelectedValue),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeEarning.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeEarning.Value),
                                            Convert.ToInt32(hdfEmployeeEarningAccountCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningAccountCodeID.Value),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                            Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] as DataSet),
                                            Convert.ToString((Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] as DataSet),
                                            Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                            txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(), txtJobCode.Text.Trim(),
                                            txtJob.Text.Trim(), txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            txtGradeCode.Text.Trim(), txtGrade.Text.Trim(), txtPositionCode.Text.Trim(),
                                            txtPosition.Text.Trim(), Convert.ToString(cmbSelectionTypeEmployee_EmployeeEarning.SelectedItem.Text.Trim()),
                                            Convert.ToString(cmbSelectionTypeEmployeeEarningAccount.SelectedItem.Text.Trim()),
                                            chkIndividualPages.Checked, varSelectedMonth, varSelectedYear) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeDocumentExpiry);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeDeduction:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_Employee_Deduction.rpt"));
                                        if (objWS_Report.EmployeeDeduction(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                            Convert.ToByte(cmbSelectionTypeEmployee_EmployeeDeduction.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeDeduction.SelectedValue),
                                            Convert.ToByte(cmbSelectionTypeEmployeeDeductionAccount.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployeeDeductionAccount.SelectedValue),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeDeduction.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeDeduction.Value),
                                            Convert.ToInt32(hdfEmployeeDeductionAccountCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeDeductionAccountCodeID.Value),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                            Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] as DataSet),
                                            Convert.ToString((Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] as DataSet),
                                            Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                            txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(), txtJobCode.Text.Trim(),
                                            txtJob.Text.Trim(), txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            txtGradeCode.Text.Trim(), txtGrade.Text.Trim(), txtPositionCode.Text.Trim(),
                                            txtPosition.Text.Trim(), Convert.ToString(cmbSelectionTypeEmployee_EmployeeDeduction.SelectedItem.Text.Trim()),
                                            Convert.ToString(cmbSelectionTypeEmployeeDeductionAccount.SelectedItem.Text.Trim()), chkIndividualPages.Checked, chkIncludeZeroBalanceInformation.Checked, varSelectedMonth, varSelectedYear) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeDocumentExpiry);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeAttendance:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_Employee_Attendance.rpt"));
                                        if (objWS_Report.Employee_Attendance(this, myReportDocument,
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                            txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                            txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                            txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                            txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                            txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                            cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                            Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                            //Convert.ToDateTime(txtAsOnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAsOnDate.Text))),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet),
                                            chkDisplayOnlyAsymmetrical.Checked, false, Convert.ToByte(cmbAsymmetricAttendanceType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAsymmetricAttendanceType.SelectedValue), Convert.ToByte(cmbTimeInTimeOut.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTimeInTimeOut.SelectedValue), cmbAsymmetricAttendanceType.SelectedItem.Text.Trim(), cmbTimeInTimeOut.SelectedItem.Text.Trim())
                                            == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeDeduction);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeIncrement:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_Employee_Increment.rpt"));
                                        if (objWS_Report.Employee_Increment(Session, this, myReportDocument,
                                            Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                            cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                            txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                            txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                            txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                            txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                            txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                            Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                            Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet), false
                                            //chkDisplayOnlyAsymmetrical.Checked
                                            )
                                            == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeSalaryInformation:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_EmployeeSalaryStructure.rpt"));
                                        if (objWS_Report.Employee_Salary_Structure(this, myReportDocument,
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                            txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                            txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                            txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                            txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                            txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                            chkDisplayAsPerSalaryStructure.Checked,
                                            Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                            cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                            //Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtStartingDate.Text))),
                                            //Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEndingDate.Text))),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet),
                                            Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)),
                                            false
                                            , Convert.ToDecimal(txtFromSalary.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtFromSalary.Text))
                                            , Convert.ToDecimal(txtToSalary.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtToSalary.Text))
                                            , Convert.ToInt32(hdfESSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfESSalaryHeadID.Value)
                                            //chkDisplayOnlyAsymmetrical.Checked
                                            )
                                            == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip:
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_hr_Employee_payslip_New.rpt"));
                                        //if (objWS_Report.Employee_PaySlip(this, myReportDocument,
                                        //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        //    Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                        //    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                        //    txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                        //    Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                        //    txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                        //    Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                        //    txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                        //    Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                        //    txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                        //    Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                        //    txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                        //    Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                        //    cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                        //    Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                        //    Convert.ToInt32(hdfCalendarPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCalendarPeriodID.Value),
                                        //    Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName),
                                        //    Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                        //    (Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet),
                                        //    chkDisplayOnlyAsymmetrical.Checked, chkIncludePayslip.Checked, varSelectedMonth,varSelectedYear)
                                        //    == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        //{
                                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeDeduction);
                                        //    return;
                                        //}


                                        if (objWS_Report.Employee_PaySlip_new(this, myReportDocument, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                           Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                            chkIncludePayslip.Checked, varSelectedMonth, varSelectedYear,0,"") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeEmployee_EmployeeDeduction);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeLeaveStatement:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_Leave_Statement.rpt"));
                                        if (objWS_Report.Leave_Statement(Session, this, myReportDocument,
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtOrganizationUnitCode.Text.Trim(), txtOrganizationUnit.Text.Trim(),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value), txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value), txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value), txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeLeaveStatement.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeLeaveStatement.Value), txtEmployeeCode_EmployeeLeaveStatement.Text.Trim(), txtEmployee_EmployeeLeaveStatement.Text.Trim(),
                                            chkEmployeeWalkOut.Checked, Convert.ToDateTime(dtpLeaveDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpLeaveDate.SelectedDate)), varSelectedMonth, varSelectedYear
                                            ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeLeaveStatement);
                                            return;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee_Document_Information:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_Employee_Document_Information.rpt"));
                                        if (objWS_Report.Employee_Document_Informantion(Session, this, myReportDocument,
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtOrganizationUnitCode.Text.Trim(), txtOrganizationUnit.Text.Trim(),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value), txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value), txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value), txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue), cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value), txtEmployeeCode_EmployeeAttendance_PaySlip.Text.Trim(), txtEmployee_EmployeeAttendance_PaySlip.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypeDocumentExpiry.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeDocumentExpiry.SelectedValue), cmbSelectionTypeDocumentExpiry.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfIdentificationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIdentificationID.Value),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName), Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet,
                                            Convert.ToString((Session["Admin_MIdentification_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["Admin_MIdentification_Detail_DataSet"] as DataSet).Tables[0].TableName), Session["Admin_MIdentification_Detail_DataSet"] as DataSet,
                                           varSelectedMonth, varSelectedYear) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry:
                                    {
                                        //For Document Expiry on startdate we assigned Server date and end date is used in backend for calculation thus in case of printing 
                                        //report as per system config we passed end date as start date
                                        myReportDocument.Load(Server.MapPath("rpt_hr_Document_expiry.rpt"));
                                        if (objWS_Report.Document_Expiry(Session, this, myReportDocument,
                                            chkPrintAsPerSystemConfig.Checked,
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                            chkPrintAsPerSystemConfig.Checked ? Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)) : Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                            Convert.ToByte(cmbLanguage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLanguage.SelectedValue),
                                            cmbLanguage.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfIdentificationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIdentificationID.Value),
                                            Convert.ToByte(cmbSelectionTypeDocumentExpiry.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeDocumentExpiry.SelectedValue),
                                            cmbSelectionTypeDocumentExpiry.SelectedItem.Text.Trim(),
                                            Convert.ToString((Session["Admin_MIdentification_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["Admin_MIdentification_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["Admin_MIdentification_Detail_DataSet"] as DataSet)
                                            ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeDocumentExpiry);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Grade:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_MGrade_Register.rpt"));
                                        if (objWS_Report.RPT_HR_Grade_Register(Session, this, myReportDocument,
                                            Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue),
                                            cmbDocumentstatus.SelectedItem.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypePayScale.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypePayScale.SelectedValue),
                                            cmbSelectionTypePayScale.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfPayScaleIDWithSeletionType.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayScaleIDWithSeletionType.Value),
                                            Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)),
                                            Convert.ToString((Session["HR_MPayScale_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["HR_MPayScale_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["HR_MPayScale_Detail_DataSet"] as DataSet), false
                                            ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Job:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_MJob_Register.rpt"));
                                        if (objWS_Report.RPT_HR_Job_Register(Session, this, myReportDocument,
                                            Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue),
                                            cmbDocumentstatus.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfJobLevelUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobLevelUserDefineTypeID.Value),
                                            txtJobLevelCode.Text.Trim(), txtJobLevelDescription.Text.Trim(),
                                            Convert.ToInt32(hdfJobClassificationUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobClassificationUserDefineTypeID.Value),
                                            txtJobClassificationCode.Text.Trim(), txtJobClassificationDescription.Text.Trim(),
                                            Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)), false
) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_PayScale:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_MPayScale_Register.rpt"));
                                        if (objWS_Report.RPT_HR_PayScale_Register(Session, this, myReportDocument,
                                            Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue),
                                            cmbDocumentstatus.SelectedItem.Text.Trim(),
                                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                            cmbCurrency.SelectedItem.Text.Trim(),
                                            Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)),
                                            false
                                            ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Position:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_MPosition_Register.rpt"));
                                        if (objWS_Report.RPT_HR_Position_Register(Session, this, myReportDocument,
                                            Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue),
                                            Convert.ToInt32(hdfDepartmentIDPosition.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentIDPosition.Value),
                                            Convert.ToInt32(hdfJobIDPosition.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobIDPosition.Value),
                                            Convert.ToInt16(txtBondDuration.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBondDuration.Text.Trim())),
                                            Convert.ToByte(cmbBondDuration.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBondDuration.SelectedValue),
                                            Convert.ToInt16(txtNoticeDuration.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNoticeDuration.Text.Trim())),
                                            Convert.ToByte(cmbNoticeDuration.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoticeDuration.SelectedValue),
                                            Convert.ToDecimal(txtSDFrom.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSDFrom.Text.Trim())),
                                            Convert.ToDecimal(txtSDTo.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSDTo.Text.Trim()))
                                            ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement:
                                    {
                                        switch (Convert.ToByte(cmbReportType.SelectedValue))
                                        {
                                            case (byte)(BL_Common.Common.Enum_Auto_MM_ReportType.Age):
                                                {
                                                    myReportDocument.Load(Server.MapPath("rpt_hr_Employee_Statement_Age.rpt"));
                                                    if (objWS_Report.Employee_Statement(Session, this, myReportDocument,
                                                       Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                       Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                                       Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                                       txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                                       Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                                       txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                                       Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                                       txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                                       Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                                       txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                                       Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                                       txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                                       Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                                       cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                                       Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                                       Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                                                       txtGeneralLedgerAccountCode.Text.Trim(), txtGeneralLedgerAccount.Text.Trim(),
                                                       Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                       Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                                       Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName),
                                                       Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                                       (Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet),
                                                       chkIncludeZeroBalanceInformation.Checked, chkIncludeSaleRelatedInfo.Checked, chkViewConsolidated.Checked, chkIncludeGroupCompanyInfo.Checked, false, (byte)(BL_Common.Common.Enum_Auto_MM_ReportType.Age), varSelectedMonth, varSelectedYear)
                                                       == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                    {
                                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                        return;
                                                    }
                                                }

                                                break;
                                            case (byte)(BL_Common.Common.Enum_Auto_MM_ReportType.Summary):
                                                {
                                                    myReportDocument.Load(Server.MapPath("rpt_hr_Employee_Statement_Summary.rpt"));
                                                    if (objWS_Report.Employee_Statement(Session, this, myReportDocument,
                                                       Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                       Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                                       Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                                       txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                                       Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                                       txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                                       Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                                       txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                                       Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                                       txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                                       Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                                       txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                                       Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                                       cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                                       Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                                       Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                                                       txtGeneralLedgerAccountCode.Text.Trim(), txtGeneralLedgerAccount.Text.Trim(),
                                                       Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                       Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                                       Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName),
                                                       Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                                       (Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet),
                                                       chkIncludeZeroBalanceInformation.Checked, chkIncludeSaleRelatedInfo.Checked, chkViewConsolidated.Checked, chkIncludeGroupCompanyInfo.Checked, true, (byte)(BL_Common.Common.Enum_Auto_MM_ReportType.Summary), varSelectedMonth, varSelectedYear)
                                                       == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                    {
                                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                        return;
                                                    }
                                                }
                                                break;


                                            case (byte)(BL_Common.Common.Enum_Auto_MM_ReportType.Earning_Deduction):
                                                {
                                                    myReportDocument.Load(Server.MapPath("rpt_hr_Employee_earning_deduction_statement.rpt"));
                                                    if (objWS_Report.Employee_Statement_EarningDeduction(Session, this, myReportDocument,
                                                       Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                       Convert.ToString(txtOrganizationUnitCode.Text.Trim()), txtOrganizationUnit.Text.Trim(),
                                                       Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                                       txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                                       Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                                       txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                                       Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                                       txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                                       Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                                       txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                                       Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                                       txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                                       Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                                       cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                                       Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                                       Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                       Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                                       varSelectedMonth, varSelectedYear,
                                                       Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName),
                                                       Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                                       (Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet))
                                                       == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                    {
                                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                        return;
                                                    }
                                                }

                                                break;
                                        }


                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_MEmployee_Information.rpt"));
                                        if (objWS_Report.Employee_Information(Session, this, myReportDocument,
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee),
                                            Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                            cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                            Convert.ToInt32(objLogin_Information.LoginCompanyID),
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            txtOrganizationUnitCode.Text.Trim(), txtOrganizationUnit.Text.Trim(),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                            txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                            txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                            txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                            txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                            txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                            Convert.ToInt32(hdfPayScaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayScaleID.Value),
                                            txtPayScaleCode.Text.Trim(), txtPayScale.Text.Trim(),
                                            Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value),
                                            txtSalaryHeadCode.Text.Trim(), txtSalaryHead.Text.Trim(),
                                            Convert.ToInt32(hdfParentTimeTableID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTimeTableID.Value),
                                            txtTimeTableCode.Text.Trim(), txtTimeTable.Text.Trim(),
                                            Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)),
                                            chkExEmployeeInfo.Checked,
                                            Convert.ToByte(txtMonth.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMonth.Text.Trim()),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName), Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet
                                            , false, Convert.ToInt32(cmbnationality.SelectedValue), Convert.ToInt32(hdfQualificationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfQualificationID.Value),
                                            cmbnationality.Text, txtQualification.Text, txtQualificationCode.Text) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeProfile:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_hr_Employee_Profile.rpt"));
                                        if (objWS_Report.Employee_Profile(Session, this, myReportDocument,
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee),
                                            Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue),
                                            cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfEmployeeID_EmployeeAttendance_PaySlip.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID_EmployeeAttendance_PaySlip.Value),
                                            Convert.ToInt32(objLogin_Information.LoginCompanyID),
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            txtOrganizationUnitCode.Text.Trim(), txtOrganizationUnit.Text.Trim(),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                            txtWarehouseCode.Text.Trim(), txtWarehouse.Text.Trim(),
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                            txtDepartmentCode.Text.Trim(), txtDepartment.Text.Trim(),
                                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                                            txtGradeCode.Text.Trim(), txtGrade.Text.Trim(),
                                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                            txtJobCode.Text.Trim(), txtJob.Text.Trim(),
                                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                                            txtPositionCode.Text.Trim(), txtPosition.Text.Trim(),
                                            Convert.ToInt32(hdfPayScaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayScaleID.Value),
                                            txtPayScaleCode.Text.Trim(), txtPayScale.Text.Trim(),
                                            Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value),
                                            txtSalaryHeadCode.Text.Trim(), txtSalaryHead.Text.Trim(),
                                            Convert.ToInt32(hdfParentTimeTableID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTimeTableID.Value),
                                            txtTimeTableCode.Text.Trim(), txtTimeTable.Text.Trim(),
                                            Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)),
                                            chkExEmployeeInfo.Checked,
                                            Convert.ToByte(txtMonth.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMonth.Text.Trim()),
                                            Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0].TableName), Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet
                                            , false, Convert.ToInt32(cmbnationality.SelectedValue), Convert.ToInt32(hdfQualificationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfQualificationID.Value),
                                            cmbnationality.Text, txtQualification.Text, txtQualificationCode.Text, chkQualificationAndTraningInformation.Checked, chkSalaryStructureIncrementInformation.Checked, chkExpenrianceDocumentInformation.Checked, chkEmployeeAssignmentFamilyInformation.Checked, varSelectedMonth, varSelectedYear) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString() + "\n" + ex.Message + "\n" + ex.InnerException);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                }
            }
        }

        #region Set_Duration_Information

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        private void clear_Position_Control()
        {
            hdfDepartmentIDPosition.Value = "";
            txtDepartmentCodePosition.Text = "";
            txtDepartmentPosition.Text = "";

            hdfJobIDPosition.Value = "";
            txtJobCodePosition.Text = "";
            txtJobPosition.Text = "";

            txtBondDuration.Text = "";
            cmbBondDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

            txtNoticeDuration.Text = "";
            cmbNoticeDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

            txtSDFrom.Text = "";
            txtSDTo.Text = "";
        }

        private void clear_Search_Criteria()
        {
            if (!pnlSearchCriteria.Visible)
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";

                hdfWarehouseID.Value = "";
                txtWarehouse.Text = "";
                txtWarehouseCode.Text = "";

                hdfDepartmentID.Value = "";
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";

                hdfGradeID.Value = "";
                txtGrade.Text = "";
                txtGradeCode.Text = "";

                hdfJobID.Value = "";
                txtJob.Text = "";
                txtJobCode.Text = "";

                hdfPositionID.Value = "";
                txtPositionCode.Text = "";
                txtPosition.Text = "";

            }
        }

        public void Set_Duration_Default_Value()
        {
            DateTime varStartDate, varEndDate;
            BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
            dtpStartingDate.SelectedDate = Convert.ToDateTime(varStartDate.ToShortDateString());
            dtpEndingDate.SelectedDate = Convert.ToDateTime(varEndDate.ToShortDateString());

            //Set_Calendar_Property(dtpStartingDate, varStartDate);
            //Set_Calendar_Property(dtpEndingDate, varEndDate);
        }

        public void OptionDuration_Change()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (optDuration.Checked == true)
            {
                cmbDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = Convert.ToDateTime(varStartDate.ToShortDateString());
                dtpEndingDate.SelectedDate = Convert.ToDateTime(varEndDate.ToShortDateString());

                //Set_Calendar_Property(dtpStartingDate, varStartDate);
                //Set_Calendar_Property(dtpEndingDate, varEndDate);
            }
            else if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }

            dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
        }

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;

                //Set_Calendar_Property(dtpStartingDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEndingDate, objLogin_Information.ServerDate);

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                }

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = Convert.ToDateTime(varStartDate.ToShortDateString());
                dtpEndingDate.SelectedDate = Convert.ToDateTime(varEndDate.ToShortDateString());

                //Set_Calendar_Property(dtpStartingDate, varStartDate);
                //Set_Calendar_Property(dtpEndingDate, varEndDate);

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;

                    //Set_Calendar_Property(dtpStartingDate, objLogin_Information.ServerDate);
                    //Set_Calendar_Property(dtpEndingDate, objLogin_Information.ServerDate);
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion

        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DateTime varStartDate, varEndDate;
            BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
            dtpStartingDate.SelectedDate = Convert.ToDateTime(varStartDate.ToShortDateString());
            dtpEndingDate.SelectedDate = Convert.ToDateTime(varEndDate.ToShortDateString());

            //Set_Calendar_Property(dtpStartingDate, varStartDate);
            //Set_Calendar_Property(dtpEndingDate, varEndDate);

            dtpStartingDate.Enabled = false;
            dtpEndingDate.Enabled = false;

            if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;

                //Set_Calendar_Property(dtpStartingDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEndingDate, objLogin_Information.ServerDate);
            }
            //Set_Duration_Information(false);
        }



        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (pnlEmployeeSalary.Visible)
                {
                    if ((Convert.ToDecimal(txtFromSalary.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtFromSalary.Text))) != 0)
                        && (Convert.ToDecimal(txtToSalary.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtToSalary.Text))) != 0))
                    {
                        if (Convert.ToDecimal(txtFromSalary.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtFromSalary.Text)) > Convert.ToDecimal(txtToSalary.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtToSalary.Text)))
                        {
                            ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromSalary);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (pnlDuration.Visible)
                {
                    if (Convert.ToInt16(cmbReport.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement)
                        && (Convert.ToInt16(cmbReport.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry))
                        )
                    {
                        if (dtpStartingDate.SelectedDate != null)
                        {
                            if (Convert.ToDateTime(dtpStartingDate.SelectedDate).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(dtpStartingDate.SelectedDate).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                            {
                                //ajxmngr.Alert(lblCust.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Custom_Range_From_Date_FinacialYearDateViolation]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (dtpEndingDate.SelectedDate != null)
                        {
                            if (Convert.ToDateTime(dtpEndingDate.SelectedDate).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(dtpEndingDate.SelectedDate).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Custom_Range_To_Date_FinacialYearDateViolation]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                if (pnlEmployeeEarning.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeEarning.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeInformation_EmployeeEarning_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_EmployeeEarning);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToByte(cmbSelectionTypeEmployeeEarningAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeEarningAccountInformation_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeEarningAccountInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlPayScaleWithSelectionType.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypePayScale.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MPayScale_Detail_DataSet"] as DataSet).Tables[0], pconst_grdPayScale_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPayScale);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                }

                if (pnlEmployeeDeduction.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeDeduction.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeInformation_EmployeeDeduction_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_EmployeeDeduction);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToByte(cmbSelectionTypeEmployeeDeductionAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeDeductionAccountInformation_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeDeductionAccountInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlEmployeeAttendance_PaySlip.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_EmployeeAttendance_PaySlip);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlDocumentExpiry.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeDocumentExpiry.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_MIdentification_Detail_DataSet"] as DataSet).Tables[0], pconst_grdIdentificationInformation_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentificationInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlBond.Visible)
                {
                    if (Convert.ToInt32(txtBondDuration.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtBondDuration.Text.Trim())) != 0 && Convert.ToByte(cmbBondDuration.SelectedValue) == 0 || Convert.ToInt32(txtBondDuration.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtBondDuration.Text.Trim())) == 0 && Convert.ToByte(cmbBondDuration.SelectedValue) != 0)
                    {
                        ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBondDuration);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(txtNoticeDuration.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtNoticeDuration.Text.Trim())) != 0 && Convert.ToByte(cmbNoticeDuration.SelectedValue) == 0 || Convert.ToInt32(txtNoticeDuration.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtNoticeDuration.Text.Trim())) == 0 && Convert.ToByte(cmbNoticeDuration.SelectedValue) != 0)
                    {
                        ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoticeDuration);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(txtBondDuration.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtBondDuration.Text.Trim())) != 0 && Convert.ToInt32(txtNoticeDuration.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtNoticeDuration.Text.Trim())) != 0)
                    {
                        if (cmbBondDuration.SelectedValue == cmbNoticeDuration.SelectedValue)
                        {
                            if (Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtBondDuration.Text)) < Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtNoticeDuration.Text)))
                            {
                                ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoticeDuration);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {
                            if (Convert.ToByte(cmbBondDuration.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Day))
                            {
                                if (Convert.ToByte(cmbNoticeDuration.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Months) || Convert.ToByte(cmbNoticeDuration.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Years))
                                {
                                    ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoticeDuration);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                            if (Convert.ToByte(cmbBondDuration.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Months))
                            {
                                if (Convert.ToByte(cmbNoticeDuration.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Years))
                                {
                                    ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                    cmbNoticeDuration.Focus();
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }

                if (pnlAsOnDate.Visible)
                {

                    if (dtpAsOnDate.SelectedDate != null)
                    {
                        if (Convert.ToDateTime(dtpAsOnDate.SelectedDate).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(dtpAsOnDate.SelectedDate).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_As_On_Date_FinacialYearDateViolation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAsOnDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlDuration.Visible == true)
                {
                    if (optDuration.Checked == true)
                    {
                        if (Convert.ToByte(cmbDuration.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDuration.SelectedValue) == 0)
                        {
                            ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (optCustomRange.Checked == true)
                    {
                        if (dtpStartingDate.SelectedDate == null || dtpEndingDate.SelectedDate == null)
                        {
                            ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)).Date > Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)).Date)
                        {
                            ajxmngr.Alert((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (
                            (Convert.ToInt16(cmbReport.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry))
                        )
                    {
                        if (Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }
        #endregion

        private void Clear_Page_Control()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                cmbReportType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                rqfvReportType.Enabled = false;

                cmbAsymmetricAttendanceType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAsymmetricAttendanceType.Enabled = false;
                cmbTimeInTimeOut.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbTimeInTimeOut.Enabled = false;
                optTimeInTimeOut.Enabled = false;
                optLeaveType.Enabled = false;
                optLeaveType.Checked = true;
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";
                hdfDepartmentID.Value = "";

                txtGrade.Text = "";
                txtGradeCode.Text = "";
                hdfGradeID.Value = "";

                txtJob.Text = "";
                txtJobCode.Text = "";
                hdfJobID.Value = "";

                txtPosition.Text = "";
                txtPositionCode.Text = "";
                hdfPositionID.Value = "";

                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                hdfOrganizationUnitID.Value = "";

                txtWarehouse.Text = "";
                txtWarehouseCode.Text = "";
                hdfWarehouseID.Value = "";

                txtEmployeeEarningAccount.Text = "";
                txtEmployeeEarningAccountCode.Text = "";
                hdfEmployeeEarningAccountCodeID.Value = "";

                txtEmployeeDeductionAccount.Text = "";
                txtEmployeeDeductionAccountCode.Text = "";
                hdfEmployeeDeductionAccountCodeID.Value = "";

                txtEmployeeCode_EmployeeEarning.Text = "";
                txtEmployee_EmployeeEarning.Text = "";
                hdfEmployeeID_EmployeeEarning.Value = "";

                txtEmployeeCode_EmployeeDeduction.Text = "";
                txtEmployee_EmployeeDeduction.Text = "";
                hdfEmployeeID_EmployeeDeduction.Value = "";

                txtEmployeeCode_EmployeeAttendance_PaySlip.Text = "";
                txtEmployee_EmployeeAttendance_PaySlip.Text = "";
                hdfEmployeeID_EmployeeAttendance_PaySlip.Value = "";

                txtEmployeeCode_EmployeeLeaveStatement.Text = "";
                txtEmployee_EmployeeLeaveStatement.Text = "";
                hdfEmployeeID_EmployeeLeaveStatement.Value = "";

                txtIdentificationCode.Text = "";
                txtIdentification.Text = "";
                hdfIdentificationID.Value = "";

                hdfCalendarPeriodID.Value = "";
                txtCalendarPeriodCode.Text = "";
                txtCalendarPeriod.Text = "";

                hdfPayScaleID.Value = "";
                txtPayScaleCode.Text = "";
                txtPayScale.Text = "";

                hdfJobClassificationUserDefineTypeID.Value = "";
                txtJobClassificationCode.Text = "";
                txtJobClassificationDescription.Text = "";

                hdfJobLevelUserDefineTypeID.Value = "";
                txtJobLevelCode.Text = "";
                txtJobLevelDescription.Text = "";

                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";

                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenter.Text = "";

                hdfChartOfAccountID.Value = "";
                txtChartOfAccountCode.Text = "";
                txtChartOfAccount.Text = "";

                hdfSalaryHeadID.Value = "";
                txtSalaryHeadCode.Text = "";
                txtSalaryHead.Text = "";

                hdfESSalaryHeadID.Value = "";
                txtESSalaryHeadCode.Text = "";
                txtESSalaryHead.Text = "";

                hdfTimeTableID.Value = "";
                hdfParentTimeTableID.Value = "";
                txtTimeTableCode.Text = "";
                txtTimeTable.Text = "";

                hdfPayScaleIDWithSeletionType.Value = "";
                txtPayScaleWithSelectionType.Text = "";
                txtPayScaleCodeWithSelectionType.Text = "";

                chkDisplayAsPerSalaryStructure.Checked = false;

                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbBondDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNoticeDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtBondDuration.Text = "";
                txtNoticeDuration.Text = "";

                txtSDFrom.Text = "";
                txtSDTo.Text = "";

                chkViewConsolidated.Checked = false;
                chkLedgerGroup.Checked = false;
                chkIncludeGroupCompanyInfo.Checked = false;

                hdfGeneralLedgerAccountID.Value = "";
                txtGeneralLedgerAccountCode.Text = "";
                txtGeneralLedgerAccount.Text = "";
                rqfvAccountGroup.Enabled = false;

                hdfJobIDPosition.Value = "";
                txtJobCodePosition.Text = "";
                txtJobPosition.Text = "";

                hdfDepartmentIDPosition.Value = "";
                txtDepartmentCodePosition.Text = "";
                txtDepartmentPosition.Text = "";

                cmbDocumentstatus.Items.Clear();
                dtpAsOnDate.SelectedDate = null;
                //Set_Calendar_Property(dtpAsOnDate, objLogin_Information.ServerDate);
                chkPrintAsPerSystemConfig.Checked = false;

                //cmbReport.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbReport.SelectedItem.Text = "";
                cmbDocumentstatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDocumentstatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                Set_Panel_Default_Visibility();
                setDocumentExpiryControl();
                Set_Grid_Value_From_DataSet_Employee_EmployeeEarning(true);
                Set_Grid_Value_From_DataSet_Employee_EmployeeDeduction(true);
                Set_Grid_Value_From_DataSet_Employee_EmployeeAttendance_PaySlip(true);
                Set_Grid_Value_From_DataSet_EmployeeEarningAccount(true);
                Set_Grid_Value_From_DataSet_EmployeeDeductionAccount(true);
                Set_Grid_Value_From_DataSet_DocumentExpiry(true);
                Set_Grid_Value_From_DataSet_PayScale(true);

                rqfvEmployeeCode_EmployeeEarning.Enabled = false;
                rqfvEmployeeCode_EmployeeDeduction.Enabled = false;
                rqfvEmployeeCode_EmployeeAttendance_PaySlip.Enabled = false;
                rqfvEmployeeEarningAccountCode.Enabled = false;
                rqfvEmployeeDeductionAccountCode.Enabled = false;
                rqfvEmployeeCode_EmployeeLeaveStatement.Enabled = false;
                rqfvIdentificationCode.Enabled = false;
                rqfvExEmployeeInfo.Enabled = false;
                rqfvAsOnDate.Enabled = false;
                chkDisplayOnlyAsymmetrical.Checked = false;
                chkIncludeZeroBalanceInformation.Checked = false;
                chkIndividualPages.Checked = false;
                chkExEmployeeInfo.Checked = false;
                setExEmployeeInfo();

                pnlCompanyChartOfAccountSelection.Visible = false;
                rqfvChartOfAccount.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }

        }

        private void SetSelectColumn_EmployeeEarningAccountInformation()
        {
            DataSet SQL_MyDataSet_Detail_Information_EmployeeEarningAccount = new DataSet();
            SQL_MyDataSet_Detail_Information_EmployeeEarningAccount = Session["FI_ACC_MEmployeeEarningAccount_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdEmployeeEarningAccountInformation.MasterTableView.Items.Count; i++)
            {
                (grdEmployeeEarningAccountInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_EmployeeEarningAccount.Tables[0].Rows[i][pconst_grdEmployeeEarningAccountInformation_ColIndex_Select]);
            }
        }

        protected void grdEmployeeEarningAccountInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdEmployeeEarningAccountInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdEmployeeEarningAccountInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdEmployeeEarningAccountInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdEmployeeEarningAccountInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdEmployeeEarningAccountInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdEmployeeEarningAccountInformation.Items.Count; i++)
                {
                    grdEmployeeEarningAccountInformation.Items[i].Edit = true;
                }
                grdEmployeeEarningAccountInformation.Rebind();
                SetSelectColumn_EmployeeEarningAccountInformation();
                ViewState["grdEmployeeEarningAccountInformation_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn_EmployeeInformation_EmployeeEarning()
        {
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning = new DataSet();
            SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning = Session["HR_MEmployee_EmployeeEarning_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdEmployeeInformation_EmployeeEarning.MasterTableView.Items.Count; i++)
            {
                (grdEmployeeInformation_EmployeeEarning.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Employee_EmployeeEarning.Tables[0].Rows[i][pconst_grdEmployeeInformation_EmployeeEarning_ColIndex_Select]);
            }
        }

        protected void grdEmployeeInformation_EmployeeEarning_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdEmployeeInformation_EmployeeEarning_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdEmployeeInformation_EmployeeEarning.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdEmployeeInformation_EmployeeEarning.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdEmployeeInformation_EmployeeEarning_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdEmployeeInformation_EmployeeEarning_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdEmployeeInformation_EmployeeEarning.Items.Count; i++)
                {
                    grdEmployeeInformation_EmployeeEarning.Items[i].Edit = true;
                }
                grdEmployeeInformation_EmployeeEarning.Rebind();
                SetSelectColumn_EmployeeInformation_EmployeeEarning();
                ViewState["grdEmployeeInformation_EmployeeEarning_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn_EmployeeDeductionAccountInformation()
        {
            DataSet SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount = new DataSet();
            SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount = Session["FI_ACC_MEmployeeDeductionAccount_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdEmployeeDeductionAccountInformation.MasterTableView.Items.Count; i++)
            {
                (grdEmployeeDeductionAccountInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_EmployeeDeductionAccount.Tables[0].Rows[i][pconst_grdEmployeeDeductionAccountInformation_ColIndex_Select]);
            }
        }

        protected void grdEmployeeDeductionAccountInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdEmployeeDeductionAccountInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdEmployeeDeductionAccountInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdEmployeeDeductionAccountInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdEmployeeDeductionAccountInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdEmployeeDeductionAccountInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdEmployeeDeductionAccountInformation.Items.Count; i++)
                {
                    grdEmployeeDeductionAccountInformation.Items[i].Edit = true;
                }
                grdEmployeeDeductionAccountInformation.Rebind();
                SetSelectColumn_EmployeeDeductionAccountInformation();
                ViewState["grdEmployeeDeductionAccountInformation_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn_EmployeeInformation_EmployeeDeduction()
        {
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = new DataSet();
            SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction = Session["HR_MEmployee_EmployeeDeduction_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdEmployeeInformation_EmployeeDeduction.MasterTableView.Items.Count; i++)
            {
                (grdEmployeeInformation_EmployeeDeduction.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Employee_EmployeeDeduction.Tables[0].Rows[i][pconst_grdEmployeeInformation_EmployeeDeduction_ColIndex_Select]);
            }
        }

        protected void grdEmployeeInformation_EmployeeDeduction_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdEmployeeInformation_EmployeeDeduction_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdEmployeeInformation_EmployeeDeduction.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdEmployeeInformation_EmployeeDeduction.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdEmployeeInformation_EmployeeDeduction_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdEmployeeInformation_EmployeeDeduction_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdEmployeeInformation_EmployeeDeduction.Items.Count; i++)
                {
                    grdEmployeeInformation_EmployeeDeduction.Items[i].Edit = true;
                }
                grdEmployeeInformation_EmployeeDeduction.Rebind();
                SetSelectColumn_EmployeeInformation_EmployeeDeduction();
                ViewState["grdEmployeeInformation_EmployeeDeduction_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn_EmployeeInformation_EmployeeAttendance_PaySlip()
        {
            DataSet SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip = new DataSet();
            SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip = Session["HR_MEmployee_EmployeeAttendance_PaySlip_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdEmployeeInformation_EmployeeAttendance_PaySlip.MasterTableView.Items.Count; i++)
            {
                (grdEmployeeInformation_EmployeeAttendance_PaySlip.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Employee_EmployeeAttendance_PaySlip.Tables[0].Rows[i][pconst_grdEmployeeInformation_EmployeeAttendance_PaySlip_ColIndex_Select]);
            }
        }

        protected void grdEmployeeInformation_EmployeeAttendance_PaySlip_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdEmployeeInformation_EmployeeAttendance_PaySlip_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdEmployeeInformation_EmployeeAttendance_PaySlip.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdEmployeeInformation_EmployeeAttendance_PaySlip.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdEmployeeInformation_EmployeeAttendance_PaySlip_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdEmployeeInformation_EmployeeAttendance_PaySlip_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdEmployeeInformation_EmployeeAttendance_PaySlip.Items.Count; i++)
                {
                    grdEmployeeInformation_EmployeeAttendance_PaySlip.Items[i].Edit = true;
                }
                grdEmployeeInformation_EmployeeAttendance_PaySlip.Rebind();
                SetSelectColumn_EmployeeInformation_EmployeeAttendance_PaySlip();
                ViewState["grdEmployeeInformation_EmployeeAttendance_PaySlip_Edit_Row"] = false;
            }
        }

        #region payScale Grid Events
        private void SetSelectColumn_PayScale()
        {
            DataSet SQL_MyDataSet_Detail_Information_PayScale = new DataSet();
            SQL_MyDataSet_Detail_Information_PayScale = Session["HR_MPayScale_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdPayScale.MasterTableView.Items.Count; i++)
            {
                (grdPayScale.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_PayScale.Tables[0].Rows[i][pconst_grdPayScale_ColIndex_Select]);
            }
        }

        protected void grdPayScale_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdPayScale_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdPayScale.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdPayScale.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdPayScale_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdPayScale_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdPayScale.Items.Count; i++)
                {
                    grdPayScale.Items[i].Edit = true;
                }
                grdPayScale.Rebind();
                SetSelectColumn_PayScale();
                ViewState["grdPayScale_Edit_Row"] = false;
            }
        }
        #endregion

        private void SetSelectColumn_IdentificationInformation()
        {
            DataSet SQL_MyDataSet_Detail_Information_Identification = new DataSet();
            SQL_MyDataSet_Detail_Information_Identification = Session["Admin_MIdentification_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdIdentificationInformation.MasterTableView.Items.Count; i++)
            {
                (grdIdentificationInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Identification.Tables[0].Rows[i][pconst_grdIdentificationInformation_ColIndex_Select]);
            }
        }

        protected void grdIdentificationInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdIdentificationInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdIdentificationInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdIdentificationInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdIdentificationInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdIdentificationInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdIdentificationInformation.Items.Count; i++)
                {
                    grdIdentificationInformation.Items[i].Edit = true;
                }
                grdIdentificationInformation.Rebind();
                SetSelectColumn_IdentificationInformation();
                ViewState["grdIdentificationInformation_Edit_Row"] = false;
            }
        }

        #region Image Button Click Events

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }

        protected void imgbtnJob_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobCode_TextChanged(sender, e);
        }

        protected void imgbtnJobPosition_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobCodePosition_TextChanged(sender, e);
        }

        protected void imgbtnTimeTable_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTimeTableCode_TextChanged(sender, e);
        }

        protected void imgbtnJobClassificationCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobClassificationCode_TextChanged(sender, e);
        }

        protected void imgbtnDepartment_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        protected void imgbtnQualification_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtQualification_TextChanged(sender, e);
        }

        protected void imgbtnDepartmentPosition_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCodePosition_TextChanged(sender, e);
        }

        protected void imgbtnGrade_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGradeCode_TextChanged(sender, e);
        }

        protected void imgbtnPosition_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositionCode_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeCode_EmployeeEarning_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_EmployeeEarning_TextChanged(sender, e);
        }

        protected void imgbtnPayScale_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayScaleCode_TextChanged(sender, e);
        }

        protected void imgbtnPayScaleWithSelectionType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayScaleCodeWithSelectionType_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeCode_EmployeeDeduction_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_EmployeeDeduction_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeCode_EmployeeAttendance_PaySlip_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_EmployeeAttendance_PaySlip_TextChanged(sender, e);
        }

        protected void imgbtnSalaryHead_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalaryHead_TextChanged(sender, e);
        }

        protected void imgbtnESSalaryHead_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtESSalaryHeadCode_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeCode_EmployeeLeaveStatement_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_EmployeeLeaveStatement_TextChanged(sender, e);
        }

        protected void imgbtnJobLevelCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobLevelCode_TextChanged(sender, e);

        }

        protected void imgbtnIdentificationCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIdentificationCode_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeEarningAccountCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeEarningAccountCode_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeDeductionAccountCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeDeductionAccountCode_TextChanged(sender, e);
        }

        protected void imgbtnCalendarPeriodCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCalendarPeriodCode_TextChanged(sender, e);
        }

        protected void imgbtnChartOfAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtChartOfAccountCode_TextChanged(sender, e);
        }

        protected void imgbtnCompany_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnCostCenterCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        #endregion

        #region Text Change Events

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow, txtCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, BL_Common.Common.Enum_SituationID.Two);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow, txtCostCenterCode.Text.Trim(), 0, Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, BL_Common.Common.Enum_SituationID.Four);
            ViewState["ImageButtonClicked"] = false;
            hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtCostCenter.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
            }
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
                (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany,
                txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow,
                0, 0, txtCompanyCode.Text.Trim(), false, true,
                Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value),
                Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue),
                BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            hdfChartOfAccountID.Value = My_DataRow["ChartofaccountID"].ToString();
            txtChartOfAccountCode.Text = My_DataRow["ChartofaccountCode"].ToString();
            txtChartOfAccount.Text = My_DataRow["Chartofaccount"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                rqfvChartOfAccount.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
            else
            {
                rqfvChartOfAccount.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartOfAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtChartOfAccountCode.ID, out My_DataRow, 0, txtChartOfAccountCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfChartOfAccountID.Value = My_DataRow["ID"].ToString();
            txtChartOfAccountCode.Text = My_DataRow["Code"].ToString();
            txtChartOfAccount.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
            }

            hdfGeneralLedgerAccountID.Value = "";
            txtGeneralLedgerAccountCode.Text = "";
            txtGeneralLedgerAccount.Text = "";
        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtWarehouseCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWarehouseCode.Text = My_DataRow["Code"].ToString();
            txtWarehouse.Text = My_DataRow["Description"].ToString();
            if (hdfWarehouseID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
        }

        //protected void txtEmployeeCode_EmployeeEarning_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Report, txtEmployeeCode_EmployeeEarning.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeEarning.ID, out My_DataRow, 0, 0, 0, 0, 0, txtEmployeeCode_EmployeeEarning.Text.Trim(), 0, 0, Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfEmployeeID_EmployeeEarning.Value = My_DataRow["ID"].ToString();
        //    txtEmployeeCode_EmployeeEarning.Text = My_DataRow["Code"].ToString();
        //    txtEmployee_EmployeeEarning.Text = My_DataRow["Description"].ToString();

        //    if (hdfEmployeeID_EmployeeEarning.Value != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeEarning);
        //    }
        //}
        protected void txtEmployeeCode_EmployeeEarning_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode_EmployeeEarning.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeEarning.ID, out My_DataRow,
                (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                                                                                       // 1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID_EmployeeEarning.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode_EmployeeEarning.Text = My_DataRow["Code"].ToString();
            txtEmployee_EmployeeEarning.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID_EmployeeEarning.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeEarning);
            }


        }
        //protected void txtEmployeeCode_EmployeeDeduction_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Report, txtEmployeeCode_EmployeeDeduction.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeDeduction.ID, out My_DataRow, 0, 0, 0, 0, 0, txtEmployeeCode_EmployeeDeduction.Text.Trim(), 0, 0, Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfEmployeeID_EmployeeDeduction.Value = My_DataRow["ID"].ToString();
        //    txtEmployeeCode_EmployeeDeduction.Text = My_DataRow["Code"].ToString();
        //    txtEmployee_EmployeeDeduction.Text = My_DataRow["Description"].ToString();

        //    if (hdfEmployeeID_EmployeeDeduction.Value != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeDeduction);
        //    }
        //}
        protected void txtEmployeeCode_EmployeeDeduction_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode_EmployeeDeduction.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeDeduction.ID, out My_DataRow,
                //1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID_EmployeeDeduction.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode_EmployeeDeduction.Text = My_DataRow["Code"].ToString();
            txtEmployee_EmployeeDeduction.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID_EmployeeDeduction.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeDeduction);
            }


        }


        protected void txtPayScaleCodeWithSelectionType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode_EmployeeAttendance_PaySlip.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeAttendance_PaySlip.ID, out My_DataRow, 0, 0, 0, 0, 0, txtEmployeeCode_EmployeeAttendance_PaySlip.Text.Trim(), 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false,
                (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale,
                txtPayScaleCodeWithSelectionType.Text.Trim(), false, true, txtPayScaleCodeWithSelectionType.ID, out My_DataRow,
                0, 0, txtPayScaleCodeWithSelectionType.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            ViewState["ImageButtonClicked"] = false;
            hdfPayScaleIDWithSeletionType.Value = My_DataRow["ID"].ToString();
            txtPayScaleCodeWithSelectionType.Text = My_DataRow["Code"].ToString();
            txtPayScaleWithSelectionType.Text = My_DataRow["Description"].ToString();

            if (hdfPayScaleIDWithSeletionType.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCodeWithSelectionType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCodeWithSelectionType);
            }
        }


        protected void txtPayScaleCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode_EmployeeAttendance_PaySlip.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeAttendance_PaySlip.ID, out My_DataRow, 0, 0, 0, 0, 0, txtEmployeeCode_EmployeeAttendance_PaySlip.Text.Trim(), 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale, txtPayScaleCode.Text.Trim(), true, true, txtPayScaleCode.ID, out My_DataRow, 0, 0, txtPayScaleCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            ViewState["ImageButtonClicked"] = false;
            hdfPayScaleID.Value = My_DataRow["ID"].ToString();
            txtPayScaleCode.Text = My_DataRow["Code"].ToString();
            txtPayScale.Text = My_DataRow["Description"].ToString();

            if (hdfPayScaleID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCode);
            }
        }

        protected void txtEmployeeCode_EmployeeAttendance_PaySlip_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode_EmployeeAttendance_PaySlip.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeAttendance_PaySlip.ID, out My_DataRow
               , (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 0//Ou
                              , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID                                                                                                                // 1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                );

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Report, txtEmployeeCode_EmployeeAttendance_PaySlip.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeAttendance_PaySlip.ID, out My_DataRow, 0, 0, 0, 0, 0, txtEmployeeCode_EmployeeAttendance_PaySlip.Text.Trim(), 0, 0, Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID_EmployeeAttendance_PaySlip.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode_EmployeeAttendance_PaySlip.Text = My_DataRow["Code"].ToString();
            txtEmployee_EmployeeAttendance_PaySlip.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID_EmployeeAttendance_PaySlip.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeAttendance_PaySlip);
            }
        }

        protected void txtJobLevelCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtJobLevelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobLevelCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobLevel, txtJobLevelCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            hdfJobLevelUserDefineTypeID.Value = My_DataRow["ID"].ToString();
            txtJobLevelCode.Text = My_DataRow["Code"].ToString();
            txtJobLevelDescription.Text = My_DataRow["Description"].ToString();
            if (hdfJobLevelUserDefineTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobLevelCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobLevelCode);
            }

        }

        //protected void txtEmployeeCode_EmployeeLeaveStatement_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Report, txtEmployeeCode_EmployeeLeaveStatement.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeLeaveStatement.ID, out My_DataRow, 0, 0, 0, 0, 0, txtEmployeeCode_EmployeeLeaveStatement.Text.Trim(), 0, 0, Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
        //    //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode_EmployeeLeaveStatement.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeLeaveStatement.ID, out My_DataRow, 1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value));


        //    ViewState["ImageButtonClicked"] = false;
        //    hdfEmployeeID_EmployeeLeaveStatement.Value = My_DataRow["ID"].ToString();
        //    txtEmployeeCode_EmployeeLeaveStatement.Text = My_DataRow["Code"].ToString();
        //    txtEmployee_EmployeeLeaveStatement.Text = My_DataRow["Description"].ToString();
        //    if (My_DataRow["DateOfJoining"].ToString() != "")
        //    {
        //        txtJoiningDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["DateOfJoining"].ToString()).ToShortDateString());
        //    }
        //    else
        //    {
        //        txtJoiningDate.Text = "";
        //    }

        //    if (My_DataRow["RenewalDate"].ToString() != "")
        //    {
        //        txtRenewalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["RenewalDate"].ToString()).ToShortDateString());
        //    }
        //    else
        //    {
        //        txtRenewalDate.Text = "";
        //    }

        //    if (hdfEmployeeID_EmployeeLeaveStatement.Value != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkEmployeeWalkOut);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeLeaveStatement);
        //    }
        //}
        protected void txtEmployeeCode_EmployeeLeaveStatement_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Report, txtEmployeeCode_EmployeeLeaveStatement.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeLeaveStatement.ID, out My_DataRow, 0, 0, 0, 0, 0, txtEmployeeCode_EmployeeLeaveStatement.Text.Trim(), 0, 0, Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode_EmployeeLeaveStatement.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode_EmployeeLeaveStatement.ID, out My_DataRow,
                (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 0//Ou
                     , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID                                                                                                                        //1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID_EmployeeLeaveStatement.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode_EmployeeLeaveStatement.Text = My_DataRow["Code"].ToString();
            txtEmployee_EmployeeLeaveStatement.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID_EmployeeLeaveStatement.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkEmployeeWalkOut);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeLeaveStatement);
            }


        }
        protected void txtTimeTableCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MTimeTable, txtTimeTableCode.Text.Trim(), false, true, txtTimeTableCode.ID, out My_DataRow,
                0, 0, txtTimeTableCode.Text.Trim(), objLogin_Information.NullDate, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;

            hdfTimeTableID.Value = My_DataRow["ID"].ToString();
            hdfParentTimeTableID.Value = My_DataRow["ParentTimeTableID"].ToString();
            txtTimeTableCode.Text = My_DataRow["Code"].ToString();
            txtTimeTable.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTimeTableCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTimeTableCode);
            }
        }

        protected void txtGradeCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGradeCode.ID, out My_DataRow);
            hdfGradeID.Value = My_DataRow["ID"].ToString();
            txtGradeCode.Text = My_DataRow["Code"].ToString();
            txtGrade.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
            }
        }

        //protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
        //        ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
        //        (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment,
        //        txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow,
        //        0, txtDepartmentCode.Text.Trim(), 0, (byte)BL_Common.Common.Enum_SituationID.None);
        //    ViewState["ImageButtonClicked"] = false;

        //    hdfDepartmentID.Value = My_DataRow["ID"].ToString();
        //    txtDepartmentCode.Text = My_DataRow["Code"].ToString();
        //    txtDepartment.Text = My_DataRow["Description"].ToString();
        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
        //    }
        //}
        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }
        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow);

            hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
            txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
            txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (txtGeneralLedgerAccountCode.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
        }

        protected void imgbtnGeneralLedgerAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }

        protected void txtDepartmentCodePosition_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
                (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment,
                txtDepartmentCodePosition.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCodePosition.ID, out My_DataRow,
                0, txtDepartmentCodePosition.Text.Trim(), 0, (byte)BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfDepartmentIDPosition.Value = My_DataRow["ID"].ToString();
            txtDepartmentCodePosition.Text = My_DataRow["Code"].ToString();
            txtDepartmentPosition.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCodePosition);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCodePosition);
            }
        }


        protected void txtJobCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;


            hdfJobID.Value = My_DataRow["ID"].ToString();
            txtJobCode.Text = My_DataRow["Code"].ToString();
            txtJob.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
        }

        protected void txtJobCodePosition_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob,
                txtJobCodePosition.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCodePosition.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;


            hdfJobIDPosition.Value = My_DataRow["ID"].ToString();
            txtJobCodePosition.Text = My_DataRow["Code"].ToString();
            txtJobPosition.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCodePosition);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCodePosition);
            }
        }

        protected void txtPositionCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition,
                txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out My_DataRow,
                0, 0, txtPositionCode.Text.Trim(), Convert.ToDateTime(objLogin_Information.NullDate), 0, 0, 0, 0, false, true, (byte)BL_Common.Common.Enum_SituationID.Two);

            hdfPositionID.Value = My_DataRow["ID"].ToString();
            txtPositionCode.Text = My_DataRow["Code"].ToString();
            txtPosition.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }

        }



        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtEmployeeEarningAccountCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeEarningAccountDefination, txtEmployeeEarningAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeEarningAccountCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeEarningAccountCodeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeEarningAccountCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeEarningAccount.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }

        }

        protected void txtJobClassificationCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtJobClassificationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobClassificationCode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobClassification, txtJobClassificationCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfJobClassificationUserDefineTypeID.Value = My_DataRow["ID"].ToString();
            txtJobClassificationCode.Text = My_DataRow["Code"].ToString();
            txtJobClassificationDescription.Text = My_DataRow["Description"].ToString();
            if (hdfJobClassificationUserDefineTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
            }
        }

        protected void txtEmployeeDeductionAccountCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, txtEmployeeDeductionAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeDeductionAccountCode.ID, out My_DataRow);
            hdfEmployeeDeductionAccountCodeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeDeductionAccountCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDeductionAccount.Text = My_DataRow["Description"].ToString();
            //hdfEmployeeDeductionAccountCodeID.Value = My_DataRow["EmployeeEarningAccountDefinationID"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountCode);
            }
        }

        protected void txtSalaryHead_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead,
                txtSalaryHeadCode.Text.Trim(), true, true, txtSalaryHeadCode.ID, out My_DataRow, txtSalaryHeadCode.Text.Trim(), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            hdfSalaryHeadID.Value = My_DataRow["ID"].ToString();
            txtSalaryHeadCode.Text = My_DataRow["Code"].ToString();
            txtSalaryHead.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
            }
        }

        protected void txtESSalaryHeadCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead,
                txtESSalaryHeadCode.Text.Trim(), true, true, txtESSalaryHeadCode.ID, out My_DataRow, txtESSalaryHeadCode.Text.Trim(), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            hdfESSalaryHeadID.Value = My_DataRow["ID"].ToString();
            txtESSalaryHeadCode.Text = My_DataRow["Code"].ToString();
            txtESSalaryHead.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtESSalaryHeadCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtESSalaryHeadCode);
            }
        }

        protected void txtIdentificationCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtIdentificationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIdentificationCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification, txtIdentificationCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfIdentificationID.Value = My_DataRow["ID"].ToString();
            txtIdentificationCode.Text = My_DataRow["Code"].ToString();
            txtIdentification.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIdentificationCode);
            }
        }

        protected void txtCalendarPeriodCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail, txtCalendarPeriodCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCalendarPeriodCode.ID, out My_DataRow, objLogin_Information.LoginPayrollCalendarID, txtCalendarPeriodCode.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;

            hdfCalendarPeriodID.Value = My_DataRow["ID"].ToString();
            txtCalendarPeriodCode.Text = My_DataRow["Code"].ToString();
            txtCalendarPeriod.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCalendarPeriodCode);
            }
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Reports);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterID);
                                            varControlArrayList.Add(txtCostCenterCode);
                                            varControlArrayList.Add(txtCostCenter);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCostCenterID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(hdfChartOfAccountID);
                                            varControlArrayList.Add(txtChartOfAccountCode);
                                            varControlArrayList.Add(txtChartOfAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                rqfvChartOfAccount.Enabled = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                            else
                                            {
                                                rqfvChartOfAccount.Enabled = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtChartOfAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfChartOfAccountID);
                                            varControlArrayList.Add(txtChartOfAccountCode);
                                            varControlArrayList.Add(txtChartOfAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfChartOfAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWarehouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWarehouseCode);
                                            varControlArrayList.Add(txtWarehouse);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfWarehouseID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayScaleCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayScaleID);
                                            varControlArrayList.Add(txtPayScaleCode);
                                            varControlArrayList.Add(txtPayScale);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfPayScaleID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtPayScaleCodeWithSelectionType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayScaleIDWithSeletionType);
                                            varControlArrayList.Add(txtPayScaleCodeWithSelectionType);
                                            varControlArrayList.Add(txtPayScaleWithSelectionType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfPayScaleIDWithSeletionType.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCodeWithSelectionType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayScaleCodeWithSelectionType);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalaryHeadCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalaryHeadID);
                                            varControlArrayList.Add(txtSalaryHeadCode);
                                            varControlArrayList.Add(txtSalaryHead);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfSalaryHeadID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtESSalaryHeadCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfESSalaryHeadID);
                                            varControlArrayList.Add(txtESSalaryHeadCode);
                                            varControlArrayList.Add(txtESSalaryHead);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfESSalaryHeadID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtESSalaryHeadCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtESSalaryHeadCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MTimeTable:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTimeTableCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfTimeTableID);
                                            varControlArrayList.Add(hdfParentTimeTableID);
                                            varControlArrayList.Add(txtTimeTableCode);
                                            varControlArrayList.Add(txtTimeTable);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfTimeTableID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTimeTableCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTimeTableCode);
                                            }
                                        }
                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                //    {

                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPositionCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPositionID);
                                            varControlArrayList.Add(txtPositionCode);
                                            varControlArrayList.Add(txtPosition);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfPositionID.Value != "")
                                            {

                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob:
                                    {
                                        if (varSearchComponent[2].ToString() == txtJobCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobID);
                                            varControlArrayList.Add(txtJobCode);
                                            varControlArrayList.Add(txtJob);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfJobID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtJobCodePosition.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobIDPosition);
                                            varControlArrayList.Add(txtJobCodePosition);
                                            varControlArrayList.Add(txtJobPosition);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfJobIDPosition.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCodePosition);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCodePosition);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentID);
                                            varControlArrayList.Add(txtDepartmentCode);
                                            varControlArrayList.Add(txtDepartment);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfDepartmentID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtDepartmentCodePosition.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentIDPosition);
                                            varControlArrayList.Add(txtDepartmentCodePosition);
                                            varControlArrayList.Add(txtDepartmentPosition);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfDepartmentIDPosition.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCodePosition);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCodePosition);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeEarningAccountDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeEarningAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeEarningAccountCodeID);
                                            varControlArrayList.Add(txtEmployeeEarningAccountCode);
                                            varControlArrayList.Add(txtEmployeeEarningAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmployeeEarningAccountCodeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningAccountCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGradeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGradeID);
                                            varControlArrayList.Add(txtGradeCode);
                                            varControlArrayList.Add(txtGrade);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtGradeCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                            varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                            varControlArrayList.Add(txtGeneralLedgerAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtGeneralLedgerAccountCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtIdentificationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfIdentificationID);
                                            varControlArrayList.Add(txtIdentificationCode);
                                            varControlArrayList.Add(txtIdentification);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfIdentificationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIdentificationCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtJobLevelCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobLevelUserDefineTypeID);
                                            varControlArrayList.Add(txtJobLevelCode);
                                            varControlArrayList.Add(txtJobLevelDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (txtJobCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobLevelCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobLevelCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtJobClassificationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobClassificationUserDefineTypeID);
                                            varControlArrayList.Add(txtJobClassificationCode);
                                            varControlArrayList.Add(txtJobClassificationDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (txtJobClassificationCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtQualificationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfQualificationID);
                                            varControlArrayList.Add(txtQualificationCode);
                                            varControlArrayList.Add(txtQualification);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfQualificationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbnationality);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQualificationCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCalendarPeriodCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCalendarPeriodID);
                                            varControlArrayList.Add(txtCalendarPeriodCode);
                                            varControlArrayList.Add(txtCalendarPeriod);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfCalendarPeriodID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCalendarPeriodCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeDeductionAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeDeductionAccountCodeID);
                                            varControlArrayList.Add(txtEmployeeDeductionAccountCode);
                                            varControlArrayList.Add(txtEmployeeDeductionAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfEmployeeDeductionAccountCodeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtEmployeeCode_EmployeeEarning.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfEmployeeID_EmployeeEarning);
                                //            varControlArrayList.Add(txtEmployeeCode_EmployeeEarning);
                                //            varControlArrayList.Add(txtEmployee_EmployeeEarning);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                //            if (hdfEmployeeID_EmployeeEarning.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeEarning);
                                //            }
                                //        }

                                //        if (varSearchComponent[2].ToString() == txtEmployeeCode_EmployeeDeduction.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfEmployeeID_EmployeeDeduction);
                                //            varControlArrayList.Add(txtEmployeeCode_EmployeeDeduction);
                                //            varControlArrayList.Add(txtEmployee_EmployeeDeduction);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                //            if (hdfEmployeeID_EmployeeEarning.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeDeduction);
                                //            }
                                //        }

                                //        if (varSearchComponent[2].ToString() == txtEmployeeCode_EmployeeAttendance_PaySlip.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfEmployeeID_EmployeeAttendance_PaySlip);
                                //            varControlArrayList.Add(txtEmployeeCode_EmployeeAttendance_PaySlip);
                                //            varControlArrayList.Add(txtEmployee_EmployeeAttendance_PaySlip);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                //            if (hdfEmployeeID_EmployeeAttendance_PaySlip.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeAttendance_PaySlip);
                                //            }
                                //        }

                                //        if (varSearchComponent[2].ToString() == txtEmployeeCode_EmployeeLeaveStatement.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfEmployeeID_EmployeeLeaveStatement);
                                //            varControlArrayList.Add(txtEmployeeCode_EmployeeLeaveStatement);
                                //            varControlArrayList.Add(txtEmployee_EmployeeLeaveStatement);
                                //            varControlArrayList.Add(txtJoiningDate);
                                //            varControlArrayList.Add(txtRenewalDate);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_11, varSearchComponent.Length);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                //            if (hdfEmployeeID_EmployeeLeaveStatement.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeLeaveStatement);
                                //            }
                                //        }
                                //    }
                                // break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {

                                        if (varSearchComponent[2].ToString() == txtEmployeeCode_EmployeeLeaveStatement.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID_EmployeeLeaveStatement);
                                            varControlArrayList.Add(txtEmployeeCode_EmployeeLeaveStatement);
                                            varControlArrayList.Add(txtEmployee_EmployeeLeaveStatement);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfEmployeeID_EmployeeLeaveStatement.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode_EmployeeLeaveStatement);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkEmployeeWalkOut);
                                            }

                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void txtQualification_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtQualificationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtQualificationCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification, txtQualificationCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

            hdfQualificationID.Value = My_DataRow["ID"].ToString();
            txtQualificationCode.Text = My_DataRow["Code"].ToString();
            txtQualification.Text = My_DataRow["Description"].ToString();

            if ((hdfQualificationID.Value) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbnationality);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQualificationCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtLeaveDate.ID)
        //    {
        //        calLeaveDate.VisibleDate = varDate;
        //        calLeaveDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtAsOnDate.ID)
        //    {
        //        calAsOnDate.VisibleDate = varDate;
        //        calAsOnDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtStartingDate.ID)
        //    {
        //        calStartingDate.VisibleDate = varDate;
        //        calStartingDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEndingDate.ID)
        //    {
        //        calEndingDate.VisibleDate = varDate;
        //        calEndingDate.SelectedDate = varDate;
        //    }
        //}

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    //Set_Calendar_Property(sender, varSelectedDate);
                    //Set_Focus_To_Next_Control((sender as TextBox));
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //protected void calLeaveDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceLeaveDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calLeaveDate.SelectedDate.ToShortDateString()));
        //    //Set_Focus_To_Next_Control(txtLeaveDate);
        //}

        //protected void calAsOnDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceAsOnDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calAsOnDate.SelectedDate.ToShortDateString()));
        //    //Set_Focus_To_Next_Control(txtAsOnDate);
        //}

        //protected void calStartingDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceStartingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calStartingDate.SelectedDate.ToShortDateString()));
        //    //Set_Focus_To_Next_Control(txtStartingDate);
        //}

        //protected void calEndingDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEndingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEndingDate.SelectedDate.ToShortDateString()));
        //    //Set_Focus_To_Next_Control(txtEndingDate);
        //}
    }
}
