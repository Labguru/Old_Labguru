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
using AjaxControlToolkit;

namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployeePersonalInformation : System.Web.UI.Page
    {
        //*** Replace HR_memployee With the your table name 
        //*** Replace WS_HR With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_memployee = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        //*** Address Contact Grid
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Attribute1 = "Attribute1";
        const string pconst_grd_Description = "Description";
        const string pconst_grd_OtherLanguage = "Language";
        const string pconst_grd_Description1 = "Description1";
        const string pconst_grd_AttributeID = "AttributeID";
        const string pconst_grd_ValidRange = "ValidRange";
        const string pconst_grd_AttributeFormatTypeID = "AttributeFormatTypeID";
        const string pconst_grd_InfoTypeID = "InfoTypeID";
        const string pconst_grd_Compulsory = "Compulsory";
        const string pconst_grd_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grd_ClassManagementID = "ClassManagementID";
        const string pconst_grd_ClassAttributeID = "ClassAttributeID";

        const int pconst_grd_ColIndex_Code = 0;
        const int pconst_grd_ColIndex_Attribute = 1;
        const int pconst_grd_ColIndex_Attribute1 = 2;
        const int pconst_grd_ColIndex_Description = 3;
        const int pconst_grd_ColIndex_OtherLanguage = 4;
        const int pconst_grd_ColIndex_Description1 = 5;
        const int pconst_grd_ColIndex_AttributeID = 6;
        const int pconst_grd_ColIndex_ValidRange = 7;
        const int pconst_grd_ColIndex_AttributeFormatTypeID = 8;
        const int pconst_grd_ColIndex_InfoTypeID = 9;
        const int pconst_grd_ColIndex_Compulsory = 10;
        const int pconst_grd_ColIndex_AttributeValidRangeID = 11;
        const int pconst_grd_ColIndex_ClassManagementID = 12;
        const int pconst_grd_ColIndex_ClassAttributeID = 13;
        //*** Address Contact Grid


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //rqfvEmployeeCode.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvEmployeeName.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvDOB.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvgender.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvMaritalStatus.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                //rqfvnationality.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                ////rqfvReligion.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                //rqfvDOJ.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                ////rqfvDepartmentCode.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                ////rqfvDesignation.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();

                revOfficialemailid.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                revPersonalemailid.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_memployee_DataSet"] == null ? null : (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_memployee_DataSet"] == null ? null : (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (DataTable)(Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (DataTable)(Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                //btnPrint_Top.Enabled = Convert.ToBoolean((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report]["Hasprivilege"]);

                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (DataTable)(Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (DataTable)(Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                //btnPrint.Enabled = Convert.ToBoolean((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report]["Hasprivilege"]);

                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["EmployeeID"] = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                hdfEmployeeID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();

                txtEmployeeCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtEmployeeName.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeePhoto"] as byte[] == null)
                {
                    Session["ImageFile"] = null;
                    rbimgEmployeePhoto.ImageUrl = DBNull.Value.ToString();
                    rbimgEmployeePhoto.DataValue = Session["ImageFile"] as byte[];
                    rbimgEmployeePhoto.DataBind();

                    //rbimgEmployeePhoto.Visible = false;
                }
                else
                {
                    //rbimgEmployeePhoto.Visible = true;
                    Session["ImageFile"] = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeePhoto"] as byte[];
                    rbimgEmployeePhoto.DataValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeePhoto"] as byte[];
                    rbimgEmployeePhoto.DataBind();
                }

                txtRefEntryNumber.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                txtProbationPeriodUnit.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProbationPeriodUnit"].ToString());
                cmbDurationTypeID.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProbationPeriodDurationID"].ToString();
                txtDateOfJoin.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfJoining"]).ToShortDateString());
                if (((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RenewalDate"]) == DBNull.Value)
                {
                    txtRenewalDate.Text = "";
                }
                else
                {
                    txtRenewalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RenewalDate"]).ToShortDateString());
                }
                txtDateOfBirth.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfBirth"]).ToShortDateString());

                //txtDepartmentCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString();
                //txtDepartment.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Department"].ToString();
                //hdfDepartmentID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();

                cmbEmployeetype.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeID"].ToString();

                txtReasonForSeparation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineTypeCode"].ToString();
                txtReasonForSeparationdescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineType"].ToString();
                hdfReasonForSeparationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineTypeID"].ToString();

                txtOfficialemailid.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OfficialEmailID"].ToString();
                txtPersonalemailid.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PersonalEmailID"].ToString();

                chkPurchasingGroupMember.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PurchasingGroupMember"]);
                //checkPurchasingGroupMember();
                if (chkPurchasingGroupMember.Checked)
                {
                    lnkbtnAssignPurchGrpMember.Enabled = true;
                    lnkbtnAssignPurchGrpMember.Attributes.Add("OnClick", "Open_AssignEmployee_To_PurchasingGroup('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + "')");
                }
                else
                {
                    lnkbtnAssignPurchGrpMember.Enabled = false;
                    lnkbtnAssignPurchGrpMember.Attributes.Remove("onclick");
                }
                chkRaiseEmployeeDocumentExpiryAlert.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RaiseEmployeeDocumentExpiryAlert"]);
                Check_chkRaiseEmployeeDocumentExpiryAlert();

                chkSalaryDoesNotDependOnAttendance.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SalaryDoesNotDependOnAttendance"]);
                chkEmployeeIsPartner.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsPartner"]);
                chkEmployeeIsManager.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsManager"]);

                chkTicketMoneyApllicable.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TicketMoneyApplicable"]);
                chkTicketMoneyApllicable_check();
                txtAgreementfor.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Agreementfor"]).ToString());

                hdfAirticket.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicketID"].ToString();
                txtAirticketCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicketCode"].ToString();
                txtAirticket.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicket"].ToString();

                cmbbonustype.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BonusTypeID"].ToString();
                txtbonus.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Bonus"].ToString());
                txtUserCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserCode"].ToString();
                txtUserDescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["User"].ToString();
                hdfUserID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserID"].ToString();

                cmbGender.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GenderID"].ToString();
                cmbMaritalStatus.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MaritalStatusID"].ToString();
                cmbBloodGroup.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BloodGroupID"].ToString();
                cmbnationality.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["NationalityCountryID"].ToString();
                cmbReligion.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReligionID"].ToString();

                hdfAssetLocationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString();
                txtAssetLocationCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationCode"].ToString();
                txtAssetLocation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocation"].ToString();

                hdfCostCenterID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                txtCostCenterCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                txtCostCenter.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConfirmationDate"] == DBNull.Value)
                {
                    txtConfirmationDate.Text = "";
                }
                else
                {

                    txtConfirmationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConfirmationDate"]).ToShortDateString());
                }

                hdfEOSCalTemplateID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplateID"].ToString();
                txtEOSCalTemplateCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplateCode"].ToString();
                txtEOSCalTemplate.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplate"].ToString();

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"] == DBNull.Value)
                {
                    txtVacationStartDate.Text = "";
                }
                else
                {
                    txtVacationStartDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"]).ToShortDateString());
                }

                if (txtVacationStartDate.Text == "")
                {
                    txtVacationReentryDate.Text = "";
                    txtVacationReentryDate.ReadOnly = true;
                }
                else
                {
                    txtVacationReentryDate.ReadOnly = false;
                }

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] == DBNull.Value)
                {
                    txtVacationReentryDate.Text = "";
                }
                else
                {

                    txtVacationReentryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"]).ToShortDateString());
                }

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActualConfirmationDate"] == DBNull.Value)
                {
                    txtActualConfirmationDate.Text = "";
                }
                else
                {
                    txtActualConfirmationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActualConfirmationDate"]).ToShortDateString());
                }

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SeprationDate"] == DBNull.Value)
                {
                    txtSeprationDate.Text = "";
                }
                else
                {
                    txtSeprationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SeprationDate"]).ToShortDateString());
                }
                txtContactPerson.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                txtContactNo.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactNumber"].ToString();

                txtRelation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeCode"].ToString();
                txtRelationdescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineType"].ToString();
                hdfRelationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeID"].ToString();

                txtReasonForSeparation.Enabled = false;
                imgbtnReasonForSeparation.Enabled = false;
                txtSeprationDate.Enabled = false;
                //*** Screen wise changes

                txtAddressClassDescription.Text = "";
                txtContactClassDescription.Text = "";

                //*** Address Contact Grid
                Fill_Combo();
                Set_Grid_Value_From_DataSet_For_ClassInformation();
                ActivateRelatedButtonsDocument();
                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] = null;
                SetFocusOnFirstControl();
                //*** Address Contact Grid
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] = null;

                txtVacationAllowForDays1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays1"].ToString());
                txtVacationAllowForDays2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays2"].ToString());
                txtVacationAllowForDays3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays3"].ToString());
                txtVacationAllowForDays4.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays4"].ToString());

                txtVacationAllowAfterDays1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays1"].ToString());
                txtVacationAllowAfterDays2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays2"].ToString());
                txtVacationAllowAfterDays3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays3"].ToString());
                txtVacationAllowAfterDays4.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays4"].ToString());

                txtTotalServiceDays1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays1"].ToString());
                txtTotalServiceDays2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays2"].ToString());
                txtTotalServiceDays3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays3"].ToString());
                txtTotalServiceDays4.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays4"].ToString());

                lblCreatedBy.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                set_Link_Button_Information();
                SetFocusOnFirstControl();

                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows.Count.ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows.Count.ToString());
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                Sql_MyDataSet = (Session["HR_memployee_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                if (Sql_MyDataSet != null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeID"] = Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value);

                    if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Code"] = txtEmployeeCode.Text.Trim();
                    }
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Description"] = txtEmployeeName.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtRefEntryNumber.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProbationPeriodUnit"] = (Convert.ToInt16(txtProbationPeriodUnit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text)));
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProbationPeriodDurationID"] = Convert.ToByte(cmbDurationTypeID.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDurationTypeID.SelectedValue);
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeID"] = Convert.ToInt32(hdfDesignationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDesignationID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfJoining"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text);

                    if (txtRenewalDate.Text == "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RenewalDate"] = DBNull.Value;
                    }
                    else
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RenewalDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRenewalDate.Text);
                    }
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RenewalDate"] = txtRenewalDate.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfBirth"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfBirth.Text);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GenderID"] = Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MaritalStatusID"] = Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BloodGroupID"] = Convert.ToByte(cmbBloodGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBloodGroup.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["NationalityCountryID"] = Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReligionID"] = Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue);
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DepartmentCode"] = txtDepartmentCode.Text;
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Department"] = txtDepartment.Text;
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DepartmentID"] = Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeID"] = Convert.ToInt32(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue);
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeCode"] = txtDesignation.Text.Trim();
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineType"] = txtDesignationdescription.Text.Trim();
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeID"] = Convert.ToInt32(hdfDesignationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDesignationID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineTypeCode"] = txtReasonForSeparation.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineType"] = txtReasonForSeparationdescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineTypeID"] = Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OfficialEmailID"] = txtOfficialemailid.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PersonalEmailID"] = txtPersonalemailid.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PurchasingGroupMember"] = Convert.ToBoolean(chkPurchasingGroupMember.Checked);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RaiseEmployeeDocumentExpiryAlert"] = Convert.ToBoolean(chkRaiseEmployeeDocumentExpiryAlert.Checked);

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SalaryDoesNotDependOnAttendance"] = Convert.ToBoolean(chkSalaryDoesNotDependOnAttendance.Checked);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsPartner"] = Convert.ToBoolean(chkEmployeeIsPartner.Checked);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsManager"] = Convert.ToBoolean(chkEmployeeIsManager.Checked);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TicketMoneyApplicable"] = Convert.ToBoolean(chkTicketMoneyApllicable.Checked);

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirticketCode"] = txtAirticketCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Airticket"] = txtAirticket.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirticketID"] = Convert.ToInt32(hdfAirticket.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAirticket.Value);

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Agreementfor"] = Convert.ToByte(txtAgreementfor.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAgreementfor.Text.Trim()));
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BonusTypeID"] = Convert.ToByte(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Bonus"] = Convert.ToDecimal(txtbonus.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtbonus.Text.Trim()));
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeePhoto"] = Session["ImageFile"] as byte[];

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserCode"] = txtUserCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["User"] = txtUserDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserID"] = Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value);

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationID"] = Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationCode"] = txtAssetLocationCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocation"] = txtAssetLocation.Text.Trim();

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterID"] = Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterCode"] = txtCostCenterCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenter.Text.Trim();

                    if (txtConfirmationDate.Text == "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConfirmationDate"] = DBNull.Value;
                    }
                    else
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConfirmationDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtConfirmationDate.Text);
                    }

                    //if (txtVacationStartDate.Text == "")
                    //{
                    //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"] = DBNull.Value;
                    //}
                    //else
                    //{
                    //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"] = Convert.ToDateTime(txtVacationStartDate.Text == "" ? objLogin_Information.NullDate : txtVacationStartDate.Text) ;
                    //}

                    if (txtVacationReentryDate.Text == "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] = DBNull.Value;
                    }
                    else
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationReentryDate.Text);
                    }

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplateID"] = Convert.ToInt32(hdfEOSCalTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEOSCalTemplateID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplateCode"] = txtEOSCalTemplateCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplate"] = txtEOSCalTemplate.Text.Trim();

                    if (txtActualConfirmationDate.Text == "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActualConfirmationDate"] = DBNull.Value;
                    }
                    else
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActualConfirmationDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtActualConfirmationDate.Text);
                    }

                    if (txtSeprationDate.Text == "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SeprationDate"] = DBNull.Value;
                    }
                    else
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SeprationDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSeprationDate.Text);
                    }

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactPerson.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactNumber"] = txtContactNo.Text;

                    if (txtVacationAllowForDays1.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays1"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays1.Text);
                    }
                    if (txtVacationAllowForDays2.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays2"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays2.Text);
                    }
                    if (txtVacationAllowForDays3.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays3"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays3.Text);
                    }
                    if (txtVacationAllowForDays4.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays4"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays4.Text);
                    }

                    if (txtVacationAllowAfterDays1.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays1"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays1.Text);
                    }
                    if (txtVacationAllowAfterDays2.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays2"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays2.Text);
                    }
                    if (txtVacationAllowAfterDays3.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays3"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays3.Text);
                    }
                    if (txtVacationAllowAfterDays4.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays4"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays4.Text);
                    }

                    if (txtTotalServiceDays1.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays1"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays1.Text);
                    }
                    if (txtTotalServiceDays2.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays2"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays2.Text);
                    }
                    if (txtTotalServiceDays3.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays3"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text);
                    }
                    if (txtTotalServiceDays4.Text != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays4"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text);
                    }

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeCode"] = txtRelation.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineType"] = txtRelationdescription.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeID"] = Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value);

                    //*** Screen wise changes

                    Sql_MyDataSet.AcceptChanges();
                    Session["HR_memployee_DataSet"] = Sql_MyDataSet;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                ViewState["EmployeeID"] = 0;
                ViewState["Code"] = 0;

                txtEmployeeCode.Text = "";
                txtEmployeeName.Text = "";
                txtRefEntryNumber.Text = "";
                txtProbationPeriodUnit.Text = "";
                cmbDurationTypeID.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //hdfDesignationID.Value = ""; ;
                txtDateOfJoin.Text = "";
                txtDateOfBirth.Text = "";
                cmbGender.SelectedValue = "";
                cmbMaritalStatus.SelectedValue = "";
                cmbBloodGroup.SelectedValue = "";
                cmbnationality.SelectedValue = "";
                cmbReligion.SelectedValue = "";
                txtConfirmationDate.Text = "";
                txtActualConfirmationDate.Text = "";
                txtRenewalDate.Text = "";
                txtSeprationDate.Text = "";
                hdfReasonForSeparationID.Value = "";
                txtPersonalemailid.Text = "";
                txtOfficialemailid.Text = "";
                cmbEmployeetype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtReasonForSeparation.Text = "";
                chkPurchasingGroupMember.Checked = false;
                chkRaiseEmployeeDocumentExpiryAlert.Checked = false;
                chkEmployeeIsPartner.Checked = false;
                chkEmployeeIsManager.Checked = false;

                txtUserCode.Text = "";
                txtUserDescription.Text = "";
                hdfUserID.Value = "";
                lblUsercode.Font.Bold = false;
                //txtUserCode.Enabled = false;
                //txtUserDescription.Enabled = false;
                //imgbtnUser.Enabled = false;
                txtReasonForSeparationdescription.Text = "";
                hdfReasonForSeparationID.Value = "";
                txtContactPerson.Text = "";
                txtContactNo.Text = "";
                txtRelation.Text = "";
                txtRelationdescription.Text = "";
                hdfRelationID.Value = "";

                txtReasonForSeparation.Enabled = true;
                imgbtnReasonForSeparation.Enabled = true;
                txtSeprationDate.Enabled = true;
                chkTicketMoneyApllicable.Checked = false;
                chkSalaryDoesNotDependOnAttendance.Checked = false;
                txtAgreementfor.Text = "";
                txtbonus.Text = "";
                cmbbonustype.SelectedValue = "";
                hdfAirticket.Value = "";
                txtAirticketCode.Text = "";
                txtAirticket.Text = "";
                lblAirticket.Font.Bold = false;

                hdfAssetLocationID.Value = "";
                txtAssetLocationCode.Text = "";
                txtAssetLocation.Text = "";

                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenter.Text = "";

                txtVacationStartDate.Text = "";
                txtVacationReentryDate.Text = "";

                hdfEOSCalTemplateID.Value = "";
                txtEOSCalTemplateCode.Text = "";
                txtEOSCalTemplate.Text = "";

                txtVacationAllowForDays1.Text = "";
                txtVacationAllowForDays2.Text = "";
                txtVacationAllowForDays3.Text = "";
                txtVacationAllowForDays4.Text = "";

                txtVacationAllowAfterDays1.Text = "";
                txtVacationAllowAfterDays2.Text = "";
                txtVacationAllowAfterDays3.Text = "";
                txtVacationAllowAfterDays4.Text = "";

                txtTotalServiceDays1.Text = "";
                txtTotalServiceDays2.Text = "";
                txtTotalServiceDays3.Text = "";
                txtTotalServiceDays4.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Search_Relation_UDT();
                    Set_Default_Value_In_Controls();
                }
                //*** Screen wise changes

                txtAddressClassDescription.Text = "";
                //txtAddressClassCode.Text = "";
                //txtContactClassCode.Text = "";
                txtContactClassDescription.Text = "";

                lblMessage.Text = "";
                //hdfContactClassID.Value = "";
                Session["ImageFile"] = null;
                rbimgEmployeePhoto.ImageUrl = DBNull.Value.ToString();
                rbimgEmployeePhoto.DataValue = Session["ImageFile"] as byte[];
                rbimgEmployeePhoto.DataBind();


                ViewState["Update_Employee_Image"] = false;
                Fill_Combo();
                Set_Grid_Value_From_DataSet_For_ClassInformation();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] = null;



                //*** Address Contact Grid
                // adress contact grid code------------------------------- 
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";


                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                set_Link_Button_Information();
                ActivateRelatedButtons();
                ActivateRelatedButtonsDocument();
                SetFocusOnFirstControl();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] = null;

                Session["HR_memployee_DataAdapter"] = null;
                Session["HR_memployee_DataSet"] = null;
                ViewState["ConfirmationPostBack"] = false;
                ViewState["ConfirmationPostBack_Save"] = false;


                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region fill combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, Convert.ToInt32(ViewState["EmployeeID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, Convert.ToInt32(ViewState["EmployeeID"]), 0, false, true, false, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEmployeetype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_EmployeeType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMaritalStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_maritalstatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbnationality, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_country, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReligion, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_Religion, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGender, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_gender, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDurationTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbbonustype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Bonus_Type, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBloodGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_BloodGroup, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, objLogin_Information.LoginLanguageID, true);


                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, 0, 0, false, false, false, true);
            }
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee), objLogin_Information.LoginLanguageID, false);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice_Top, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee), objLogin_Information.LoginLanguageID, false);
            //cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            //cmbInvoice_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbMaritalStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_maritalstatus);
            cmbnationality.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_country);

            // cmbDurationTypeID.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_duration);

        }
        #endregion


        #region set Link Button

        protected void set_Link_Button_Information()
        {


            if ((bool)ViewState["ScreenInEditMode"])
            {
                chkPurchasingGroupMember.Enabled = true;
                if (chkPurchasingGroupMember.Checked == true)
                {
                    lnkbtnAssignPurchGrpMember.Enabled = true;
                }
                else
                {
                    lnkbtnAssignPurchGrpMember.Enabled = false;
                }
                ActivateRelatedButtons();

            }
            else
            {
                chkPurchasingGroupMember.Enabled = false;
                lnkbtnAssignPurchGrpMember.Enabled = false;
                lnkEmployeeAssignment.Enabled = false;
                lnkEmployeeAttendance.Enabled = false;
                lnkEmployeeIncrement.Enabled = false;
                lnkEmployeeInformationReport.Enabled = false;
                lnkSalaryStructure.Enabled = false;
                lnkAssetInformation.Enabled = false;
                DeactivateRelatedButtons();
            }
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + ViewState["EmployeeID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + ViewState["EmployeeID"].ToString() + "',0,0,true,0)", true);
        }
        protected void imgbtnRemoveLogo_OnClick(object sender, EventArgs e)
        {
            if (Session["ImageFile"] != null)
            {
                Session["ImageFile"] = null;
                rbimgEmployeePhoto.ImageUrl = DBNull.Value.ToString();
                rbimgEmployeePhoto.DataValue = null;
                rbimgEmployeePhoto.DataBind();
            }
        }

        #region Activate_Related_ButtonsDocument

        private void ActivateRelatedButtonsDocument()
        {

            btnUpload.Attributes.Add("onclick", "Open_ImageDetailWindow(" + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ")");

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["EmployeeID"]) + "','" + Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployeeCode.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtDesignation, txtDesignation.ID, imgbtnDesignation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonForSeparation, txtReasonForSeparation.ID, imgbtnReasonForSeparation.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_SeprationReason);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, txtUserCode, txtUserCode.ID, imgbtnUser.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtRelation, txtRelation.ID, imgbtnRelation.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode, txtAssetLocationCode.ID, imgbtnAssetLocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEOSCalculationTemplate, txtEOSCalTemplateCode, txtEOSCalTemplateCode.ID, imgbtnEOSCalTemplate.ID, "", 0, "");
        }


        protected void imgbtnEmployeeCode_click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.ToString(), true, true, txtEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                txtEmployeeCode.Text = My_DataRow["Code"].ToString();
                txtEmployeeName.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeName);
            }
        }

        protected void imgbtnRelation_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRelation_TextChanged(sender, e);
        }

        protected void imgbtnReasonForSeparation_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReasonForSeparation_TextChanged(sender, e);
        }

        protected void imgbtnUser_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtUserCode_TextChanged(sender, e);
        }

        protected void txtSeprationDate_SelectedDateChanged(object sender, EventArgs e)
        {
            if (txtSeprationDate.Text != "")
            {
                Search_Reason_For_Separation();
                //lblReasonForSeparation.Font.Bold = true;
            }
            else
            {
                txtReasonForSeparation.Text = "";
                txtReasonForSeparationdescription.Text = "";
                hdfReasonForSeparationID.Value = "";
                lblReasonForSeparation.Font.Bold = false;
            }
        }

        protected void txtDateOfJoin_SelectedDateChanged(object sender, EventArgs e)
        {
            ConfirmationDate();
            rdtabPersonalInfomation.SelectedIndex = 0;
            rdmulpagePersonalInfomation.SelectedIndex = 0;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
        }

        protected void cmbDurationTypeID_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConfirmationDate();
            rdtabPersonalInfomation.SelectedIndex = 0;
            rdmulpagePersonalInfomation.SelectedIndex = 0;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtActualConfirmationDate);
        }

        //protected void cmbInvoice_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    cmbInvoice_Top.SelectedValue = cmbInvoice.SelectedValue;
        //}

        //protected void cmbInvoice_Top_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    cmbInvoice.SelectedValue = cmbInvoice_Top.SelectedValue;
        //}

        protected void txtProbationPeriodUnit_TextChanged(object sender, EventArgs e)
        {
            ConfirmationDate();
            rdtabPersonalInfomation.SelectedIndex = 0;
            rdmulpagePersonalInfomation.SelectedIndex = 0;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDurationTypeID);
        }

        private void ConfirmationDate()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DateTime ProbationPeriod = objLogin_Information.NullDate;

            if ((txtDateOfJoin.Text != "") && (txtProbationPeriodUnit.Text != "") && (cmbDurationTypeID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (cmbDurationTypeID.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Day)))
                {
                    txtConfirmationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text)).AddDays(Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text))).ToShortDateString());
                }
                else if (cmbDurationTypeID.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Months)))
                {
                    txtConfirmationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text)).AddMonths(Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text))).ToShortDateString());
                }
                else if (cmbDurationTypeID.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Weeks)))
                {
                    txtConfirmationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text)).AddDays(Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text)) * 7).ToShortDateString());
                }
                else if (cmbDurationTypeID.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration.Years)))
                {
                    txtConfirmationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text)).AddYears(Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text))).ToShortDateString());
                }
            }
            else
            {
                txtConfirmationDate.Text = txtDateOfJoin.Text;
            }
        }

        private void ActivateRelatedButtons()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkFamilyspecialdetail.Enabled = true;
                lnkIdentificationknownlanguagedetail.Enabled = true;
                lnkbtnEmployeeReplacement.Enabled = true;
                lnkQualificationexperiencedetail.Enabled = true;


                lnkFamilyspecialdetail.Attributes.Add("OnClick", "Open_Employee_Family_SpDate('" + hdfEmployeeID.Value + "' ,'" + Server.UrlEncode(txtEmployeeCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtEmployeeName.Text).Replace("'", "\\'") + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + "')");
                lnkIdentificationknownlanguagedetail.Attributes.Add("OnClick", "Open_Employee_ID_Lang('" + hdfEmployeeID.Value + "' ,'" + Server.UrlEncode(txtEmployeeCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtEmployeeName.Text).Replace("'", "\\'") + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + "')");
                lnkbtnEmployeeReplacement.Attributes.Add("OnClick", "Open_EmployeeReplacement('" + hdfEmployeeID.Value + "' ,'" + Server.UrlEncode(txtEmployeeCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtEmployeeName.Text).Replace("'", "\\'") + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + "')");
                lnkQualificationexperiencedetail.Attributes.Add("OnClick", "Open_Employee_Qual_Exp_Training('" + hdfEmployeeID.Value + "' ,'" + Server.UrlEncode(txtEmployeeCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtEmployeeName.Text).Replace("'", "\\'") + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + "')");
                //lnkAccedintdetail.Attributes.Add("OnClick", "Open_Employee_Qual_Exp_Training('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + "')");
                if (chkPurchasingGroupMember.Checked == true)
                {
                    lnkbtnAssignPurchGrpMember.Enabled = true;
                    lnkbtnAssignPurchGrpMember.Attributes.Add("OnClick", "Open_AssignEmployee_To_PurchasingGroup('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + "')");
                }
                lnkEmployeeInformationReport.Enabled = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report);
                if ((hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkAssetInformation.Enabled = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Assets), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report);
                }
                else
                {
                    lnkAssetInformation.Enabled = false;
                }
                lnkSalaryStructure.Enabled = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeSalaryInformation), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report);
                lnkEmployeeIncrement.Enabled = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeIncrement), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report);
                lnkEmployeeAssignment.Enabled = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeAssignment), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report);
                lnkEmployeeAttendance.Enabled = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeAttendance), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report);

            }
            else
            {
                lnkFamilyspecialdetail.Enabled = false;
                lnkIdentificationknownlanguagedetail.Enabled = false;
                lnkbtnEmployeeReplacement.Enabled = false;
                lnkQualificationexperiencedetail.Enabled = false;

                lnkEmployeeInformationReport.Enabled = false;
                lnkAssetInformation.Enabled = false;
                lnkSalaryStructure.Enabled = false;
                lnkEmployeeIncrement.Enabled = false;
                lnkEmployeeAssignment.Enabled = false;
                lnkEmployeeAttendance.Enabled = false;

                lnkFamilyspecialdetail.Attributes.Remove("OnClick");
                lnkIdentificationknownlanguagedetail.Attributes.Remove("OnClick");
                lnkbtnEmployeeReplacement.Attributes.Remove("OnClick");
                lnkQualificationexperiencedetail.Attributes.Remove("OnClick");

                lnkbtnAssignPurchGrpMember.Enabled = false;
                lnkbtnAssignPurchGrpMember.Attributes.Remove("OnClick");

            }
        }

        private void DeactivateRelatedButtons()
        {
            lnkFamilyspecialdetail.Attributes.Remove("OnClick");
            lnkIdentificationknownlanguagedetail.Attributes.Remove("OnClick");
            lnkbtnEmployeeReplacement.Attributes.Remove("OnClick");
            lnkQualificationexperiencedetail.Attributes.Remove("OnClick");
            //lnkAccedintdetail.Attributes.Remove("OnClick");
            if (chkPurchasingGroupMember.Checked == false)
            {
                lnkbtnAssignPurchGrpMember.Attributes.Remove("OnClick");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                   // SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee);
                   // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                    Session["HR_memployee_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    {
                       // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMEmployeePersonalInformation);
                    }
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMEmployeePersonalInformation, 9016, 2, "A", "Metacube", "Common_i18N", 0);

                    Fill_Combo();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ConfirmationPostBack_Save"] = false;

                    Set_Validator_Error_Message();
                    rbimgEmployeePhoto.AlternateText = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString();

                    ViewState["EmployeeID"] = 0;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ActivateRelatedButtonsDocument();

                    Search_Relation_UDT();
                    ViewState["Update_Employee_Image"] = false;
                    Session["Employee_Image"] = null;
                    ViewState["Address_Class_ID"] = "";
                    ViewState["Address_Class_Code"] = "";
                    ViewState["Address_Class_Description"] = "";

                    ViewState["Contact_Class_ID"] = "";
                    ViewState["Contact_Class_Code"] = "";
                    ViewState["Contact_Class_Description"] = "";

                    ViewState["Edit_Address_GridRow"] = true;
                    ViewState["CheckForUpdate_Address"] = false;
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;

                    ViewState["CheckForUpdate_Contact"] = false;
                    ViewState["Edit_Contact_GridRow"] = true;
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;
                    Set_Default_Value_In_Controls();
                    Set_Grid_Value_From_DataSet_For_ClassInformation();
                    Set_Operation_Button();
                    ActivateRelatedButtons();
                    //lnkFamilyspecialdetail.Attributes.Add("OnClick", "Open_Employee_Family_SpDate('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ")");

                    if (
                       objLogin_Information.MultiLanguageSupported == false
                       ||
                       (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                       )
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;

                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;

                        if (objLogin_Information.MultiLanguageSupported == false)
                        {
                            grdAddressInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                        }
                    }

                    if (
                        objLogin_Information.MultiLanguageSupported == true
                        &&
                        (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        )
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;
                        grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;

                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;

                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                    }

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            lblEmployeeCode.Font.Bold = false;
                            rdtabPersonalInfomation.SelectedIndex = 0;
                            rdmulpagePersonalInfomation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeName);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            lblEmployeeCode.Font.Bold = true;
                            rdtabPersonalInfomation.SelectedIndex = 0;
                            rdmulpagePersonalInfomation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        }
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    SetFocusOnFirstControl();

                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        #region Saving validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SavingValidation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_HR = new WS_MetaCube.WS_HR();

            try
            {
                if (((bool)(Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] != false) && ((bool)(Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] != false))
                {
                    if (txtEmployeeCode.Text == "")
                    {
                        ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        rdtabPersonalInfomation.SelectedIndex = 0;
                        rdmulpagePersonalInfomation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }

                if (txtEmployeeName.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeName);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue) == 0)
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGender);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtDateOfBirth.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDateOfBirth);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue) == 0)
                //{
                //    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                //    rdtabPersonalInfomation.SelectedIndex = 0;
                //    rdmulpagePersonalInfomation.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMaritalStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue) == 0)
                //{
                //    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //    rdtabPersonalInfomation.SelectedIndex = 0;
                //    rdmulpagePersonalInfomation.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbnationality);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (txtDateOfJoin.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDateOfJoin);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue) == 0)
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbEmployeetype);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToByte(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue) == 0)
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToDecimal(txtbonus.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtbonus.Text)) == 0)
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtbonus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //                
                //if (txtOfficialemailid.Text != "")
                //{
                //    revOfficialemailid.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOfficialemailid);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (txtPersonalemailid.Text != "")
                //{
                //    revPersonalemailid.ErrorMessage = (Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPersonalemailid);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Common_Admin_ClassDetailInformation.Address_Contact_Validation(Session, ajxmngr, (Session["HR_MEmployee_InfoType_DataSet"] as DataSet), BL_Common.Common.Enum_Auto_admin_infotype.Address, cmbAddress, txtAddressClassDescription, grdAddressInformation, rdtabPersonalInfomation, rdmulpagePersonalInfomation) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ViewState["Edit_Address_GridRow"] = true;
                    ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                    ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                    ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                    ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Common_Admin_ClassDetailInformation.Address_Contact_Validation(Session, ajxmngr, (Session["HR_MEmployee_InfoType_DataSet"] as DataSet), BL_Common.Common.Enum_Auto_admin_infotype.Contact, cmbContact, txtContactClassDescription, grdContactInformation, rdtabPersonalInfomation, rdmulpagePersonalInfomation) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ViewState["Edit_Contact_GridRow"] = true;
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                    ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                    ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                    ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee), Convert.ToInt32(ViewState["EmployeeID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] = SQL_MyDataSet_MultiLanguage_Information;

                if ((txtSeprationDate.Text != "") && (txtDateOfJoin.Text != "") && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSeprationDate.Text)).Date <= Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text))))
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSeprationDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((txtDateOfBirth.Text != "") && (txtDateOfJoin.Text != "") && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfBirth.Text)).Date >= Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text)).Date))
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDateOfJoin);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((txtDateOfJoin.Text != "") && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text)).Date > objLogin_Information.ServerDate.Date))
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDateOfJoin);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtRenewalDate.Text != "")
                {
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRenewalDate.Text)).Date > objLogin_Information.ServerDate.Date)
                    {
                        ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                        rdtabPersonalInfomation.SelectedIndex = 0;
                        rdmulpagePersonalInfomation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRenewalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRenewalDate.Text)).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text)).Date)
                    {
                        ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                        rdtabPersonalInfomation.SelectedIndex = 0;
                        rdmulpagePersonalInfomation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRenewalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((Convert.ToInt16(txtProbationPeriodUnit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text))) == 0 && cmbDurationTypeID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProbationPeriodUnit);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((Convert.ToInt16(txtProbationPeriodUnit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text))) != 0 && cmbDurationTypeID.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDurationTypeID);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtProbationPeriodUnit.Text == "" && cmbDurationTypeID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProbationPeriodUnit);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((txtConfirmationDate.Text != "") && (txtActualConfirmationDate.Text != "") && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtActualConfirmationDate.Text)).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtConfirmationDate.Text)).Date))
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtActualConfirmationDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkRaiseEmployeeDocumentExpiryAlert.Checked && txtUserCode.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtUserCode.Text != "")
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    if (objWS_HR.HR_MEmployee_Check_EmployeeMappedWithUser(Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value), Convert.ToInt32(ViewState["EmployeeID"])) == true)
                    {
                        ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                // president related checking...........

                if (Convert.ToByte(cmbEmployeetype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_employeeType.President))
                {
                    if (objWS_HR.HR_MEmployee_Check_PresidentExist(Convert.ToInt32(ViewState["EmployeeID"])) == true)
                    {
                        ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbEmployeetype);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (chkTicketMoneyApllicable.Checked && txtAirticketCode.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                    rdtabPersonalInfomation.SelectedIndex = 0;
                    rdmulpagePersonalInfomation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirticketCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if ((txtSeprationDate.Text != "") && (txtReasonForSeparation.Text == ""))
                //{
                //    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                //    rdtabPersonalInfomation.SelectedIndex = 0;
                //    rdmulpagePersonalInfomation.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForSeparation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if ((txtReasonForSeparation.Text != "") && (txtSeprationDate.Text == ""))
                //{
                //    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                //    rdtabPersonalInfomation.SelectedIndex = 0;
                //    rdmulpagePersonalInfomation.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSeprationDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (chkPurchasingGroupMember.Checked == true)
                //{
                //    DataRow[] dr;
                //    dr = (Session["HR_MAssignEmployeeToPurchasingGroup"] as DataSet).Tables[0].Select("EmployeeID =" + ViewState["EmployeeID"]);

                //    if (dr.Length <= 0)
                //    {
                //        ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //}

                objWS_HR = new WS_MetaCube.WS_HR();
                int varReturnVal = 0;
                varReturnVal = objWS_HR.HR_MEmployee_SavingValidations(Convert.ToBoolean(ViewState["ScreenInEditMode"]),
                    Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
                    Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserID"]) : Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
                    Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value),
                    Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineTypeID"]) : Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value),
                    Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value),
                    Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeID"]) : Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value));
                switch (varReturnVal)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                        {
                            ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                            rdtabPersonalInfomation.SelectedIndex = 0;
                            rdmulpagePersonalInfomation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                        {
                            ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                            rdtabPersonalInfomation.SelectedIndex = 0;
                            rdmulpagePersonalInfomation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForSeparation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                        {
                            ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                            rdtabPersonalInfomation.SelectedIndex = 0;
                            rdmulpagePersonalInfomation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRelation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }

                if (
                    (
                        (
                          Convert.ToInt16(txtTotalServiceDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays1.Text))
                        > Convert.ToInt16(txtTotalServiceDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays2.Text))
                        )
                        &&
                        (
                            Convert.ToInt16(txtTotalServiceDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays2.Text)) != 0
                        )
                    )
                    ||
                    (
                        (
                            Convert.ToInt16(txtTotalServiceDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays2.Text))
                        > Convert.ToInt16(txtTotalServiceDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text))
                        )
                        &&
                        (
                            Convert.ToInt16(txtTotalServiceDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text)) != 0
                        )
                    )
                    ||
                    (
                        (
                            Convert.ToInt16(txtTotalServiceDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text))
                        > Convert.ToInt16(txtTotalServiceDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text))
                        )
                        &&
                        (
                            Convert.ToInt16(txtTotalServiceDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text)) != 0
                        )
                    )
                    ||
                    (
                        (
                          Convert.ToInt16(txtTotalServiceDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays1.Text))
                        > Convert.ToInt16(txtTotalServiceDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text))
                        )
                        &&
                        (
                            Convert.ToInt16(txtTotalServiceDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text)) != 0
                        )
                    )
                    ||
                    (
                        (
                            Convert.ToInt16(txtTotalServiceDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays2.Text))
                        > Convert.ToInt16(txtTotalServiceDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text))
                        )
                        &&
                        (
                            Convert.ToInt16(txtTotalServiceDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text)) != 0
                        )
                    )
                    ||
                    (
                        (
                            Convert.ToInt16(txtTotalServiceDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays1.Text))
                        > Convert.ToInt16(txtTotalServiceDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text))
                        )
                        &&
                        (
                            Convert.ToInt16(txtTotalServiceDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text)) != 0
                        )
                    )
                )
                {
                    ajxmngr.Alert((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalServiceDays1);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                SetFocusOnFirstControl();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        private void SetFocusOnFirstControl()
        {
            if (((bool)(Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)(Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeName);

            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }

        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            //objWS_Report = new WS_MetaCube.WS_Reports();
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //ReportDocument myReportDocument = new ReportDocument();


            //switch (Convert.ToByte(cmbInvoice.SelectedValue))
            //{
            //    case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Employee_Information:
            //        {
            //            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_hr_MEmployee_Information.rpt"));
            //            if (objWS_Report.Employee_Information(Session, this, myReportDocument,
            //                    (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
            //                     0, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
            //                     0, 0, 0, 0, 0, 0, 0, 0, 0, 0, Convert.ToDateTime(objLogin_Information.ServerDate), false, 0, "", "", null) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //            {
            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //                return;
            //            }
            //        }
            //        break;
            //    case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Employee_Assignment:
            //        {
            //            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_hr_MEmployee_Assignment.rpt"));
            //            if (objWS_Report.Employee_Assignment(Session, this, myReportDocument, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //            {
            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //                return;
            //            }
            //        }
            //        break;
            //}



        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            string varEmployeeCode;
            int varEmployeeID = 0;
            int varError_Number = 0;
            if (Page.IsValid)
            {

                if (SavingValidation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {

                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_HR.HR_MEmployee_Update(
                        Convert.ToInt32(ViewState["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["EmployeeID"]),
                        txtEmployeeCode.Text.Trim(),
                        txtEmployeeName.Text.Trim(),
                        Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
                        Convert.ToDateTime(txtDateOfBirth.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfBirth.Text))),
                        Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
                        Convert.ToByte(cmbBloodGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBloodGroup.SelectedValue),
                        Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue),
                        Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue),
                        Convert.ToDateTime(txtDateOfJoin.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text))),
                        Convert.ToDateTime(txtRenewalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRenewalDate.Text))),
                        txtRefEntryNumber.Text.Trim(), Convert.ToByte(txtProbationPeriodUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text.Trim())),
                        Convert.ToByte(cmbDurationTypeID.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDurationTypeID.SelectedValue),
                        Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue),
                        Convert.ToDateTime(txtConfirmationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtConfirmationDate.Text))),
                        Convert.ToDateTime(txtActualConfirmationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtActualConfirmationDate.Text))),
                        txtOfficialemailid.Text.Trim(),
                        txtPersonalemailid.Text.Trim(),
                        chkPurchasingGroupMember.Checked,
                        chkRaiseEmployeeDocumentExpiryAlert.Checked,
                        Convert.ToInt16(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
                        txtContactPerson.Text.Trim(), txtContactNo.Text.Trim(), Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value),
                        chkSalaryDoesNotDependOnAttendance.Checked, chkEmployeeIsPartner.Checked, chkEmployeeIsManager.Checked, chkTicketMoneyApllicable.Checked,
                        Convert.ToByte(txtAgreementfor.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAgreementfor.Text.Trim())),
                        Convert.ToInt32(hdfAirticket.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAirticket.Value),
                        Convert.ToByte(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue),
                        Convert.ToDecimal(txtbonus.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtbonus.Text.Trim())),
                        Session["ImageFile"] as byte[], Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                        Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                        Convert.ToInt32(hdfEOSCalTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEOSCalTemplateID.Value),
                        Convert.ToDateTime(txtVacationReentryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationReentryDate.Text))),
                        Convert.ToInt16(txtVacationAllowForDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays1.Text)),
                        Convert.ToInt16(txtVacationAllowForDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays2.Text)),
                        Convert.ToInt16(txtVacationAllowForDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays3.Text)),
                        Convert.ToInt16(txtVacationAllowForDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays4.Text)),
                        Convert.ToInt16(txtVacationAllowAfterDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays1.Text)),
                        Convert.ToInt16(txtVacationAllowAfterDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays2.Text)),
                        Convert.ToInt16(txtVacationAllowAfterDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays3.Text)),
                        Convert.ToInt16(txtVacationAllowAfterDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays4.Text)),
                        Convert.ToInt16(txtTotalServiceDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays1.Text)),
                        Convert.ToInt16(txtTotalServiceDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays2.Text)),
                        Convert.ToInt16(txtTotalServiceDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text)),
                        Convert.ToInt16(txtTotalServiceDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text)),
                        objLogin_Information.LoginUserID,
                        (bool)ViewState["AutomaticNumberingSystem"],
                        (DataSet)Session["HR_MEmployee_InfoType_DataSet"], (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet).Copy())
                         );


                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                                    ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();

                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    SetFocusOnFirstControl();

                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    SetFocusOnFirstControl();
                                }
                            }
                        }

                        //$$$ If Screen is in insert mode then insert record
                        else
                        {

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_HR.HR_MEmployee_Insert(
                                    txtEmployeeCode.Text.Trim(),
                                    txtEmployeeName.Text.Trim(),
                                    Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
                                    Convert.ToDateTime(txtDateOfBirth.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfBirth.Text))),
                                    Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
                                    Convert.ToByte(cmbBloodGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBloodGroup.SelectedValue),
                                    Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue),
                                    Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue),
                                    Convert.ToDateTime(txtDateOfJoin.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text))),
                                    Convert.ToDateTime(txtRenewalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRenewalDate.Text))),
                                    txtRefEntryNumber.Text.Trim(), Convert.ToByte(txtProbationPeriodUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtProbationPeriodUnit.Text.Trim())),
                                    Convert.ToByte(cmbDurationTypeID.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDurationTypeID.SelectedValue),
                                    Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue),
                                    Convert.ToDateTime(txtConfirmationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtConfirmationDate.Text))),
                                    Convert.ToDateTime(txtActualConfirmationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtActualConfirmationDate.Text))),
                                    txtOfficialemailid.Text.Trim(),
                                    txtPersonalemailid.Text.Trim(),
                                    chkPurchasingGroupMember.Checked,
                                    chkRaiseEmployeeDocumentExpiryAlert.Checked,
                                    Convert.ToInt16(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
                                    txtContactPerson.Text.Trim(), txtContactNo.Text.Trim(), Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value),
                                    chkSalaryDoesNotDependOnAttendance.Checked, chkEmployeeIsPartner.Checked, chkEmployeeIsManager.Checked, chkTicketMoneyApllicable.Checked, Convert.ToByte(txtAgreementfor.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAgreementfor.Text)),
                                    Convert.ToInt32(hdfAirticket.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAirticket.Value),
                                    Convert.ToByte(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue), Convert.ToDecimal(txtbonus.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtbonus.Text.Trim())),
                                    Session["ImageFile"] as byte[], Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                                    Convert.ToInt32(hdfEOSCalTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEOSCalTemplateID.Value),
                                    Convert.ToDateTime(txtVacationReentryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationReentryDate.Text))),
                                    Convert.ToInt16(txtVacationAllowForDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays1.Text)),
                                    Convert.ToInt16(txtVacationAllowForDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays2.Text)),
                                    Convert.ToInt16(txtVacationAllowForDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays3.Text)),
                                    Convert.ToInt16(txtVacationAllowForDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays4.Text)),
                                    Convert.ToInt16(txtVacationAllowAfterDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays1.Text)),
                                    Convert.ToInt16(txtVacationAllowAfterDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays2.Text)),
                                    Convert.ToInt16(txtVacationAllowAfterDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays3.Text)),
                                    Convert.ToInt16(txtVacationAllowAfterDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays4.Text)),
                                    Convert.ToInt16(txtTotalServiceDays1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays1.Text)),
                                    Convert.ToInt16(txtTotalServiceDays2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays2.Text)),
                                    Convert.ToInt16(txtTotalServiceDays3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text)),
                                    Convert.ToInt16(txtTotalServiceDays4.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text)),
                                    objLogin_Information.LoginUserID,
                                    objLogin_Information.LoginUserID,
                                    (bool)ViewState["AutomaticNumberingSystem"],
                                    (DataSet)Session["HR_MEmployee_InfoType_DataSet"], (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet).Copy()),
                                    out varEmployeeCode,
                                    out varEmployeeID
                                    );

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                hdfEmployeeID.Value = varEmployeeID.ToString();
                                ViewState["Code"] = varEmployeeCode;
                                ViewState["EmployeeID"] = varEmployeeID;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack_Save"] = true;
                                return;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    SetFocusOnFirstControl();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                    SetFocusOnFirstControl();
                                }
                            }
                        }
                    }
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            SetFocusOnFirstControl();
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            SetFocusOnFirstControl();
                        }
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
            }
        }



        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    objWS_HR = new WS_MetaCube.WS_HR();

        //    string varEmployeeCode;
        //    int varEmployeeID = 0;
        //    int varError_Number = 0;
        //    if (Page.IsValid)
        //    {
        //        if (SavingValidation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            try
        //            {

        //                //$$$ If Screen is in edit mode then update record
        //                if ((bool)ViewState["ScreenInEditMode"] == true)
        //                {
        //                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

        //                    //*** Screen wise changes for parameters
        //                    varError_Number = objWS_HR.HR_MEmployee_Update(
        //                    BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
        //                    objLogin_Information.LoginLanguageID,
        //                    Convert.ToInt32(ViewState["EmployeeID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["EmployeeID"]),
        //                    txtEmployeeCode.Text.Trim(),
        //                    txtEmployeeName.Text.Trim(),
        //                    Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
        //                    Convert.ToDateTime(txtDateOfBirth.Text == "" ? objLogin_Information.NullDate : txtDateOfBirth.Text),
        //                    Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
        //                    Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue),
        //                    Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue),
        //                    Convert.ToDateTime(txtDateOfJoin.Text == "" ? objLogin_Information.NullDate : txtDateOfJoin.Text),
        //                    txtRefEntryNumber.Text.Trim(), Convert.ToByte(txtProbationPeriodUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text.Trim()), Convert.ToByte(cmbDurationTypeID.SelectedValue),
        //                    Convert.ToInt32(hdfEmployeetypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeetypeID.Value),
        //                    Convert.ToDateTime(txtConfirmationDate.Text == "" ? objLogin_Information.NullDate : txtConfirmationDate.Text),
        //                    Convert.ToDateTime(txtActualConfirmationDate.Text == "" ? objLogin_Information.NullDate : txtActualConfirmationDate.Text),
        //                    txtOfficialemailid.Text.Trim(),
        //                    txtPersonalemailid.Text.Trim(),
        //                    chkRaiseEmployeeDocumentExpiryAlert.Checked,
        //                    chkPurchasingGroupMember.Checked,
        //                    Convert.ToInt16(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
        //                    Convert.ToDateTime(txtSeprationDate.Text == "" ? objLogin_Information.NullDate : txtSeprationDate.Text),
        //                    Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value),
        //                    txtContactPerson.Text.Trim(), txtContactNo.Text.Trim(), Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value),
        //                    objLogin_Information.LoginUserID,
        //                    (bool)ViewState["AutomaticNumberingSystem"],
        //                    (DataSet)Session["HR_MEmployee_InfoType_DataSet"], (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet).Copy())
        //                   );

        //                    //$$$ If update into database is sucessful
        //                    if (varError_Number == 0)
        //                    {
        //                        //$$$ If insert into dataset is sucessful
        //                        if (Update_Into_DataSet() == true)
        //                        {
        //                            Set_Control_Value_From_DataSet();
        //                            ViewState["Set_Address_Grid_ControlWise_Information"] = true;
        //                            ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
        //                        }
        //                        //$$$ If update into dataset is not sucessful
        //                        else
        //                        {
        //                            Clear_Page_Control();
        //                            Set_Operation_Button();
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
        //                        }
        //                    }
        //                    //$$$ If update into database is not sucessful
        //                    else
        //                    {
        //                        //$$$ If Unique Key Violation 
        //                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                            SetFocusOnFirstControl();
        //                        }
        //                        //$$$ If Other than Unique Key Violation 
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                            SetFocusOnFirstControl();
        //                        }
        //                    }
        //                }

        //                //$$$ If Screen is in insert mode then insert record
        //                else
        //                {
        //                    //*** Screen wise changes for parameters
        //                    varError_Number = objWS_HR.HR_MEmployee_Insert(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
        //                                objLogin_Information.LoginLanguageID,
        //                                txtEmployeeCode.Text.Trim(),
        //                                txtEmployeeName.Text.Trim(),
        //                                Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
        //                                Convert.ToDateTime(txtDateOfBirth.Text == "" ? objLogin_Information.NullDate : txtDateOfBirth.Text),
        //                                Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
        //                                Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue),
        //                                Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue),
        //                                Convert.ToDateTime(txtDateOfJoin.Text == "" ? objLogin_Information.NullDate : txtDateOfJoin.Text),
        //                                txtRefEntryNumber.Text.Trim(), Convert.ToByte(txtProbationPeriodUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text.Trim()), Convert.ToByte(cmbDurationTypeID.SelectedValue),
        //                                Convert.ToInt32(hdfEmployeetypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeetypeID.Value),
        //                                Convert.ToDateTime(txtConfirmationDate.Text == "" ? objLogin_Information.NullDate : txtConfirmationDate.Text),
        //                                Convert.ToDateTime(txtActualConfirmationDate.Text == "" ? objLogin_Information.NullDate : txtActualConfirmationDate.Text),
        //                                txtOfficialemailid.Text.Trim(),
        //                                txtPersonalemailid.Text.Trim(),
        //                                chkPurchasingGroupMember.Checked,
        //                                chkRaiseEmployeeDocumentExpiryAlert.Checked,
        //                                Convert.ToInt16(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
        //                                Convert.ToDateTime(txtSeprationDate.Text == "" ? objLogin_Information.NullDate : txtSeprationDate.Text),
        //                                Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value),
        //                                txtContactPerson.Text.Trim(), txtContactNo.Text.Trim(), Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value),
        //                                objLogin_Information.LoginUserID,
        //                                objLogin_Information.LoginUserID,
        //                                (bool)ViewState["AutomaticNumberingSystem"],
        //                                (DataSet)Session["HR_MEmployee_InfoType_DataSet"], (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet).Copy()),
        //                                out varEmployeeCode,
        //                                out varEmployeeID
        //                                );

        //                    //$$$ If insert into database is sucessful
        //                    if (varError_Number == 0)
        //                    {
        //                        if (varError_Number == 0)
        //                        {
        //                            hdfEmployeeID.Value = varEmployeeID.ToString();
        //                            ViewState["EmployeeID"] = hdfEmployeeID.Value;
        //                            ViewState["ScreenInEditMode"] = true;
        //                            set_Link_Button_Information();
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varEmployeeCode;
        //                        }
        //                        else
        //                        {
        //                            Clear_Page_Control();
        //                            set_Link_Button_Information();
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varEmployeeCode;
        //                        }

        //                    }
        //                    //$$$ If insert into database is not sucessful
        //                    else
        //                    {
        //                        //$$$ If Unique Key Violation 
        //                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                            SetFocusOnFirstControl();
        //                        }
        //                        //$$$ If Other than Unique Key Violation 
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
        //                            SetFocusOnFirstControl();
        //                        }
        //                    }
        //                }
        //            }
        //            catch
        //            {
        //                //$$$ If Screen is in edit mode
        //                if ((bool)ViewState["ScreenInEditMode"] == true)
        //                {
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                    SetFocusOnFirstControl();
        //                }
        //                //$$$ If Screen is in insert mode
        //                else
        //                {
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
        //                    SetFocusOnFirstControl();
        //                }
        //            }
        //            finally
        //            {
        //                objWS_HR = null;
        //            }
        //        }
        //    }
        //}


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    Sql_MyDataSet = objWS_HR.HR_MEmployee_Search(
                    0,
                    txtEmployeeCode.Text.Trim(),
                    "",
                    0,
                    objLogin_Information.NullDate, 0, 0, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, "", 0, objLogin_Information.NullDate, objLogin_Information.NullDate,
                    "", "", 0, objLogin_Information.NullDate, 0, "", "", 0, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    Sql_MyDataSet = objWS_HR.HR_MEmployee_Search(
                        0,
                        txtEmployeeCode.Text.Trim(),
                        txtEmployeeName.Text.Trim(),
                        Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
                        Convert.ToDateTime(txtDateOfBirth.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfBirth.Text))),
                        Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
                        Convert.ToByte(cmbBloodGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBloodGroup.SelectedValue),
                        Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue),
                        Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue),
                        Convert.ToDateTime(txtDateOfJoin.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateOfJoin.Text))),
                        Convert.ToDateTime(txtRenewalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRenewalDate.Text))),
                        txtRefEntryNumber.Text.Trim(),
                        Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue),
                        Convert.ToDateTime(txtConfirmationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtConfirmationDate.Text))),
                        Convert.ToDateTime(txtActualConfirmationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtActualConfirmationDate.Text))),
                        txtOfficialemailid.Text.Trim(),
                        txtPersonalemailid.Text.Trim(),
                        Convert.ToInt16(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
                        Convert.ToDateTime(txtSeprationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSeprationDate.Text))),
                        Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value),
                        txtContactPerson.Text.Trim(), txtContactNo.Text.Trim(), Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value),
                        0, Convert.ToInt32(hdfAirticket.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAirticket.Value),
                        Convert.ToByte(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue),
                        Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                        Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                        Convert.ToInt32(hdfEOSCalTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEOSCalTemplateID.Value),
                        objLogin_Information.NullDate,
                        Convert.ToDateTime(txtVacationReentryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationReentryDate.Text))),
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["HR_memployee_DataSet"] = Sql_MyDataSet;
                    Session["HR_memployee_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    SetFocusOnFirstControl();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                SetFocusOnFirstControl();
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (Session["HR_memployee_DataSet"] as DataSet);
                    int varTotalCount = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows.Count;
                    int varDeletedEmployeeID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[(int)ViewState["DataSet_RowCounter"]]["EmployeeID"]);
                    //int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_HR.HR_MEmployee_Delete(varDeletedEmployeeID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["HR_memployee_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                SetFocusOnFirstControl();
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                SetFocusOnFirstControl();
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        SetFocusOnFirstControl();
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    SetFocusOnFirstControl();
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                }
            }
        }




        protected void txtUserCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, txtUserCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtUserCode.ID, out My_DataRow, txtUserCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfUserID.Value = My_DataRow["ID"].ToString();
            txtUserCode.Text = My_DataRow["Code"].ToString();
            txtUserDescription.Text = My_DataRow["Description"].ToString();
            if (hdfUserID.Value != "")
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
            }
            else
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
            }
            Set_Focus_To_Contol_AfterAirTicket(sender as Control);
        }

        protected void txtRelation_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtRelation.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRelation.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation, txtRelation.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfRelationID.Value = My_DataRow["ID"].ToString();
            txtRelation.Text = My_DataRow["Code"].ToString();
            txtRelationdescription.Text = My_DataRow["Description"].ToString();
            if (hdfRelationID.Value != "")
            {
                rdtabPersonalInfomation.SelectedIndex = 1;
                rdmulpagePersonalInfomation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
            }
            else
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRelation);
            }
        }

        #region Search_Reason_For_Separation

        private void Search_Reason_For_Separation()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ReasonForSeparation, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfReasonForSeparationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtReasonForSeparation.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtReasonForSeparationdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfReasonForSeparationID.Value = "";
                txtReasonForSeparation.Text = "";
                txtReasonForSeparationdescription.Text = "";
            }
        }

        #endregion

        #region Search_Relation_UDT

        private void Search_Relation_UDT()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfRelationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtRelation.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtRelationdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfRelationID.Value = "";
                txtRelation.Text = "";
                txtRelationdescription.Text = "";
            }
        }

        #endregion

        protected void txtReasonForSeparation_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonForSeparation.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonForSeparation.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_SeprationReason, txtReasonForSeparation.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfReasonForSeparationID.Value = My_DataRow["ID"].ToString();
            txtReasonForSeparation.Text = My_DataRow["Code"].ToString();
            txtReasonForSeparationdescription.Text = My_DataRow["Description"].ToString();
            if (hdfReasonForSeparationID.Value != "")
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForSeparation);
            }
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                SetFocusOnFirstControl();
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                SetFocusOnFirstControl();
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                SetFocusOnFirstControl();
            }
        }

        protected void lnkEmployeeInformationReport_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_hr_MEmployee_Information.rpt"));
            if (objWS_Report.Employee_Information(Session, this, myReportDocument,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
                     0, "", Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                     0, 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", Convert.ToDateTime(objLogin_Information.ServerDate), false, 0, "", "", null, true, 0, 0, "", "", "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeInformationReport);
                return;
            }

        }

        protected void lnkAssetInformation_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MAsset_Information.rpt"));
            if (objWS_Report.Asset_Information(Session, this, myReportDocument,
                    0, "", "",
                    0, "", "",
                    Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), txtAssetLocationCode.Text.Trim(), txtAssetLocation.Text.Trim(),
                    0, "", "",
                    0, "",
                    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Asset_class), "", 0, "",
                    objLogin_Information.NullDate, objLogin_Information.NullDate, true
                   ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeInformationReport);
                return;
            }

        }

        protected void lnkSalaryStructure_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"../Reports/rpt_hr_EmployeeSalaryStructure.rpt"));

            if (objWS_Report.Employee_Salary_Structure(this, myReportDocument,
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                false,
                0, "",
                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                //Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : txtStartingDate.Text),
                //Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : txtEndingDate.Text),
                "", "", null,
                Convert.ToDateTime(objLogin_Information.ServerDate), true, 0, 0, 0
                //chkDisplayOnlyAsymmetrical.Checked
                )
                == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkSalaryStructure);
                return;
            }
        }

        protected void lnkEmployeeIncrement_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"../Reports/rpt_hr_Employee_Increment.rpt"));
            if (objWS_Report.Employee_Increment(Session, this, myReportDocument,
                0, "",
                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToDateTime(objLogin_Information.ServerDate),
                "", "", null, true
                //chkDisplayOnlyAsymmetrical.Checked
                )
                == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeIncrement);
                return;
            }
        }

        protected void lnkEmployeeAssignment_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_hr_MEmployee_Assignment.rpt"));
            if (objWS_Report.Employee_Assignment(Session, this, myReportDocument, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeAssignment);
                return;
            }
        }

        protected void lnkEmployeeAttendance_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            DateTime varStartDate = (objLogin_Information.ServerDate).AddDays(-(objLogin_Information.ServerDate.Day - 1));

            myReportDocument.Load(Server.MapPath(@"../Reports/rpt_hr_Employee_Attendance.rpt"));
            if (objWS_Report.Employee_Attendance(this, myReportDocument,
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "",
                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                varStartDate,
                Convert.ToDateTime(objLogin_Information.ServerDate),
                //Convert.ToDateTime(txtAsOnDate.Text == "" ? objLogin_Information.NullDate : txtAsOnDate.Text),
                "", "", null, false, true, 0, 0, "", "")
                == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeAttendance);
                return;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                SetFocusOnFirstControl();
            }
        }


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_memployee_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_memployee_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                SetFocusOnFirstControl();
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void chkPurchasingGroupMember_CheckedChanged(object sender, EventArgs e)
        {
            // checkPurchasingGroupMember();

        }


        //private void checkPurchasingGroupMember()
        //{
        //    objWS_HR = new WS_MetaCube.WS_HR();
        //    DataSet SQL_MyDataSet_Detail_Information;

        //    //*** Screen wise changes for parameter
        //    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MAssignEmployeeToPurchasingGroup_search(Convert.ToInt32(ViewState["EmployeeID"]));
        //    Session["HR_MAssignEmployeeToPurchasingGroup"] = SQL_MyDataSet_Detail_Information;

        //    if (chkPurchasingGroupMember.Checked == false)
        //    {
        //        DataRow[] dr;
        //        dr = (Session["HR_MAssignEmployeeToPurchasingGroup"] as DataSet).Tables[0].Select("EmployeeID =" + ViewState["EmployeeID"] + "AND Select =" + true);

        //        if (dr.Length > 0)
        //        {
        //            //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
        //            //{
        //            BL_Common.Error_Message.ShowConfirm((Session["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
        //            ViewState["ConfirmationPostBack"] = true;
        //            return;
        //            //}
        //        }
        //    }

        //    set_Link_Button_Information();
        //}

        protected void chkRaiseEmployeeDocumentExpiryAlert_CheckedChanged(object sender, EventArgs e)
        {
            Check_chkRaiseEmployeeDocumentExpiryAlert();
        }

        private void Check_chkRaiseEmployeeDocumentExpiryAlert()
        {
            if (chkRaiseEmployeeDocumentExpiryAlert.Checked)
            {
                //txtUserCode.Enabled = true;
                //imgbtnUser.Enabled = true;
                //txtUserDescription.Enabled = true;
                lblUsercode.Font.Bold = true;
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                // rqfvUser.Enabled = true;
            }
            else
            {
                //txtUserCode.Enabled = false;
                //imgbtnUser.Enabled = false;
                lblUsercode.Font.Bold = false;
                //txtUserDescription.Enabled = false;
                txtUserCode.Text = "";
                txtUserDescription.Text = "";
                hdfUserID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkRaiseEmployeeDocumentExpiryAlert);
                // rqfvUser.Enabled = false;
            }
        }
        protected void chkTicketMoneyApllicable_CheckedChanged(object sender, EventArgs e)
        {
            chkTicketMoneyApllicable_check();
        }

        private void chkTicketMoneyApllicable_check()
        {
            if (chkTicketMoneyApllicable.Checked)
            {
                txtAirticketCode.Enabled = true;
                imgbtnAirticket.Enabled = true;
                lblAirticket.Font.Bold = true;
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAirTicket, txtAirticketCode, txtAirticketCode.ID, imgbtnAirticket.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirticketCode);
                // rqfvUser.Enabled = true;
            }
            else
            {
                txtAirticketCode.Enabled = false;
                imgbtnAirticket.Enabled = false;
                lblAirticket.Font.Bold = false;

                txtAirticketCode.Text = "";
                txtAirticket.Text = "";
                hdfAirticket.Value = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkTicketMoneyApllicable);

                // rqfvUser.Enabled = false;
            }
        }

        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocationCode_TextChanged(sender, e);
        }

        protected void txtAssetLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow,
                    txtAssetLocationCode.Text.Trim(), 0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfAssetLocationID.Value = My_DataRow["ID"].ToString();
            txtAssetLocationCode.Text = My_DataRow["Code"].ToString();
            txtAssetLocation.Text = My_DataRow["Description"].ToString();

            if (hdfAssetLocationID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void imgbtnCostCenter_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow,
                    txtCostCenterCode.Text.Trim(), 0, 0, objLogin_Information.LoginCompanyID, 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtCostCenter.Text = My_DataRow["Description"].ToString();

            if (hdfCostCenterID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }


        protected void imgbtnEOSCalTemplate_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEOSCalTemplateCode_TextChanged(sender, e);
        }

        protected void txtEOSCalTemplateCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEOSCalculationTemplate, txtEOSCalTemplateCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEOSCalTemplateCode.ID, out My_DataRow,
                    txtEOSCalTemplateCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfEOSCalTemplateID.Value = My_DataRow["ID"].ToString();
            txtEOSCalTemplateCode.Text = My_DataRow["Code"].ToString();
            txtEOSCalTemplate.Text = My_DataRow["Description"].ToString();

            if (hdfEOSCalTemplateID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEOSCalTemplateCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }



        protected void imgbtnAirticket_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAirticketCode_TextChanged(sender, e);
        }

        protected void txtAirticketCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAirTicket, txtAirticketCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAirticketCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfAirticket.Value = My_DataRow["ID"].ToString();
            txtAirticketCode.Text = My_DataRow["Code"].ToString();
            txtAirticket.Text = My_DataRow["Description"].ToString();
            if (hdfAirticket.Value != "")
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirticketCode);
            }
            Set_Focus_To_Contol_AfterAirTicket(sender as Control);
        }

        public void Set_Focus_To_Contol_AfterAirTicket(object sender)
        {
            if (sender == txtAirticketCode)
            {
                if (txtAirticketCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirticketCode);
                }
                else if (txtDateOfJoin.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDateOfJoin);
                }
                else if (chkRaiseEmployeeDocumentExpiryAlert.Checked == true && txtUserCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);

                }
                else if (cmbbonustype.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
                }
                else if (txtbonus.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtbonus);

                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtUserCode)
            {
                if (chkRaiseEmployeeDocumentExpiryAlert.Checked == true && txtUserCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);

                }
                else if (Convert.ToByte(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
                }
                else if (txtbonus.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtbonus);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
        }

        //*** Address, Contact, Tax, Document
        #region Address_Grid_Related_Code

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["Set_Address_Grid_Focus"] = true;
                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                DataRow[] MyDatRow = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.DataSource = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.Rebind();
            }
            else
            {
                txtAddressClassDescription.Text = "";

                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = 0;
                grdAddressInformation.Rebind();
            }
        }

        protected void imgbtnAddressClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["HR_MEmployee_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet), Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]), false);
                grdAddressInformation.Rebind();
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
            }
        }

        protected void imgbtnAddressClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
            }
        }

        protected void grdAddressInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Address_GridRow"]) == true)
            {
                for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                {
                    grdAddressInformation.Items[i].Edit = true;
                }
                grdAddressInformation.Rebind();
                ViewState["Edit_Address_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Address_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet_New(Session, ajxmngr, (DataSet)Session["HR_MEmployee_InfoType_DataSet"], grdAddressInformation, Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
            if (Convert.ToBoolean(ViewState["Set_Address_Grid_Focus"]) == true)
            {
                BL_Common.Common_Admin_ClassDetailInformation.SetGridControlFocus_New(grdAddressInformation, ajxmngr);
                ViewState["Set_Address_Grid_Focus"] = false;
            }
        }

        protected void grdAddressInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control_New(Session, grdAddressInformation, cmbAddress, imgbtnAddressClassCancel, imgbtnAddressClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + ViewState["EmployeeID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + ")");
            }

            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                imgbtnAddressClassCancel.Attributes.Add("onClick", "if(confirm('" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString() + "') == true) {document.getElementById('" + imgbtnAddressClassCancel.ID + "').click();} else {return false;}");
            }
            else
            {
                imgbtnAddressClassCancel.Attributes.Remove("onClick");
            }
        }

        protected void grdAddressInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation.DataSource = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));//txtAddressClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAddressClassCode.Text));
            }
        }

        #endregion

        #region Contact_Grid_Related_Code

        protected void cmbContact_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                ViewState["Set_Contact_Grid_Focus"] = true;
                ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                grdContactInformation.DataSource = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.Rebind();
            }
            else
            {
                txtContactClassDescription.Text = "";

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = 0;
                grdContactInformation.Rebind();
            }
        }

        protected void imgbtnContactClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["HR_MEmployee_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)] as DataSet), Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]), false);
                grdContactInformation.Rebind();
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnContactClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact);
            }
        }

        protected void grdContactInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Contact_GridRow"]) == true)
            {
                for (int i = 0; i < grdContactInformation.Items.Count; i++)
                {
                    grdContactInformation.Items[i].Edit = true;
                }
                grdContactInformation.Rebind();
                ViewState["Edit_Contact_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet_New(Session, ajxmngr, (DataSet)Session["HR_MEmployee_InfoType_DataSet"], grdContactInformation, Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_Focus"]) == true)
            {
                BL_Common.Common_Admin_ClassDetailInformation.SetGridControlFocus_New(grdContactInformation, ajxmngr);
                ViewState["Set_Contact_Grid_Focus"] = false;
            }
        }

        protected void grdContactInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control_New(Session, grdContactInformation, cmbContact, imgbtnContactClassCancel, imgbtnContactClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + ViewState["EmployeeID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + ")");
            }

            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                imgbtnContactClassCancel.Attributes.Add("onClick", "if(confirm('" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString() + "') == true) {document.getElementById('" + imgbtnContactClassCancel.ID + "').click();} else {return false;}");
            }
            else
            {
                imgbtnContactClassCancel.Attributes.Remove("onClick");
            }
        }

        protected void grdContactInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdContactInformation.DataSource = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));//txtContactClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtContactClassCode.Text));
            }
        }

        #endregion

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype enuminfotype)
        {
            try
            {
                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Address || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbAddress.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value) == false)
                    {
                        DataSet SQL_MyDataSet_Address_Information = new DataSet();
                        SQL_MyDataSet_Address_Information = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Address_GridRow"] = true;
                        ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet_New(Session, SQL_MyDataSet_Address_Information, grdAddressInformation, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, ajxmngr, grdAddressInformation, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbAddress.SelectedValue = ViewState["Address_Class_ID"].ToString();
                                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabPersonalInfomation.SelectedIndex = 1;
                                rdmulpagePersonalInfomation.SelectedIndex = 1;
                                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;
                            BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                        }
                        else
                        {
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                            BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
                        }
                        ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                        ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                        ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                        Session["HR_MEmployee_InfoType_DataSet"] = SQL_MyDataSet_Address_Information;
                        grdAddressInformation.DataSource = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        grdAddressInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Contact || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbContact.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Contact_Information = new DataSet();
                        SQL_MyDataSet_Contact_Information = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Contact_GridRow"] = true;
                        ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet_New(Session, SQL_MyDataSet_Contact_Information, grdContactInformation, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, ajxmngr, grdContactInformation, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbContact.SelectedValue = ViewState["Contact_Class_ID"].ToString();
                                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabPersonalInfomation.SelectedIndex = 2;
                                rdmulpagePersonalInfomation.SelectedIndex = 2;
                                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                        ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                        ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                        Session["HR_MEmployee_InfoType_DataSet"] = SQL_MyDataSet_Contact_Information;
                        grdContactInformation.DataSource = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        grdContactInformation.Rebind();
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();
            try
            {
                //Comment by Gokul 
               SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information( 0,1,1,Convert.ToByte(ViewState["EmployeeID"]), 0, Convert.ToInt32( BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee),0);
               // SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information( 0,1,1,1,0,1,0);
                Session["HR_MEmployee_InfoType_DataSet"] = SQL_MyDataSet_Info_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_For_ClassInformation//Grid New Code

        private void Set_Grid_Value_From_DataSet_For_ClassInformation()
        {
            try
            {
                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                if (cmbAddress.SelectedIndex != -1)
                {
                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtAddressClassDescription.Text = "";
                }

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                if (cmbContact.SelectedIndex != -1)
                {
                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtContactClassDescription.Text = "";
                }

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Set_Address_Grid_Focus"] = false;
                ViewState["Set_Contact_Grid_Focus"] = false;
                if (Search_Detail_Information_For_ClassInformation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAddressInformation.DataSource = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                    grdAddressInformation.DataBind();

                    grdContactInformation.DataSource = (Session["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                    grdContactInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        //*** Address, Contact, Tax, Document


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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            string[] varResponse = hdfSoftwareSubComponentID.Value.Split(',');
                            if (varResponse[1] == "" ? false : Convert.ToBoolean(varResponse[1]) == true)
                            {
                                txtEmployeeCode.Text = ViewState["Code"].ToString();
                                hdfEmployeeID.Value = ViewState["EmployeeID"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["Code"].ToString();
                            }
                            else
                            {
                                set_Link_Button_Information();
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                SetFocusOnFirstControl();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["Code"].ToString();
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        //{
                        //    string[] varResponse = hdfSoftwareSubComponentID.Value.Split(',');
                        //    if (varResponse[1] == "" ? false : Convert.ToBoolean(varResponse[1]) == true)
                        //    {
                        //        objWS_HR = new WS_MetaCube.WS_HR();
                        //        objWS_HR.HR_MAssignEmployeeToPurchasingGroup_Delete(Convert.ToInt32(ViewState["EmployeeID"]));
                        //        set_Link_Button_Information();
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        //    }
                        //    else
                        //    {
                        //        chkPurchasingGroupMember.Checked = true;
                        //        set_Link_Button_Information();
                        //        rdtabPersonalInfomation.SelectedIndex = 0;
                        //        rdmulpagePersonalInfomation.SelectedIndex = 0;
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkPurchasingGroupMember);
                        //    }
                        //    ViewState["ConfirmationPostBack"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //}


                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromLinkPage:
                    {
                        if (Convert.ToInt16(varSearchComponent[1]) == 0)
                        {
                            if (Session["ImageFile"] != null)
                            {
                                rbimgEmployeePhoto.ImageUrl = DBNull.Value.ToString();
                                rbimgEmployeePhoto.DataValue = Session["ImageFile"] as byte[];
                                rbimgEmployeePhoto.DataBind();
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, rbimgEmployeePhoto.ID, false);
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                        else if (Convert.ToInt16(varSearchComponent[1]) == 1)
                        {
                            Session["ImageFile"] = null;
                            rbimgEmployeePhoto.ImageUrl = DBNull.Value.ToString();
                            rbimgEmployeePhoto.DataValue = null;
                            rbimgEmployeePhoto.DataBind();
                        }
                        hdfSoftwareSubComponentID.Value = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAssetLocationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAssetLocationID);
                                            varControlArrayList.Add(txtAssetLocationCode);
                                            varControlArrayList.Add(txtAssetLocation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAssetLocationID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterID);
                                            varControlArrayList.Add(txtCostCenterCode);
                                            varControlArrayList.Add(txtCostCenter);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCostCenterID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEOSCalculationTemplate:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEOSCalTemplateCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEOSCalTemplateID);
                                            varControlArrayList.Add(txtEOSCalTemplateCode);
                                            varControlArrayList.Add(txtEOSCalTemplate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEOSCalTemplateID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEOSCalTemplateCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployeeName);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (txtEmployeeCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                SetFocusOnFirstControl();
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtUserCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfUserID);
                                            varControlArrayList.Add(txtUserCode);
                                            varControlArrayList.Add(txtUserDescription);
                                            //varControlArrayList.Add(cmbCurrency);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfUserID.Value == "")
                                            {
                                                rdtabPersonalInfomation.SelectedIndex = 0;
                                                rdmulpagePersonalInfomation.SelectedIndex = 0;
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                                            }
                                            else
                                            {
                                                rdtabPersonalInfomation.SelectedIndex = 0;
                                                rdmulpagePersonalInfomation.SelectedIndex = 0;
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
                                            }
                                            Set_Focus_To_Contol_AfterAirTicket(txtUserCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAirTicket:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAirticketCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAirticket);
                                            varControlArrayList.Add(txtAirticketCode);
                                            varControlArrayList.Add(txtAirticket);
                                            //varControlArrayList.Add(cmbCurrency);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAirticket.Value == "")
                                            {
                                                rdtabPersonalInfomation.SelectedIndex = 0;
                                                rdmulpagePersonalInfomation.SelectedIndex = 0;
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirticketCode);
                                            }
                                            else
                                            {
                                                rdtabPersonalInfomation.SelectedIndex = 0;
                                                rdmulpagePersonalInfomation.SelectedIndex = 0;
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            Set_Focus_To_Contol_AfterAirTicket(txtAirticketCode);
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReasonForSeparation.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReasonForSeparationID);
                                            varControlArrayList.Add(txtReasonForSeparation);
                                            varControlArrayList.Add(txtReasonForSeparationdescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfReasonForSeparationID.Value == "")
                                            {
                                                rdtabPersonalInfomation.SelectedIndex = 0;
                                                rdmulpagePersonalInfomation.SelectedIndex = 0;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForSeparation);
                                            }
                                            else
                                            {
                                                rdtabPersonalInfomation.SelectedIndex = 0;
                                                rdmulpagePersonalInfomation.SelectedIndex = 0;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtRelation.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRelationID);
                                            varControlArrayList.Add(txtRelation);
                                            varControlArrayList.Add(txtRelationdescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfRelationID.Value == "")
                                            {
                                                rdtabPersonalInfomation.SelectedIndex = 0;
                                                rdmulpagePersonalInfomation.SelectedIndex = 0;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRelation);
                                            }
                                            else
                                            {
                                                rdtabPersonalInfomation.SelectedIndex = 1;
                                                rdmulpagePersonalInfomation.SelectedIndex = 1;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
                                            }
                                        }
                                    }
                                    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    //Set_Calendar_Property(sender, varSelectedDate);
                    //Set_Focus_To_Next_Control(sender as TextBox);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calDateOfBirth_SelectionChanged(object sender, EventArgs e)
        {
            pceDateOfBirth.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calDateOfBirth.SelectedDate.ToShortDateString()));
            //Set_Focus_To_Next_Control(txtEstablishmentDate);

        }

        protected void calDateOfJoin_SelectionChanged(object sender, EventArgs e)
        {
            pceDateOfJoin.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calDateOfJoin.SelectedDate.ToShortDateString()));
            ConfirmationDate();
            rdtabPersonalInfomation.SelectedIndex = 0;
            rdmulpagePersonalInfomation.SelectedIndex = 0;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
        }

        protected void calActualConfirmationDate_SelectionChanged(object sender, EventArgs e)
        {
            pceActualConfirmationDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calActualConfirmationDate.SelectedDate.ToShortDateString()));
            //Set_Focus_To_Next_Control(txtEstablishmentDate);

        }

        protected void calRenewalDate_SelectionChanged(object sender, EventArgs e)
        {
            pceRenewalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calRenewalDate.SelectedDate.ToShortDateString()));
            //Set_Focus_To_Next_Control(txtEstablishmentDate);

        }

        protected void calVacationReentryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceVacationReentryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calVacationReentryDate.SelectedDate.ToShortDateString()));
            //Set_Focus_To_Next_Control(txtEstablishmentDate);

        }

        protected void calSeprationDate_SelectionChanged(object sender, EventArgs e)
        {
            pceSeprationDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calSeprationDate.SelectedDate.ToShortDateString()));
            //Set_Focus_To_Next_Control(txtEstablishmentDate);

        }

        protected void calAddressDateTimeValue_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceAddressDateTimeValue = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceAddressDateTimeValue");
            pceAddressDateTimeValue.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }
        protected void txtAddressDateTimeValue_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                throw;
            }
        }
        protected void calAddressDateTimeValue_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }


        //

        //contact

        protected void calContactDateTimeValue_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceContactDateTimeValue = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceContactDateTimeValue");
            pceContactDateTimeValue.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }
        protected void txtContactDateTimeValue_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                throw;
            }
        }
        protected void calContactDateTimeValue_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }

        protected void txtOfficialemailid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtOfficialemailid.Text.Trim(),objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOfficialemailid);
                ajxmngr.Alert("Please Enter Valid Official Email ID : " + txtOfficialemailid.Text);
                txtOfficialemailid.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPersonalemailid);
            }
        }

        protected void txtPersonalemailid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtPersonalemailid.Text.Trim(),objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPersonalemailid);
                ajxmngr.Alert("Please Enter Valid Personal Email ID : " + txtPersonalemailid.Text);
                txtPersonalemailid.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRenewalDate);
            }

        }
    }
}