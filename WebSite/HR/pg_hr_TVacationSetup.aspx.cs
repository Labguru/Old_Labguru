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
using AjaxControlToolkit;
using CrystalDecisions.CrystalReports.Engine;
namespace DentaSoft.HR
{
    public partial class pg_hr_TVacationSetup : System.Web.UI.Page
    {

        #region Varibles_Declaration

        //*** Changes required if module is different

        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_MM_TVacationSetup = 0;

        const string pconst_grdReplacementEmployeeInformation_Select = "Select";
        const string pconst_grdReplacementEmployeeInformation_VacationReplacementDetailID = "VacationReplacementDetailID";
        const string pconst_grdReplacementEmployeeInformation_VacationID = "VacationID";
        const string pconst_grdReplacementEmployeeInformation_ReferenceID = "ReferenceID";
        const string pconst_grdReplacementEmployeeInformation_EmployeeID = "EmployeeID";
        const string pconst_grdReplacementEmployeeInformation_ReplacementEmployeeID = "ReplacementEmployeeID";
        const string pconst_grdReplacementEmployeeInformation_ReplacementEmployeeEmployeeCode = "ReplacementEmployeeCode";
        const string pconst_grdReplacementEmployeeInformation_ReplacementEmployeeEmployee = "ReplacementEmployee";
        const string pconst_grdReplacementEmployeeInformation_ReplacementEmployeeEmployee1 = "ReplacementEmployee";

        const int pconst_grdReplacementEmployeeInformation_ColIndex_Select = 0;
        const int pconst_grdReplacementEmployeeInformation_ColIndex__VacationReplacementDetailID = 1;
        const int pconst_grdReplacementEmployeeInformation_ColIndex__VacationID = 2;
        const int pconst_grdReplacementEmployeeInformation_ColIndex__ReferenceID = 3;
        const int pconst_grdReplacementEmployeeInformation_ColIndex__EmployeeID = 4;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployeeID = 5;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployeeCode = 6;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployee = 7;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployee1 = 8;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes

                rqfvOrganizationunit.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvVacationno.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvVacationdate.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvPaymentMode.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvInstrumentDate.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                rqfvCaseDetail.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvBankDetail.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();

                rqfvCurrency.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvPaymentRoute.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();

                rqfvEmployeeCode.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvExitEntryVisaDate.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvVacationShouldStartBefore.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvExpectedLeaveStartDate.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvLastDateOfReentryAfterVacation.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvExpectedReturnDate.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvNetAmount.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvNumberingSystemForProcess.ErrorMessage = (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MVacationSetUp_Dataset"] == null ? null : (Session["HR_MVacationSetUp_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TVacationSetup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MVacationSetUp_Dataset"] == null ? null : (Session["HR_MVacationSetUp_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TVacationSetup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation), Convert.ToInt32(ViewState["VacationID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] = SQL_MyDataSet_MultiLanguage_Information;

                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //Date Validations
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblVacationDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() )), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationDate );
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReferenceEntryDate, lblVacationDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,  dtpReferenceEntryDate.SelectedDate.ToString() )), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() ))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate );
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //$$ Reversal date Validation
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    if (dtpReversalDate.SelectedDate == null)
                    {
                        ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblVacationDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString() )), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() ))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpReversalDate.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,dtpReversalDate.SelectedDate.ToString()  ))).Date, objLogin_Information.LoginReferenceID) == true)
                    {
                        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedReturnDate.SelectedDate.ToString() )) > Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpLastDateOfReentryAfterVacation.SelectedDate.ToString())))
                    {
                        ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString() )) > Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationShouldStartBefore.SelectedDate.ToString() )))
                    {
                        ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate );
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    int varReturnValue = 0;
                    objWS_HR = new WS_MetaCube.WS_HR();
                    varReturnValue = objWS_HR.HR_TVacation_SavingValidations(
                    Convert.ToInt32(ViewState["VacationID"]),
                    Convert.ToInt32(ViewState["ReferenceID"]),
                    objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() )),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedReturnDate.SelectedDate.ToString())));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                            {
                                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                            {
                                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                            {
                                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    if (grdReplacementEmployeeInformation.Items.Count > 0)
                    {
                        if ((Session["HR_TVacation_Detail_DataSet"] as DataSet).Tables[0].Select("Select = true and IsOccupied = true").Length > 0)
                        {
                            ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }


                //<<<<<<  CHECKING FOR DETAILED DATA............... VERY IMPORTANT --------NEED TO HANDLE WITH SO MUCH CARE

                if (Convert.ToDecimal(txtEarningAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEarningAmount.Text.Trim())) != 0)
                {
                    GetDetailedData(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                      Convert.ToInt32(ViewState["ReferenceID"]),
                                      Convert.ToInt32(ViewState["RefDocDetailID"]),
                                      Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning),
                                      objLogin_Information.LoginPayrollCalendarID,
                                      Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                      Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                }
                if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text.Trim())) != 0)
                {
                    GetDetailedData(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                      Convert.ToInt32(ViewState["ReferenceID"]),
                                      Convert.ToInt32(ViewState["RefDocDetailID"]),
                                      Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction),
                                      objLogin_Information.LoginPayrollCalendarID,
                                      Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                      Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                }
                if (Convert.ToDecimal(txtShiftOTBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftOTBioMetrics.Text.Trim())) != 0)
                {
                    GetDetailedData(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                      Convert.ToInt32(ViewState["ReferenceID"]),
                                      Convert.ToInt32(ViewState["RefDocDetailID"]),
                                      Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics),
                                      objLogin_Information.LoginPayrollCalendarID,
                                      Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                      Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                }
                if (Convert.ToDecimal(txtShiftDeductionBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftDeductionBioMetrics.Text.Trim())) != 0)
                {
                    GetDetailedData(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                      Convert.ToInt32(ViewState["ReferenceID"]),
                                      Convert.ToInt32(ViewState["RefDocDetailID"]),
                                      Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics),
                                      objLogin_Information.LoginPayrollCalendarID,
                                      Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                      Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                }
                if (Convert.ToDecimal(txtSaleCommission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSaleCommission.Text.Trim())) != 0)
                {
                    GetDetailedData(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                      Convert.ToInt32(ViewState["ReferenceID"]),
                                      Convert.ToInt32(ViewState["RefDocDetailID"]),
                                      Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission),
                                      objLogin_Information.LoginPayrollCalendarID,
                                      Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                      Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                }
                if (Convert.ToDecimal(txtPenalty.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenalty.Text.Trim())) != 0)
                {
                    GetDetailedData(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                      Convert.ToInt32(ViewState["ReferenceID"]),
                                      Convert.ToInt32(ViewState["RefDocDetailID"]),
                                      Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty),
                                      objLogin_Information.LoginPayrollCalendarID,
                                      Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                      Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                }

                //>>>>>>>>>>>>>.


            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        private void GetDetailedData(int varOrganizationUnitID, int varReferenceID, int varProcessEmployeePaymentReceiptDetailID, byte varOtherPaymentDeductionID, int varCalenderID, int varEmployeeID, int varCalenderPeriodID)
        {
            DataSet SQL_MyDataSet_DetailInformation = new DataSet();
            DataSet SQL_MyDataSet_DetailInformation_Out = new DataSet();
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning))
                {
                    if (Session["HR_TVacationSetup_Earning_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        Session["HR_TVacationSetup_Earning_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["HR_TVacationSetup_Earning_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Earning_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                    else if ((Session["HR_TVacationSetup_Earning_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == true && GetSelectedColumn((Session["HR_TVacationSetup_Earning_Information_Dataset"] as DataSet).Tables[0.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Earning_Information_Dataset"] as DataSet).Tables.Remove(0.ToString());
                        (Session["HR_TVacationSetup_Earning_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                }
                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction))
                {
                    if (Session["HR_TVacationSetup_Deduction_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        Session["HR_TVacationSetup_Deduction_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["HR_TVacationSetup_Deduction_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Deduction_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                    else if ((Session["HR_TVacationSetup_Deduction_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == true && GetSelectedColumn((Session["HR_TVacationSetup_Deduction_Information_Dataset"] as DataSet).Tables[0.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Deduction_Information_Dataset"] as DataSet).Tables.Remove(0.ToString());
                        (Session["HR_TVacationSetup_Deduction_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                }
                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics))
                {
                    if (Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                    else if ((Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == true && GetSelectedColumn((Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables[0.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Remove(0.ToString());
                        (Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                }

                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics))
                {
                    if (Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                    else if ((Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == true && GetSelectedColumn((Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables[0.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Remove(0.ToString());
                        (Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                }
                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission))
                {
                    if (Session["HR_TVacationSetup_Commission_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        Session["HR_TVacationSetup_Commission_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["HR_TVacationSetup_Commission_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Commission_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                    else if ((Session["HR_TVacationSetup_Commission_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == true && GetSelectedColumn((Session["HR_TVacationSetup_Commission_Information_Dataset"] as DataSet).Tables[0.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Commission_Information_Dataset"] as DataSet).Tables.Remove(0.ToString());
                        (Session["HR_TVacationSetup_Commission_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                }
                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty))
                {
                    if (Session["HR_TVacationSetup_Penalty_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        Session["HR_TVacationSetup_Penalty_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["HR_TVacationSetup_Penalty_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Penalty_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                    else if ((Session["HR_TVacationSetup_Penalty_Information_Dataset"] as DataSet).Tables.Contains(0.ToString()) == true && GetSelectedColumn((Session["HR_TVacationSetup_Penalty_Information_Dataset"] as DataSet).Tables[0.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = 0.ToString();
                        (Session["HR_TVacationSetup_Penalty_Information_Dataset"] as DataSet).Tables.Remove(0.ToString());
                        (Session["HR_TVacationSetup_Penalty_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[0.ToString()].Copy());
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }


        private void SetSelectColumn(DataSet SQL_MyDataSet_DetailInformation, out DataSet SQL_MyDataSet_DetailInformation_Out)
        {
            for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
            {
                SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Select"] = true;
            }
            SQL_MyDataSet_DetailInformation_Out = SQL_MyDataSet_DetailInformation;
        }
        private bool GetSelectedColumn(DataTable SQL_MyDataTable_DetailInformation)
        {
            bool varAllUnSelected = true;
            for (int i = 0; i < SQL_MyDataTable_DetailInformation.Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataTable_DetailInformation.Rows[i]["Select"]) == true)
                {
                    varAllUnSelected = false;
                }

            }
            return varAllUnSelected;
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ReplacementEmployee(int varVacationID, int varReferenceID, int varEmployeeID, bool varFromPageLoad)
        {
            DataSet SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdReplacementEmployeeInformation);
                    Session["HR_TVacation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation.Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation = objWS_HR.HR_TVacation_Search_Detail_Information(varVacationID, varReferenceID, varEmployeeID);
                    Session["HR_TVacation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation;
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation = null;
                objWS_HR = null;
            }
        }

        private void Set_Grid_Value_From_DataSet_ReplacementEmployee(int varVacationID, int varReferenceID, int varEmployeeID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_ReplacementEmployee(varVacationID, varReferenceID, varEmployeeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdReplacementEmployeeInformation.DataSource = (Session["HR_TVacation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TVacationSetup];
                    grdReplacementEmployeeInformation.DataBind();
                    ViewState["grdReplacementEmployeeInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void grdReplacementEmployeeInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdReplacementEmployeeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdReplacementEmployeeInformation.DataSource = (DataSet)Session["HR_TVacation_Detail_DataSet"];
            }
        }
        protected void grdReplacementEmployeeInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdReplacementEmployeeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdReplacementEmployeeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TVacation_Detail_DataSet"];
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < grdReplacementEmployeeInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReplacementEmployeeInformation_Select] = (grdReplacementEmployeeInformation.Items[i][pconst_grdReplacementEmployeeInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    }
                }
                Session["HR_TVacation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdReplacementEmployeeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdReplacementEmployeeInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdReplacementEmployeeInformation.Items.Count; i++)
                {
                    grdReplacementEmployeeInformation.Items[i].Edit = true;
                }
                grdReplacementEmployeeInformation.Rebind();
                ViewState["grdReplacementEmployeeInformation_Edit_Row"] = false;
            }
        }


        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_AmendmentNo)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes

                ViewState["VacationID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();


                ViewState["RefDocDetailID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["RefDocDetailID"].ToString();
                ViewState["RefDocID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                ViewState["RefDocReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                

                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemForProcess, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, false);


                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                cmbNumberingSystemForProcess.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PaymentReceiptNumberingsystemID"].ToString();
                txtNumberingSystemForProcess.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PaymentReceiptNS"].ToString();
                cmbNumberingSystemForProcess.Enabled = false;

                txtVacationNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                //txtVacationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToShortDateString());
                dtpVacationDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["TransactionDate"]);

               // Set_Calendar_Property(txtVacationDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                //txtReferenceEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EntryDate"]);
               // Set_Calendar_Property(txtReferenceEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbPaymentRoute.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();
                cmbPaymentMode.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                cmbPaymentMode.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();

                hdfBankID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                txtBankCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                txtBank.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();

                hdfCashID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                txtCashCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                txtCashDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                txtInstrumentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["InstrumentDate"].ToString() == "")
                {
                    //txtInstrumentDate.Text = "";
                    dtpInstrumentDate.SelectedDate = null;
                   // Set_Calendar_Property(txtInstrumentDate, objLogin_Information.ServerDate);
                }
                else
                {
                   // txtInstrumentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["InstrumentDate"]).ToShortDateString());

                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                    //Set_Calendar_Property(txtInstrumentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDate"].ToString() == "")
                {
                    txtBankDate.Text = "";
                }
                else
                {
                    txtBankDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDate"]).ToShortDateString());
                }

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[varRowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                Set_Reversal_Information();

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() == "")
                {
                    //txtReversalDate.Text = "";
                    dtpReversalDate.SelectedDate = null;
                   // Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    //txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());

                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                   // Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                SetPaymentModeControls(false);


                txtEmployeeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployee.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                hdfEmployeeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();




                txtBasicSalaryPerMonth.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BasicSalaryPerMonth"].ToString());
                txtTotalSalaryPerMonth.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["TotalSalaryPerMonth"].ToString());

                dtpDateOFJoining.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["DateOfJoining"]);

                txtSalaryOfPresentMonthTillExpectedLeaveDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["SalaryOfPresentMonthTillExpectedLeaveDate"].ToString());
                txtVacationAllowance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationAllowance"].ToString());
                txtDaysOfVacationAllowed.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationDays"].ToString());

                txtPendingDeductionAgainstAdvance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PendingDeductionAgainstAdvance"].ToString());
                txtEarningAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EarningAmount"].ToString());
                txtDeductionAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["DeductionAmount"].ToString());
                txtDaysOfVacationAllowed.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationDays"].ToString());
                txtVacationAllowance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationAllowance"].ToString());
                txtAirTicket.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["AirTicketAllowance"].ToString());
                txtExtraEarning.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExtraEarning"].ToString());
                txtExtraDeduction.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExtraDeduction"].ToString());
                txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString());


                txtPresentDays.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PresentDays"].ToString());
                txtAbsentDays.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["AbsentDays"].ToString());
                txtShiftDeductionBioMetrics.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ShiftOT"].ToString());
                txtShiftOTBioMetrics.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ShiftDeduction"].ToString());
                txtSaleCommission.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["SaleCommission"].ToString());
                txtPenalty.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Penalty"].ToString());



                txtNoOfDayBeforeReEntry.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExitReentryDays"].ToString());

                //Last vacation return date

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] == DBNull.Value)
                {
                    txtLastVacationReturnDate.Text = "";
                }
                else
                {
                    txtLastVacationReturnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationReentryDate"]).ToShortDateString());
                   // Set_Calendar_Property(txtLastVacationReturnDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationReentryDate"]));

                }
                //VacationShouldStartBefore
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationStartBefore"] == DBNull.Value)
                {
                    //txtVacationShouldStartBefore.Text = "";
                    dtpVacationShouldStartBefore.SelectedDate = null;
                }
                else
                {
                   // txtVacationShouldStartBefore.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationStartBefore"]).ToShortDateString());
                    dtpVacationShouldStartBefore.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationStartBefore"]);
                  //  Set_Calendar_Property(txtVacationShouldStartBefore, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationStartBefore"]));
                }
                //ExpectedLeaveStartDate

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedLeaveStartDate"] == DBNull.Value)
                {
                    //txtExpectedLeaveStartDate.Text = "";
                    dtpExpectedLeaveStartDate.SelectedDate = null;
                }
                else
                {
                    //txtExpectedLeaveStartDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedLeaveStartDate"]).ToShortDateString());
                    dtpExpectedLeaveStartDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedLeaveStartDate"]);
                   // Set_Calendar_Property(txtExpectedLeaveStartDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedLeaveStartDate"]));
                }
                //tExitEntryVisaDate
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExitReentryVisaDate"] == DBNull.Value)
                {
                    //txtExitReEntryVisaDate.Text = "";
                    dtpExitReEntryVisaDate.SelectedDate = null;
                }
                else
                {
                   // txtExitReEntryVisaDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExitReentryVisaDate"]).ToShortDateString());
                    dtpExitReEntryVisaDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExitReentryVisaDate"]);
                    //Set_Calendar_Property(txtExitReEntryVisaDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExitReentryVisaDate"]));
                }

                //DateOfReentryAfterVacation
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["LastDateOfReentryAfterVacation"] == DBNull.Value)
                {
                    //txtLastDateOfReentryAfterVacation.Text = "";
                    DtpLastDateOfReentryAfterVacation.SelectedDate = null;
                   
                }
                else
                {
                    DtpLastDateOfReentryAfterVacation.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["LastDateOfReentryAfterVacation"]);
                    //txtLastDateOfReentryAfterVacation.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["LastDateOfReentryAfterVacation"]).ToShortDateString());
                    //Set_Calendar_Property(txtLastDateOfReentryAfterVacation, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["LastDateOfReentryAfterVacation"]));
                }
                //ExpectedReturnDate
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedReturnDate"] == DBNull.Value)
                {
                    //txtExpectedReturnDate.Text = "";
                    dtpExpectedReturnDate.SelectedDate =null;
                    //dtpNewEffectiveFrom.SelectedDate = null;
                }
                else
                {
                 //   txtExpectedReturnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedReturnDate"]).ToShortDateString());
                    dtpExpectedReturnDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedReturnDate"]);

                  //  Set_Calendar_Property(txtExpectedReturnDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedReturnDate"]));
                }
                Set_Grid_Value_From_DataSet_ReplacementEmployee(Convert.ToInt32(ViewState["VacationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false);


                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows.Count.ToString());

                ViewState["UpdateReferenceData"] = false;
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());


                Session["HR_TVacationSetup_Earning_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Deduction_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Commission_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Penalty_Information_Dataset"] = null;
                Session["Earning_Amount_Vacation"] = null;
                Session["Deduction_Amount_Vacation"] = null;
                Session["Shift_OT_Amount_Vacation"] = null;
                Session["Shift_Deduction_Amount_Vacation"] = null;
                Session["Commission_Amount_Vacation"] = null;
                Session["Penalty_Amount_Vacation"] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVacationNo);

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
            try
            {
                Sql_MyDataSet = (Session["HR_MVacationSetUp_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PaymentReceiptNumberingsystemID"] = cmbNumberingSystemForProcess.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PaymentReceiptNS"] = txtNumberingSystemForProcess.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtVacationNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["TransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,dtpVacationDate.SelectedDate.ToString() ));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,dtpReferenceEntryDate.SelectedDate.ToString()  ));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployee.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfEmployeeID.Value;


                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExitReentryDays"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNoOfDayBeforeReEntry.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BasicSalaryPerMonth"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicSalaryPerMonth.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["TotalSalaryPerMonth"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalSalaryPerMonth.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["SalaryOfPresentMonthTillExpectedLeaveDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSalaryOfPresentMonthTillExpectedLeaveDate.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["EarningAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEarningAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["DeductionAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationDays"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDaysOfVacationAllowed.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationAllowance"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowance.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["AirTicketAllowance"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAirTicket.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExtraEarning"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExtraEarning.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExtraEarning.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExtraDeduction"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExtraDeduction.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExtraDeduction.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["NetAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["DateOfJoining"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDateOFJoining.SelectedDate.ToString().Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PendingDeductionAgainstAdvance"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPendingDeductionAgainstAdvance.Text.Trim());


                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PresentDays"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPresentDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPresentDays.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["AbsentDays"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAbsentDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAbsentDays.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ShiftOT"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftOTBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShiftOTBioMetrics.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ShiftDeduction"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftDeductionBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShiftDeductionBioMetrics.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["SaleCommission"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSaleCommission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSaleCommission.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["Penalty"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenalty.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPenalty.Text.Trim());



                if (txtLastVacationReturnDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtLastVacationReturnDate.Text);
                }

                if (dtpExitReEntryVisaDate.SelectedDate == null)// txtExitReEntryVisaDate.Text == ""
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExitReentryVisaDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExitReentryVisaDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExitReEntryVisaDate.SelectedDate.ToString());
                }

                if (dtpVacationShouldStartBefore.SelectedDate == null)//txtVacationShouldStartBefore.Text == ""
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationStartBefore"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["VacationStartBefore"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,dtpVacationShouldStartBefore.SelectedDate.ToString() );
                }


                if (dtpExpectedLeaveStartDate.SelectedDate==null)
                    //txtExpectedLeaveStartDate.Text == ""
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedLeaveStartDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedLeaveStartDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString() );
                }

                if (DtpLastDateOfReentryAfterVacation.SelectedDate == null)//txtLastDateOfReentryAfterVacation.Text == ""
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["LastDateOfReentryAfterVacation"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["LastDateOfReentryAfterVacation"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,DtpLastDateOfReentryAfterVacation.SelectedDate.ToString()  );
                }

                if (dtpExpectedReturnDate.SelectedDate==null )
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedReturnDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExpectedReturnDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedReturnDate.SelectedDate.ToString());
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)//txtReversalDate.Text == ""
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                if (txtBankDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.Text));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = cmbPaymentMode.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDetailID"] = hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBank.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CashDetailID"] = hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtCashCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtCashDescription.Text.Trim();

                if (dtpInstrumentDate.SelectedDate==null )
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExchangeRate.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MVacationSetUp_Dataset"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ViewState["UpdateReferenceData"] = false;
                txtNumberingTypeDescription.Text = "";
                txtVacationNo.Text = "";
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                dtpReferenceEntryDate.SelectedDate = null;
                //txtReferenceEntryDate.Text = "";
                dtpVacationDate.SelectedDate = null;
                //txtVacationDate.Text = "";

                hdfBankID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";
                txtCashCode.Text = "";
                txtCashDescription.Text = "";
                hdfCashID.Value = "";

                txtBankDate.Text = "";
                txtReversalNumber.Text = "";
                //txtReversalDate.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                ViewState["RefDocDetailID"] = 0;
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                hdfEmployeeID.Value = "";
                cmbStatus.Text = "";
                txtBasicSalaryPerMonth.Text = "";
                txtTotalSalaryPerMonth.Text = "";
                dtpDateOFJoining.SelectedDate = null;
                txtLastVacationReturnDate.Text = "";
                txtNoOfDayBeforeReEntry.Text = "";
                txtSalaryOfPresentMonthTillExpectedLeaveDate.Text = "";
                txtPendingDeductionAgainstAdvance.Text = "";
                txtEarningAmount.Text = "";
                txtDeductionAmount.Text = "";
                //txtVacationShouldStartBefore.Text = "";
                dtpVacationShouldStartBefore.SelectedDate = null;
                dtpExpectedLeaveStartDate.SelectedDate = null;
                //txtExpectedLeaveStartDate.Text = "";
                //txtLastDateOfReentry.Text = "";
              //  txtLastDateOfReentryAfterVacation.Text = "";
                DtpLastDateOfReentryAfterVacation.SelectedDate = null;
                dtpExpectedReturnDate.SelectedDate = null;
                dtpExpectedReturnDate.SelectedDate = null;
                //txtExpectedReturnDate.Text = "";
                txtDaysOfVacationAllowed.Text = "";
                txtVacationAllowance.Text = "";
                txtAirTicket.Text = "";
                txtExtraEarning.Text = "";
                txtExtraDeduction.Text = "";
                txtNetAmount.Text = "";
                //txtExitReEntryVisaDate.Text = "";
                dtpExitReEntryVisaDate.SelectedDate = null;
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                ViewState["RefDocID"] = 0;
                ViewState["RefDocReferenceID"] = 0;
                ViewState["Get_EarningAmoun"] = false;
                txtPresentDays.Text = "";
                txtAbsentDays.Text = "";
                txtShiftDeductionBioMetrics.Text = "";
                txtShiftOTBioMetrics.Text = "";
                txtSaleCommission.Text = "";
                txtPenalty.Text = "";
                hdfPeriodID.Value = "";


                ViewState["VacationID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

              //  Set_Calendar_Property(txtExitReEntryVisaDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtVacationShouldStartBefore, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtExpectedLeaveStartDate, objLogin_Information.ServerDate);
                // Set_Calendar_Property(txtLastDateOfReentry, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtLastDateOfReentryAfterVacation, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtExpectedReturnDate, objLogin_Information.ServerDate);
               // Set_Calendar_Property(txtVacationDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReferenceEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Set_Grid_Value_From_DataSet_ReplacementEmployee(0, 0, 0, true);

                txtInstrumentNumber.Text = "";
                //txtInstrumentDate.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                // cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                // txtExchangeRate.Text = "";

                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
               // cmbNumberingSystem.Items.Clear();
               // txtNumberingTypeDescription.Text = "";
               // cmbNumberingSystemForProcess.Items.Clear();
              //  txtNumberingSystemForProcess.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                Set_Reversal_Information();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
                else if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_OU_Value();
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                    cmbNumberingSystemForProcess.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystemForProcess.Text = "";
                }

                cmbNumberingSystem.Enabled = true;
                cmbNumberingSystemForProcess.Enabled = true;
                SetPaymentModeControls(false);
                Session["HR_MVacationSetUp_Dataset"] = null;
                Session["HR_MVacationSetUp_DataAdapter"] = null;


                Session["HR_TVacationSetup_Earning_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Deduction_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Commission_Information_Dataset"] = null;
                Session["HR_TVacationSetup_Penalty_Information_Dataset"] = null;
                Session["Earning_Amount_Vacation"] = null;
                Session["Deduction_Amount_Vacation"] = null;
                Session["Shift_OT_Amount_Vacation"] = null;
                Session["Shift_Deduction_Amount_Vacation"] = null;
                Session["Commission_Amount_Vacation"] = null;
                Session["Penalty_Amount_Vacation"] = null;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] = null;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, txtVacationNo, txtVacationNo.ID, imgbtnVacationNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCashCode, txtCashCode.ID, imgbtnCashCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBankCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation_Reversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation);
        }


        protected void imgbtnVacationNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVacationNo_textChanged(sender, e);
        }

        protected void txtVacationNo_textChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, txtVacationNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVacationNo.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID,
                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                0,
                0,
                txtVacationNo.Text.Trim(),
                0,
                objLogin_Information.NullDate,
                Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                txtReversalNumber.Text = "";
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtVacationNo.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                ViewState["ImageButtonClicked"] = false;

            }
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }  

           // DataRow My_DataRow;
           // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           // objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
           // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

           //// Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

           // hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
           // txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
           // txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
           // hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
           // ViewState["ImageButtonClicked"] = false;

           // hdfEmployeeID.Value = "";
           // txtEmployeeCode.Text = "";
           // txtEmployee.Text = "";

           // if (My_DataRow["ID"].ToString() != "")
           // {
           //     ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
           //     BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
           //     BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemForProcess, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, false);
           //     if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
           //     {
           //         Set_Numbering_System_ViewState();
           //         txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
           //     }
           //     else
           //     {
           //         cmbNumberingSystem.Items.Clear();
           //         txtNumberingTypeDescription.Text = "";
           //         BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
           //     }
           //     if (Numbering_Type_Defined_Process() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
           //     {
           //         txtNumberingSystemForProcess.Text = (cmbNumberingSystemForProcess.Items[cmbNumberingSystemForProcess.SelectedIndex].FindControl("lblDescription") as Label).Text;
           //     }
           //     else
           //     {
           //         cmbNumberingSystemForProcess.Items.Clear();
           //         txtNumberingSystemForProcess.Text = "";
           //         BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
           //     }

           // }
           // else
           // {
           //     cmbNumberingSystem.Items.Clear();
           //     txtNumberingTypeDescription.Text = "";
           //     cmbNumberingSystemForProcess.Items.Clear();
           //     txtNumberingSystemForProcess.Text = "";
           //     BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
           // }
        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystem.SelectedValue == ""))
            {
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblVacationNo.Font.Bold = true;
                lblVacationNo.Font.Italic = true;
                rqfvVacationno.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblVacationNo.Font.Bold = false;
                lblVacationNo.Font.Italic = false;
                rqfvVacationno.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        private void Set_Numbering_System_ViewState_Process()
        {
            if ((cmbNumberingSystemForProcess.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystemForProcess.SelectedValue == ""))
            {
            }
            else if (Convert.ToInt32(cmbNumberingSystemForProcess.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingSystemForProcess.Text = (cmbNumberingSystemForProcess.Items[cmbNumberingSystemForProcess.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem_Process"] = false;
            }
            else
            {
                txtNumberingSystemForProcess.Text = (cmbNumberingSystemForProcess.Items[cmbNumberingSystemForProcess.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem_Process"] = true;

            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        #endregion
        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        #region Numbering_Type_Defined_Process

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined_Process()
        {
            if (cmbNumberingSystemForProcess.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        protected void imgbtnBankCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCode_TextChanged(sender, e);
        }
        protected void imgbtnCashCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCashCode_TextChanged(sender, e);
        }


        protected void imgbtnEmployeeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }


        protected void txtCashCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                txtCashCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCashCode.ID, out My_DataRow,
            0, txtCashCode.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);

            hdfCashID.Value = My_DataRow["ID"].ToString();
            txtCashCode.Text = My_DataRow["Code"].ToString();
            txtCashDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                Set_Focus_To_Next_Control(txtCashCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
            }
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text, 0,
               objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten));
            txtVacationNo.Text = "";
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
            ViewState["ImageButtonClicked"] = false;

        }


        protected void txtBankCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                txtBankCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow,
            0, 0, txtBankCode.Text.Trim(), false, false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);

            hdfBankID.Value = My_DataRow["ID"].ToString();
            txtBankCode.Text = My_DataRow["Code"].ToString();
            txtBank.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                {
                    Set_Focus_To_Next_Control(txtBankCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);

                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
            }
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
        }

        protected void cmbNumberingSystemForProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystemForProcess.Text = (cmbNumberingSystemForProcess.Items[cmbNumberingSystemForProcess.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState_Process();
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Reversal_Information();
            Set_Focus_To_Next_Control(cmbStatus);
        }
        protected void Set_Reversal_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReversalInfo.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;

                }
                else
                {
                    pnlReversalInfo.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReversalInfo.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }

            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                rqfvReversalDate.Enabled = true;
            }
            else
            {
                rqfvReversalDate.Enabled = false;
                //txtReversalDate.Text = "";
                dtpReversalDate.SelectedDate =null;
                txtReversalRemark.Text = "";
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfBankID.Value != "")
            {
                hdfBankID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";
            }
            else if (hdfCashID.Value != "")
            {
                hdfCashID.Value = "";
                txtCashCode.Text = "";
                txtCashDescription.Text = "";
            }
            currencyChange();
            ViewState["Currency"] = cmbCurrency.SelectedValue;

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            }


        }

        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                if (Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime( dtpVacationDate.SelectedDate  == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() ))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtExchangeRate.Text = "";
                }
                else
                {
                    //txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(txtVacationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() ))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpVacationDate.SelectedDate  ==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                }
                txtExchangeRate.ReadOnly = false;
            }
        }

        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbPaymentMode.Items.Clear();
            paymentMode();
            SetPaymentModeControls(true);
            Set_Focus_To_Next_Control(cmbPaymentRoute);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, dtpInstrumentDate.ID, dtpInstrumentDate.ID, false);
        }

        private void paymentMode()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Atribute_For_Search_Component_And_Link_Window();
            if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                cmbPaymentMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                cmbPaymentMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else
            {
                cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }


        protected void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetPaymentModeControls(true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, dtpInstrumentDate.ID, dtpInstrumentDate.ID, false);
        }

        private void SetPaymentModeControls(bool varSetFocus)
        {
            if (cmbPaymentMode.SelectedValue != "" && cmbPaymentMode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
                {
                    rqfvInstrumentNumber.Enabled = false;
                    rqfvInstrumentDate.Enabled = false;
                    rqfvCaseDetail.Enabled = true;
                    rqfvBankDetail.Enabled = false;

                    lblInstrumentNumber.Font.Bold = false;
                    lblInstrumentDate.Font.Bold = false;
                    lblCashCode.Font.Bold = true;
                    lblBank.Font.Bold = false;
                    txtBankCode.ReadOnly = true;
                    imgbtnBankCode.Enabled = false;
                    txtCashCode.ReadOnly = false;
                    imgbtnCashCode.Enabled = true;
                    txtBankCode.Text = "";
                    txtBank.Text = "";
                    hdfBankID.Value = "";
                    txtInstrumentNumber.Text = "";
                   // txtInstrumentDate.Text = "";
                    dtpInstrumentDate.SelectedDate = null;
                    txtInstrumentNumber.ReadOnly = true;
                    //txtInstrumentDate.Enabled = false;

                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                }
                else
                {
                    if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        rqfvInstrumentNumber.Enabled = false;
                        rqfvInstrumentDate.Enabled = false;

                        lblInstrumentNumber.Font.Bold = false;
                        lblInstrumentDate.Font.Bold = false;

                        txtInstrumentNumber.Text = "";
                        //txtInstrumentDate.Text = "";
                        dtpInstrumentDate.SelectedDate = null;
                        txtInstrumentNumber.ReadOnly = true;
                        //                        txtInstrumentDate.Enabled = false;

                        rqfvCaseDetail.Enabled = false;
                        rqfvBankDetail.Enabled = true;

                        lblCashCode.Font.Bold = false;
                        lblBank.Font.Bold = true;
                        txtBankCode.ReadOnly = false;
                        imgbtnBankCode.Enabled = true;
                        txtCashCode.ReadOnly = true;
                        imgbtnCashCode.Enabled = false;
                        txtCashCode.Text = "";
                        txtCashDescription.Text = "";
                        hdfCashID.Value = "";

                    }
                    else
                    {
                        rqfvInstrumentNumber.Enabled = true;
                        rqfvInstrumentDate.Enabled = true;
                        rqfvBankDetail.Enabled = true;

                        rqfvCaseDetail.Enabled = false;
                        lblInstrumentNumber.Font.Bold = true;
                        lblInstrumentDate.Font.Bold = true;

                        lblCashCode.Font.Bold = false;
                        lblBank.Font.Bold = true;
                        txtBankCode.ReadOnly = false;
                        imgbtnBankCode.Enabled = true;
                        txtCashCode.ReadOnly = true;
                        imgbtnCashCode.Enabled = false;
                        txtCashCode.Text = "";
                        txtCashDescription.Text = "";
                        hdfCashID.Value = "";
                        txtInstrumentNumber.ReadOnly = false;
                        //                        txtInstrumentDate.Enabled = true;
                    }
                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                }
            }
            else
            {
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;
                rqfvCaseDetail.Enabled = false;
                rqfvBankDetail.Enabled = false;

                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;
                lblCashCode.Font.Bold = false;
                lblBank.Font.Bold = false;
                txtInstrumentNumber.Text = "";
                //txtInstrumentDate.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtInstrumentNumber.ReadOnly = true;
                //                txtInstrumentDate.Enabled = false;
                txtBankCode.ReadOnly = true;
                imgbtnBankCode.Enabled = false;
                txtCashCode.ReadOnly = true;
                imgbtnCashCode.Enabled = false;
                txtCashCode.Text = "";
                txtCashDescription.Text = "";
                hdfCashID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";
                hdfBankID.Value = "";
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
            }
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationunitID.Value == "")
            {
                txtEmployeeCode.Text = "";
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            DataRow SQL_MyDataRow = null;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out SQL_MyDataRow,
            objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationunitID.Value), objLogin_Information.LoginWarehouseID, 0, txtEmployeeCode.Text.Trim(), 0, 0, Convert.ToDateTime(dtpVacationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() ))), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            hdfEmployeeID.Value = SQL_MyDataRow["ID"].ToString();
            txtEmployeeCode.Text = SQL_MyDataRow["Code"].ToString();
            txtEmployee.Text = SQL_MyDataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            Set_Grid_Value_From_DataSet_ReplacementEmployee(0, 0, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false);

            ViewState["UpdateReferenceData"] = true;
            if (SQL_MyDataRow["ID"].ToString() != "")
            {

                dtpDateOFJoining.SelectedDate = Convert.ToDateTime(SQL_MyDataRow["JoiningDate"].ToString());
                if (SQL_MyDataRow["VacationReentryDate"].ToString() != "")
                {
                    txtLastVacationReturnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(SQL_MyDataRow["VacationReentryDate"]).ToShortDateString());
                }
                //SetVacationRelatedInforamtion(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), txtExpectedLeaveStartDate.Text == "" ? objLogin_Information.ServerDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExpectedLeaveStartDate.Text)));
                SetVacationRelatedInforamtion(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), dtpExpectedLeaveStartDate.SelectedDate==null  ? objLogin_Information.ServerDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString() )));
                btnCalculateNetAmount_Click(sender, e);


            }
            else
            {
                dtpDateOFJoining.SelectedDate = null;
                txtLastVacationReturnDate.Text = "";
                txtVacationAllowance.Text = "";
                txtBasicSalaryPerMonth.Text = "";
                txtTotalSalaryPerMonth.Text = "";
                txtPendingDeductionAgainstAdvance.Text = "";
                txtAirTicket.Text = "";
                txtSalaryOfPresentMonthTillExpectedLeaveDate.Text = "";
                txtEarningAmount.Text = "";
                txtDeductionAmount.Text = "";
                txtDaysOfVacationAllowed.Text = "";
                txtNetAmount.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        private void SetVacationRelatedInforamtion(int varEmployeeID, DateTime varLeaveDate)
        {
            DataRow SQL_MyDataRow = null;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out SQL_MyDataRow,
            objLogin_Information.LoginCompanyID,
            Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
            0,
            0,
            txtVacationNo.Text.Trim(),
            varEmployeeID, varLeaveDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

            txtVacationAllowance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["VacationAllowance"].ToString());
            txtBasicSalaryPerMonth.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["BasicSalaryPerMonth"].ToString());
            txtTotalSalaryPerMonth.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["TotalSalaryPerMonth"].ToString());
            txtPendingDeductionAgainstAdvance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["PendingDeductionAgainstAdvance"].ToString());
            txtAirTicket.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["AirTicketAllowance"].ToString());
            txtSalaryOfPresentMonthTillExpectedLeaveDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["SalaryOfPresentMonthTillExpectedLeaveDate"].ToString());
            //txtEarningAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["EarningAmount"].ToString());
           // txtDeductionAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["DeductionAmount"].ToString());
            txtDaysOfVacationAllowed.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataRow["VacationAllowedDays"].ToString());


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
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    
                  //  SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation);
                    Session["HR_TVacationSetup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help( BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, hlnkHelp);

                    ViewState["VacationID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Get_EarningAmount"] = false;
                    ViewState["UpdateReferenceData"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                   // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMVacation);
                    ViewState["RefDocDetailID"] = 0;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Screen_Default_Information();
                    Set_Reversal_Information();
                    SetLoginOrganizationUnitDetail();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Grid_Value_From_DataSet_ReplacementEmployee(0, 0, 0, true);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdReplacementEmployeeInformation.Columns[pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployee1].Visible = true;
                    }
                    else
                    {
                        grdReplacementEmployeeInformation.Columns[pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployee1].Visible = false;
                    }

                    if (objLogin_Information.RoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVacationNo);
                    }

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtVacationNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
           // txtVacationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            dtpVacationDate.SelectedDate = null;// BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString);
            //txtReferenceEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            dtpReferenceEntryDate = null;//BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

           // Set_Calendar_Property(txtVacationDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
          //  Set_Calendar_Property(txtReferenceEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbPaymentRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.ReadOnly = true;
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            ViewState["StatusID"] = cmbStatus.SelectedValue;
            paymentMode();
            SetPaymentModeControls(false);
            Set_Default_OU_Value();
        }
        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                rqfvOrganizationunit.Enabled = false;
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemForProcess, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, false);
                if (Numbering_Type_Defined_Process() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystemForProcess.Text = (cmbNumberingSystemForProcess.Items[cmbNumberingSystemForProcess.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    //txtNumberingSystemForProcess.Text = (cmbNumberingSystemForProcess.Items[1].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    cmbNumberingSystemForProcess.Items.Clear();
                    txtNumberingSystemForProcess.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
        }

        #endregion
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_hr_mvacationsetup.rpt"));
            if (objWS_Report.Vacation_Setup(Session, this, myReportDocument, Convert.ToInt32(ViewState["VacationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["VacationID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string varTransactionNumber = "", varprocessTransactionNumber="";
                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        btnCalculateNetAmount_Click(sender, e);
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {

                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                {
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        varError_Number = Update_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        }
                                    }
                                    else
                                    {
                                        if ((bool)ViewState["Get_EarningAmount"] == false)
                                        {
                                            ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetPaymentDetail);
                                            return;
                                        }
                                        varError_Number = Insert_Record(false, BL_Common.Common.Enum_Operation_Button.Save, out varTransactionNumber, out varprocessTransactionNumber);
                                    }
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                {
                                    Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                    }
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                                {
                                    Reverse_Record(sender);
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    Cancel_Record();
                                }
                                break;
                        }
                    }
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string varTransactionNumber = "", varprocessTransactionNumber = "" ;
                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        btnCalculateNetAmount_Click(sender, e);
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                                else
                                {
                                    if ((bool)ViewState["Get_EarningAmount"] == false)
                                    {
                                        ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetPaymentDetail);
                                        return;
                                    }
                                    varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, out varTransactionNumber, out varprocessTransactionNumber);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionNumber + (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString() + varprocessTransactionNumber;
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                                break;

                        }
                    }
                }
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes for parameter

                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.HR_TVacation_Search(0, 0, 0, txtVacationNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate,
                   txtReversalNumber.Text, objLogin_Information.NullDate, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate,
                   objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, 0, "", objLogin_Information.NullDate,
                   0, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_TVacation_Search(0,
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    txtVacationNo.Text.Trim(),
                    //Convert.ToDateTime(txtVacationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationDate.Text))),
                     Convert.ToDateTime( dtpVacationDate.SelectedDate  == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() ))),
                    txtReferenceEntryNumber.Text.Trim(),
                    //Convert.ToDateTime(txtReferenceEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReferenceEntryDate.Text))),
                    Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString() ))),
                    txtReversalNumber.Text.Trim(),
                    Convert.ToDateTime(dtpReversalDate.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString() ))),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToDateTime(txtLastVacationReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtLastVacationReturnDate.Text.Trim()))),
                    Convert.ToDateTime(dtpExitReEntryVisaDate.SelectedDate==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,  dtpExpectedReturnDate.SelectedDate.ToString() ))),
                    //Convert.ToDateTime(txtExpectedLeaveStartDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExpectedLeaveStartDate.Text.Trim()))),
                    Convert.ToDateTime(dtpExpectedLeaveStartDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString()))),
                    Convert.ToDateTime(DtpLastDateOfReentryAfterVacation.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpLastDateOfReentryAfterVacation.SelectedDate.ToString()  ))),
                    Convert.ToDateTime(DtpLastDateOfReentryAfterVacation.SelectedDate==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpLastDateOfReentryAfterVacation.SelectedDate.ToString() ))),
                    //Convert.ToDateTime(txtExpectedReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExpectedReturnDate.Text.Trim()))),
                    Convert.ToDateTime(dtpExpectedReturnDate.SelectedDate  == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedReturnDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    txtInstrumentNumber.Text.Trim(),
                    Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,dtpInstrumentDate.SelectedDate.ToString() ))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(),
                    out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_MVacationSetUp_DataSet"] = Sql_MyDataSet;
                    Session["HR_MVacationSetUp_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;

                    //  Set_Amendment_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);

                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        //#region Set_Amendment_Combo

        //private void Set_Amendment_Combo(byte varVersionno)
        //{
        //    cmbAmendment.Items.Clear();
        //    for (int i = Convert.ToByte(varVersionno); i >= 0; i--)
        //    {
        //        if (varVersionno == 0)
        //        {
        //            cmbAmendment.Items.Clear();
        //        }
        //        else if (i == 0)
        //        {
        //            cmbAmendment.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
        //        }
        //        else
        //        {
        //            cmbAmendment.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, i.ToString()), "" + i));
        //        }
        //    }
        //    cmbAmendment.SelectedValue = varVersionno.ToString();
        //    ViewState["RecordWise_Max_Amendment"] = cmbAmendment.SelectedValue;
        //}

        //#endregion


        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                //  Set_Amendment_Combo(Convert.ToByte((Session["HR_MVacationSetUp_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MVacationSetUp_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                //Set_Amendment_Combo(Convert.ToByte((Session["HR_MVacationSetUp_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MVacationSetUp_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["HR_MVacationSetUp_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TVacationSetup].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    //Set_Amendment_Combo(Convert.ToByte((Session["HR_MVacationSetUp_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet((Session["HR_MVacationSetUp_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MVacationSetUp_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MVacationSetUp_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TVacationSetup].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((Session["HR_MVacationSetUp_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button, out string varTransactionNumber, out string varprocessTransactionNumber)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            varTransactionNumber = "";
            varprocessTransactionNumber = "";
            int varError_Number = 0;

            try
            {
                varError_Number = objWS_HR.HR_TVacation_Insert(
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    Convert.ToInt32(cmbNumberingSystemForProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemForProcess.SelectedValue),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    txtVacationNo.Text.Trim(),
                    //Convert.ToDateTime(txtVacationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationDate.Text))),
                    Convert.ToDateTime( dtpVacationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() ))),
                    txtReferenceEntryNumber.Text.Trim(),
                    //Convert.ToDateTime(txtReferenceEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString().Trim() ))),
                    Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString().Trim()))),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue),
                    Convert.ToDecimal(txtBasicSalaryPerMonth.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicSalaryPerMonth.Text.Trim())),
                    Convert.ToDecimal(txtTotalSalaryPerMonth.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalSalaryPerMonth.Text.Trim())),
                    0, 0,
                    true, 0,
                    Convert.ToDateTime(txtLastVacationReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtLastVacationReturnDate.Text.Trim()))),

                    Convert.ToDateTime(dtpExitReEntryVisaDate.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExitReEntryVisaDate.SelectedDate.ToString()))),
                    Convert.ToDateTime(dtpVacationShouldStartBefore.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationShouldStartBefore.SelectedDate.ToString() ))),
                    Convert.ToDecimal(txtNoOfDayBeforeReEntry.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNoOfDayBeforeReEntry.Text.Trim())),
                    0,
                    //Convert.ToDateTime(txtExpectedLeaveStartDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExpectedLeaveStartDate.Text.Trim()))),
                    Convert.ToDateTime( dtpExpectedLeaveStartDate.SelectedDate  == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString() ))),
                    Convert.ToDateTime(dtpLastDateOfReentry.SelectedDate==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpLastDateOfReentry.SelectedDate.ToString() ))),
                    Convert.ToDateTime(DtpLastDateOfReentryAfterVacation.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpLastDateOfReentryAfterVacation.SelectedDate.ToString() ))),
                    //Convert.ToDateTime(txtExpectedReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExpectedReturnDate.Text.Trim()))),
                    Convert.ToDateTime( dtpExpectedReturnDate.SelectedDate  == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedReturnDate.SelectedDate.ToString() ))),
                    Convert.ToDecimal(txtDaysOfVacationAllowed.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDaysOfVacationAllowed.Text.Trim())),
                    Convert.ToDecimal(txtVacationAllowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowance.Text.Trim())),
                    Convert.ToDecimal(txtAirTicket.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAirTicket.Text.Trim())),
                    Convert.ToDecimal(txtSalaryOfPresentMonthTillExpectedLeaveDate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSalaryOfPresentMonthTillExpectedLeaveDate.Text.Trim())),
                    Convert.ToDecimal(txtEarningAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEarningAmount.Text.Trim())),
                    Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text.Trim())),
                    Convert.ToDecimal(txtExtraEarning.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExtraEarning.Text.Trim())),
                    Convert.ToDecimal(txtExtraDeduction.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExtraDeduction.Text.Trim())),
                    Convert.ToDecimal(txtPendingDeductionAgainstAdvance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPendingDeductionAgainstAdvance.Text.Trim())),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    txtInstrumentNumber.Text.Trim(),
                    Convert.ToDateTime(dtpInstrumentDate.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExchangeRate.Text.Trim())),

                    objLogin_Information.LoginPayrollCalendarID,
                    Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value.Trim()),
                    Convert.ToDecimal(txtPresentDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPresentDays.Text.Trim())),
                    Convert.ToDecimal(txtAbsentDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAbsentDays.Text.Trim())),
                    Convert.ToDecimal(txtShiftOTBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftOTBioMetrics.Text.Trim())),
                    Convert.ToDecimal(txtShiftDeductionBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftDeductionBioMetrics.Text.Trim())),
                    Convert.ToDecimal(txtSaleCommission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSaleCommission.Text.Trim())),
                    Convert.ToDecimal(txtPenalty.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenalty.Text.Trim())),



                    txtRemark.Text.Trim(),
                    Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text.Trim())),
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized,
                    (Session["HR_TVacation_Detail_DataSet"] as DataSet),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] as DataSet)),
                    (Session["HR_TVacationSetup_Earning_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Deduction_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Commission_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Penalty_Information_Dataset"] as DataSet), out varTransactionNumber, out varprocessTransactionNumber);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["VacationNo"] = varTransactionNumber;
                    ViewState["ProcessNo"] = varprocessTransactionNumber;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    if (objLogin_Information.RoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varError_Number = 0;
            try
            {
                varError_Number = objWS_HR.HR_TVacation_Update(Convert.ToInt32(ViewState["VacationID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                    txtVacationNo.Text.Trim(),
                    //Convert.ToDateTime(txtVacationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationDate.Text))),
                    Convert.ToDateTime( dtpVacationDate.SelectedDate==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(),
                    //Convert.ToDateTime(txtReferenceEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReferenceEntryDate.Text))),
                    Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString() ))),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToDecimal(txtBasicSalaryPerMonth.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicSalaryPerMonth.Text.Trim())),
                    Convert.ToDecimal(txtTotalSalaryPerMonth.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalSalaryPerMonth.Text.Trim())), 0, 0,
                    true, 0,
                    Convert.ToDateTime(txtLastVacationReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtLastVacationReturnDate.Text.Trim()))),
                    //Convert.ToDateTime(txtExitReEntryVisaDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExitReEntryVisaDate.Text.Trim()))),
                     Convert.ToDateTime(dtpExitReEntryVisaDate.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExitReEntryVisaDate.SelectedDate.ToString() ))),
                    Convert.ToDateTime(dtpVacationShouldStartBefore.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationShouldStartBefore.SelectedDate.ToString() ))),
                    Convert.ToDecimal(txtNoOfDayBeforeReEntry.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNoOfDayBeforeReEntry.Text.Trim())),
                    0,
                    //Convert.ToDateTime(txtExpectedLeaveStartDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExpectedLeaveStartDate.Text.Trim()))),
                     Convert.ToDateTime(dtpExpectedLeaveStartDate.SelectedDate  == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString() ))),
                    Convert.ToDateTime(dtpLastDateOfReentry.SelectedDate==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpLastDateOfReentry.SelectedDate.ToString() ))),
                    Convert.ToDateTime(DtpLastDateOfReentryAfterVacation.SelectedDate==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpLastDateOfReentryAfterVacation.SelectedDate.ToString() ))),
                    //Convert.ToDateTime(txtExpectedReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExpectedReturnDate.Text.Trim()))),
                    Convert.ToDateTime(dtpExpectedReturnDate.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedReturnDate.SelectedDate.ToString() ))),
                    Convert.ToDecimal(txtDaysOfVacationAllowed.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDaysOfVacationAllowed.Text.Trim())),
                    Convert.ToDecimal(txtVacationAllowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowance.Text.Trim())),
                    Convert.ToDecimal(txtAirTicket.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAirTicket.Text.Trim())),
                    Convert.ToDecimal(txtSalaryOfPresentMonthTillExpectedLeaveDate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSalaryOfPresentMonthTillExpectedLeaveDate.Text.Trim())),
                    Convert.ToDecimal(txtEarningAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEarningAmount.Text.Trim())),
                    Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text.Trim())),
                    Convert.ToDecimal(txtExtraEarning.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExtraEarning.Text.Trim())),
                    Convert.ToDecimal(txtExtraDeduction.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExtraDeduction.Text.Trim())),
                    Convert.ToDecimal(txtPendingDeductionAgainstAdvance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPendingDeductionAgainstAdvance.Text.Trim())),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    txtInstrumentNumber.Text.Trim(),
                    Convert.ToDateTime(dtpInstrumentDate.SelectedDate==null  ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString() ))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExchangeRate.Text.Trim())),


                     objLogin_Information.LoginPayrollCalendarID,
                    Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value.Trim()),
                    Convert.ToDecimal(txtPresentDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPresentDays.Text.Trim())),
                    Convert.ToDecimal(txtAbsentDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAbsentDays.Text.Trim())),
                    Convert.ToDecimal(txtShiftOTBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftOTBioMetrics.Text.Trim())),
                    Convert.ToDecimal(txtShiftDeductionBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftDeductionBioMetrics.Text.Trim())),
                    Convert.ToDecimal(txtSaleCommission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSaleCommission.Text.Trim())),
                    Convert.ToDecimal(txtPenalty.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenalty.Text.Trim())),

                    Convert.ToInt32(ViewState["RefDocID"]),
                    Convert.ToInt32(ViewState["RefDocReferenceID"]),

                    txtRemark.Text.Trim(),
                    Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text.Trim())),
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized,
                    (bool)ViewState["UpdateReferenceData"], Convert.ToInt32(ViewState["RefDocDetailID"]),(Session["HR_TVacation_Detail_DataSet"] as DataSet),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] as DataSet)),
                    (Session["HR_TVacationSetup_Earning_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Deduction_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Commission_Information_Dataset"] as DataSet),
                    (Session["HR_TVacationSetup_Penalty_Information_Dataset"] as DataSet));

                if (varError_Number == 0)
                {

                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet(Session["HR_MVacationSetUp_Dataset"] as DataSet, (int)ViewState["DataSet_RowCounter"], true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    if (objLogin_Information.RoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }


        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, Convert.ToInt32(ViewState["VacationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation_Reversal, 0, Convert.ToInt32(ViewState["VacationID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt16(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate== null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString() ))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["HR_MVacationSetUp_DataSet"]).Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["HR_MVacationSetUp_DataSet"]).Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                ((DataSet)Session["HR_MVacationSetUp_DataSet"]).Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString());
                ((DataSet)Session["HR_MVacationSetUp_DataSet"]).Tables[pconstDataSet_Table_MM_TVacationSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        //#region Amend_Record

        //protected int Amend_Record(object sender, bool varFromActivated)
        //{

        //    int varError_Number = 0;
        //    int varError_Number2 = 0;

        //    try
        //    {

        //        if (Check_For_Change() == true)
        //        {
        //            varError_Number = Insert_Record(true, varFromActivated);

        //            //$$$ If amendment is sucessful


        //            ViewState["RecordWise_Max_Amendment"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Amendment"]) + 1);
        //            Set_Amend_Record(sender, varFromActivated, varError_Number, out varError_Number2);

        //            ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //        }
        //    }
        //    catch
        //    {
        //        varError_Number = -1;
        //        if (varFromActivated == true)
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //        }
        //    }

        //    return varError_Number;
        //}

        //protected int Set_Amend_Record(object sender, bool varFromActivated, int varErrNo1, out int varErrNo2)
        //{
        //    varErrNo2 = 0;
        //    if (varErrNo1 == 0)
        //    {

        //        if (Update_Into_DataSet() == true)
        //        {
        //            Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendment"]));
        //            Set_Control_Value_From_DataSet((Session["HR_MVacationSetUp_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
        //            ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);

        //            if (varFromActivated)
        //            {
        //                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
        //                ViewState["StatusID"] = cmbStatus.SelectedValue;
        //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Successful]["Description"].ToString();
        //            }
        //            else
        //            {
        //                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)).ToString();
        //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
        //            }
        //            Set_Operation_Button();
        //        }
        //        //$$$ If update into dataset is not sucessful
        //        else
        //        {
        //            Clear_Page_Control();
        //            Set_Operation_Button();
        //            if (varFromActivated == true)
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activated_Created_Fail]["Description"].ToString());
        //            }
        //            else
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Fail]["Description"].ToString());
        //            }
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //        }
        //    }
        //    //$$$ If amend is not sucessful
        //    else
        //    {
        //        //$$$ If Unique Key Violation 
        //        if (varErrNo1 == BL_Common.Common.Const_Unique_Key_Violation)
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //        }
        //        //$$$ If Other than Unique Key Violation
        //        else
        //        {
        //            if (varFromActivated == true)
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
        //            }
        //            else
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
        //            }
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //        }
        //    }
        //    return varErrNo2;
        //}

        //#endregion


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
             // Add By gokul
               

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                //Exit
                #region ForNumberingSystem


                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation), (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }

                    }
                    break;
                #endregion
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromLinkPage:
                    {
                        // need to set amount
                        if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning))
                        {
                            if (Session["Earning_Amount_Vacation"] != null)
                            {
                                txtEarningAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Earning_Amount_Vacation"].ToString());
                                btnCalculateNetAmount_Click(sender, e);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction))
                        {
                            if (Session["Deduction_Amount_Vacation"] != null)
                            {
                                txtDeductionAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Deduction_Amount_Vacation"].ToString());
                                btnCalculateNetAmount_Click(sender, e);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics))
                        {
                            if (Session["Shift_OT_Amount_Vacation"] != null)
                            {
                                txtShiftOTBioMetrics.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Shift_OT_Amount_Vacation"].ToString());
                                btnCalculateNetAmount_Click(sender, e);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics))
                        {
                            if (Session["Shift_Deduction_Amount_Vacation"] != null)
                            {
                                txtShiftDeductionBioMetrics.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Shift_Deduction_Amount_Vacation"].ToString());
                                btnCalculateNetAmount_Click(sender, e);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission))
                        {
                            if (Session["Commission_Amount_Vacation"] != null)
                            {
                                txtSaleCommission.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Commission_Amount_Vacation"].ToString());
                                btnCalculateNetAmount_Click(sender, e);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty))
                        {
                            if (Session["Penalty_Amount_Vacation"] != null)
                            {
                                txtPenalty.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Penalty_Amount_Vacation"].ToString());
                                btnCalculateNetAmount_Click(sender, e);
                            }
                        }
                        else
                        {
                            Session["Earning_Amount_Vacation"] = null;
                            Session["Deduction_Amount_Vacation"] = null;
                            Session["Shift_OT_Amount_Vacation"] = null;
                            Session["Shift_Deduction_Amount_Vacation"] = null;
                            Session["Commission_Amount_Vacation"] = null;
                            Session["Penalty_Amount_Vacation"] = null;
                        }
                        hdfSoftwareSubComponentID.Value = "";
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtVacationNo.Text = ViewState["VacationNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["VacationNo"] + (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString() + ViewState["ProcessNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["VacationNo"] + (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString() + ViewState["ProcessNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["VacationNo"] + (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString() + ViewState["ProcessNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["VacationNo"] + (Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString() + ViewState["ProcessNo"];
                                }
                            }
                            ViewState["VacationNo"] = "";
                            ViewState["ProcessNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Currency"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfBankID.Value = "";
                                hdfCashID.Value = "";
                                txtBankCode.Text = "";
                                txtBank.Text = "";
                                txtCashCode.Text = "";
                                txtCashDescription.Text = "";
                                cmbCurrency_SelectedIndexChanged(sender, e);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCashCode.ID, false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtBankCode.ID, false);

                            }
                            else
                            {
                                cmbCurrency.SelectedValue = ViewState["Currency"].ToString();
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                            ViewState["ConfirmationPostBack_Currency"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationunitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationunitdescription);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationunitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingTypeDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingTypeDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationunitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationunitdescription);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            hdfEmployeeID.Value = "";
                                            txtEmployeeCode.Text = "";
                                            txtEmployee.Text = "";
                                            if (hdfOrganizationunitID.Value != "")
                                            {
                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Numbering_System_ViewState();
                                                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingTypeDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemForProcess, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, false);
                                                if (Numbering_Type_Defined_Process() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystemForProcess.Text = (cmbNumberingSystemForProcess.Items[cmbNumberingSystemForProcess.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                }
                                                else
                                                {
                                                    cmbNumberingSystemForProcess.Items.Clear();
                                                    txtNumberingSystemForProcess.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingTypeDescription.Text = "";
                                                cmbNumberingSystemForProcess.Items.Clear();
                                                txtNumberingSystemForProcess.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCashCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCashID);
                                            varControlArrayList.Add(txtCashCode);
                                            varControlArrayList.Add(txtCashDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfCashID.Value != "")
                                            {
                                                Set_Focus_To_Next_Control(txtCashCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBankID);
                                            varControlArrayList.Add(txtBankCode);
                                            varControlArrayList.Add(txtBank);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfBankID.Value != "")
                                            {
                                                Set_Focus_To_Next_Control(txtBankCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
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
                                            varControlArrayList.Add(txtEmployee);
                                            varControlArrayList.Add(dtpDateOFJoining);
                                            varControlArrayList.Add(DtpLastDateOfReentryAfterVacation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);

                                            Set_Grid_Value_From_DataSet_ReplacementEmployee(0, 0, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false);


                                            if (hdfEmployeeID.Value != "")
                                            {
                                                SetVacationRelatedInforamtion(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), dtpExpectedLeaveStartDate.SelectedDate  == null ? objLogin_Information.ServerDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpLastDateOfReentryAfterVacation.SelectedDate.ToString())));
                                                btnCalculateNetAmount_Click(sender, e);
                                                Set_Focus_To_Next_Control(txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtVacationNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtVacationNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                         //   BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtVacationNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVacationNo);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtReversalNumber);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtReversalNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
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

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //           // Set_Calendar_Property(sender, varSelectedDate);

        //            if ((sender as TextBox).ID == txtExitReEntryVisaDate.ID)
        //            {
        //                txtVacationShouldStartBefore.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSelectedDate.AddDays(objLogin_Information.StampValidDuration).ToShortDateString());
        //               // Set_Calendar_Property(txtVacationShouldStartBefore, varSelectedDate.AddDays(objLogin_Information.StampValidDuration));
        //            }
        //            else if ((sender as TextBox).ID == txtVacationShouldStartBefore.ID)
        //            {
        //            }
        //            else if ((sender as TextBox).ID == dtpExpectedLeaveStartDate.ID )
        //            {
        //                txtLastDateOfReentryAfterVacation.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSelectedDate.AddDays(objLogin_Information.StampValidDuration).ToShortDateString());
        //              //  Set_Calendar_Property(txtLastDateOfReentryAfterVacation, varSelectedDate.AddDays(objLogin_Information.StampValidDuration));
        //                if (txtVacationShouldStartBefore.Text != "")
        //                {
        //                    txtNoOfDayBeforeReEntry.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ((Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationShouldStartBefore.Text)).Date - varSelectedDate.Date)).Days.ToString());
        //                }
        //            }
        //            else if ((sender as TextBox).ID == txtLastDateOfReentryAfterVacation.ID)
        //            {
        //              //  Set_Calendar_Property(txtLastDateOfReentryAfterVacation, varSelectedDate);

        //            }
        //            else if ((sender as TextBox).ID == dtpExpectedReturnDate.ID )
        //            {
        //               // Set_Calendar_Property(dtpExpectedReturnDate, varSelectedDate);
        //            }
        //            else if ((sender as TextBox).ID == dtpVacationDate.ID)
        //            {
        //               // Set_Calendar_Property(dtpVacationDate, varSelectedDate);
        //            }
        //            else if ((sender as TextBox).ID == dtpReferenceEntryDate.ID)
        //            {
        //               // Set_Calendar_Property(dtpReferenceEntryDate, varSelectedDate);
        //            }
        //            else if ((sender as TextBox).ID == txtReversalDate.ID)
        //            {
        //                Set_Calendar_Property(txtReversalDate, varSelectedDate);
        //            }
        //            else
        //            {
        //            }
        //            Set_Focus_To_Next_Control((sender as TextBox));
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID ==  dtpVacationDate.ID)
        //    {
        //        dtpVacationDate.SelectedDate = varDate;
        //        //calVacationDate.VisibleDate = varDate;
        //        //calVacationDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReferenceEntryDate.ID)
        //    {
        //        dtpReferenceEntryDate.SelectedDate = varDate;
        //        //calReferenceEntryDate.VisibleDate = varDate;
        //        //calReferenceEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtExitReEntryVisaDate.ID)
        //    {
        //        calExitEntryVisaDate.VisibleDate = varDate;
        //        calExitEntryVisaDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtVacationShouldStartBefore.ID)
        //    {
        //        calVacationShouldStartBefore.VisibleDate = varDate;
        //        calVacationShouldStartBefore.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpExpectedLeaveStartDate.ID)
        //    {
        //        dtpExpectedLeaveStartDate.SelectedDate =  varDate;// calExpectedLeaveStartDate.VisibleDate = varDate;
        //        //calExpectedLeaveStartDate.SelectedDate = varDate;
        //    }
        //    //else if ((sender as TextBox).ID == txtLastDateOfReentry.ID)
        //    //{
        //    //    calLastDateOfReentry.VisibleDate = varDate;
        //    //    calLastDateOfReentry.SelectedDate = varDate;
        //    //}
        //    else if ((sender as TextBox).ID == txtLastDateOfReentryAfterVacation.ID)
        //    {
        //        calLastDateOfReentryAfterVacation.VisibleDate = varDate;
        //        calLastDateOfReentryAfterVacation.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpExpectedReturnDate.ID )
        //    {
        //        dtpExpectedReturnDate.SelectedDate = varDate;
        //       // calExpectedReturnDate.VisibleDate = varDate;
        //        //calExpectedReturnDate.SelectedDate = varDate;
        //    }
        //}

        //protected void calVacationDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    //pceVacationDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calVacationDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control( dtpVacationDate );
        //}

        //protected void calReferenceEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    //pceReferenceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReferenceEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReferenceEntryDate );
        //}

        //protected void calInstrumentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInstrumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInstrumentDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtInstrumentDate);
        //}
        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}

        //protected void calExitEntryVisaDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    pceExitEntryVisaDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calExitEntryVisaDate.SelectedDate.ToShortDateString()));
        //    txtVacationShouldStartBefore.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calExitEntryVisaDate.SelectedDate.AddDays(objLogin_Information.StampValidDuration).ToShortDateString());
        //   // Set_Calendar_Property(txtVacationShouldStartBefore, calExitEntryVisaDate.SelectedDate.AddDays(objLogin_Information.StampValidDuration));
        //    Set_Focus_To_Next_Control(txtExitReEntryVisaDate);
        //}

        //protected void calVacationShouldStartBefore_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceVacationShouldStartBefore.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calVacationShouldStartBefore.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtVacationShouldStartBefore);
        //}

        //protected void calExpectedLeaveStartDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //  //  pceExpectedLeaveStartDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calExpectedLeaveStartDate.SelectedDate.ToShortDateString()));
        //    txtLastDateOfReentryAfterVacation.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calExpectedLeaveStartDate.SelectedDate.AddDays(objLogin_Information.StampValidDuration).ToShortDateString());
        //    //Set_Calendar_Property(txtLastDateOfReentryAfterVacation, calExpectedLeaveStartDate.SelectedDate.AddDays(objLogin_Information.StampValidDuration));
        //    if (txtVacationShouldStartBefore.Text != "")
        //    {
        //        txtNoOfDayBeforeReEntry.Text = (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ((Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationShouldStartBefore.Text)).Date - calExpectedLeaveStartDate.SelectedDate.Date)).Days.ToString())).ToString();
        //    }
        //    Set_Focus_To_Next_Control(dtpExpectedLeaveStartDate );
        //}

        //protected void calLastDateOfReentry_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceLastDateOfReentry.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calLastDateOfReentry.SelectedDate.ToShortDateString()));
        //     Set_Focus_To_Next_Control(txtVacationDate);
        //}

        //protected void calLastDateOfReentryAfterVacation_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceLastDateOfReentryAfterVacation.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calLastDateOfReentryAfterVacation.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtLastDateOfReentryAfterVacation);
        //}

        //protected void calExpectedReturnDate_SelectionChanged(object sender, EventArgs e)
        //{
        //   // pceExpectedReturnDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, dtpExpectedReturnDate.SelectedDate.ToString() ));
        //    //calExpectedReturnDate.SelectedDate.ToShortDateString()
        //    Set_Focus_To_Next_Control(btnCalculateNetAmount);

        //}

        protected void btnCalculateNetAmount_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            SetVacationRelatedInforamtion(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), dtpExpectedLeaveStartDate.SelectedDate==null ? objLogin_Information.ServerDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString() )));

            decimal varEarningAmount = 0, varDeductionAmount = 0;
            varEarningAmount = Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowance.Text.Trim())) +
                                 Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAirTicket.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAirTicket.Text.Trim())) +
                                 Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSalaryOfPresentMonthTillExpectedLeaveDate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSalaryOfPresentMonthTillExpectedLeaveDate.Text.Trim())) +
                                 Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEarningAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEarningAmount.Text.Trim())) +

                                 Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftOTBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShiftOTBioMetrics.Text.Trim())) +
                                 Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSaleCommission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSaleCommission.Text.Trim())) +

                                 Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExtraEarning.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExtraEarning.Text.Trim()));

            varDeductionAmount = Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDeductionAmount.Text.Trim())) +
                                Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPendingDeductionAgainstAdvance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPendingDeductionAgainstAdvance.Text.Trim())) +
                                Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtShiftDeductionBioMetrics.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShiftDeductionBioMetrics.Text.Trim())) +
                                Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenalty.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPenalty.Text.Trim())) +

                                Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExtraDeduction.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExtraDeduction.Text.Trim()));

            txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (varEarningAmount - varDeductionAmount).ToString());
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Set_Numbering_System_ViewState();
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }
        #endregion


        #region Set_Focus_To_Next_Control

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationunit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVacationNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVacationNo);
                }
                else if (dtpVacationDate.SelectedDate==null)
                // txtVacationDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,dtpVacationDate  );
                    //txtVacationDate
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpReferenceEntryDate.SelectedDate==null )
                    //txtReferenceEntryDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (dtpExitReEntryVisaDate.SelectedDate  == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExitReEntryVisaDate);
                }
                else if (dtpVacationShouldStartBefore.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationShouldStartBefore);
                }
                else if ( dtpExpectedLeaveStartDate.SelectedDate==null)
                // txtExpectedLeaveStartDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                else if ( dtpExpectedReturnDate.SelectedDate==null )
                //txtExpectedReturnDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVacationNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVacationNo);
                }
                else if (dtpVacationDate.SelectedDate  == null)
                   // txtVacationDate.Text
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpReferenceEntryDate.SelectedDate==null)
                // txtReferenceEntryDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (dtpExitReEntryVisaDate.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExitReEntryVisaDate);
                }
                else if (dtpVacationShouldStartBefore.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationShouldStartBefore);
                }
                else if (dtpExpectedLeaveStartDate.SelectedDate==null)
                    //txtExpectedLeaveStartDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                else if (dtpExpectedReturnDate.SelectedDate==null)
                    //txtExpectedReturnDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null  && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == dtpVacationDate)//txtVacationDate
            {
                if (dtpVacationDate.SelectedDate==null )
                //txtVacationDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpReferenceEntryDate==null )
                //txtReferenceEntryDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (dtpExitReEntryVisaDate.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExitReEntryVisaDate);
                }
                else if (dtpVacationShouldStartBefore.SelectedDate==null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationShouldStartBefore);
                }
                else if (dtpExpectedLeaveStartDate.SelectedDate==null )
                //txtExpectedLeaveStartDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                else if (dtpExpectedReturnDate.SelectedDate==null )
                    //txtExpectedReturnDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpReferenceEntryDate.SelectedDate==null )
                //txtReferenceEntryDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (dtpExitReEntryVisaDate.SelectedDate  ==null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExitReEntryVisaDate);
                }
                else if (dtpVacationShouldStartBefore.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationShouldStartBefore);
                }
                else if (dtpExpectedLeaveStartDate.SelectedDate==null )
                //txtExpectedLeaveStartDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate  == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                else if (dtpExpectedReturnDate.SelectedDate==null)
                    //txtExpectedReturnDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null  && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == dtpReferenceEntryDate )
            //txtReferenceEntryDate
            {
               // if (txtReferenceEntryDate.Text == "")
                if (dtpReferenceEntryDate.SelectedDate ==null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (dtpExitReEntryVisaDate.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExitReEntryVisaDate);
                }
                else if (dtpVacationShouldStartBefore.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationShouldStartBefore);
                }
                else if ( dtpExpectedLeaveStartDate.SelectedDate ==null)
                // txtExpectedLeaveStartDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                else if (dtpExpectedReturnDate.SelectedDate==null)
                    //txtExpectedReturnDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpVacationDate.SelectedDate  == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == txtEmployeeCode)
            {
                if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (dtpExitReEntryVisaDate.SelectedDate==null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExitReEntryVisaDate);
                }
                else if (dtpVacationShouldStartBefore.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationShouldStartBefore);
                }
                else if (dtpExpectedLeaveStartDate.SelectedDate==null)
                    //txtExpectedLeaveStartDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                else if (dtpExpectedReturnDate.SelectedDate==null )
                //txtExpectedReturnDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null  && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }

            else if (sender == dtpExitReEntryVisaDate )
            {
                if (dtpExitReEntryVisaDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExitReEntryVisaDate);
                }
                else if (dtpVacationShouldStartBefore.SelectedDate  == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationShouldStartBefore);
                }
                else if ( dtpExpectedLeaveStartDate.SelectedDate ==null)
                //txtExpectedLeaveStartDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                else if ( dtpExpectedReturnDate.SelectedDate == null)
                //txtExpectedReturnDate.Text == ""
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null  && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }

            else if (sender == dtpVacationShouldStartBefore )
            {
                if (dtpVacationShouldStartBefore.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVacationShouldStartBefore);
                }
                else if (dtpExpectedLeaveStartDate.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                //else if (txtExpectedReturnDate.Text == "")//dtpExpectedReturnDate
                else if (dtpExpectedReturnDate.SelectedDate ==null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null  && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == dtpExpectedLeaveStartDate )
            {
                if (dtpExpectedLeaveStartDate.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                }
                else if (DtpLastDateOfReentryAfterVacation.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
                else if (dtpExpectedReturnDate.SelectedDate == null)
               // else if ( txtExpectedReturnDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null  && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }

            else if (sender == DtpLastDateOfReentryAfterVacation )
            {
                if (DtpLastDateOfReentryAfterVacation.SelectedDate==null )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpLastDateOfReentryAfterVacation);
                }
            //    else if ( txtExpectedReturnDate.Text == "")
                else if (dtpExpectedReturnDate.SelectedDate==null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null  && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }

            else if (sender == dtpExpectedReturnDate)
            {
              //  if (txtExpectedReturnDate.Text == "")
                if (dtpExpectedReturnDate.SelectedDate==null  )
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedReturnDate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == btnCalculateNetAmount)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateNetAmount);
            }
            else if (sender == cmbPaymentRoute)
            {
                if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == cmbPaymentMode)
            {
                if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == cmbCurrency)
            {
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == txtCashCode)
            {
                if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate  == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == txtBankCode)
            {
                if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate==null  && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == dtpInstrumentDate)
            {
                if (dtpInstrumentDate.SelectedDate ==null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        #endregion

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation) + ",'" + ViewState["VacationID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SituationID.One) + "')", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation) + ",'" + ViewState["VacationID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)", true);
            }
        }

        protected void btnGetPaymentDetail_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }

            if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString()) == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,dtpExpectedLeaveStartDate  );
                return;
            }
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();
            returnVal = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Get_Admin_mcalendardetailID(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpExpectedLeaveStartDate.SelectedDate.ToString() )));
            if (returnVal != 0)
            {
                hdfPeriodID.Value = returnVal.ToString();
                SetRelatedInformation(true, returnVal);
            }
            else
            {
                hdfPeriodID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedLeaveStartDate);
                return;
            }
            Session["HR_TVacationSetup_Earning_Information_Dataset"] = null;
            Session["HR_TVacationSetup_Deduction_Information_Dataset"] = null;
            Session["HR_TVacationSetup_Shift_OT_Bio_Metrics_Information_Dataset"] = null;
            Session["HR_TVacationSetup_Shift_Deduction_Bio_Metrics_Information_Dataset"] = null;
            Session["HR_TVacationSetup_Commission_Information_Dataset"] = null;
            Session["HR_TVacationSetup_Penalty_Information_Dataset"] = null;
            Session["Earning_Amount_Vacation"] = null;
            Session["Deduction_Amount_Vacation"] = null;
            Session["Shift_OT_Amount_Vacation"] = null;
            Session["Shift_Deduction_Amount_Vacation"] = null;
            Session["Commission_Amount_Vacation"] = null;
            Session["Penalty_Amount_Vacation"] = null;
            btnCalculateNetAmount_Click(sender, e);
            ViewState["Get_EarningAmount"] = true;
        }

        private void SetRelatedInformation(bool varSetValue, int varPeriodID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();
            returnVal = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_Detail_Information(0, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), true, true,
            Convert.ToInt32(0), Convert.ToInt32(0), Convert.ToInt32(0), Convert.ToInt32(0), Convert.ToInt32(0), Convert.ToInt32(0), Convert.ToInt32(varPeriodID), Convert.ToDateTime(dtpVacationDate.SelectedDate  == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationDate.SelectedDate.ToString() ))), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
            if (varSetValue == true)
            {
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    txtPresentDays.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["PresentDays"].ToString());
                    txtAbsentDays.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["AbsentDays"].ToString());
                    // (varGridEditableItem[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_Salary].ToString());

                    // (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_ShiftOT].ToString());
                    txtShiftOTBioMetrics.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ShiftOT_Original"].ToString());

                    //(varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_ShiftDeduction].ToString());
                    txtShiftDeductionBioMetrics.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ShiftDeduction_Original"].ToString());

                    txtEarningAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Earning"].ToString());
                    txtDeductionAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Deduction"].ToString());
                    txtSaleCommission.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["SaleCommission"].ToString());
                    txtPenalty.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Penalty"].ToString());

                    ////(varGridEditableItem[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_Salary]) +
                    ////                                                                                                              Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_ShiftOT]) -
                    //                                                                                                              Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_ShiftDeduction])).ToString()).ToString();

                    //(varGridEditableItem[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_Salary]) +
                    //                                                                                                              Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_ShiftOT]) -
                    //                                                                                                              Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_ShiftDeduction]) +
                    //                                                                                                              Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_Earning]) -
                    //                                                                                                              Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_Deduction]) +
                    //                                                                                                              Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_SaleCommision]) -
                    //                                                                                                              Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPaymentInformation_Penalty])).ToString()).ToString();

                }
                else
                {
                    txtPresentDays.Text = "";
                    txtAbsentDays.Text = "";
                    //(varGridEditableItem[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text = "";
                    // (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text = "";
                    //(varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text = "";
                    txtShiftDeductionBioMetrics.Text = "";
                    txtShiftOTBioMetrics.Text = "";
                    txtEarningAmount.Text = "";
                    txtDeductionAmount.Text = "";
                    txtSaleCommission.Text = "";
                    txtPenalty.Text = "";
                    // (varGridEditableItem[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).Text = "";
                    // (varGridEditableItem[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).Text = "";
                    //(varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text = "";
                    // (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text = "";


                }

            }
            else
            {
                txtPresentDays.Text = "";
                txtAbsentDays.Text = "";
                //(varGridEditableItem[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text = "";
                // (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text = "";
                txtShiftDeductionBioMetrics.Text = "";
                txtShiftOTBioMetrics.Text = "";
                txtEarningAmount.Text = "";
                txtDeductionAmount.Text = "";
                txtSaleCommission.Text = "";
                txtPenalty.Text = "";
                // (varGridEditableItem[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).Text = "";
                // (varGridEditableItem[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text = "";
                // (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text = "";


            }
        }

        protected void btnShiftOTBioMetrics_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow1", "Open_EmployeeEarningWindow_Vacation(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics) + "," + 0 + "," + Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) + "," + Convert.ToInt32(ViewState["RefDocDetailID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + hdfEmployeeID.Value + "'," + objLogin_Information.LoginPayrollCalendarID + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ", " + 0 + ", " + txtShiftOTBioMetrics.Text + ")", true);
        }
        protected void btnShiftDeductionBioMetrics_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow1", "Open_EmployeeEarningWindow_Vacation(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics) + "," + 0 + "," + Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) + "," + Convert.ToInt32(ViewState["RefDocDetailID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + hdfEmployeeID.Value + "'," + objLogin_Information.LoginPayrollCalendarID + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ", " + 0 + ", " + txtShiftDeductionBioMetrics.Text + ")", true);

        }
        protected void btnEarning_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow1", "Open_EmployeeEarningWindow_Vacation(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning) + "," + 0 + "," + Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) + "," + Convert.ToInt32(ViewState["RefDocDetailID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + hdfEmployeeID.Value + "'," + objLogin_Information.LoginPayrollCalendarID + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)", true);

        }
        protected void btnDeduction_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow1", "Open_EmployeeEarningWindow_Vacation(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction) + "," + 0 + "," + Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) + "," + Convert.ToInt32(ViewState["RefDocDetailID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + hdfEmployeeID.Value + "'," + objLogin_Information.LoginPayrollCalendarID + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)", true);

        }
        protected void btnSaleCommission_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow1", "Open_EmployeeEarningWindow_Vacation(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission) + "," + 0 + "," + Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) + "," + Convert.ToInt32(ViewState["RefDocDetailID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + hdfEmployeeID.Value + "'," + objLogin_Information.LoginPayrollCalendarID + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)", true);

        }
        protected void btnPenalty_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["HR_TVacationSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow1", "Open_EmployeeEarningWindow_Vacation(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty) + "," + 0 + "," + Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) + "," + Convert.ToInt32(ViewState["RefDocDetailID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + hdfEmployeeID.Value + "'," + objLogin_Information.LoginPayrollCalendarID + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)", true);

        }
        #region Gokul
        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                  imgbtnOrganizationunit.Enabled = false;
               // BL_Common.Form_Common_Method.Set_Focus_Control (ajxmngr, cmb cmbJobTypeSoftwareSubComponent);
                  BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationunitdescription.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
        }
        #endregion

    }
}
