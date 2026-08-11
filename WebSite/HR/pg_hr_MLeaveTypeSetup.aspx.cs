using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;

namespace DentaSoft.HR
{
    public partial class pg_hr_MLeaveTypeSetup : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_LeaveTypeSetup = 0;

        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvNewEffectiveFrom.ErrorMessage = (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntitlementUnits.ErrorMessage = (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                //$$$ If code generation setting is automatic.

                //*** Screen wise changes
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet) == null ? null : (Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet) == null ? null : (Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord_Top.Text != "")
            {
                txtRecord.Text = txtRecord_Top.Text;
            }
            else
            {
                txtRecord_Top.Text = "";
            }
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord.Text != "")
            {
                txtRecord_Top.Text = txtRecord.Text;
            }
            else
            {
                txtRecord.Text = "";
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.One, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, txtPayRuleCode, txtPayRuleCode.ID, imgbtnPayRuleCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, txtCarryoverAsLeaveTypeCode, txtCarryoverAsLeaveTypeCode.ID, imgbtnCarryoverAsLeaveCode.ID, "", 0, "");
        }

        #endregion


        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {
            try
            {
                pvarDataSet_RowCounter = varRowCounter;
                //*** Screen wise changes
                ViewState["LeaveTypeSetupID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["LeaveTypeSetupID"].ToString();
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtRemark.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Comments"]).ToString();
                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["VersionNo"].ToString();
                dtpEffectiveFrom.SelectedDate = (DateTime)(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] == DBNull.Value)
                {
                    dtpNewEffectiveFrom.SelectedDate = null;
                }
                else
                {
                    dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                }
                cmbLeaveUnit.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["LeaveDurationID"]).ToString();
                txtEntitlementUnits.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EntitlementUnits"].ToString();
                txtMinServiceMonths.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumServiceMonths"].ToString();
                txtMaxTimesPerCalendar.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumTimesPerCalendar"].ToString();
                cmbGender.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["GenderID"]).ToString();
                chkPaid.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Paid"]);
                chkConfirmationRequired.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ConfirmationRequired"]);

                hdfPayRuleID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleID"]).ToString();
                txtPayRuleCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleCode"]).ToString();
                txtPayRuleDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRule"]).ToString();

                txtMinLeaveUnits.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumLeaveUnits"]).ToString();
                txtMaxLeaveUnits.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumLeaveUnits"]).ToString();

                chkNegativeBalanceAllowed.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["NegativeBalanceAllowed"]);
                chkSupportingDocuments.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["SupportingDocuments"]);
                chkHolidayInclusive.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["HolidayInclusive"]);

                cmbCompensationOff.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CompOffID"]).ToString();
                txtCompOffAllowedInDays.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CompOffAllowedInDays"]).ToString();
                cmbAvailingPeriodLimit.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["AvailingPeriodLimitID"]).ToString();

                chkCarryOver.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOver"]);
                txtRatioNum.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RatioNum"]).ToString();
                txtRatioDen.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RatioDen"]).ToString();
                cmbRound.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RoundTypeID"]).ToString();

                chkAllowNegativeBalance.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverNegativeBalanceAllowed"]);
                hdfParentCarryoverAsLeaveTypeID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverParentLeaveTypeSetupID"]).ToString();
                txtCarryoverAsLeaveTypeCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverParentLeaveTypeSetupCode"]).ToString();
                txtCarryoverAsLeaveTypeDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverParentLeaveTypeSetup"]).ToString();

                txtMinCarryover.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinCarryOverUnits"]).ToString();
                txtMaxCarryover.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaxCarryOverUnits"]).ToString();

                chkEncashment.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Encashment"]);
                txtEncashmentRatioNum.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRatioNum"]).ToString();
                txtEncashmentRatioDen.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRatioDen"]).ToString();

                cmbEncashmentRoundType.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRoundTypeID"]).ToString();
                chkEncashOnlyOnNotice.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentOnlyOnNotice"]);
                txtMinBalanceRequired.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumBalanceRequired"]).ToString();
                txtMaxEncashment.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumEncashment"]).ToString();

                chkAdjustment.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentOnlyOnNotice"]);
                txtMaxAdjustableUnits.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumAdjustableUnits"]).ToString();
                txtMinAdjustableUnits.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumAdjustableUnits"]).ToString();

                chkDeactivate.Enabled = true;
                chkDeactivate.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                Encashment_Checked();
                Carryover_Checked();
                Adjustment_Checked();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);
                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows.Count.ToString();
                    lblRecord_Top.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows.Count.ToString();
                }
                hdfParentLeaveTypeSetupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentLeaveTypeSetupID"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] = null;
                Set_MultiLanguage_Attribute();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                Sql_MyDataSet = (DataSet)Session["HR_MLeaveTypeSetup_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["LeaveTypeSetupID"] = ViewState["LeaveTypeSetupID"].ToString();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["LeaveDurationID"] = cmbLeaveUnit.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EntitlementUnits"] = txtEntitlementUnits.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumServiceMonths"] = txtMinServiceMonths.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumTimesPerCalendar"] = txtMaxTimesPerCalendar.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["GenderID"] = cmbGender.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Paid"] = chkPaid.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ConfirmationRequired"] = chkConfirmationRequired.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleID"] = Convert.ToInt32(hdfPayRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayRuleID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleCode"] = txtPayRuleCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRule"] = txtPayRuleDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumLeaveUnits"] = txtMinLeaveUnits.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumLeaveUnits"] = txtMaxLeaveUnits.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["NegativeBalanceAllowed"] = chkNegativeBalanceAllowed.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["SupportingDocuments"] = chkSupportingDocuments.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["HolidayInclusive"] = chkHolidayInclusive.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CompOffID"] = cmbCompensationOff.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CompOffAllowedInDays"] = txtCompOffAllowedInDays.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["AvailingPeriodLimitID"] = cmbAvailingPeriodLimit.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOver"] = chkCarryOver.Checked;

                if (chkCarryOver.Checked == true)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RatioNum"] = Convert.ToDecimal(txtRatioNum.Text);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RatioDen"] = Convert.ToDecimal(txtRatioDen.Text);
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RatioNum"] = Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RatioDen"] = Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType);
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RoundTypeID"] = cmbRound.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverNegativeBalanceAllowed"] = chkNegativeBalanceAllowed.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverParentLeaveTypeSetupID"] = Convert.ToInt32(hdfParentCarryoverAsLeaveTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCarryoverAsLeaveTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverParentLeaveTypeSetupCode"] = txtCarryoverAsLeaveTypeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverParentLeaveTypeSetup"] = txtCarryoverAsLeaveTypeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinCarryOverUnits"] = Convert.ToInt32(txtMinCarryover.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinCarryover.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaxCarryOverUnits"] = Convert.ToInt32(txtMaxCarryover.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxCarryover.Text);

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Encashment"] = chkEncashment.Checked;

                if (chkEncashment.Checked == true)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRatioNum"] = Convert.ToDecimal(txtEncashmentRatioNum.Text);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRatioDen"] = Convert.ToDecimal(txtEncashmentRatioDen.Text);
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRatioNum"] = Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRatioDen"] = Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType);
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRoundTypeID"] = cmbEncashmentRoundType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentOnlyOnNotice"] = chkEncashOnlyOnNotice.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumBalanceRequired"] = Convert.ToDecimal(txtMinBalanceRequired.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinBalanceRequired.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumEncashment"] = Convert.ToDecimal(txtMaxEncashment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxEncashment.Text);

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Adjustment"] = chkAdjustment.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumAdjustableUnits"] = Convert.ToDecimal(txtMaxAdjustableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAdjustableUnits.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumAdjustableUnits"] = Convert.ToDecimal(txtMinAdjustableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAdjustableUnits.Text);

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Comments"] = txtRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Createdby"] = lblCreatedBy.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ModifyBy"] = lblModifyBy.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CreationDate"] = lblCreationDate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ModificationDate"] = lblModificationDate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentLeaveTypeSetupID"] = Convert.ToInt32(hdfParentLeaveTypeSetupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentLeaveTypeSetupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["VersionNo"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.AcceptChanges();
                Session["HR_MLeaveTypeSetup_DataSet"] = Sql_MyDataSet;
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfParentLeaveTypeSetupID.Value = "";
                hdfLeaveTypeSetupID.Value = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbVersionno.SelectedValue = "";
                cmbVersionno.Items.Clear();

                dtpEffectiveFrom.SelectedDate = null;
                dtpNewEffectiveFrom.SelectedDate = null;
                cmbLeaveUnit.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtEntitlementUnits.Text = "";
                txtMinServiceMonths.Text = "";
                txtMaxTimesPerCalendar.Text = "";
                cmbGender.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkPaid.Checked = false;
                chkConfirmationRequired.Checked = false;
                hdfPayRuleID.Value = "";
                txtPayRuleCode.Text = "";
                txtPayRuleDescription.Text = "";
                txtRemark.Text = "";

                txtMinLeaveUnits.Text = "";
                txtMaxLeaveUnits.Text = "";
                chkNegativeBalanceAllowed.Checked = false;
                chkSupportingDocuments.Checked = false;
                chkHolidayInclusive.Checked = false;
                cmbCompensationOff.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtCompOffAllowedInDays.Text = "";
                cmbAvailingPeriodLimit.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                chkCarryOver.Checked = false;
                txtRatioNum.Text = "";
                txtRatioDen.Text = "";
                cmbRound.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkAllowNegativeBalance.Checked = false;
                hdfParentCarryoverAsLeaveTypeID.Value = "";
                txtCarryoverAsLeaveTypeCode.Text = "";
                txtCarryoverAsLeaveTypeDescription.Text = "";
                txtMinCarryover.Text = "";
                txtMaxCarryover.Text = "";

                chkEncashment.Checked = false;
                txtEncashmentRatioNum.Text = "";
                txtEncashmentRatioDen.Text = "";
                cmbEncashmentRoundType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkEncashOnlyOnNotice.Checked = false;
                txtMinBalanceRequired.Text = "";
                txtMaxEncashment.Text = "";

                chkAdjustment.Checked = false;
                txtMaxAdjustableUnits.Text = "";
                txtMinAdjustableUnits.Text = "";

                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                ViewState["LeaveTypeSetupID"] = 0;
                
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                cmbVersionno.Items.Clear();
                cmbVersionno.SelectedValue = "";
                chkDeactivate.Checked = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Encashment_Checked();
                Carryover_Checked();
                Adjustment_Checked();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] = null;
                Set_MultiLanguage_Attribute();
                Session["HR_MLeaveTypeSetup_DataAdapter"] = null;
                Session["HR_MLeaveTypeSetup_DataSet"] = null;
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
            dtpNewEffectiveFrom.SelectedDate = objLogin_Information.ServerDate;
        }

        #endregion

        #region Saving validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (dtpNewEffectiveFrom.SelectedDate < dtpEffectiveFrom.SelectedDate)
            {
                ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
            {
                ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (txtMinLeaveUnits.Text != "" && txtMaxLeaveUnits.Text != "")
            {
                if (Convert.ToInt32(txtMinLeaveUnits.Text) > Convert.ToInt32(txtMaxLeaveUnits.Text))
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinLeaveUnits);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            if (txtMinCarryover.Text != "" && txtMaxCarryover.Text != "")
            {
                if (Convert.ToInt32(txtMinCarryover.Text) > Convert.ToInt32(txtMaxCarryover.Text))
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinCarryover);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            if (txtMinAdjustableUnits.Text != "" && txtMaxAdjustableUnits.Text != "")
            {
                if (Convert.ToInt32(txtMinAdjustableUnits.Text) > Convert.ToInt32(txtMaxAdjustableUnits.Text))
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinAdjustableUnits);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            if (chkCarryOver.Checked == true)
            {
                if ((txtRatioNum.Text == "") && (txtRatioDen.Text == ""))
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRatioNum);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if ((txtRatioNum.Text == "") || (txtRatioDen.Text == ""))
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    if (txtRatioNum.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRatioNum);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRatioDen);
                    }
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            if (chkEncashment.Checked == true)
            {
                if ((txtEncashmentRatioNum.Text == "") && (txtEncashmentRatioDen.Text == ""))
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEncashmentRatioNum);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if ((txtEncashmentRatioNum.Text == "") || (txtEncashmentRatioDen.Text == ""))
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    if (txtEncashmentRatioNum.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEncashmentRatioNum);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEncashmentRatioDen);
                    }
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            bool varOutputState = true;
            if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
            {
                if (Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((bool)(Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true)
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (objWS_HR.HR_MLeaveTypeSetup_Parent_Deactivate(
                Convert.ToInt32(hdfParentLeaveTypeSetupID.Value),
                Convert.ToInt32(hdfLeaveTypeSetupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfLeaveTypeSetupID.Value)) == true)
                {
                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                {
                     //int varIndex = 0;

                    if (hdfPayRuleID.Value != "")
                    {
                        if (objWS_HR.HR_MEligibilityAndRecoveryRule_Parent_Deactivate(Convert.ToInt32(hdfPayRuleID.Value), 0) == true)
                        {
                            ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCarryoverAsLeaveTypeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    if (hdfParentCarryoverAsLeaveTypeID.Value != "")
                    {
                        if (objWS_HR.HR_MLeaveTypeSetup_Parent_Deactivate(
                            Convert.ToInt32(hdfParentCarryoverAsLeaveTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCarryoverAsLeaveTypeID.Value), 0) == true)
                        {
                            ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCarryoverAsLeaveTypeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (((bool)(Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                        {
                            if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Versioned))
                            {
                                if (dtpNewEffectiveFrom.SelectedDate == dtpEffectiveFrom.SelectedDate)
                                {
                                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                            if (cmbVersionno.Items.Count > 0)
                            {
                                if (BL_Common.Form_Common_Method.Check_EffectiveFrom_Clash((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate), Convert.ToInt32(hdfParentLeaveTypeSetupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentLeaveTypeSetupID.Value), out varOutputState) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    if (varOutputState == true)
                                    {
                                        ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (Convert.ToBoolean((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                            {
                                if (Check_For_Change() == true || Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate) != Convert.ToDateTime((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]))
                                {
                                    ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

                        if ((bool)(Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Deactivate"] == false && chkDeactivate.Checked == false)
                        {
                            if (Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate).ToShortDateString() != Convert.ToDateTime(objLogin_Information.ServerDate).ToShortDateString())
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }
                    }
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup), Convert.ToInt32(ViewState["LeaveTypeSetupID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] = SQL_MyDataSet_MultiLanguage_Information;

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLeaveUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGender, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_gender, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRound, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEncashmentRoundType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAvailingPeriodLimit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_AvailingPeriodLimit, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompensationOff, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_compoff, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

        }

        protected void Set_MultiLanguage_Attribute()
        {
            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup) + ",'" + ViewState["LeaveTypeSetupID"].ToString() + "',0,0,true,0)");
            btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup) + ",'" + ViewState["LeaveTypeSetupID"].ToString() + "',0,0,true,0)");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Fill_Combo();

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMLeaveTypeSetup, 9004, 2, "Ar", "Metacube", "Common_i18N");

                    Set_Validator_Error_Message();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["LeaveTypeSetupID"] = 0;

                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    Set_MultiLanguage_Attribute();
                    Encashment_Checked();
                    Carryover_Checked();
                    Adjustment_Checked();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMLeaveTypeSetup);
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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


        #region Text_Change

        protected void imgbtnCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnPayRuleCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayRuleCode_TextChanged(sender, e);
        }

        protected void imgbtnCarryoverLeaveTypeCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCarryoverAsLeaveTypeCode_TextChanged(sender, e);
        }


        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

                hdfParentLeaveTypeSetupID.Value = My_DataRow["ID"].ToString();
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                else
                {
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPayRuleCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, txtPayRuleCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayRuleCode.ID, out My_DataRow,
                0, 0, BL_Common.Common.Enum_Auto_HR_RuleFor.LeaveMaintenances, txtPayRuleCode.Text.Trim(), objLogin_Information.NullDate, false, true, BL_Common.Common.Enum_SituationID.Two);

            hdfPayRuleID.Value = My_DataRow["ID"].ToString();
            txtPayRuleCode.Text = My_DataRow["Code"].ToString();
            txtPayRuleDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayRuleCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtCarryoverAsLeaveTypeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup, txtCarryoverAsLeaveTypeCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCarryoverAsLeaveTypeCode.ID, out My_DataRow);

            hdfParentCarryoverAsLeaveTypeID.Value = My_DataRow["ID"].ToString();
            txtCarryoverAsLeaveTypeCode.Text = My_DataRow["Code"].ToString();
            txtCarryoverAsLeaveTypeDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCarryoverAsLeaveTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinCarryover);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        #endregion

        #region Check_Change

        protected void chkCarryOver_CheckedChanged(object sender, EventArgs e)
        {
            ViewState["RatioNum"] = txtRatioNum.Text;
            ViewState["RatioDen"] = txtRatioDen.Text;
            ViewState["Round"] = cmbRound.SelectedValue;
            ViewState["AllowNegativeBalance"] = chkAllowNegativeBalance.Checked;
            ViewState["ParentCarryoverAsLeaveTypeID"] = hdfParentCarryoverAsLeaveTypeID.Value;
            ViewState["CarryoverAsLeaveTypeCode"] = txtCarryoverAsLeaveTypeCode.Text;
            ViewState["CarryoverAsLeaveTypeDescription"] = txtCarryoverAsLeaveTypeDescription.Text;
            ViewState["MinCarryover"] = txtMinCarryover.Text;
            ViewState["MaxCarryover"] = txtMaxCarryover.Text;

            Carryover_Checked();
            if (chkCarryOver.Checked == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CarryOver"] = true;
                return;
            }
        }

        private void Carryover_Checked()
        {
            if (chkCarryOver.Checked == true)
            {
                lblRatio.Font.Bold = true;
                txtRatioNum.ReadOnly = false;
                txtRatioDen.ReadOnly = false;
                if (txtRatioNum.Text == "")
                {
                    txtRatioNum.Text = Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate));
                }
                if (txtRatioDen.Text == "")
                {
                    txtRatioDen.Text = Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate));
                }
                cmbRound.Enabled = true;
                chkAllowNegativeBalance.Enabled = true;
                txtCarryoverAsLeaveTypeCode.ReadOnly = false;
                imgbtnCarryoverAsLeaveCode.Enabled = true;
                txtCarryoverAsLeaveTypeDescription.ReadOnly = false;
                txtMinCarryover.ReadOnly = false;
                txtMaxCarryover.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRound);
            }
            else
            {
                lblRatio.Font.Bold = false;
                txtRatioNum.Text = "";
                txtRatioNum.ReadOnly = true;
                txtRatioDen.Text = "";
                txtRatioDen.ReadOnly = true;
                cmbRound.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRound.Enabled = false;
                chkAllowNegativeBalance.Checked = false;
                chkAllowNegativeBalance.Enabled = false;
                hdfParentCarryoverAsLeaveTypeID.Value = "";
                txtCarryoverAsLeaveTypeCode.Text = "";
                imgbtnCarryoverAsLeaveCode.Enabled = false;
                txtCarryoverAsLeaveTypeCode.ReadOnly = true;
                txtCarryoverAsLeaveTypeDescription.Text = "";
                txtCarryoverAsLeaveTypeDescription.ReadOnly = true;
                txtMinCarryover.Text = "";
                txtMinCarryover.ReadOnly = true;
                txtMaxCarryover.Text = "";
                txtMaxCarryover.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void chkEncashment_CheckedChanged(object sender, EventArgs e)
        {
            ViewState["EncashmentRatioNum"] = txtEncashmentRatioNum.Text;
            ViewState["EncashmentRatioDen"] = txtEncashmentRatioDen.Text;
            ViewState["EncashmentRoundType"] = cmbEncashmentRoundType.SelectedValue;
            ViewState["EncashOnlyOnNotice"] = chkEncashOnlyOnNotice.Checked;
            ViewState["MinBalanceRequired"] = txtMinBalanceRequired.Text;
            ViewState["MaxEncashment"] = txtMaxEncashment.Text;

            Encashment_Checked();
            if (chkEncashment.Checked == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Encashment"] = true;
                return;
            }
        }

        private void Encashment_Checked()
        {
            if (chkEncashment.Checked == true)
            {
                lblEncashmentRatio.Font.Bold = true;
                txtEncashmentRatioNum.ReadOnly = false;
                txtEncashmentRatioDen.ReadOnly = false;
                if (txtEncashmentRatioNum.Text == "")
                {
                    txtEncashmentRatioNum.Text = Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate));
                }
                if (txtEncashmentRatioDen.Text == "")
                {
                    txtEncashmentRatioDen.Text = Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate));
                }
                cmbEncashmentRoundType.Enabled = true;
                chkEncashOnlyOnNotice.Enabled = true;
                txtMinBalanceRequired.Enabled = true;
                txtMaxEncashment.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbEncashmentRoundType);
            }
            else
            {
                lblEncashmentRatio.Font.Bold = false;
                txtEncashmentRatioNum.Text = "";
                txtEncashmentRatioNum.ReadOnly = true;
                txtEncashmentRatioDen.Text = "";
                txtEncashmentRatioDen.ReadOnly = true;
                cmbEncashmentRoundType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbEncashmentRoundType.Enabled = false;
                chkEncashOnlyOnNotice.Checked = false;
                chkEncashOnlyOnNotice.Enabled = false;
                txtMinBalanceRequired.Text = "";
                txtMinBalanceRequired.Enabled = false;
                txtMaxEncashment.Text = "";
                txtMaxEncashment.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void chkAdjustment_CheckedChanged(object sender, EventArgs e)
        {
            ViewState["MaxAdjustableUnits"] = txtMaxAdjustableUnits.Text;
            ViewState["MinAdjustableUnits"] = txtMinAdjustableUnits.Text;

            Adjustment_Checked();

            if (chkAdjustment.Checked == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Adjustment"] = true;
                return;
            }
        }

        private void Adjustment_Checked()
        {
            if (chkAdjustment.Checked == true)
            {
                txtMaxAdjustableUnits.ReadOnly = false;
                txtMinAdjustableUnits.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMaxAdjustableUnits);
            }
            else
            {
                txtMinAdjustableUnits.Text = "";
                txtMinAdjustableUnits.ReadOnly = true;
                txtMaxAdjustableUnits.Text = "";
                txtMaxAdjustableUnits.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varVersionno)
        {
            cmbVersionno.Items.Clear();
            for (int i = Convert.ToByte(varVersionno); i >= 0; i--)
            {
                if (varVersionno == 0)
                {
                    cmbVersionno.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + i, "" + i));
                }
            }
            cmbVersionno.SelectedValue = varVersionno.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbVersionno.SelectedValue;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromActivated, out int varLeaveTypeSetupID)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            string varLeaveTypeSetupCode = "";
            varLeaveTypeSetupID = 0;
            int varOutPutParentLeaveTypeSetupID = 0;

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.HR_MLeaveTypeSetup_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToInt32(hdfParentLeaveTypeSetupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentLeaveTypeSetupID.Value),
                                                                    Convert.ToByte(cmbStatus.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : (Convert.ToByte(cmbVersionno.SelectedValue) + 1)),
                                                                    Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpNewEffectiveFrom.SelectedDate), objLogin_Information.NullDate, Convert.ToByte(cmbLeaveUnit.SelectedValue),
                                                                    Convert.ToDecimal(txtEntitlementUnits.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEntitlementUnits.Text.Trim()),
                                                                    Convert.ToDecimal(txtMinServiceMonths.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinServiceMonths.Text.Trim()),
                                                                    Convert.ToDecimal(txtMaxTimesPerCalendar.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxTimesPerCalendar.Text.Trim()),
                                                                    Convert.ToByte(cmbGender.SelectedValue), chkPaid.Checked, chkConfirmationRequired.Checked, Convert.ToInt32(hdfPayRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayRuleID.Value),
                                                                    Convert.ToDecimal(txtMinLeaveUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinLeaveUnits.Text), Convert.ToDecimal(txtMaxLeaveUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxLeaveUnits.Text),
                                                                    chkNegativeBalanceAllowed.Checked, chkSupportingDocuments.Checked, chkHolidayInclusive.Checked, Convert.ToByte(cmbCompensationOff.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCompensationOff.SelectedValue),
                                                                    Convert.ToDecimal(txtCompOffAllowedInDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCompOffAllowedInDays.Text),
                                                                    Convert.ToByte(cmbAvailingPeriodLimit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAvailingPeriodLimit.SelectedValue),
                                                                    chkCarryOver.Checked, Convert.ToDecimal(txtRatioNum.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRatioNum.Text), Convert.ToDecimal(txtRatioDen.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRatioDen.Text),
                                                                    Convert.ToByte(cmbRound.SelectedValue), chkAllowNegativeBalance.Checked, Convert.ToInt32(hdfParentCarryoverAsLeaveTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCarryoverAsLeaveTypeID.Value),
                                                                    Convert.ToDecimal(txtMinCarryover.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinCarryover.Text), Convert.ToDecimal(txtMaxCarryover.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxCarryover.Text),
                                                                    chkEncashment.Checked, Convert.ToDecimal(txtEncashmentRatioNum.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEncashmentRatioNum.Text), Convert.ToDecimal(txtEncashmentRatioDen.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEncashmentRatioDen.Text),
                                                                    Convert.ToByte(cmbEncashmentRoundType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEncashmentRoundType.SelectedValue), chkEncashOnlyOnNotice.Checked, Convert.ToDecimal(txtMinBalanceRequired.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinBalanceRequired.Text.Trim()),
                                                                    Convert.ToDecimal(txtMaxEncashment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxEncashment.Text), chkAdjustment.Checked, Convert.ToDecimal(txtMaxAdjustableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAdjustableUnits.Text),
                                                                    Convert.ToDecimal(txtMinAdjustableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAdjustableUnits.Text), txtRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                                                    out varLeaveTypeSetupCode, out varLeaveTypeSetupID, out varOutPutParentLeaveTypeSetupID, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] as DataSet)), varFromAmendment, varFromActivated);


                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromActivated == true)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varLeaveTypeSetupCode;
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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

        private int Update_Record(object sender, bool varFromActivated)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["HR_MLeaveTypeSetup_DataSet"] as DataSet);
            try
            {
                varError_Number = objWS_HR.HR_MLeaveTypeSetup_Update(Convert.ToInt32(ViewState["LeaveTypeSetupID"]), Convert.ToInt32(hdfParentLeaveTypeSetupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentLeaveTypeSetupID.Value),
                                    txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate), Convert.ToByte(cmbLeaveUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLeaveUnit.SelectedValue),
                                    Convert.ToDecimal(txtEntitlementUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEntitlementUnits.Text), Convert.ToDecimal(txtMinServiceMonths.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinServiceMonths.Text),
                                    Convert.ToDecimal(txtMaxTimesPerCalendar.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxTimesPerCalendar.Text), Convert.ToByte(cmbGender.SelectedValue), chkPaid.Checked, chkConfirmationRequired.Checked,
                                    Convert.ToInt32(hdfPayRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayRuleID.Value), Convert.ToDecimal(txtMinLeaveUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinLeaveUnits.Text),
                                    Convert.ToDecimal(txtMaxLeaveUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxLeaveUnits.Text), chkNegativeBalanceAllowed.Checked, chkSupportingDocuments.Checked, chkHolidayInclusive.Checked, Convert.ToByte(cmbCompensationOff.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCompensationOff.SelectedValue),
                                    Convert.ToDecimal(txtCompOffAllowedInDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCompOffAllowedInDays.Text), Convert.ToByte(cmbAvailingPeriodLimit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAvailingPeriodLimit.SelectedValue), chkCarryOver.Checked,
                                    Convert.ToDecimal(txtRatioNum.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRatioNum.Text), Convert.ToDecimal(txtRatioDen.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRatioDen.Text), Convert.ToByte(cmbRound.SelectedValue), chkAllowNegativeBalance.Checked, Convert.ToInt32(hdfParentCarryoverAsLeaveTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCarryoverAsLeaveTypeID.Value),
                                    Convert.ToDecimal(txtMinCarryover.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinCarryover.Text), Convert.ToDecimal(txtMaxCarryover.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxCarryover.Text),
                                    chkEncashment.Checked, Convert.ToDecimal(txtEncashmentRatioNum.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEncashmentRatioNum.Text), Convert.ToDecimal(txtEncashmentRatioDen.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEncashmentRatioDen.Text),
                                    Convert.ToByte(cmbEncashmentRoundType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEncashmentRoundType.SelectedValue), chkEncashOnlyOnNotice.Checked, Convert.ToDecimal(txtMinBalanceRequired.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinBalanceRequired.Text.Trim()), Convert.ToDecimal(txtMaxEncashment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxEncashment.Text), chkAdjustment.Checked, Convert.ToDecimal(txtMaxAdjustableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAdjustableUnits.Text),
                                    Convert.ToInt32(txtMinAdjustableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAdjustableUnits.Text), txtRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup)] as DataSet)), varFromActivated);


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
                        Set_Control_Value_From_DataSet((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        //Grid New Code
                        if (varFromActivated == true)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                        }
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        }
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        if (varFromActivated == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                        }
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
                ((cmbLeaveUnit.SelectedValue != ((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["LeaveDurationID"]).ToString())
                || (Convert.ToDecimal(txtEntitlementUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEntitlementUnits.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EntitlementUnits"].ToString()))
                || (Convert.ToDecimal(txtMinServiceMonths.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinServiceMonths.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumServiceMonths"].ToString()))
                || (Convert.ToDecimal(txtMaxTimesPerCalendar.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxTimesPerCalendar.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumTimesPerCalendar"].ToString()))
                || (Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue) != Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["GenderID"].ToString()))
                || (chkPaid.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Paid"]))
                || (chkConfirmationRequired.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ConfirmationRequired"]))

                || (Convert.ToInt32(hdfPayRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayRuleID.Value) != Convert.ToInt32((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleID"].ToString()))

                || (Convert.ToDecimal(txtMinLeaveUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinLeaveUnits.Text) != Convert.ToInt32((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumLeaveUnits"].ToString()))
                || (Convert.ToDecimal(txtMaxLeaveUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxLeaveUnits.Text) != Convert.ToInt32((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumLeaveUnits"].ToString()))

                || (chkNegativeBalanceAllowed.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["NegativeBalanceAllowed"]))
                || (chkSupportingDocuments.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["SupportingDocuments"]))
                || (chkHolidayInclusive.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["HolidayInclusive"]))

                || (Convert.ToByte(cmbCompensationOff.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCompensationOff.SelectedValue) != Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CompOffID"].ToString()))
                || (Convert.ToDecimal(txtCompOffAllowedInDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCompOffAllowedInDays.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CompOffAllowedInDays"].ToString()))
                || (Convert.ToByte(cmbAvailingPeriodLimit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAvailingPeriodLimit.SelectedValue) != Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["AvailingPeriodLimitID"].ToString()))

                || (chkCarryOver.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOver"]))
                || (Convert.ToDecimal(txtRatioNum.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRatioNum.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RatioNum"].ToString()))
                || (Convert.ToDecimal(txtRatioDen.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRatioDen.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RatioDen"].ToString()))
                || (Convert.ToByte(cmbRound.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRound.SelectedValue) != Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString()))

                || (chkAllowNegativeBalance.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverNegativeBalanceAllowed"]))
                || (Convert.ToInt32(hdfParentCarryoverAsLeaveTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCarryoverAsLeaveTypeID.Value) != Convert.ToInt32((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["CarryOverParentLeaveTypeSetupID"].ToString()))

                || (Convert.ToDecimal(txtMinCarryover.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinCarryover.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinCarryOverUnits"].ToString()))
                || (Convert.ToDecimal(txtMaxCarryover.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxCarryover.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaxCarryOverUnits"].ToString()))

                || (chkEncashment.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Encashment"]))
                || (Convert.ToDecimal(txtEncashmentRatioNum.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEncashmentRatioNum.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRatioNum"].ToString()))
                || (Convert.ToDecimal(txtEncashmentRatioDen.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtEncashmentRatioDen.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRatioDen"].ToString()))

                || (Convert.ToByte(cmbEncashmentRoundType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEncashmentRoundType.SelectedValue) != Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentRoundTypeID"].ToString()))
                || (chkEncashOnlyOnNotice.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentOnlyOnNotice"]))
                || (Convert.ToDecimal(txtMinBalanceRequired.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinBalanceRequired.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumBalanceRequired"].ToString()))
                || (Convert.ToDecimal(txtMaxEncashment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxEncashment.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumEncashment"].ToString()))

                || (chkAdjustment.Checked != Convert.ToBoolean((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["EncashmentOnlyOnNotice"]))
                || (Convert.ToDecimal(txtMaxAdjustableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAdjustableUnits.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MaximumAdjustableUnits"].ToString()))
                || (Convert.ToDecimal(txtMinAdjustableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAdjustableUnits.Text) != Convert.ToDecimal((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["MinimumAdjustableUnits"].ToString()))

                || (chkDeactivate.Checked != (bool)((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Deactivate"]))
                ))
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
            int varLeaveTypeSetupID = 0;
            int varError_Number = 0;
            try
            {
                if (Check_For_Change() == true)
                {
                    varError_Number = Insert_Record(true, varFromActivated, out varLeaveTypeSetupID);
                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["LeaveTypeSetupID"] = varLeaveTypeSetupID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromActivated)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activated_Created_Successfully]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Successfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromActivated == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activated_Created_Fail]["Description"].ToString());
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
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
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }

            }
            finally
            {

            }
            return varError_Number;
        }

        #endregion

        #region cmbVersionnono_SelectedIndexChanged

        protected void cmbVersionno_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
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
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_HR.HR_MLeaveTypeSetup_Search(0, 0, 0, txtCode.Text.Trim(), "", Convert.ToByte(cmbVersionno.SelectedValue), true, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, "", true, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        #region linkbutton

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Version_Combo(Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                Set_Version_Combo(Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MLeaveTypeSetup_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;
                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Versionno"]));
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

        #endregion

        #region Operation Button

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varLeaveTypeSetupID = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varLeaveTypeSetupID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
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
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varLeaveTypeSetupID = 0;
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varLeaveTypeSetupID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                            {

                                if ((bool)(Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false)
                                {
                                    Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session["HR_MLeaveTypeSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {

                    Sql_MyDataSet = (DataSet)Session["HR_MLeaveTypeSetup_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows.Count;
                    int varDeletedLeaveTypeSetupID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["LeaveTypeSetupID"];
                    int varDeletedParentLeaveTypeSetupID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["ParentLeaveTypeSetupID"];
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_HR.HR_MLeaveTypeSetup_Delete(varDeletedLeaveTypeSetupID, varDeletedParentLeaveTypeSetupID);
                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["HR_MLeaveTypeSetup_DataSet"] = Sql_MyDataSet;
                                //$$$ If only one record was present and that was deleted suceessfully.
                                if (cmbVersionno.Items.Count == 0)
                                {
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
                                    SearchResult = objWS_HR.HR_MLeaveTypeSetup_Search(0, 0, 0, txtCode.Text.Trim(), "", 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, "", false, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                                    Session["HR_MLeaveTypeSetup_DataSet"] = Sql_MyDataSet;
                                    //$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, true);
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
                {
                    SearchResult = objWS_HR.HR_MLeaveTypeSetup_Search(0, 0, 0, txtCode.Text.Trim(), "", 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, "", false, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_MLeaveTypeSetup_Search(Convert.ToByte(cmbStatus.SelectedValue), Convert.ToInt32(hdfLeaveTypeSetupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfLeaveTypeSetupID.Value), Convert.ToInt32(hdfParentLeaveTypeSetupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentLeaveTypeSetupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), false, Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpNewEffectiveFrom.SelectedDate), Convert.ToByte(cmbGender.SelectedValue), Convert.ToInt32(hdfPayRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayRuleID.Value), Convert.ToInt32(hdfParentCarryoverAsLeaveTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCarryoverAsLeaveTypeID.Value), txtRemark.Text.Trim(), false, chkDeactivate.Checked, false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_MLeaveTypeSetup_DataSet"] = Sql_MyDataSet;
                    Session["HR_MLeaveTypeSetup_DataAdapter"] = SQL_MyDataAdapter;
                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MLeaveTypeSetup_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MLeaveTypeSetup_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_LeaveTypeSetup].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Version_Combo(Convert.ToByte((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_LeaveTypeSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                        Set_Control_Value_From_DataSet((Session["HR_MLeaveTypeSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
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

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CarryOver"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                            }
                            else
                            {
                                chkCarryOver.Checked = true;
                                txtRatioNum.Text = Convert.ToString(ViewState["RatioNum"]);
                                txtRatioDen.Text = Convert.ToString(ViewState["RatioDen"]);
                                cmbRound.SelectedValue = Convert.ToString(ViewState["Round"]);
                                chkAllowNegativeBalance.Checked = Convert.ToBoolean(ViewState["AllowNegativeBalance"]);
                                hdfParentCarryoverAsLeaveTypeID.Value = Convert.ToString(ViewState["ParentCarryoverAsLeaveTypeID"]);
                                txtCarryoverAsLeaveTypeCode.Text = Convert.ToString(ViewState["CarryoverAsLeaveTypeCode"]);
                                txtCarryoverAsLeaveTypeDescription.Text = Convert.ToString(ViewState["CarryoverAsLeaveTypeDescription"]);
                                txtMinCarryover.Text = Convert.ToString(ViewState["MinCarryover"]);
                                txtMaxCarryover.Text = Convert.ToString(ViewState["MaxCarryover"]);
                            }
                            Carryover_Checked();

                            ViewState["ConfirmationPostBack_CarryOver"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Encashment"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                            }
                            else
                            {
                                chkEncashment.Checked = true;
                                txtEncashmentRatioNum.Text = Convert.ToString(ViewState["EncashmentRatioNum"]);
                                txtEncashmentRatioDen.Text = Convert.ToString(ViewState["EncashmentRatioDen"]);
                                cmbEncashmentRoundType.SelectedValue = Convert.ToString(ViewState["EncashmentRoundType"]);
                                chkEncashOnlyOnNotice.Checked = Convert.ToBoolean(ViewState["EncashOnlyOnNotice"]);
                                txtMinBalanceRequired.Text = Convert.ToString(ViewState["MinBalanceRequired"]);
                                txtMaxEncashment.Text = Convert.ToString(ViewState["MaxEncashment"]);
                            }
                            Encashment_Checked();
                            ViewState["ConfirmationPostBack_Encashment"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Adjustment"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                            }
                            else
                            {
                                chkAdjustment.Checked = true;
                                txtMaxAdjustableUnits.Text = Convert.ToString(ViewState["MaxAdjustableUnits"]);
                                txtMinAdjustableUnits.Text = Convert.ToString(ViewState["MinAdjustableUnits"]);
                            }
                            Adjustment_Checked();
                            ViewState["ConfirmationPostBack_Adjustment"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayRuleCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayRuleID);
                                            varControlArrayList.Add(txtPayRuleCode);
                                            varControlArrayList.Add(txtPayRuleDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPayRuleID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayRuleCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentLeaveTypeSetupID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfParentLeaveTypeSetupID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtCarryoverAsLeaveTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCarryoverAsLeaveTypeID);
                                            varControlArrayList.Add(txtCarryoverAsLeaveTypeCode);
                                            varControlArrayList.Add(txtCarryoverAsLeaveTypeDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfParentLeaveTypeSetupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinCarryover);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCarryoverAsLeaveTypeCode);
                                            }
                                        }
                                    }
                                    break;
                            }

                        }

                        Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }
    }

}
