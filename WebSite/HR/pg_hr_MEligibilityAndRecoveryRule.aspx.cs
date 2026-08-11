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

namespace DentaSoft.HR
{
    public partial class pg_hr_MEligibilityAndRecoveryRule : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_meligibilityandrecoveryrule = 0;
        const byte pconstDataSet_Table_HR_meligibilityandrecoveryrule_Employee = 0;
        const byte pconstDataSet_Table_HR_meligibilityandrecoveryrule_SalaryHead = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;
        //Exception Employee Grid

        const string pconst_grdExceptionEmployee_Edit = "Edit";
        const string pconst_grdExceptionEmployee_Delete = "Delete";
        const string pconst_grdExceptionEmployee_EligibilityAndRecoveryRuleEmployeeID = "EligibilityAndRecoveryRuleEmployeeID";
        const string pconst_grdExceptionEmployee_EligibilityAndRecoveryRuleID = "EligibilityAndRecoveryRuleID";
        const string pconst_grdExceptionEmployee_EmployeeID = "EmployeeID#";
        const string pconst_grdExceptionEmployee_EmployeeCode = "EmployeeCode@";
        const string pconst_grdExceptionEmployee_Employee = "Employee$";
        const string pconst_grdExceptionEmployee_Exception = "Exception";
        const string pconst_grdExceptionEmployee_Remark = "Remark";
        const string pconst_grdExceptionEmployee_Remark1 = "Remark1";
        const string pconst_grdExceptionEmployee_Language = "Language";
        const string pconst_grdExceptionEmployee_Createdby = "Createdby";
        const string pconst_grdExceptionEmployee_CreationDate = "CreationDate";
        const string pconst_grdExceptionEmployee_ModifyBy = "ModifyBy";
        const string pconst_grdExceptionEmployee_ModificationDate = "ModificationDate";


        const int pconst_grdExceptionEmployee_ColIndex_Edit = 0;
        const int pconst_grdExceptionEmployee_ColIndex_Delete = 1;
        const int pconst_grdExceptionEmployee_ColIndex_EligibilityAndRecoveryRuleEmployeeID = 2;
        const int pconst_grdExceptionEmployee_ColIndex_EligibilityAndRecoveryRuleID = 3;
        const int pconst_grdExceptionEmployee_ColIndex_EmployeeID = 4;
        const int pconst_grdExceptionEmployee_ColIndex_EmployeeCode = 5;
        const int pconst_grdExceptionEmployee_ColIndex_Employee = 6;
        //const int pconst_grdExceptionEmployee_ColIndex_Exception = 7;
        const int pconst_grdExceptionEmployee_ColIndex_Remark = 7;
        const int pconst_grdExceptionEmployee_ColIndex_Remark1 = 8;
        const int pconst_grdExceptionEmployee_ColIndex_Language = 9;
        const int pconst_grdExceptionEmployee_ColIndex_Createdby = 10;
        const int pconst_grdExceptionEmployee_ColIndex_CreationDate = 11;
        const int pconst_grdExceptionEmployee_ColIndex_ModifyBy = 12;
        const int pconst_grdExceptionEmployee_ColIndex_ModificationDate = 13;

        //SalaryHead Information Grid

        const string pconst_grdSalaryHeadInformation_Edit = "Edit";
        const string pconst_grdSalaryHeadInformation_Delete = "Delete";
        const string pconst_grdSalaryHeadInformation_EligibilityAndRecoveryRuleSalaryHeadID = "EligibilityAndRecoveryRuleSalaryHeadID";
        const string pconst_grdSalaryHeadInformation_EligibilityAndRecoveryRuleID = "EligibilityAndRecoveryRuleID";
        const string pconst_grdSalaryHeadInformation_SalaryHeadID = "SalaryHeadID#";
        const string pconst_grdSalaryHeadInformation_SalaryHeadCode = "SalaryHeadCode@";
        const string pconst_grdSalaryHeadInformation_SalaryHead = "SalaryHead$";
        const string pconst_grdSalaryHeadInformation_RelationalOperationID = "RelationalOperationID#";
        const string pconst_grdSalaryHeadInformation_RelationalOperation = "RelationalOperation";
        const string pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue = "PercentageOfSalaryHeadValue";
        const string pconst_grdSalaryHeadInformation_Remark = "Remark";
        const string pconst_grdSalaryHeadInformation_Remark1 = "Remark1";
        const string pconst_grdSalaryHeadInformation_Language = "Language";
        const string pconst_grdSalaryHeadInformation_Createdby = "Createdby";
        const string pconst_grdSalaryHeadInformation_CreationDate = "CreationDate";
        const string pconst_grdSalaryHeadInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSalaryHeadInformation_ModificationDate = "ModificationDate";

        const int pconst_grdSalaryHeadInformation_ColIndex_Edit = 0;
        const int pconst_grdSalaryHeadInformation_ColIndex_Delete = 1;
        const int pconst_grdSalaryHeadInformation_ColIndex_EligibilityAndRecoveryRuleSalaryHeadID = 2;
        const int pconst_grdSalaryHeadInformation_ColIndex_EligibilityAndRecoveryRuleID = 3;
        const int pconst_grdSalaryHeadInformation_ColIndex_SalaryHeadID = 4;
        const int pconst_grdSalaryHeadInformation_ColIndex_SalaryHeadCode = 5;
        const int pconst_grdSalaryHeadInformation_ColIndex_SalaryHead = 6;
        const int pconst_grdSalaryHeadInformation_ColIndex_RelationalOperationID = 7;
        const int pconst_grdSalaryHeadInformation_ColIndex_RelationalOperation = 8;
        const int pconst_grdSalaryHeadInformation_ColIndex_PercentageOfSalaryHeadValue = 9;
        const int pconst_grdSalaryHeadInformation_ColIndex_Remark = 10;
        const int pconst_grdSalaryHeadInformation_ColIndex_Remark1 = 11;
        const int pconst_grdSalaryHeadInformation_ColIndex_Language = 12;
        const int pconst_grdSalaryHeadInformation_ColIndex_Createdby = 13;
        const int pconst_grdSalaryHeadInformation_ColIndex_CreationDate = 14;
        const int pconst_grdSalaryHeadInformation_ColIndex_ModifyBy = 15;
        const int pconst_grdSalaryHeadInformation_ColIndex_ModificationDate = 16;

        #endregion

        #region Set_Validator_Message
        
        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvRuleFor.ErrorMessage = (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvRuleCode.ErrorMessage = (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvRule.ErrorMessage = (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();                
                rqfvNewEffectiveFrom.ErrorMessage = (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_meligibilityandrecoveryrule_DataSet"] == null ? null : (Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_meligibilityandrecoveryrule_DataSet"] == null ? null : (Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);

                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)

        {
            DataSet SQl_MyDataSet = (DataSet)(Session["HR_meligibilityandrecoveryrule_DataSet"]);
            DataSet SQL_MyDataSet_Detail_Employee;
            DataSet SQL_MyDataSet_Detail_SalaryHead;
            SQL_MyDataSet_Detail_Employee = (DataSet)(Session["HR_MEligibilityAndRecoveryRule_Employee"]);
            SQL_MyDataSet_Detail_SalaryHead = (DataSet)(Session["HR_MEligibilityAndRecoveryRule_SalaryHead"]);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(SQl_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((bool)SQl_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false || (bool)(Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true)
                    {
                        ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {


                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if ((grdSalaryHeadInformation.EditItems.Count != 0) || (grdSalaryHeadInformation.MasterTableView.IsItemInserted == true))
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if ((grdExceptionEmployee.EditItems.Count != 0) || (grdExceptionEmployee.MasterTableView.IsItemInserted == true))
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 2;
                        rdmulpagedetails.SelectedIndex = 2;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExceptionEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information(SQL_MyDataSet_Detail_SalaryHead.Tables[0], pconst_grdSalaryHeadInformation_EligibilityAndRecoveryRuleSalaryHeadID, pconst_grdSalaryHeadInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                    {
                        //if ((bool)SQl_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Deactivate"] == false && chkDeactivate.Checked == false)
                        {
                            if (dtpNewEffectiveFrom.SelectedDate < dtpEffectiveFrom.SelectedDate)
                            {
                                ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
                            {
                                ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            if (((bool)SQl_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)SQl_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                            {
                                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Versioned))
                                {
                                    if (dtpNewEffectiveFrom.SelectedDate == dtpEffectiveFrom.SelectedDate)
                                    {
                                        ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }

                                if (cmbVersionno.Items.Count > 0)
                                {
                                    bool varOutputState = false;
                                    if (BL_Common.Form_Common_Method.Check_EffectiveFrom_Clash((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate), Convert.ToInt32(hdfParentRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentRuleID.Value), out varOutputState) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        if (varOutputState == true)
                                        {
                                            ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRuleCode);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (Convert.ToBoolean((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                                {
                                    if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true || Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate) != Convert.ToDateTime(SQl_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]))
                                    {
                                        ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRuleCode);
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

                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdExceptionEmployee, SQL_MyDataSet_Detail_Employee.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdExceptionEmployee_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdExceptionEmployee_ColIndex_EligibilityAndRecoveryRuleEmployeeID) == false)
                            {
                                rdtabdetails.SelectedIndex = 2;
                                rdmulpagedetails.SelectedIndex = 2;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExceptionEmployee);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdSalaryHeadInformation, SQL_MyDataSet_Detail_SalaryHead.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdSalaryHeadInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSalaryHeadInformation_ColIndex_EligibilityAndRecoveryRuleSalaryHeadID) == false)
                            {
                                rdtabdetails.SelectedIndex = 0;
                                rdmulpagedetails.SelectedIndex = 0;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadInformation);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            //if (BL_Common.Grid_Common_Function.Check_For_Grid_Decimal_Number_Slab_Information_With_Repeated_Column(false, ajxmngr, grdExceptionEmployee, (DataTable)(Session["HR_MPayScale_MScaleDetail"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryruleDetail], pconst_grdPayScale_ColIndex_LowerLimit, pconst_grdPayScale_LowerLimit, pconst_grdPayScale_ColIndex_UpperLimit, pconst_grdPayScale_UpperLimit, pconst_grdPayScale_ColIndex_Delete, false, ((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages]), false) == false)
                            //{
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            //if (BL_Common.Grid_Common_Function.Check_For_Grid_Decimal_Number_Slab_Information_With_Repeated_Column(false, ajxmngr, grdSalaryHeadInformation, (DataTable)(Session["HR_MPayScale_MScaleDetail"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryruleDetail], pconst_grdPayScale_ColIndex_LowerLimit, pconst_grdPayScale_LowerLimit, pconst_grdPayScale_ColIndex_UpperLimit, pconst_grdPayScale_UpperLimit, pconst_grdPayScale_ColIndex_Delete, false, ((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages]), false) == false)
                            //{
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            if (txtProbationPeriodUnit.Text != "")
                            {
                                if (cmbDurationTypeID.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    rdtabdetails.SelectedIndex = 1;
                                    rdmulpagedetails.SelectedIndex = 1;
                                    ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDurationTypeID);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            if (cmbDurationTypeID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                if (txtProbationPeriodUnit.Text == "")
                                {
                                    rdtabdetails.SelectedIndex = 1;
                                    rdmulpagedetails.SelectedIndex = 1;
                                    ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProbationPeriodUnit);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            byte varRetVal = 0;
                            ///int varIndex = 0;

                            varRetVal = objWS_HR.HR_MEligibilityAndRecoveryRule_SavingValidations(
                                Convert.ToInt32(hdfParentPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPositionID.Value),
                                Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                                Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value));

                            switch (varRetVal)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                                    {
                                        ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                    {
                                        ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                                    {
                                        ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                            }
                        }
                    }

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] as DataSet);
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule), Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] = SQL_MyDataSet_MultiLanguage_Information;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_HR = null;
                objLogin_Information = null;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                ViewState["EligibilityAndRecoveryRuleID"] = 0;
                ViewState["LanguageID"] = 0;
                ViewState["StatusID"] = 0;

                cmbRuleFor.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbVersionno.SelectedValue = "";
                cmbVersionno.Items.Clear();
                cmbDurationTypeID.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkDeactivate.Checked = false;

                hdfRuleID.Value = "";
                hdfParentRuleID.Value = "";
                txtRuleCode.Text = "";
                txtRule.Text = "";

                dtpEffectiveFrom.Clear();
                dtpNewEffectiveFrom.Clear();

                hdfParentPositionID.Value = "";
                txtPositionCode.Text = "";
                txtPosition.Text = "";
                hdfDepartmentID.Value = "";
                txtDepartmentCode.Text = "";
                txtDepartment.Text = "";
                hdfJobID.Value = "";
                txtJobCode.Text = "";
                txtJob.Text = "";
                hdfGradeID.Value = "";
                txtGradeCode.Text = "";
                txtGrade.Text = "";
                hdfReasonforChangeUserDefineTypeID.Value = "";
                txtReasonforChangeCode.Text = "";
                txtReasonforChange.Text = "";

                txtDepartmentCode.ReadOnly = false;
                txtJobCode.ReadOnly = false;
                imgbtnDepartmentCode.Enabled = true;
                imgbtnJobCode.Enabled = true;

                txtProbationPeriodUnit.Text = "";
                txtRemainingYearsOfService.Text = "";
                txtMaximumAmount.Text = "";
                txtMinimumAmount.Text = "";
                
                txtRemark.Text = "";

                

                ViewState["SetReadOnlyColumn_Employee"] = true;
                ViewState["SetReadOnlyColumn_SalaryHeadInformation"] = true;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]), false);
                
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                //lblRecord_Top.Text = "";
                //txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] = null;
                Set_MultiLanguage_Attribute();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Detail_Info_Changed"] = false;
                Session["HR_meligibilityandrecoveryrule_DataAdapter"] = null;
                Session["HR_meligibilityandrecoveryrule_DataSet"] = null;
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRuleFor);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                Sql_MyDataSet = (Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["RuleForID"] = Convert.ToInt32(cmbRuleFor.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"] = ViewState["EligibilityAndRecoveryRuleID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleID"] = Convert.ToInt32(hdfParentRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentRuleID.Value);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Code"] = txtRuleCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Description"] = txtRule.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Versionno"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = dtpNewEffectiveFrom.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = dtpNewEffectiveFrom.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["DepartmentID"] = Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["DepartmentCode"] = txtDepartmentCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Department"] = txtDepartment.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentJobID"] = Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentJobCode"] = txtJobCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentJob"] = txtJob.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentGradeID"] = Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentGradeCode"] = txtGradeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentGrade"] = txtGrade.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentPositionID"] = Convert.ToInt32(hdfParentPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPositionID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentPositionCode"] = txtPositionCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentPosition"] = txtPosition.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ProbationUnit"] = Convert.ToInt16(txtProbationPeriodUnit.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["DurationID"] = Convert.ToByte(cmbDurationTypeID.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["RemainingYearOfService"] = Convert.ToInt32(txtRemainingYearsOfService.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["MaximumAmount"] = Convert.ToDecimal(txtMaximumAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["MinimumAmount"] = Convert.ToDecimal(txtMinimumAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ReasionForChangeUserDefineTypeID"] = Convert.ToInt32(hdfReasonforChangeUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonforChangeUserDefineTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ReasionForChangeUserDefineTypeCode"] = txtReasonforChangeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ReasionForChangeUserDefineType"] = txtReasonforChange.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_meligibilityandrecoveryrule_DataSet"] = Sql_MyDataSet;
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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter,bool varIsRecordWise_Max_Versionno)
        {
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                cmbRuleFor.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["RuleForID"].ToString();
                ViewState["EligibilityAndRecoveryRuleID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"].ToString();

                hdfParentRuleID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleID"].ToString();
                hdfRuleID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"].ToString();
                txtRuleCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtRule.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Versionno"].ToString();                

                dtpEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                
                hdfDepartmentID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();
                txtDepartmentCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString();
                txtDepartment.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Department"].ToString();
                hdfJobID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentJobID"].ToString();
                txtJobCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentJobCode"].ToString();
                txtJob.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentJob"].ToString();
                hdfGradeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentGradeID"].ToString();
                txtGradeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentGradeCode"].ToString();
                txtGrade.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentGrade"].ToString();
                hdfParentPositionID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentPositionID"].ToString();
                txtPositionCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentPositionCode"].ToString();
                txtPosition.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentPosition"].ToString();
                txtProbationPeriodUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ProbationUnit"].ToString();
                cmbDurationTypeID.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["DurationID"].ToString();
                txtRemainingYearsOfService.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["RemainingYearOfService"].ToString();
                txtMaximumAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["MaximumAmount"].ToString();
                txtMinimumAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["MinimumAmount"].ToString();
                hdfReasonforChangeUserDefineTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ReasionForChangeUserDefineTypeID"].ToString();
                txtReasonforChangeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ReasionForChangeUserDefineTypeCode"].ToString();
                txtReasonforChange.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ReasionForChangeUserDefineType"].ToString();
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                if (hdfParentPositionID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfParentPositionID.Value != "")
                {
                    txtDepartmentCode.ReadOnly = true;
                    txtJobCode.ReadOnly = true;
                    imgbtnDepartmentCode.Enabled = false;
                    imgbtnJobCode.Enabled = false;
                }
                else
                {
                    txtDepartmentCode.ReadOnly = false;
                    txtJobCode.ReadOnly = false;
                    imgbtnDepartmentCode.Enabled = true;
                    imgbtnJobCode.Enabled = true;
                }

                ViewState["SetReadOnlyColumn_Employee"] = true;
                ViewState["SetReadOnlyColumn_SalaryHeadInformation"] = true;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]), false);

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count.ToString();
                //txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                //lblRecord_Top.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count.ToString();

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);
                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count.ToString();
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] = null;
                Set_MultiLanguage_Attribute();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRuleCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varEligibilityAndRecoveryRuleID, bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdExceptionEmployee);
                if (Search_Detail_Information_Employee(varEligibilityAndRecoveryRuleID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdExceptionEmployee.DataSource = (DataSet)Session["HR_MEligibilityAndRecoveryRule_Employee"];
                    grdExceptionEmployee.VirtualItemCount = (Session["HR_MEligibilityAndRecoveryRule_Employee"] as DataSet).Tables[0].Rows.Count;
                    
                    grdExceptionEmployee.DataBind();
                }
                BL_Common.Grid_Common_Function.Clear_Grid(grdSalaryHeadInformation);
                if (Search_Detail_Information_SalaryHead(varEligibilityAndRecoveryRuleID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalaryHeadInformation.DataSource = (DataSet)Session["HR_MEligibilityAndRecoveryRule_SalaryHead"];
                    grdSalaryHeadInformation.VirtualItemCount = (Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] as DataSet).Tables[0].Rows.Count;

                    grdSalaryHeadInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Employee(int varEligibilityAndRecoveryRuleID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (varFromPageLoad == true && varEligibilityAndRecoveryRuleID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdExceptionEmployee);
                    Session["HR_MEligibilityAndRecoveryRule_Employee"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEligibilityAndRecoveryRule_Employee_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varEligibilityAndRecoveryRuleID == 0)
                {
                    (Session["HR_MEligibilityAndRecoveryRule_Employee"] as DataSet).Tables[0].Rows.Clear();
                    Session["HR_MEligibilityAndRecoveryRule_Employee_Original"] = (Session["HR_MEligibilityAndRecoveryRule_Employee"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEligibilityAndRecoveryRule_Search_Detail_Information_Employee(varEligibilityAndRecoveryRuleID);

                    Session["HR_MEligibilityAndRecoveryRule_Employee"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEligibilityAndRecoveryRule_Employee_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_SalaryHead(int varEligibilityAndRecoveryRuleID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (varFromPageLoad == true && varEligibilityAndRecoveryRuleID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalaryHeadInformation);
                    Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEligibilityAndRecoveryRule_SalaryHead_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varEligibilityAndRecoveryRuleID == 0)
                {
                    (Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] as DataSet).Tables[0].Rows.Clear();
                    Session["HR_MEligibilityAndRecoveryRule_SalaryHead_Original"] = (Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEligibilityAndRecoveryRule_Search_Detail_Information_SalaryHead(varEligibilityAndRecoveryRuleID);

                    Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEligibilityAndRecoveryRule_SalaryHead_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Check_For_Change_Grid
        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e, short varGridID)
        {
            DataSet SQL_MyDataSet_Employee = (DataSet)Session["HR_MPayScaleListDetail_Compare"];
            DataSet SQL_MyDataSet_SalaryHead = (DataSet)Session["HR_MPayScaleListDetail_Compare"];

            if (varGridID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead))
            {
                if (
                    (Convert.ToInt32(DataSet_Row[pconst_grdSalaryHeadInformation_SalaryHeadID.Remove(pconst_grdSalaryHeadInformation_SalaryHeadID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSalaryHeadInformation_SalaryHeadID.Remove(pconst_grdSalaryHeadInformation_SalaryHeadID.Length - 1)].ToString()) != Convert.ToInt32(SQL_MyDataSet_Employee.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_SalaryHeadID.Remove(pconst_grdSalaryHeadInformation_SalaryHeadID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Employee.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_SalaryHeadID.Remove(pconst_grdSalaryHeadInformation_SalaryHeadID.Length - 1)].ToString())) ||
                    (Convert.ToInt16(DataSet_Row[pconst_grdSalaryHeadInformation_RelationalOperationID.Remove(pconst_grdSalaryHeadInformation_RelationalOperationID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSalaryHeadInformation_RelationalOperationID.Remove(pconst_grdSalaryHeadInformation_RelationalOperationID.Length - 1)].ToString()) != Convert.ToInt16(SQL_MyDataSet_Employee.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_RelationalOperationID.Remove(pconst_grdSalaryHeadInformation_RelationalOperationID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Employee.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_RelationalOperationID.Remove(pconst_grdSalaryHeadInformation_RelationalOperationID.Length - 1)].ToString())) ||
                    (Convert.ToDecimal(DataSet_Row[pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue].ToString()) != Convert.ToDecimal(SQL_MyDataSet_Employee.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Employee.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue].ToString())) ||
                    DataSet_Row[pconst_grdSalaryHeadInformation_Remark].ToString() != SQL_MyDataSet_Employee.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_Remark].ToString()
                   )
                {
                    return true;
                }
                else
                {
                    return false;
                }                
            }
            else if (varGridID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee))
            {
                if (
                        (Convert.ToInt32(DataSet_Row[pconst_grdExceptionEmployee_EmployeeID.Remove(pconst_grdExceptionEmployee_EmployeeID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdExceptionEmployee_EmployeeID.Remove(pconst_grdExceptionEmployee_EmployeeID.Length - 1)].ToString()) != Convert.ToInt32(SQL_MyDataSet_SalaryHead.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdExceptionEmployee_EmployeeID.Remove(pconst_grdExceptionEmployee_EmployeeID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_SalaryHead.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdExceptionEmployee_EmployeeID.Remove(pconst_grdExceptionEmployee_EmployeeID.Length - 1)].ToString())) ||
                        DataSet_Row[pconst_grdSalaryHeadInformation_Remark].ToString() != SQL_MyDataSet_SalaryHead.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_Remark].ToString()
                    )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRuleFor, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_RuleFor, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDurationTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Set_Screen_Default_Information
        
        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpNewEffectiveFrom.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromVersion, bool varFromActivate, out int varEligibilityAndRecoveryRuleID, out string varEligibilityAndRecoveryRuleCode)
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            varEligibilityAndRecoveryRuleCode = "";
            varEligibilityAndRecoveryRuleID = 0;
            int varParentEligibilityAndRecoveryRuleID = 0;
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_HR.HR_MEligibilityAndRecoveryRule_Insert(                
                txtRuleCode.Text.Trim(),
                txtRule.Text.Trim(), chkDeactivate.Checked,
                Convert.ToInt32(hdfParentRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentRuleID.Value),
                //Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["EligibilityAndRecoveryRuleID"]),
                Convert.ToByte(cmbStatus.SelectedValue),
                Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : (Convert.ToByte(cmbVersionno.SelectedValue)+1)),
                Convert.ToByte(cmbRuleFor.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRuleFor.SelectedValue),
                Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpNewEffectiveFrom.SelectedDate),
                objLogin_Information.NullDate,
                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                Convert.ToInt32(hdfParentPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPositionID.Value),
                Convert.ToInt16(txtProbationPeriodUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text.Trim()),
                Convert.ToByte(cmbDurationTypeID.SelectedValue),
                Convert.ToByte(txtRemainingYearsOfService.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRemainingYearsOfService.Text.Trim()),
                Convert.ToInt32(txtMaximumAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumAmount.Text.Trim()),
                Convert.ToInt32(txtMinimumAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumAmount.Text.Trim()),
                Convert.ToInt32(hdfReasonforChangeUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonforChangeUserDefineTypeID.Value), 
                txtRemark.Text.Trim(),
                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                out varEligibilityAndRecoveryRuleCode, out varEligibilityAndRecoveryRuleID, out varParentEligibilityAndRecoveryRuleID,
                (Session["HR_MEligibilityAndRecoveryRule_Employee"] as DataSet), 
                (Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] as DataSet),                
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] as DataSet)),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee)] as DataSet)),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead)] as DataSet)),
                varFromActivate,
                varFromVersion);
                if (varError_Number == 0)
                {
                    if (varFromActivate)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromVersion == false)
                    {
                        Clear_Page_Control(true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varEligibilityAndRecoveryRuleCode;
                    }
                    Set_Operation_Button();
                }                
                else
                {
                    if (varFromActivate == false)
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                        //}
                        else
                        {
                            if (varFromVersion == false)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRuleCode);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromVersion == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_HR.HR_MEligibilityAndRecoveryRule_Update(                
                Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]),
                Convert.ToInt32(hdfParentRuleID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfParentRuleID.Value),
                txtRuleCode.Text.Trim(),
                txtRule.Text.Trim(), chkDeactivate.Checked,                
                Convert.ToByte(cmbRuleFor.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRuleFor.SelectedValue),
                Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpNewEffectiveFrom.SelectedDate),
                objLogin_Information.NullDate ,
                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                Convert.ToInt32(hdfParentPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPositionID.Value),
                Convert.ToInt16(txtProbationPeriodUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text.Trim()),
                Convert.ToByte(cmbDurationTypeID.SelectedValue),
                Convert.ToByte(txtRemainingYearsOfService.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRemainingYearsOfService.Text.Trim()),
                Convert.ToInt32(txtMaximumAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumAmount.Text.Trim()),
                Convert.ToInt32(txtMinimumAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumAmount.Text.Trim()),
                Convert.ToInt32(hdfReasonforChangeUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonforChangeUserDefineTypeID.Value), 
                txtRemark.Text.Trim(),
                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                (Session["HR_MEligibilityAndRecoveryRule_Employee"] as DataSet), 
                (Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] as DataSet),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)] as DataSet)),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee)] as DataSet)),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead)] as DataSet)),
                varFromActivated
                );
                

                if (varError_Number == 0)
                {
                    if (varFromActivated)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                        Set_Control_Value_From_DataSet((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]), false);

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
                        Set_Operation_Button();
                    }
                }
                else
                {
                    if (varFromActivated == false)
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                        //}
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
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

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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

        #region Activate_Record

        protected void Activate_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
            }
        }

        #endregion

        #region Code_For_Version

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if
                (Convert.ToBoolean(ViewState["Detail_Info_Changed"]) == true
                    || cmbRuleFor.SelectedValue != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["RuleForID"]).ToString()
                    || hdfParentPositionID.Value != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["DepartmentID"]).ToString()
                    || hdfDepartmentID.Value != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["DepartmentID"]).ToString()
                    || hdfJobID.Value != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["JobID"]).ToString()
                    || hdfGradeID.Value != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["GradeID"]).ToString()
                    || txtProbationPeriodUnit.Text != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ProbationUnit"]).ToString()
                    || cmbDurationTypeID.SelectedValue != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["DurationID"]).ToString()
                    || txtRemainingYearsOfService.Text != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["RemainingYearOfService"]).ToString()
                    || txtMaximumAmount.Text != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["MaximumAmount"]).ToString()
                    || txtMinimumAmount.Text != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["MinimumAmount"]).ToString()
                    || hdfReasonforChangeUserDefineTypeID.Value != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ReasionForChangeUserDefineTypeID"]).ToString()
                    || txtRemark.Text != ((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Comments"]).ToString()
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
            int varEligibilityAndRecoveryRuleID = 0;
            string varEligibilityAndRecoveryRuleCode = "";
            int varError_Number = 0;

            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(true, varFromActivated, out varEligibilityAndRecoveryRuleID, out varEligibilityAndRecoveryRuleCode);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["EligibilityAndRecoveryRuleID"] = varEligibilityAndRecoveryRuleID;                        
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]), false);

                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromActivated)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                Update_Into_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activated_Created_Successfully]["Description"].ToString();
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activated_Created_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }                    
                    else
                    {
                        
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }                        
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

        #region cmbVersionno_SelectedIndexChanged

        protected void cmbVersionno_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                    SearchResult = objWS_HR.HR_MEligibilityAndRecoveryRule_Search(0, 0, 0, txtRuleCode.Text.Trim(), txtRule.Text.Trim(), 0, Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), true, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, "", false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;
                    }                    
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
                    objLogin_Information = null;
                }
            }
        }

        #endregion

        #endregion

        #region Set_Search_Component_And_Language_Attribute

        protected void Set_Search_Component_And_Language_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, txtRuleCode, txtRuleCode.ID + "," + (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self, imgbtnRuleCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode, txtJobCode.ID, imgbtnJobCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode, txtPositionCode.ID, imgbtnPositionCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode, txtGradeCode.ID, imgbtnGradeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonforChangeCode, txtReasonforChangeCode.ID, imgbtnReasonforChangeCode.ID, "", 0, "");
        }

        #endregion            

        protected void Set_MultiLanguage_Attribute()
        {
            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + ",'" + Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["EligibilityAndRecoveryRuleID"].ToString()) + "',0,0,true,'')");
        }        
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    ViewState["EligibilityAndRecoveryRuleID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["StatusID"] = 0;
                    ViewState["SetReadOnlyColumn_Employee"] = true;
                    ViewState["SetReadOnlyColumn_SalaryHeadInformation"] = true;


                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Search_Component_And_Language_Attribute();
                    Set_Screen_Default_Information();
                    Set_MultiLanguage_Attribute();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EligibilityAndRecoveryRuleID"]), true);
                    Set_Operation_Button();

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdExceptionEmployee, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalaryHeadInformation, null);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            rqfvRuleCode.Enabled = false;                            
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            rqfvRuleCode.Enabled = true;                            
                        }
                    }
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdExceptionEmployee.Columns[pconst_grdExceptionEmployee_ColIndex_Remark1].Visible = true;
                        grdSalaryHeadInformation.Columns[pconst_grdSalaryHeadInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdExceptionEmployee.Columns[pconst_grdExceptionEmployee_ColIndex_Remark1].Visible = false;
                        grdSalaryHeadInformation.Columns[pconst_grdSalaryHeadInformation_ColIndex_Remark1].Visible = false;
                        if (objLogin_Information.MultiLanguageSupported == false)
                        {
                            grdSalaryHeadInformation.Columns[pconst_grdSalaryHeadInformation_ColIndex_Language].Visible = false;
                            grdExceptionEmployee.Columns[pconst_grdExceptionEmployee_ColIndex_Language].Visible = false;
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRuleFor);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRuleFor);
                }
                finally
                {
                    objWS_HR = null;
                    objLogin_Information = null;
                }
            }
        }
        
        #region Operation Buttons

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        int varEligibilityAndRecoveryRuleID = 0;
                        string varEligibilityAndRecoveryRuleCode = "";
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
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRuleCode);
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, false, out varEligibilityAndRecoveryRuleID, out varEligibilityAndRecoveryRuleCode);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                                {

                                    if ((bool)(Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false)
                                    {
                                        Update_Record(sender, false);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRuleCode);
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
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRuleCode);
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
                    catch
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
            }
        }
        
        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varEligibilityAndRecoveryRuleID = 0;
                    string varEligibilityAndRecoveryRuleCode = "";
 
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
                                varError_Number = Insert_Record(false, true, out varEligibilityAndRecoveryRuleID, out varEligibilityAndRecoveryRuleCode);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varEligibilityAndRecoveryRuleCode;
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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.HR_MEligibilityAndRecoveryRule_Search(0, 0, 0, txtRuleCode.Text.Trim(), "", 0, 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, "", false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_MEligibilityAndRecoveryRule_Search(
                    Convert.ToByte(cmbStatus.SelectedValue), 0,
                    Convert.ToInt32(hdfParentRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentRuleID.Value),
                    txtRuleCode.Text.Trim(), txtRule.Text.Trim(),
                    Convert.ToByte(cmbRuleFor.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRuleFor.SelectedValue),
                    Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue),
                    false,
                    Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate),
                    objLogin_Information.NullDate,
                    Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                    Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                    Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                    Convert.ToInt32(hdfParentPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPositionID.Value),
                    //Convert.ToByte(txtProbationPeriodUnit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text),
                    Convert.ToByte(txtRemainingYearsOfService.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRemainingYearsOfService.Text),
                    Convert.ToInt32(hdfReasonforChangeUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonforChangeUserDefineTypeID.Value),
                    txtRemark.Text.Trim(), chkDeactivate.Checked, false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                }

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_meligibilityandrecoveryrule_DataSet"] = Sql_MyDataSet;
                    Session["HR_meligibilityandrecoveryrule_DataAdapter"] = SQL_MyDataAdapter;
                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    Set_Control_Value_From_DataSet((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]), true);
                    Set_Operation_Button();
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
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
                objLogin_Information = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_meligibilityandrecoveryrule_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_meligibilityandrecoveryrule_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Version_Combo(Convert.ToByte((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                        Set_Control_Value_From_DataSet((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]),true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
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

                    Sql_MyDataSet = (DataSet)Session["HR_meligibilityandrecoveryrule_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count;
                    int varDeletedEligibilityAndRecoveryRuleID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"];
                    int varDeletedParentEligibilityAndRecoveryRuleID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleID"];
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //varError_Number = objWS_HR.HR_MEligibilityAndRecoveryRule_Delete(varDeletedEligibilityAndRecoveryRuleID, varDeletedParentEligibilityAndRecoveryRuleID);

                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["HR_meligibilityandrecoveryrule_DataSet"] = Sql_MyDataSet;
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

                                    //SearchResult = objWS_HR.HR_MPayScale_Search( 0, 0, "", "", 0, 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, "", false, false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                                    SearchResult = objWS_HR.HR_MEligibilityAndRecoveryRule_Search(0, 0, 0, txtRuleCode.Text.Trim(), "", 0, 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, "", false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                                    Session["HR_meligibilityandrecoveryrule_DataSet"] = Sql_MyDataSet;

                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, true);
                                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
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

        #endregion

        #region Navigation Buttons

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Version_Combo(Convert.ToByte((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]),true);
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
                Set_Version_Combo(Convert.ToByte((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]),true);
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
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Version_Combo(Convert.ToByte((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                    Set_Control_Value_From_DataSet((Session["HR_meligibilityandrecoveryrule_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]),true);
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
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
        }
        
        #endregion

        #region Text Changed

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            //if (txtRecord_Top.Text != "")
            //{
            //    txtRecord.Text = txtRecord_Top.Text;
            //}
            //else
            //{
            //    txtRecord.Text = "";

            //}
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            //if (txtRecord.Text != "")
            //{
            //    txtRecord_Top.Text = txtRecord.Text;
            //}
            //else
            //{
            //    txtRecord_Top.Text = "";

            //}
        }

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow,
            //    BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtDepartmentCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
           
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProbationPeriodUnit);
            }
            ViewState["ImageButtonClicked"] = false;            
        }

        protected void txtGradeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGradeCode.ID, out My_DataRow,
            //    BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, txtGradeCode.Text.Trim(), objLogin_Information.NullDate, false, true, BL_Common.Common.Enum_SituationID.Two);


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGradeCode.ID, out My_DataRow);

            hdfGradeID.Value = My_DataRow["ID"].ToString();
            txtGradeCode.Text = My_DataRow["Code"].ToString();
            txtGrade.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinimumAmount);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtJobCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCode.ID, out My_DataRow,
            //    BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, txtJobCode.Text.Trim(), 0, 0, 0, false, false, BL_Common.Common.Enum_SituationID.Two);


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfJobID.Value = My_DataRow["ID"].ToString();
            txtJobCode.Text = My_DataRow["Code"].ToString();
            txtJob.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemainingYearsOfService);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPositionCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out My_DataRow);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out My_DataRow,
            //   BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, txtPositionCode.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.Two);

            hdfParentPositionID.Value = My_DataRow["ID"].ToString();
            txtPositionCode.Text = My_DataRow["Code"].ToString();
            txtPosition.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                txtDepartmentCode.ReadOnly = false;
                txtJobCode.ReadOnly = false;
                imgbtnDepartmentCode.Enabled = true;
                imgbtnJobCode.Enabled = true;
                
                hdfDepartmentID.Value = "";
                txtDepartmentCode.Text = "";
                txtDepartment.Text = "";
                hdfJobID.Value = "";
                txtJobCode.Text = "";
                txtJob.Text = "";
            }
            else
            {
                Get_PositionRelatedData(My_DataRow);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        private void Get_PositionRelatedData(DataRow My_DataRow)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out My_DataRow,
               BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfParentPositionID.Value), txtPositionCode.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.Three);

            hdfDepartmentID.Value = My_DataRow["DepartmentID"].ToString();
            txtDepartmentCode.Text = My_DataRow["DepartmentCode"].ToString();
            txtDepartment.Text = My_DataRow["Department"].ToString();

            hdfJobID.Value = My_DataRow["ParentJobID"].ToString();
            txtJobCode.Text = My_DataRow["JobCode"].ToString();
            txtJob.Text = My_DataRow["Job"].ToString();
            
            txtDepartmentCode.ReadOnly = true;
            txtJobCode.ReadOnly = true;
            imgbtnDepartmentCode.Enabled = false;
            imgbtnJobCode.Enabled = false;
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdExceptionEmployee_EmployeeCode.ToString()), out My_DataRow,
            //    BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, (sender as TextBox).Text.ToString(), 0, 0, objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdExceptionEmployee_EmployeeCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdExceptionEmployee_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdExceptionEmployee_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            
            ViewState["SearchComponentButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdExceptionEmployee_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdExceptionEmployee_Remark].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtSalaryHead_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalaryHeadInformation_SalaryHeadCode.ToString()), out My_DataRow,
                (sender as TextBox).Text.Trim(), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (sender as TextBox).Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalaryHeadInformation_SalaryHeadCode.ToString()),
            //    out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, Convert.ToInt32(BL_Common.Common.Enum_Acc_MAccountGroup.Expense), 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
            
            (varGridEditableItem[pconst_grdSalaryHeadInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSalaryHeadInformation_SalaryHeadCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            
            ViewState["SearchComponentButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalaryHeadInformation_SalaryHeadCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalaryHeadInformation_RelationalOperationID].Controls[0] as RadComboBox));
            }
        }

        protected void txtReasonforChangeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonforChangeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonforChangeCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule_UDT_ReasonForChange, txtReasonforChangeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            
            hdfReasonforChangeUserDefineTypeID.Value = My_DataRow["ID"].ToString();
            txtReasonforChangeCode.Text = My_DataRow["Code"].ToString();
            txtReasonforChange.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonforChangeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMaximumAmount);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtRuleCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, txtRuleCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRuleCode.ID, out My_DataRow,
                0, 0, 0, txtRuleCode.Text.Trim(), objLogin_Information.NullDate, true, true, BL_Common.Common.Enum_SituationID.One);

            //hdfRuleID.Value = My_DataRow["ID"].ToString();
            hdfParentRuleID.Value = My_DataRow["ID"].ToString();
            txtRuleCode.Text = My_DataRow["Code"].ToString();
            txtRule.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRuleCode);
            }
            else
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
        }        
        #endregion

        #region imgbtn Click
        protected void imgbtnRuleCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRuleCode_TextChanged(sender, e);
        }
        protected void imgbtnPositionCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositionCode_TextChanged(sender, e);
        }
        protected void imgbtnDepartmentCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }
        protected void imgbtnGradeCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGradeCode_TextChanged(sender, e);
        }
        protected void imgbtnJobCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobCode_TextChanged(sender, e);
        }
        protected void imgbtnReasonforChangeCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReasonforChangeCode_TextChanged(sender, e);
        }
        #endregion

        #region Exception Employee Grid Code

        protected void grdExceptionEmployee_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Employee"]) == true)
            {
                for (int i = 0; i < grdExceptionEmployee.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdExceptionEmployee, (Session["HR_MEligibilityAndRecoveryRule_Employee"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule_Employee], pconst_grdExceptionEmployee_Edit, pconst_grdExceptionEmployee_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Employee"] = false;
            }
        }

        protected void grdExceptionEmployee_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdExceptionEmployee.DataSource = (DataSet)Session["HR_MEligibilityAndRecoveryRule_Employee"];
            }
        }

        protected void grdExceptionEmployee_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdExceptionEmployee_Row"] = e;

                GridEditableItem item = (GridEditableItem)e.Item;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdExceptionEmployee_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdExceptionEmployee_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdExceptionEmployee_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdExceptionEmployee_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdExceptionEmployee.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdExceptionEmployee_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdExceptionEmployee.ID);
                }
            }
        }

        protected void grdExceptionEmployee_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdExceptionEmployee, e, BL_Common.Common.Enum_SoftwareComponent.HR);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdExceptionEmployee, e);

                varModuleDetailID = Convert.ToInt32((item[pconst_grdExceptionEmployee_EligibilityAndRecoveryRuleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdExceptionEmployee_EligibilityAndRecoveryRuleID].Controls[0] as RadNumericTextBox).Text);

                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdExceptionEmployee_Language].FindControl("imgbtnLanguage");
                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdExceptionEmployee_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdExceptionEmployee_ItemsCount"] = grdExceptionEmployee.Items.Count;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdExceptionEmployee_ItemsCount"].ToString() + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee) + ")");

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdExceptionEmployee, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdExceptionEmployee_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdExceptionEmployee_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdExceptionEmployee, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox), (item[pconst_grdExceptionEmployee_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdExceptionEmployee, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox), (item[pconst_grdExceptionEmployee_Remark].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                //hdfFixedColumnText1.Value = pconst_grdSalaryHeadInformation_SalaryHeadCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                hdfFixedColumnText1.Value = pconst_grdExceptionEmployee_EmployeeCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdExceptionEmployee_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Employee(e);                
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MEligibilityAndRecoveryRule_Employee"] = null;
                Session["HR_MEligibilityAndRecoveryRule_Employee"] = (Session["HR_MEligibilityAndRecoveryRule_Employee_Original"] as DataSet).Copy();
                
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
                ViewState["SetReadOnlyColumn_Employee"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdExceptionEmployee.EditItems.Count != 0 || (grdExceptionEmployee.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }            
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varIndex)
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["HR_meligibilityandrecoveryrule_Screen_Initial_Information_Session"];

                if (varColumnUniqueName == pconst_grdExceptionEmployee_EmployeeID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 2;
                    rdmulpagedetails.SelectedIndex = 2;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExceptionEmployee, varIndex, pconst_grdExceptionEmployee_EmployeeCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExceptionEmployee, varIndex, pconst_grdExceptionEmployee_Employee, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdSalaryHeadInformation_SalaryHeadID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalaryHeadInformation, varIndex, pconst_grdSalaryHeadInformation_SalaryHeadCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalaryHeadInformation, varIndex, pconst_grdSalaryHeadInformation_SalaryHead, false);
                    }
                    
                }

                if (varColumnUniqueName == pconst_grdSalaryHeadInformation_RelationalOperationID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalaryHeadInformation, varIndex, pconst_grdSalaryHeadInformation_RelationalOperationID, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        private void Update_Single_Row_In_Dataset_Employee(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEligibilityAndRecoveryRule_Employee"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) 
                        {
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdExceptionEmployee_Delete] = false;
                                DataSet_Row[pconst_grdExceptionEmployee_ColIndex_EligibilityAndRecoveryRuleEmployeeID] = 0;
                                //DataSet_Row[pconst_grdExceptionEmployee_SRNO] = grdExceptionEmployee.Items.Count + 1;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["HR_MEligibilityAndRecoveryRule_Employee"] = SQL_MyDataSet_Detail_Information;
                                grdExceptionEmployee.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_Employee)) == true)
                                {
                                    DataSet_Row[pconst_grdExceptionEmployee_Edit] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdExceptionEmployee_Edit] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }
                                Session["HR_MEligibilityAndRecoveryRule_Employee"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdExceptionEmployee.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEligibilityAndRecoveryRule_Employee"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdExceptionEmployee_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdExceptionEmployee_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdExceptionEmployee_Delete].ToString()));
                    Session["HR_MEligibilityAndRecoveryRule_Employee"] = SQL_MyDataSet_Detail_Information;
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
            }
        }       

        #endregion

        #region SalaryHead Information Grid Code

        protected void grdSalaryHeadInformation_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_SalaryHeadInformation"]) == true)
            {
                for (int i = 0; i < grdSalaryHeadInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSalaryHeadInformation, (Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] as DataSet).Tables[pconstDataSet_Table_HR_meligibilityandrecoveryrule_SalaryHead], pconst_grdSalaryHeadInformation_Edit, pconst_grdSalaryHeadInformation_Delete, i);
                }
                ViewState["SetReadOnlyColumn_SalaryHeadInformation"] = false;
            }
        }

        protected void grdSalaryHeadInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalaryHeadInformation.DataSource = (DataSet)Session["HR_MEligibilityAndRecoveryRule_SalaryHead"];
            }
        }

        protected void grdSalaryHeadInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalaryHeadInformation_Row"] = e;

                GridEditableItem item = (GridEditableItem)e.Item;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHeadCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHeadCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalaryHead_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, ((e.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHeadCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalaryHeadInformation_SalaryHeadCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalaryHeadInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalaryHead_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, ((e.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalaryHeadInformation_SalaryHead.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalaryHeadInformation.ID);

                }
            }
        }

        protected void grdSalaryHeadInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalaryHeadInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalaryHeadInformation, e);

                (item[pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
                (item[pconst_grdSalaryHeadInformation_PercentageOfSalaryHeadValue].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value; //922337203685476.5807;

                varModuleDetailID = Convert.ToInt32((item[pconst_grdSalaryHeadInformation_EligibilityAndRecoveryRuleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdSalaryHeadInformation_EligibilityAndRecoveryRuleID].Controls[0] as RadNumericTextBox).Text);

                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdSalaryHeadInformation_Language].FindControl("imgbtnLanguage");
                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdSalaryHeadInformation_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdSalaryHeadInformation_ItemsCount"] = grdExceptionEmployee.Items.Count;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdSalaryHeadInformation_ItemsCount"].ToString() + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead) + ")");


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalaryHeadInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalaryHeadInformation_SalaryHeadCode].Controls[0] as TextBox), (item[pconst_grdExceptionEmployee_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalaryHeadInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox), (item[pconst_grdExceptionEmployee_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalaryHeadInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox), (item[pconst_grdExceptionEmployee_Remark].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdSalaryHeadInformation_SalaryHeadCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdSalaryHeadInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_SalaryHeadInformation(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] = null;
                Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] = (Session["HR_MEligibilityAndRecoveryRule_SalaryHead_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_SalaryHeadInformation"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdSalaryHeadInformation.EditItems.Count != 0 || (grdSalaryHeadInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Update_Single_Row_In_Dataset_SalaryHeadInformation(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEligibilityAndRecoveryRule_SalaryHead"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdSalaryHeadInformation_Delete] = false;
                                DataSet_Row[pconst_grdSalaryHeadInformation_ColIndex_EligibilityAndRecoveryRuleSalaryHeadID] = 0;
                                //DataSet_Row[pconst_grdExceptionEmployee_SRNO] = grdExceptionEmployee.Items.Count + 1;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] = SQL_MyDataSet_Detail_Information;
                                grdSalaryHeadInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.HR_MEligibilityAndRecoveryRule_SalaryHead)) == true)
                                {
                                    DataSet_Row[pconst_grdSalaryHeadInformation_Edit] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdSalaryHeadInformation_Edit] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }
                                Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSalaryHeadInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEligibilityAndRecoveryRule_SalaryHead"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSalaryHeadInformation_Delete].ToString()));
                    Session["HR_MEligibilityAndRecoveryRule_SalaryHead"] = SQL_MyDataSet_Detail_Information;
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
            }
        }
        
        protected void dsRelationalOperationID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRelationalOperationID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_relationaloperation, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, objLogin_Information.LoginLanguageID, true);
        }

        #endregion        

        #region btnrdwin // Search Component
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRuleCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentRuleID);
                                            varControlArrayList.Add(txtRuleCode);
                                            varControlArrayList.Add(txtRule);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfParentRuleID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRule);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPositionCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentPositionID);
                                            varControlArrayList.Add(txtPositionCode);
                                            varControlArrayList.Add(txtPosition);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfParentPositionID.Value != "")
                                            {
                                                DataRow row = null;
                                                Get_PositionRelatedData(row);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                            else
                                            {
                                                txtDepartmentCode.ReadOnly = false;
                                                txtJobCode.ReadOnly = false;
                                                imgbtnDepartmentCode.Enabled = true;
                                                imgbtnJobCode.Enabled = true;
                                                
                                                hdfDepartmentID.Value = "";
                                                txtDepartmentCode.Text = "";
                                                txtDepartment.Text = "";
                                                hdfJobID.Value = "";
                                                txtJobCode.Text = "";
                                                txtJob.Text = "";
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

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfJobID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemainingYearsOfService);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentID);
                                            varControlArrayList.Add(txtDepartmentCode);
                                            varControlArrayList.Add(txtDepartment);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfDepartmentID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProbationPeriodUnit);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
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
                                            if (hdfGradeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinimumAmount);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReasonforChangeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReasonforChangeUserDefineTypeID);
                                            varControlArrayList.Add(txtReasonforChangeCode);
                                            varControlArrayList.Add(txtReasonforChange);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfReasonforChangeUserDefineTypeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMaximumAmount);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonforChangeCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdExceptionEmployee.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdExceptionEmployee_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdExceptionEmployee_EmployeeCode)
                                            {

                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExceptionEmployee_EmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExceptionEmployee_EmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdExceptionEmployee_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExceptionEmployee, e1.Item.ItemIndex, pconst_grdExceptionEmployee_EmployeeCode, false);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExceptionEmployee, e1.Item.ItemIndex, pconst_grdExceptionEmployee_Employee, false);
                                                    }

                                                }
                                                else
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExceptionEmployee, e1.Item.ItemIndex, pconst_grdExceptionEmployee_Remark, false);
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdExceptionEmployee_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                    {
                                        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdSalaryHeadInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalaryHeadInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdSalaryHeadInformation_SalaryHeadCode)
                                            {

                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHeadID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHeadCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox);
                                                
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalaryHeadInformation, e1.Item.ItemIndex, pconst_grdSalaryHeadInformation_RelationalOperationID, false);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalaryHeadInformation, e1.Item.ItemIndex, pconst_grdSalaryHeadInformation_SalaryHeadCode, false);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalaryHeadInformation, e1.Item.ItemIndex, pconst_grdSalaryHeadInformation_SalaryHead, false);
                                                    }
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdSalaryHeadInformation_Row"] = null;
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdExceptionEmployee_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdExceptionEmployee_EmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdExceptionEmployee_Employee].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalaryHeadInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtSalaryHead_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHeadCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSalaryHead_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalaryHeadInformation_SalaryHead].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        #endregion
    }
}
