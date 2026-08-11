using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployeeWorkProfile : System.Web.UI.Page
    {

        #region Varibles_Declaration


        WS_MetaCube.WS_HR objWS_HR;
       // WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_HR_MEmployeeWorkProfile = 0;
        const byte pconstDataSet_Table_HR_MEmployeeWorkProfile_Detail = 0;
        const byte pconstDataSet_Table_HR_MEmployeeWorkProfile_WeeklyOff = 0;

        const string pconst_grdEmployeeWorkProfileDetail_Edit = "Edit";
        const string pconst_grdEmployeeWorkProfileDetail_Delete = "Delete";
        const string pconst_grdEmployeeWorkProfileDetail_SerialNo = "SerialNo";
        const string pconst_grdEmployeeWorkProfileDetail_WorkProfileDetailID = "WorkProfileDetailID";
        const string pconst_grdEmployeeWorkProfileDetail_WorkProfileID = "WorkProfileID";
        const string pconst_grdEmployeeWorkProfileDetail_SalaryDeduction = "SalaryDeduction";
        const string pconst_grdEmployeeWorkProfileDetail_ToleranceMinutes = "ToleranceMinutes";
        const string pconst_grdEmployeeWorkProfileDetail_CreatedBy = "CreatedBy";
        const string pconst_grdEmployeeWorkProfileDetail_CreationDate = "CreationDate";
        const string pconst_grdEmployeeWorkProfileDetail_ModifyBy = "ModifyBy";
        const string pconst_grdEmployeeWorkProfileDetail_ModificationDate = "ModificationDate";

        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_Edit = 0;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_Delete = 1;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_SerialNo = 2;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_WorkProfileDetailID = 3;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_WorkProfileID = 4;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_SalaryDeduction = 5;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_ToleranceMinutes = 6;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_CreatedBy = 7;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_CreationDate = 8;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_ModifyBy = 9;
        const int pconst_grdEmployeeWorkProfileDetail_ColIndex_ModificationDate = 10;


        const string pconst_grdOverTimeRateDetail_Select = "Select";
        const string pconst_grdOverTimeRateDetail_Select_Old = "Select_Old";
        const string pconst_grdOverTimeRateDetail_WorkProfileID = "WorkProfileID";
        const string pconst_grdOverTimeRateDetail_WeekdayID = "WeekdayID";
        const string pconst_grdOverTimeRateDetail_Weekday = "Weekday";
        const string pconst_grdOverTimeRateDetail_OverTimeRate = "OverTimeRate";
        const string pconst_grdOverTimeRateDetail_CreatedBy = "CreatedBy";
        const string pconst_grdOverTimeRateDetail_CreationDate = "CreationDate";
        const string pconst_grdOverTimeRateDetail_ModifyBy = "ModifyBy";
        const string pconst_grdOverTimeRateDetail_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdOverTimeRateDetail_ColIndex_Select = 0;
        const int pconst_grdOverTimeRateDetail_ColIndex_WorkProfileID = 1;
        const int pconst_grdOverTimeRateDetail_ColIndex_WeekdayID = 2;
        const int pconst_grdOverTimeRateDetail_ColIndex_Weekday = 3;
        const int pconst_grdOverTimeRateDetail_ColIndex_OverTimeRate = 4;
        const int pconst_grdOverTimeRateDetail_ColIndex_CreatedBy = 5;
        const int pconst_grdOverTimeRateDetail_ColIndex_CreationDate = 6;
        const int pconst_grdOverTimeRateDetail_ColIndex_ModifyBy = 7;
        const int pconst_grdOverTimeRateDetail_ColIndex_ModificationDate = 8;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvWorkProfileCode.ErrorMessage = (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvWorkProfileDescription.ErrorMessage = (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvWorkingDaysInAYear.ErrorMessage = (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvNoOfWorkingHoursPerDay.ErrorMessage = (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvAbsentRateWithPermission.ErrorMessage = (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvAbsentRateWithoutPermission.ErrorMessage = (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqftxtNewEffectiveFrom.ErrorMessage = (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //txtNewEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objLogin_Information.ServerDate.ToShortDateString());
            dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime( objLogin_Information.ServerDate);
           // Set_Calendar_Property(txtNewEffectiveFrom, objLogin_Information.ServerDate);
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Update_Into_Detail_DataSet();

            objWS_HR = new WS_MetaCube.WS_HR();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployeeWorkProfile_Detail"];

            DataSet SQL_MyDataSet_Detail_Information_WeeklyOff = new DataSet();
            SQL_MyDataSet_Detail_Information_WeeklyOff = (DataSet)Session["HR_MWorkProfile_WeeklyOff_Detail"];

            try
            {
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile), Convert.ToInt32(ViewState["WorkProfileID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile)] = SQL_MyDataSet_MultiLanguage_Information;

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false || (bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true)
                    {
                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate.ToString()).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
                    {
                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom );
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (((bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                        {
                            if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() )).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFrom.Text)).Date)
                            {
                                ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() )).Date != objLogin_Information.ServerDate.Date)
                            {
                                ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {
                            if (Convert.ToBoolean((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                            {
                                if (Check_For_Change() == true)
                                {
                                    ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Privilege_Fail_Update]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if ((bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Deactivate"] == false && chkDeactivate.Checked == false)
                        {
                            if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date != Convert.ToDateTime(objLogin_Information.ServerDate).Date)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }
                    }
                    else
                    {
                        if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (txtEffectiveFrom.Text != "" )
                        {
                            if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() )).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFrom.Text)).Date)
                            {
                                ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date != objLogin_Information.ServerDate.Date)
                            {
                                ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            
                        }
                       
                    }

                    if (txtWorkingDaysInAYear.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkingDaysInAYear);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (txtNoOfWorkingHoursPerDay.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoOfWorkingHoursPerDay);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (txtAbsentRateWithPermission.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAbsentRateWithPermission);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (txtAbsentRateWithoutPermission.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAbsentRateWithoutPermission);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    // validation for status............
                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }



                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEmployeeWorkProfileDetail, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MWorkProfile_WeeklyOff_Detail"] as DataSet).Tables[0], pconst_grdOverTimeRateDetail_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOverTimeRateDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MEmployeeWorkProfile_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile], pconst_grdEmployeeWorkProfileDetail_SalaryDeduction, pconst_grdEmployeeWorkProfileDetail_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeWorkProfileDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Activate)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate))
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            if (((bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                            {
                                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFrom.Text)).Date)
                                {
                                    ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() )).Date != objLogin_Information.ServerDate.Date)
                                {
                                    ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                if (Convert.ToBoolean((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                                {
                                    if (Check_For_Change() == true)
                                    {
                                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Privilege_Fail_Update]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MWorkProfile_WeeklyOff_Detail"] as DataSet).Tables[0], pconst_grdOverTimeRateDetail_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOverTimeRateDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        int varSelectedDays = 0;
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information_WeeklyOff.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WeeklyOff.Tables[0].Rows[i][pconst_grdOverTimeRateDetail_Select]) == true)
                            {
                                varSelectedDays = varSelectedDays + 1;
                            }
                        }
                        if (varSelectedDays == 7)
                        {
                            ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOverTimeRateDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MEmployeeWorkProfile_DataSet"] == null ? null : (Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MEmployeeWorkProfile_DataSet"] == null ? null : (Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varWorkProfileID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true && varWorkProfileID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeWorkProfileDetail);
                    Session["HR_MEmployeeWorkProfile_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEmployeeWorkProfile_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == false && varWorkProfileID == 0)
                {
                    (Session["HR_MEmployeeWorkProfile_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["HR_MEmployeeWorkProfile_Detail_Original"] = (Session["HR_MEmployeeWorkProfile_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEmployeeWorkProfile_Search_Detail_Information(0, varWorkProfileID, 0);
                    Session["HR_MEmployeeWorkProfile_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEmployeeWorkProfile_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varWorkProfileID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varWorkProfileID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeWorkProfileDetail);
                    grdEmployeeWorkProfileDetail.DataSource = (DataSet)Session["HR_MEmployeeWorkProfile_Detail"];
                    grdEmployeeWorkProfileDetail.VirtualItemCount = (Session["HR_MEmployeeWorkProfile_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdEmployeeWorkProfileDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        #region Set_Grid_Value_From_DataSet_WeeklyOff
        //Grid New Code

        private void Set_Grid_Value_From_DataSet_WeeklyOff(int varWorkProfileID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_WeeklyOff(varWorkProfileID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOverTimeRateDetail.DataSource = (DataSet)Session["HR_MWorkProfile_WeeklyOff_Detail"];
                    grdOverTimeRateDetail.DataBind();
                    ViewState["TimeTableDetail_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_WeeklyOff
        //Grid New Code 

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_WeeklyOff(int varWorkProfileID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdOverTimeRateDetail);
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOverTimeRateDetail);
                    Session["HR_MWorkProfile_WeeklyOff_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["HR_MWorkProfile_WeeklyOff_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_WeeklyOff(varWorkProfileID);
                    Session["HR_MWorkProfile_WeeklyOff_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MWorkProfile_WeeklyOff_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion


        #region Update_Into_Detail_DataSet

        private void Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MWorkProfile_WeeklyOff_Detail"];

                for (int i = 0; i < grdOverTimeRateDetail.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOverTimeRateDetail_Select] = (grdOverTimeRateDetail.Items[i][pconst_grdOverTimeRateDetail_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    if ((grdOverTimeRateDetail.Items[i][pconst_grdOverTimeRateDetail_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_WeeklyOff].Rows[i][pconst_grdOverTimeRateDetail_OverTimeRate] = (grdOverTimeRateDetail.Items[i][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,(grdOverTimeRateDetail.Items[i][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).Text);
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_WeeklyOff].Rows[i][pconst_grdOverTimeRateDetail_OverTimeRate] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,(grdOverTimeRateDetail.Items[i][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdOverTimeRateDetail.Items[i][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).Text);
                    }
                }
                Session["HR_MWorkProfile_WeeklyOff_Detail"] = SQL_MyDataSet_Detail_Information;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {

            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                txtWorkProfileCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtWorkProfileDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                hdfParentWorkProfile.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ParentWorkProfileID"].ToString();

                ViewState["WorkProfileID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["WorkProfileID"].ToString();

                txtNoOfWorkingHoursPerDay.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["NumberOfWorkingHoursPerDay"].ToString());
                txtWorkingDaysInAYear.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["WorkingDaysAYear"].ToString());
                txtOverTimeStartsAfter.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["OvertimeStartAfter"].ToString());
                txtOvertimeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["OvertimeRate"].ToString());
                txtDeductionRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["DeductiontimeRate"].ToString());
                txtOvertimeRateOnHoliday.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["OvertimeRateOnHoliday"].ToString());
                txtAbsentRateWithPermission.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["AbsentRateWithPermission"].ToString());
                txtAbsentRateWithoutPermission.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["AbsentRateWithoutPermission"].ToString());
                //txtToleranceMinutes.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ToleranceMinutes"]);
                txtToleranceMinutes.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ToleranceMinutes"].ToString());
                chkConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff"]);
                chkConsiderOvertimeGraceDurationAsDeduction.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ConsiderOvertimeGraceDurationAsDeduction"]);

                cmbVersion.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["VersionNo"].ToString();
                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();

                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]).ToShortDateString());
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] == DBNull.Value)
                {
                   // txtNewEffectiveFrom.Text = "";
                    dtpNewEffectiveFrom.SelectedDate = null;
                }
                else
                {
                   // txtNewEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]).ToShortDateString());
                    dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                    //Set_Calendar_Property(txtNewEffectiveFrom, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]));
                }
                chkDeactivate.Enabled = true;
                chkDeactivate.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblActivatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ActivatedBy"].ToString();
                lblActivationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ActivationDate"].ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile)] = null;


                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersion.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows.Count.ToString());
                    txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows.Count.ToString());
                }
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["WorkProfileID"]), false);
                Set_Grid_Value_From_DataSet_WeeklyOff(Convert.ToInt32(ViewState["WorkProfileID"]), false);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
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
                Sql_MyDataSet = (DataSet)Session["HR_MEmployeeWorkProfile_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Code"] = txtWorkProfileCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Description"] = txtWorkProfileDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["WorkProfileID"] = ViewState["WorkProfileID"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["NumberOfWorkingHoursPerDay"] = txtNoOfWorkingHoursPerDay.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNoOfWorkingHoursPerDay.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["WorkingDaysAYear"] = txtWorkingDaysInAYear.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtWorkingDaysInAYear.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["OvertimeStartAfter"] = txtOverTimeStartsAfter.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOverTimeStartsAfter.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["OvertimeRate"] = txtOvertimeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOvertimeRate.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["DeductiontimeRate"] = txtDeductionRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionRate.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["OvertimeRateOnHoliday"] = txtOvertimeRateOnHoliday.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOvertimeRateOnHoliday.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["AbsentRateWithPermission"] = txtAbsentRateWithPermission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAbsentRateWithPermission.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["AbsentRateWithoutPermission"] = txtAbsentRateWithoutPermission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAbsentRateWithoutPermission.Text);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ToleranceMinutes"] = txtToleranceMinutes.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ToleranceMinutes"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtToleranceMinutes.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff"] = chkConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ConsiderOvertimeGraceDurationAsDeduction"] = chkConsiderOvertimeGraceDurationAsDeduction.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()));

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["Createdby"] = lblCreatedBy.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ModifyBy"] = lblModifyBy.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["CreationDate"] = lblCreationDate.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ModificationDate"] = lblModificationDate.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ParentWorkProfileID"] = Convert.ToInt32(hdfParentWorkProfile.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentWorkProfile.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["VersionNo"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MEmployeeWorkProfile_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter].Delete();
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                txtWorkProfileCode.Text = "";
                txtWorkProfileDescription.Text = "";
                ViewState["WorkProfileID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfParentWorkProfile.Value = "";
                hdfWorkProfilecode.Value = "";

                txtWorkingDaysInAYear.Text = "";
                txtNoOfWorkingHoursPerDay.Text = "";
                txtOverTimeStartsAfter.Text = "";
                txtOvertimeRate.Text = "";
                txtDeductionRate.Text = "";
                txtOvertimeRateOnHoliday.Text = "";
                txtAbsentRateWithPermission.Text = "";
                txtAbsentRateWithoutPermission.Text = "";
                txtToleranceMinutes.Text = "";
                chkConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff.Checked = false;
                chkConsiderOvertimeGraceDurationAsDeduction.Checked = false;

                txtEffectiveFrom.Text = "";
                //txtNewEffectiveFrom.Text = "";
                dtpNewEffectiveFrom.SelectedDate = null;
                chkDeactivate.Checked = false;

                cmbVersion.Items.Clear();
                cmbVersion.SelectedValue = "";
                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblActivatedBy.Text = "";
                lblActivationDate.Text = "";

                //Set_Calendar_Property(txtNewEffectiveFrom, objLogin_Information.ServerDate);

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile)] = null;

                ViewState["Detail_Info_Changed"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["WorkProfileID"]), false);
                Set_Grid_Value_From_DataSet_WeeklyOff(Convert.ToInt32(ViewState["WorkProfileID"]), false);

                Session["HR_MEmployeeWorkProfile_DataAdapter"] = null;
                Session["HR_MEmployeeWorkProfile_DataSet"] = null;

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Display_Message_For_Compulsary_Column

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                //if (varColumnUniqueName == pconst_grdEmployeeWorkProfileDetail_ParentGradeID)
                //{
                //    ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdEmployeeWorkProfileDetail, varItemIndex, pconst_grdEmployeeWorkProfileDetailCode, false);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Single_Row_In_Dataset

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            
            Session["HR_MEmployeeWorkProfile_Detail_Compare"] = (Session["HR_MEmployeeWorkProfile_Detail"] as DataSet).Copy();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployeeWorkProfile_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdEmployeeWorkProfileDetail.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdEmployeeWorkProfileDetail.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;

                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdEmployeeWorkProfileDetail.ID)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                    DataSet_Row[pconst_grdEmployeeWorkProfileDetail_Delete] = false;
                                    DataSet_Row[pconst_grdEmployeeWorkProfileDetail_WorkProfileID] = Convert.ToInt32(ViewState["WorkProfileID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_Detail].Rows.Add(DataSet_Row);
                                }
                                Session["HR_MEmployeeWorkProfile_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdEmployeeWorkProfileDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_Detail].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    DataSet_Row[pconst_grdEmployeeWorkProfileDetail_Edit] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdEmployeeWorkProfileDetail_Edit] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }

                                Session["HR_MEmployeeWorkProfile_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeWorkProfileDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployeeWorkProfile_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_Detail].Rows[e.Item.ItemIndex][pconst_grdEmployeeWorkProfileDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_Detail].Rows[e.Item.ItemIndex][pconst_grdEmployeeWorkProfileDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_Detail].Rows[e.Item.ItemIndex][pconst_grdEmployeeWorkProfileDetail_Delete].ToString()));
                    Session["HR_MEmployeeWorkProfile_Detail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
                //Add By Gokul
                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["WorkProfileID"]), true);
                //Set_Grid_Value_From_DataSet_WeeklyOff(Convert.ToInt32(ViewState["WorkProfileID"]), false);
            }
        }

        #endregion

        #region Check_For_Change_Grid_WeeklyOff

        private bool Check_For_Change_Grid_WeeklyOff()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = Session["HR_MWorkProfile_WeeklyOff_Detail"] as DataSet;

            bool varWorkProfile_WeeklyOff_Change = false;
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_WeeklyOff].Rows[i][pconst_grdOverTimeRateDetail_Select]) != Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_WeeklyOff].Rows[i][pconst_grdOverTimeRateDetail_Select_Old]))
                {
                    varWorkProfile_WeeklyOff_Change = true;
                    break;
                }
                else if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_WeeklyOff].Rows[i][pconst_grdOverTimeRateDetail_OverTimeRate]) != Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_WeeklyOff].Rows[i][pconst_grdOverTimeRateDetail_OverTimeRate]))
                {
                    varWorkProfile_WeeklyOff_Change = true;
                    break;
                }
                else
                {
                    varWorkProfile_WeeklyOff_Change = false;
                }
            }

            if (varWorkProfile_WeeklyOff_Change == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region Check_For_Change_Grid
        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (
                (Convert.ToString(DataSet_Row[pconst_grdEmployeeWorkProfileDetail_SalaryDeduction].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdEmployeeWorkProfileDetail_SalaryDeduction]) != Convert.ToString((Session["HR_MEmployeeWorkProfile_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[e.Item.ItemIndex][pconst_grdEmployeeWorkProfileDetail_SalaryDeduction].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_MEmployeeWorkProfile_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[e.Item.ItemIndex][pconst_grdEmployeeWorkProfileDetail_SalaryDeduction]))
               )
            {
                return true;
            }
            else
            {
                return false;
            }


        }
        #endregion

        #region Fill combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile), objLogin_Information.LoginLanguageID, true);
        }
        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varVersionNo)
        {
            cmbVersion.Items.Clear();
            for (int i = Convert.ToByte(varVersionNo); i >= 0; i--)
            {
                if (varVersionNo == 0)
                {
                    cmbVersion.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbVersion.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersion.Items.Add(new RadComboBoxItem("" + i, "" + i));
                }
            }
            cmbVersion.SelectedValue = varVersionNo.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbVersion.SelectedValue;
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromActivated, out string varWorkProfileCode, out int varWorkProfileID)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            varWorkProfileCode = "";
            varWorkProfileID = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;

            try
            {
                //*** Screen wise changes for parameters
                //nt varParentWorkProfileID,
                //int varWorkProfileID,
                //byte varStatusID,
                //string varCode,
                //string varDescription,
                //bool varDeactivate,
                //byte varAmendmentNo,
                //bool varIsLastAmendment,
                //short varNoOfWorkingHoursPerDay,
                //short varWorkingDaysInAYear,
                //short varOvertimeStartAfter,
                //decimal varOvertimeRate,
                //decimal varDeductiontimeRate,
                //decimal varOvertimeRateOnHoliday,
                //decimal varAbsentRateWithPermission,
                //decimal varAbsentRateWithoutPermission,
                //decimal varToleranceMinutes,
                varError_Number = objWS_HR.HR_MEmployeeWorkProfile_Insert(
                    Convert.ToInt32(hdfParentWorkProfile.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentWorkProfile.Value),
                    Convert.ToInt32(ViewState["WorkProfileID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["WorkProfileID"].ToString()),
                    Convert.ToByte(cmbStatus.SelectedValue),
                    txtWorkProfileCode.Text.Trim(),
                    txtWorkProfileDescription.Text.Trim(),
                    Convert.ToBoolean(chkDeactivate.Checked),
                    Convert.ToByte(cmbVersion.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersion.SelectedValue) + 1),
                    true, 
                    Convert.ToInt16(txtNoOfWorkingHoursPerDay.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtNoOfWorkingHoursPerDay.Text)), 
                    Convert.ToInt16(txtWorkingDaysInAYear.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtWorkingDaysInAYear.Text)),
                    Convert.ToInt16(txtOverTimeStartsAfter.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtOverTimeStartsAfter.Text)),
                    Convert.ToDecimal(txtOvertimeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtOvertimeRate.Text)),
                    Convert.ToDecimal(txtDeductionRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDeductionRate.Text)), 
                    Convert.ToDecimal(txtOvertimeRateOnHoliday.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtOvertimeRateOnHoliday.Text)),
                    Convert.ToDecimal(txtAbsentRateWithPermission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAbsentRateWithPermission.Text)),
                    Convert.ToDecimal(txtAbsentRateWithoutPermission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAbsentRateWithoutPermission.Text)),
                    Convert.ToDecimal(txtToleranceMinutes.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtToleranceMinutes.Text)), 
                    chkConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff.Checked,
                    chkConsiderOvertimeGraceDurationAsDeduction.Checked, 
                    (bool)ViewState["AutomaticNumberingSystem"], 
                    Session["HR_MEmployeeWorkProfile_Detail"] as DataSet, Session["HR_MWorkProfile_WeeklyOff_Detail"] as DataSet,
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile)] as DataSet).Copy()),
                    varFromActivated,
                    varFromAmendment,
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() )),
                    objLogin_Information.NullDate,
                    out varWorkProfileCode,
                    out varWorkProfileID);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromActivated)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varWorkProfileCode;
                    }
                    Set_Operation_Button();
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(object sender, bool varFromActivated)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_HR = new WS_MetaCube.WS_HR();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();

            Sql_MyDataSet = (Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet);

            try
            {
            //    int varWorkProfileID,
            //int varParentWorkProfileID,
            //string varCode,
            //string varDescription,
            //short varNoOfWorkingHoursPerDay,
            //short varWorkingDaysInAYear,
            //short varOvertimeStartAfter,
            //decimal varOvertimeRate,
            //decimal varDeductiontimeRate,
            //decimal varOvertimeRateOnHoliday,
            //decimal varAbsentRateWithPermission,
            //decimal varAbsentRateWithoutPermission,
            //decimal varToleranceMinutes,
            //bool varConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff,
            //bool varConsiderOvertimeGraceDurationAsDeduction,
            //bool varAutomaticNumberingSystem,
            //bool varActive,
            //bool varDeactivate,

                varError_Number = objWS_HR.HR_MEmployeeWorkProfile_Update(
                    Convert.ToInt32(ViewState["WorkProfileID"]), 
                    Convert.ToInt32(hdfParentWorkProfile.Value),
                    txtWorkProfileCode.Text.Trim(),
                    txtWorkProfileDescription.Text.Trim(), 
                    Convert.ToInt16(txtNoOfWorkingHoursPerDay.Text), 
                    Convert.ToInt16(txtWorkingDaysInAYear.Text ), 
                    Convert.ToInt16(txtOverTimeStartsAfter.Text),
                    Convert.ToDecimal(txtOvertimeRate.Text), 
                    Convert.ToDecimal(txtDeductionRate.Text), 
                    Convert.ToDecimal(txtOvertimeRateOnHoliday.Text),
                    Convert.ToDecimal(txtAbsentRateWithPermission.Text), 
                    Convert.ToDecimal(txtAbsentRateWithoutPermission.Text),
                    Convert.ToDecimal(txtToleranceMinutes.Text), 
                    chkConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff.Checked
                    , chkConsiderOvertimeGraceDurationAsDeduction.Checked, 
                    (bool)ViewState["AutomaticNumberingSystem"], 
                    varFromActivated, 
                    chkDeactivate.Checked,
                    Convert.ToDateTime(  dtpNewEffectiveFrom.SelectedDate.ToString() ), 
                    objLogin_Information.NullDate,
                    Session["HR_MEmployeeWorkProfile_Detail"] as DataSet,
                    Session["HR_MWorkProfile_WeeklyOff_Detail"] as DataSet,
                    (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile)] as DataSet));

                if (varError_Number == 0)
                {
                    if (varFromActivated)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                        Set_Control_Value_From_DataSet((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        //Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (varFromActivated == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndActivate);
                }
                else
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

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if
                (
                    (((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["WorkingDaysAYear"]).ToString() != "" && (Convert.ToInt16(txtWorkingDaysInAYear.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtWorkingDaysInAYear.Text) != Convert.ToInt16(((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["WorkingDaysAYear"]).ToString()))) ||

                    (((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["NumberOfWorkingHoursPerDay"]).ToString() != "" && (Convert.ToInt16(txtNoOfWorkingHoursPerDay.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNoOfWorkingHoursPerDay.Text) != Convert.ToInt16(((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["NumberOfWorkingHoursPerDay"]).ToString()))) ||

                    (((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["OvertimeStartAfter"]).ToString() != "" && (Convert.ToInt16(txtOverTimeStartsAfter.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOverTimeStartsAfter.Text) != Convert.ToInt16(((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["OvertimeStartAfter"]).ToString()))) ||

                    (((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["OvertimeRate"]).ToString() != "" && (Convert.ToDecimal(txtOvertimeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOvertimeRate.Text) != Convert.ToDecimal(((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["OvertimeRate"]).ToString()))) ||

                    (((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["OvertimeRateOnHoliday"]).ToString() != "" && (Convert.ToDecimal(txtOvertimeRateOnHoliday.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOvertimeRateOnHoliday.Text) != Convert.ToDecimal(((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["OvertimeRateOnHoliday"]).ToString()))) ||

                    (((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["AbsentRateWithPermission"]).ToString() != "" && (Convert.ToDecimal(txtAbsentRateWithPermission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAbsentRateWithPermission.Text) != Convert.ToDecimal(((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["AbsentRateWithPermission"]).ToString()))) ||

                    (((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["AbsentRateWithoutPermission"]).ToString() != "" && (Convert.ToDecimal(txtAbsentRateWithoutPermission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAbsentRateWithoutPermission.Text) != Convert.ToDecimal(((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["AbsentRateWithoutPermission"]).ToString()))) ||

                    (((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ToleranceMinutes"]).ToString() != "" && (Convert.ToDecimal(txtToleranceMinutes.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtToleranceMinutes.Text) != Convert.ToDecimal(((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ToleranceMinutes"]).ToString()))) ||

                    ((chkConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff.Checked != Convert.ToBoolean((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ConsiderOvertimeRateOnHolidayIfItIsAWeeklyOff"])))

                )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Version_Record

        protected int Version_Record(object sender, bool varFromActivated)
        {
            int varWorkProfileID = 0;
            string varWorkProfileCode = "";
            int varError_Number = 0;

            try
            {
                if ((Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true) || Check_For_Change_Grid_WeeklyOff() == true)
                {
                    varError_Number = Insert_Record(true, varFromActivated, out varWorkProfileCode, out varWorkProfileID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["WorkProfileID"] = varWorkProfileID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromActivated)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activate_Successful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Successfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromActivated == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromActivated == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Fail]["Description"].ToString());
                            }

                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromActivated == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activate_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Fail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {

            }
            return varError_Number;
        }

        #endregion

        #region cmbVersionno_SelectedIndexChanged

        protected void cmbVersionno_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbVersion.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

            }
            else
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //*** Screen wise changes for parameter
                    //Commentd By Vaibhav,...
                    SearchResult = objWS_HR.HR_MEmployeeWorkProfile_Search(0, 0, txtWorkProfileCode.Text.Trim(), "", Convert.ToByte(cmbVersion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersion.SelectedValue), false, 0, 0, 0, 0, 0, 0, 0, 0, 0, true, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        #endregion


        #region Set_Component_Search_Attribute

        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, txtWorkProfileCode, txtWorkProfileCode.ID, imgbtnWorkProfileCode.ID, "", 0, "");
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile) + ",'" + ViewState["WorkProfileID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile) + ",'" + ViewState["WorkProfileID"].ToString() + "',0,0,true,0)", true);
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    
                    //SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                    Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                   // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMWorkProfile);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMWorkProfile, 9124, 2, "A", "Metacube", "Common_i18N", 0);
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["Detail_Info_Changed"] = false;

                    Fill_Combo();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["WorkProfileID"] = 0;
                    ViewState["SetReadOnlyColumn"] = false;

                    hdfParentWorkProfile.Value = "";

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["WorkProfileID"]), true);
                    Set_Grid_Value_From_DataSet_WeeklyOff(Convert.ToInt32(ViewState["WorkProfileID"]), false);
                    Set_Operation_Button();
                    Set_Screen_Default_Information();

                    Set_Component_Search_Attribute();
                    Set_Validator_Error_Message();

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeWorkProfileDetail, null);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvWorkProfileCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
                        }
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    throw ex;
                }
                finally
                {
                    objWS_HR = null;

                }
            }

        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            ReportDocument myReportDocument = new ReportDocument();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Report = new WS_DentaSoft.WS_Reports();

            //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_HR_MEmployeeWorkProfile_Register.rpt"));
            //if (objWS_Report.RPT_HR_WorkProfile_Register(Session, this, myReportDocument,
            //    0, "", 0, "", "", 0, "", "", Convert.ToDateTime(objLogin_Information.NullDate), true
            //    ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //    return;
            //}
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    int varWorkProfileID = 0;
                    string varWorkProfileCode = "";
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));

                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varWorkProfileCode, out varWorkProfileID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                            {
                                if ((bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false)
                                {
                                    Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }
                                else
                                {
                                    Update_Record(sender, true);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Versioned)
                                {
                                    Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                {
                                    Version_Record(sender, false);
                                }
                            }
                            break;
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
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {        //*** Screen wise changes for parameter
                    SearchResult = objWS_HR.HR_MEmployeeWorkProfile_Search(0, 0, txtWorkProfileCode.Text.Trim(), "", 0, false, 0, 0, 0, 0, 0, 0, 0, 0, 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_MEmployeeWorkProfile_Search(Convert.ToByte(cmbStatus.SelectedValue), Convert.ToInt32(hdfParentWorkProfile.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentWorkProfile.Value),
                            txtWorkProfileCode.Text.Trim(), txtWorkProfileDescription.Text.Trim(), Convert.ToByte(cmbVersion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersion.SelectedValue), false, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                            false, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                }
                //*** Screen wise changes for parameter
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_MEmployeeWorkProfile_DataSet"] = Sql_MyDataSet;
                    Session["HR_MEmployeeWorkProfile_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["VersionNo"]));

                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["HR_MEmployeeWorkProfile_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows.Count;
                    int varDeletedWorkProfileCodeID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["WorkProfileID"];
                    int varParentDeletedWorkProfileCodeID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[pvarDataSet_RowCounter]["ParentWorkProfileID"];
                    //$$$ If delete from dataset is successful
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_HR.HR_MEmployeeWorkProfile_Delete(varDeletedWorkProfileCodeID, varParentDeletedWorkProfileCodeID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["HR_MEmployeeWorkProfile_DataSet"] = Sql_MyDataSet;
                                if (cmbVersion.Items.Count == 0)
                                {
                                    //$$$ If only one record was present and that was deleted suceessfully.
                                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //$$$ If last record was deleted and that was deleted suceessfully.
                                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                        {
                                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                        }
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                                        Set_Operation_Button();

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    SearchResult = objWS_HR.HR_MEmployeeWorkProfile_Search(0, 0, txtWorkProfileCode.Text.Trim(), "", Convert.ToByte(cmbVersion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersion.SelectedValue), false, 0, 0, 0, 0, 0, 0, 0, 0, 0, true, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                                    Session["HR_MEmployeeWorkProfile_DataSet"] = Sql_MyDataSet;
                                    //$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, false);
                                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    //$$$ If in search system not found record
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }
                            }
                            //$$$ If delete from database is not successful
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                }
                                else
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {

                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {   //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MEmployeeWorkProfile_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MEmployeeWorkProfile_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Version_Combo(Convert.ToByte((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["VersionNo"]));
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                    }
                }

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

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varWorkProfileID = 0;
                    string varWorkProfileCode = "";

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varWorkProfileCode, out varWorkProfileID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Successful]["Description"].ToString() + varWorkProfileCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                            {
                                Version_Record(sender, true);
                            }
                            else
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            break;

                    }
                }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Version_Combo(Convert.ToByte((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["VersionNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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

            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Version_Combo(Convert.ToByte((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["VersionNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MEmployeeWorkProfile_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MEmployeeWorkProfile_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #region grid

        protected void grdOverTimeRateDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdOverTimeRateDetail_Row"] = e;

                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWorkPatern_TextChanged);
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MWorkPattern, ((e.Item as GridEditableItem)[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOverTimeRateDetail_ParentWorkPatternCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOverTimeRateDetail.ID);
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).TextChanged += new EventHandler(txtWorkPatern_TextChanged);
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MWorkPattern, ((e.Item as GridEditableItem)[pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOverTimeRateDetail_ParentWorkPattern.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOverTimeRateDetail.ID);
                //}
            }
        }
        protected void grdOverTimeRateDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOverTimeRateDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOverTimeRateDetail, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdOverTimeRateDetail_OverTimeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Percentage);
                
                if ((item[pconst_grdOverTimeRateDetail_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                {
                    (item[pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = true;
                }

               // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, item, grdOverTimeRateDetail, pconst_grdOverTimeRateDetail_OverTimeRate);
            }
        }
        protected void grdOverTimeRateDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["TimeTableDetail_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdOverTimeRateDetail.Items.Count; i++)
                {
                    grdOverTimeRateDetail.Items[i].Edit = true;
                }
                grdOverTimeRateDetail.Rebind();
                SetSelectColumn();
                ViewState["TimeTableDetail_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdOverTimeRateDetail, pconst_grdOverTimeRateDetail_OverTimeRate);
        }

        private void SetSelectColumn()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["HR_MWorkProfile_WeeklyOff_Detail"] as DataSet;

            for (int i = 0; i < grdOverTimeRateDetail.MasterTableView.Items.Count; i++)
            {
                (grdOverTimeRateDetail.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOverTimeRateDetail_Select]);

                if ((grdOverTimeRateDetail.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked == true)
                {
                    (grdOverTimeRateDetail.Items[i][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (grdOverTimeRateDetail.Items[i][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = true;
                }
            }
        }

        //protected void grdOverTimeRateDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdOverTimeRateDetail.DataSource = (DataSet)Session["HR_MWorkProfile_WeeklyOff_Detail"];
        //    }
        //}

        protected void grdOverTimeRateDetail_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as CheckBox).Checked == false)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = true;
                //}
                //else
                //{
                //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).ReadOnly = true;
                //}
                (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = true;
                (grdOverTimeRateDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            else
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = false;
                //}
                //else
                //{
                //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).ReadOnly = false;
                //}
                (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = false;
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOverTimeRateDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox));
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOverTimeRateDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox));
                //}
            }

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;

            //if ((sender as CheckBox).Checked == true)
            //{
            //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = false;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox));
            //}
            //else
            //{
            //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = true;
            //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternID].Controls[0] as RadNumericTextBox).Text = "";
            //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).Text = "";
            //    (grdOverTimeRateDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).Text = "";
            //}
        }

        protected void grdOverTimeRateDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if ((sender as CheckBox).Checked)
            //{
            //    foreach (GridDataItem dataItem in grdOverTimeRateDetail.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
            //        dataItem.Selected = true;
            //        (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = false;
            //    }
            //}
            //else
            //{
            //    foreach (GridDataItem dataItem in grdOverTimeRateDetail.MasterTableView.Items)
            //    {
            //        dataItem.Selected = false;
            //        (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = true;
            //    }
            //    ViewState["TimeTableDetail_Edit_Row"] = true;
            //}


            if (Convert.ToBoolean(ViewState["TimeTableDetail_Edit_Row"]) == false)
            {
                if ((sender as CheckBox).Checked)
                {
                    foreach (GridDataItem dataItem in grdOverTimeRateDetail.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            //if (objLogin_Information.MultiLanguageSupported == true)
                            //{
                            //    (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = false;
                            //}
                            //else
                            //{
                            //    (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).ReadOnly = false;
                            //}
                            (dataItem[pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = false;
                        }
                        else
                        {
                            //if (objLogin_Information.MultiLanguageSupported == true)
                            //{
                            //    (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = true;
                            //}
                            //else
                            //{
                            //    (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).ReadOnly = true;
                            //}
                            (dataItem[pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = true;
                            (grdOverTimeRateDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            //(grdOverTimeRateDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternID].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            //(grdOverTimeRateDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).Text = "";
                            //(grdOverTimeRateDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).Text = "";
                        }
                    }
                }
                else
                {
                    foreach (GridDataItem dataItem in grdOverTimeRateDetail.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            //if (objLogin_Information.MultiLanguageSupported == true)
                            //{
                            //    (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = false;
                            //}
                            //else
                            //{
                            //    (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).ReadOnly = false;
                            //}
                            (dataItem[pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).ReadOnly = false;
                        }
                        else
                        {
                            //if (objLogin_Information.MultiLanguageSupported == true)
                            //{
                            //    (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).ReadOnly = true;
                            //}
                            //else
                            //{
                            //    (dataItem[pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).ReadOnly = true;
                            //}
                            (dataItem[pconst_grdOverTimeRateDetail_OverTimeRate].Controls[0] as TextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            //(dataItem[pconst_grdOverTimeRateDetail_ParentWorkPatternID].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            //(dataItem[pconst_grdOverTimeRateDetail_ParentWorkPatternCode].Controls[0] as TextBox).Text = "";
                            //(dataItem[pconst_grdOverTimeRateDetail_ParentWorkPattern].Controls[0] as TextBox).Text = "";
                        }
                    }
                }
            }
        }

        #endregion

        #region Grid Code

        protected void grdEmployeeWorkProfileDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdEmployeeWorkProfileDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdEmployeeWorkProfileDetail, (Session["HR_MEmployeeWorkProfile_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_Detail], pconst_grdEmployeeWorkProfileDetail_Edit, pconst_grdEmployeeWorkProfileDetail_Delete, i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }
            //Gokul
            //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdEmployeeWorkProfileDetail,
            //       pconst_grdEmployeeWorkProfileDetail_SalaryDeduction,
            //       pconst_grdEmployeeWorkProfileDetail_CreationDate,
            //       pconst_grdEmployeeWorkProfileDetail_ModificationDate);
        }
        protected void grdEmployeeWorkProfileDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeWorkProfileDetail.DataSource = (Session["HR_MEmployeeWorkProfile_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployeeWorkProfile_Detail];
            }
        }

        protected void grdEmployeeWorkProfileDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeWorkProfileDetail, e, BL_Common.Common.Enum_SoftwareComponent.HR);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeWorkProfileDetail, e);

                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdEmployeeWorkProfileDetailCode].Controls[0] as TextBox));
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdEmployeeWorkProfileDetail].Controls[0] as TextBox));
                //}
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdEmployeeWorkProfileDetail_SalaryDeduction, BL_Common.Common.Enum_TypeOfDecimalColumns.Percentage);

                //(item[pconst_grdEmployeeWorkProfileDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEmployeeWorkProfileDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdEmployeeWorkProfileDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdEmployeeWorkProfileDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdEmployeeWorkProfileDetail,
                //   pconst_grdEmployeeWorkProfileDetail_SalaryDeduction,
                //   pconst_grdEmployeeWorkProfileDetail_CreationDate,
                //   pconst_grdEmployeeWorkProfileDetail_ModificationDate);
            }
            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdEmployeeWorkProfileDetailCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdEmployeeWorkProfileDetail + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}

                //hdfFixedColumnText1.Value = pconst_grdEmployeeWorkProfileDetailCode + "," + pconst_grdEmployeeWorkProfileDetail + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //Comment by gokul
                BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["HR_MEmployeeWorkProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void grdEmployeeWorkProfileDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["ApplicableGrade"] = e;
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdEmployeeWorkProfileDetailCode].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdEmployeeWorkProfileDetailCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGradeCode_TextChanged);
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(((e.Item as GridEditableItem)[grdEmployeeWorkProfileDetail.Columns[pconst_grdEmployeeWorkProfileDetail_ColIndex].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, ((e.Item as GridEditableItem)[pconst_grdEmployeeWorkProfileDetailCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeWorkProfileDetailCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeWorkProfileDetail.ID);
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdEmployeeWorkProfileDetail].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdEmployeeWorkProfileDetail].Controls[0] as TextBox).TextChanged += new EventHandler(txtGradeCode_TextChanged);
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(((e.Item as GridEditableItem)[grdEmployeeWorkProfileDetail.Columns[pconst_grdEmployeeWorkProfileDetail_ColIndex].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, ((e.Item as GridEditableItem)[pconst_grdEmployeeWorkProfileDetail].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeWorkProfileDetailCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeWorkProfileDetail.ID);
                //}
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdEmployeeWorkProfileDetail, pconst_grdEmployeeWorkProfileDetail_SalaryDeduction);
            }
        }

        protected void grdEmployeeWorkProfileDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)

               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MEmployeeWorkProfile_Detail"] as DataSet).Tables[0], pconst_grdEmployeeWorkProfileDetail_Edit, pconst_grdEmployeeWorkProfileDetail_Delete, pconst_grdEmployeeWorkProfileDetail_SerialNo);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MEmployeeWorkProfile_Detail"] = null;
                Session["HR_MEmployeeWorkProfile_Detail"] = (Session["HR_MEmployeeWorkProfile_Detail_Original"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn"] = true;
                        grdEmployeeWorkProfileDetail.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEmployeeWorkProfileDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["ApplicableGrade"];
                    //if (objLogin_Information.MultiLanguageSupported == true)
                    //{
                    //    txtGradeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox), e);
                    //}
                    //else
                    //{
                    //    txtGradeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox), e);
                    //}
                }
            }
        }

        #endregion

        protected void imgbtnWorkProfileCode_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile, txtWorkProfileCode.Text.Trim(), true, true, txtWorkProfileCode.ID, out My_DataRow);

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfParentWorkProfile.Value = My_DataRow["ID"].ToString();
                txtWorkProfileCode.Text = My_DataRow["Code"].ToString();
                txtWorkProfileDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWorkProfileCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentWorkProfile);
                                            varControlArrayList.Add(txtWorkProfileCode);
                                            varControlArrayList.Add(txtWorkProfileDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                           // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtWorkProfileCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWorkProfileCode);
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
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    //Set_Focus_To_Next_Control(sender);
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                   // Set_Calendar_Property(sender, varSelectedDate);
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

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtNewEffectiveFrom.ID)
        //    {
        //        calNewEffectiveFrom.VisibleDate = varDate;
        //        calNewEffectiveFrom.SelectedDate = varDate;
        //    }
        //}

        //protected void calNewEffectiveFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceNewEffectiveFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calNewEffectiveFrom.SelectedDate.ToShortDateString()));
        //    //Set_Focus_To_Next_Control(txtReceiptdate);
        //}
    }
}
