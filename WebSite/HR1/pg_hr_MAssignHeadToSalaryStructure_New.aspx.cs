using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using MetaCube;
using System.Collections;
using Telerik.Web.UI;
using AjaxControlToolkit;
using DentaSoft;

namespace HR
{
    public partial class pg_hr_MAssignHeadToSalaryStructure_New : System.Web.UI.Page

    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MAssignHeadToSalaryStructure = 0;

        const string pconst_grdSalaryHeadEarningInformation_Select = "Select";
        const string pconst_grdSalaryHeadEarningInformation_Select_Old = "Select_Old";
        const string pconst_grdSalaryHeadEarningInformation_AssignHeadToSalaryStructure_EarningID = "AssignHeadToSalaryStructure_EarningID";
        const string pconst_grdSalaryHeadEarningInformation_AssignHeadToSalaryStructureID = "AssignHeadToSalaryStructureID";
        const string pconst_grdSalaryHeadEarningInformation_SalaryHeadID = "SalaryHeadID";
        const string pconst_grdSalaryHeadEarningInformation_SalaryHeadCode = "SalaryHeadCode";
        const string pconst_grdSalaryHeadEarningInformation_SalaryHead = "SalaryHead";
        const string pconst_grdSalaryHeadEarningInformation_Createdby = "Createdby";
        const string pconst_grdSalaryHeadEarningInformation_CreationDate = "CreationDate";
        const string pconst_grdSalaryHeadEarningInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSalaryHeadEarningInformation_ModificationDate = "ModificationDate";

        const int pconst_grdSalaryHeadEarningInformation_ColIndex_Select = 0;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_AssignHeadToSalaryStructure_EarningID = 1;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_AssignHeadToSalaryStructureID = 2;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_SalaryHeadID = 3;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_SalaryHeadCode = 4;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_SalaryHead = 5;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_Createdby = 6;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_CreationDate = 7;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_ModifyBy = 8;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_ModificationDate = 9;

        const string pconst_grdSalaryHeadDeductionInformation_Select = "Select";
        const string pconst_grdSalaryHeadDeductionInformation_Select_Old = "Select_Old";
        const string pconst_grdSalaryHeadDeductionInformation_AssignHeadToSalaryStructure_DeductionID = "AssignHeadToSalaryStructure_DeductionID";
        const string pconst_grdSalaryHeadDeductionInformation_AssignHeadToSalaryStructureID = "AssignHeadToSalaryStructureID";
        const string pconst_grdSalaryHeadDeductionInformation_SalaryHeadID = "SalaryHeadID";
        const string pconst_grdSalaryHeadDeductionInformation_SalaryHeadCode = "SalaryHeadCode";
        const string pconst_grdSalaryHeadDeductionInformation_SalaryHead = "SalaryHead";
        const string pconst_grdSalaryHeadDeductionInformation_Createdby = "Createdby";
        const string pconst_grdSalaryHeadDeductionInformation_CreationDate = "CreationDate";
        const string pconst_grdSalaryHeadDeductionInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSalaryHeadDeductionInformation_ModificationDate = "ModificationDate";

        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_Select = 0;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_AssignHeadToSalaryStructure_DeductionID = 1;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_AssignHeadToSalaryStructure_AssignHeadToSalaryStructureID = 2;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_SalaryHeadID = 3;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_SalaryHeadCode = 4;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_SalaryHead = 5;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_Createdby = 6;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_CreationDate = 7;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_ModifyBy = 8;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_ModificationDate = 9;



        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCode.ErrorMessage = (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                ///rqfNewEffectiveFrom.ErrorMessage = (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] == null ? null : (ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] == null ? null : (ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((bool)(ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false || (bool)(ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true)
                    {
                        ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }
                }

                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
                {
                    ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (((bool)(ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                        {
                            //if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNewEffectiveFrom.Text)).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFrom.Text)).Date)
                            if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFrom.Text)).Date)
                            {
                                ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNewEffectiveFrom.Text)).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
                            else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
                            {
                                ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            //if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Versioned))
                            //{
                            //    if (txtNewEffectiveFrom.Text == txtEffectiveFrom.Text)
                            //    {
                            //        ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //}
                        }
                        else
                        {
                            if (Convert.ToBoolean((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                            {
                                if (Check_For_Change() == true)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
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
                    }
                    else
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFrom.Text)).Date)
                        {
                            ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
                        {
                            ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure), Convert.ToInt32(ViewState["SalaryStructureID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] = SQL_MyDataSet_MultiLanguage_Information;

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbVersionno.SelectedValue = varVersionno.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbVersionno.SelectedValue;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //*** Screen wise changes
                ViewState["SalaryStructureID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["SalaryStructureID"].ToString();

                hdfSalaryStructureID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["SalaryStructureID"].ToString();
                hdfParentSalaryStructureID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["ParentSalaryStructureID"].ToString();
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["Description"].ToString();

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["VersionNo"].ToString();

                txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["EffectiveFrom"])).ToShortDateString());
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["EffectiveFrom"] == DBNull.Value)
                {
                    //txtNewEffectiveFrom.Text = "";
                    dtpNewEffectiveFrom.SelectedDate = null;
                }
                else
                {
                    //txtNewEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["EffectiveFrom"]).ToShortDateString());
                    dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["EffectiveFrom"]);
                    // Set_Calendar_Property(txtNewEffectiveFrom, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]));
                }

                chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                Set_Grid_Value_From_Earning_DataSet(Convert.ToInt32(ViewState["SalaryStructureID"]), false);
                Set_Grid_Value_From_Deduction_DataSet(Convert.ToInt32(ViewState["SalaryStructureID"]), false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] = null;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["ModificationDate"].ToString());
                lblActivatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ActivatedBy"].ToString();
                lblActivationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ActivationDate"].ToString());

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString());
                    lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString());
                }
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (varRowCounter + 1).ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (varRowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ParentSalaryStructureID"] = Convert.ToInt32(hdfParentSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentSalaryStructureID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryStructureID"] = Convert.ToInt32(Convert.ToString(ViewState["SalaryStructureID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Convert.ToString(ViewState["SalaryStructureID"]));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["VersionNo"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["SalaryStructureID"] = 0;
                ViewState["ParentSalaryStructureID"] = 0;

                hdfSalaryStructureID.Value = "";
                hdfParentSalaryStructureID.Value = "";

                txtCode.Text = "";
                txtDescription.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                cmbVersionno.Items.Clear();
                cmbVersionno.SelectedValue = "";

                txtEffectiveFrom.Text = "";
                //txtNewEffectiveFrom.Text = "";
                dtpNewEffectiveFrom.SelectedDate = null;
                chkDeactivate.Checked = false;
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblActivatedBy.Text = "";
                lblActivationDate.Text = "";
                //Set_Calendar_Property(txtNewEffectiveFrom, objLogin_Information.ServerDate);
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] = null;

                Set_Grid_Value_From_Deduction_DataSet(Convert.ToInt32(ViewState["SalaryStructureID"]), false);
                Set_Grid_Value_From_Earning_DataSet(Convert.ToInt32(ViewState["SalaryStructureID"]), false);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_MAssignHeadToSalaryStructure_DataAdapter"] = null;
                ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        #endregion

        #region Search_Detail_Earning_Information //Grid New MinimumQuantity

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Earning_Information(int varAssignHeadToSalaryStructureID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalaryHeadEarningInformation);
                    ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MAssignHeadToSalaryStructureEarning_Detail_Origin"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MAssignHeadToSalaryStructure_Search_Earning_Detail_Information(varAssignHeadToSalaryStructureID);

                    ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MAssignHeadToSalaryStructureEarning_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Search_Detail_Deduction_Information //Grid New MinimumQuantity

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Deduction_Information(int varAssignHeadToSalaryStructureID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalaryHeadDeductionInformation);
                    ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MAssignHeadToSalaryStructureDeduction_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MAssignHeadToSalaryStructure_Search_Deduction_Detail_Information(varAssignHeadToSalaryStructureID);

                    ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MAssignHeadToSalaryStructureDeduction_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_Earning_DataSet(int varAssignHeadToSalaryStructureID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Earning_Information(varAssignHeadToSalaryStructureID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalaryHeadEarningInformation.DataSource = (DataSet)ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"];
                    grdSalaryHeadEarningInformation.DataBind();
                    ViewState["AssignHeadToSalaryStructureEarning_Edit_Row"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_Deduction_DataSet(int varAssignHeadToSalaryStructureID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Deduction_Information(varAssignHeadToSalaryStructureID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalaryHeadDeductionInformation.DataSource = (DataSet)ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"];
                    grdSalaryHeadDeductionInformation.DataBind();
                    ViewState["AssignHeadToSalaryStructureDeduction_Edit_Row"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// /////
        /// 
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                    // SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure);
                    ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMAssignHeadSalaryStructure);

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
                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SalaryStructureID"] = 0;

                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Fill_Combo();

                    Set_Grid_Value_From_Earning_DataSet(Convert.ToInt32(ViewState["SalaryStructureID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalaryStructureID"]), false);
                    Set_Grid_Value_From_Deduction_DataSet(Convert.ToInt32(ViewState["SalaryStructureID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalaryStructureID"]), false);
                    Set_Screen_Default_Information();

                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, objLogin_Information.LoginLanguageID, true);
        }

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //dtpNewEffectiveFrom.SelectedDate.ToString() = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objLogin_Information.ServerDate.ToShortDateString());
            //dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime(objLogin_Information.ServerDate.ToShortDateString());
            // dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[varRowCounter]["EffectiveFrom"]);
            // Set_Calendar_Property(txtNewEffectiveFrom, objLogin_Information.ServerDate);

        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryStructure, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }
        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromActivated, out int varAssignHeadToSalryStructureID, out string varSalaryStructureCode)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varAssignHeadToSalryStructureID = 0;
            int varError_Number = 0;
            varSalaryStructureCode = "";
            int varOutPutParentSalaryStructureID = 0;

            try
            {
                varError_Number = objWS_HR.HR_MAssignHeadToSalaryStructure_New_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked,
                    Convert.ToInt32(hdfParentSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentSalaryStructureID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())), objLogin_Information.NullDate, (bool)ViewState["AutomaticNumberingSystem"],
                    (ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"] as DataSet),
                    (ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"] as DataSet),
                    varFromAmendment, varFromActivated,
                    (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] as DataSet == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] as DataSet)),
                    out varSalaryStructureCode, out varAssignHeadToSalryStructureID, out varOutPutParentSalaryStructureID);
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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varSalaryStructureCode;
                    }
                }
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
                }
            }

            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varError_Number = 0;
            try
            {
                varError_Number = objWS_HR.HR_MAssignHeadToSalaryStructure_New_Update(Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToInt32(hdfParentSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentSalaryStructureID.Value),
                txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue),
                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())), objLogin_Information.NullDate,
                (bool)ViewState["AutomaticNumberingSystem"],
                varFromActivated, (ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"] as DataSet),
                (ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"] as DataSet),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure)] as DataSet)));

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

                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                        Set_Control_Value_From_DataSet((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                    }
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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, Convert.ToInt32(ViewState["SalaryStructureID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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


        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion


        #region Code_For_Activate

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                DataSet SQL_MyDataSet_Deduction_Detail_Information = new DataSet();
                DataSet SQL_MyDataSet_Earning_Detail_Information = new DataSet();
                bool varCheckForEarning = false;
                bool varCheckForDeduction = false;

                SQL_MyDataSet_Deduction_Detail_Information = (DataSet)ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"];
                SQL_MyDataSet_Earning_Detail_Information = (DataSet)ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"];

                for (int i = 0; i < SQL_MyDataSet_Deduction_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (
                            Convert.ToBoolean(SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadDeductionInformation_Select]) != Convert.ToBoolean(SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadDeductionInformation_Select_Old])
                       )
                    {
                        varCheckForDeduction = true;
                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Earning_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (
                            Convert.ToBoolean(SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadEarningInformation_Select]) != Convert.ToBoolean(SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadEarningInformation_Select_Old])
                       )
                    {
                        varCheckForEarning = true;
                    }
                }

                if
                (
                    varCheckForEarning == true || varCheckForDeduction == true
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


        protected void cmbVersionno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_HR.HR_MAssignHeadToSalaryStructure_New_Search(
                         0, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, Convert.ToByte(cmbVersionno.SelectedValue),
                         true, false, true, objLogin_Information.NullDate,
                        objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;
                        btnSave_Top.Enabled = false;
                        btnSaveAndActivate_Top.Enabled = false;
                        //btnDelete.Enabled = false;
                        //btnDelete_Top.Enabled = false;
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
        }

        #endregion

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MAssignHeadToSalaryStructure_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Version_Combo(Convert.ToByte((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                        Set_Control_Value_From_DataSet((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    Set_Screen_Default_Information();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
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
                try
                {

                    Sql_MyDataSet = (DataSet)ViewState["HR_MAssignHeadToSalaryStructure_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count;
                    int varDeletedAssignHeadToSalaryStructureID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryStructureID"];
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_HR.HR_MAssignHeadToSalaryStructure_New_Delete(varDeletedAssignHeadToSalaryStructureID);
                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;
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
                                    SearchResult = objWS_HR.HR_MAssignHeadToSalaryStructure_New_Search(0, "", "", 0, 0, false, false, true, objLogin_Information.NullDate, objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);
                                    ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;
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
                //*** Screen wise changes for parameter
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.HR_MAssignHeadToSalaryStructure_New_Search(0, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, false, false, true, objLogin_Information.NullDate, objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_MAssignHeadToSalaryStructure_New_Search(0, txtCode.Text.Trim(), txtDescription.Text.Trim(),
                        Convert.ToByte(cmbStatus.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), false, chkDeactivate.Checked, true, Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()))),
                        objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                Set_Grid_Value_From_Earning_DataSet(Convert.ToInt32(ViewState["SalaryStructureID"]), false);
                Set_Grid_Value_From_Deduction_DataSet(Convert.ToInt32(ViewState["SalaryStructureID"]), false);
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;
                    Session["HR_MAssignHeadToSalaryStructure_DataAdapter"] = SQL_MyDataAdapter;
                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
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

        #region Version_Record

        protected int Version_Record(object sender, bool varFromActivated)
        {
            int varAssignHeadToSalaryStructureID = 0;
            string varSalaryStructureCode = "";
            int varError_Number = 0;
            try
            {
                if ((Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true))
                {
                    varError_Number = Insert_Record(true, varFromActivated, out varAssignHeadToSalaryStructureID, out varSalaryStructureCode);
                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["SalaryStructureID"] = varAssignHeadToSalaryStructureID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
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
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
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

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varAssignHeadToSalaryStructureID = 0;
                        string varSalaryStructureCode = "";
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
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, false, out varAssignHeadToSalaryStructureID, out varSalaryStructureCode);
                                    }
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                                {
                                    Update_Record(sender, true);
                                    if (varError_Number == 0)
                                    {
                                        //lblMessage.Text = (ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                                        }
                                    }
                                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                    {
                                        Version_Record(sender, false);
                                    }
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
                else
                {
                    ajxmngr.Alert((ViewState["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                }
            }
        }

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                    {
                        int varError_Number = 0;
                        string varSalaryStructureCode = "";
                        int varAssignHeadToSalaryStructureID = 0;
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
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, true, out varAssignHeadToSalaryStructureID, out varSalaryStructureCode);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Successful]["Description"].ToString() + varSalaryStructureCode;
                                    }
                                    else
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString();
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
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString();
                                    }
                                }
                                break;
                        }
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
            }
        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure) + ",'" + ViewState["SalaryStructureID"].ToString() + "',0,0,true,0)", true);
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Version_Combo(Convert.ToByte((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Version_Combo(Convert.ToByte((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_MAssignHeadToSalaryStructure_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Version_Combo(Convert.ToByte((ViewState["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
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
                //Exit
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalaryStructureID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSalaryStructureID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

            hdfSalaryStructureID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void grdSalaryHeadDeductionInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalaryHeadDeductionInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalaryHeadDeductionInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdSalaryHeadDeductionInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSalaryHeadDeductionInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdSalaryHeadDeductionInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdSalaryHeadDeductionInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdSalaryHeadDeductionInformation, pconst_grdSalaryHeadDeductionInformation_CreationDate, pconst_grdSalaryHeadDeductionInformation_ModificationDate);

            }
        }

        protected void grdSalaryHeadDeductionInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalaryHeadDeductionInformation.DataSource = (DataSet)ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"];
            }
        }

        protected void grdSalaryHeadDeductionInformation_PreRender(object source, EventArgs e)
        {

            if (Convert.ToBoolean(ViewState["AssignHeadToSalaryStructureDeduction_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdSalaryHeadDeductionInformation.Items.Count; i++)
                {
                    grdSalaryHeadDeductionInformation.Items[i].Edit = true;
                }
                grdSalaryHeadDeductionInformation.Rebind();
                ViewState["AssignHeadToSalaryStructureDeduction_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdSalaryHeadDeductionInformation, pconst_grdSalaryHeadDeductionInformation_CreationDate, pconst_grdSalaryHeadDeductionInformation_ModificationDate);
        }

        protected void grdSalaryHeadDeductionInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdSalaryHeadDeductionInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSalaryHeadDeductionInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdSalaryHeadDeductionInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdSalaryHeadEarningInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalaryHeadEarningInformation_Row"] = e;
            }
        }

        protected void grdSalaryHeadEarningInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalaryHeadEarningInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalaryHeadEarningInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdSalaryHeadEarningInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSalaryHeadEarningInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdSalaryHeadEarningInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdSalaryHeadEarningInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

               // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdSalaryHeadEarningInformation, pconst_grdSalaryHeadEarningInformation_CreationDate, pconst_grdSalaryHeadEarningInformation_ModificationDate);

            }
        }

        protected void grdSalaryHeadEarningInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalaryHeadEarningInformation.DataSource = (DataSet)ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"];
            }
        }

        protected void grdSalaryHeadEarningInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Deduction_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Earning_Detail_Information = new DataSet();
            bool varCheckForEarning = false;
            bool varCheckForDeduction = false;
            try
            {
                SQL_MyDataSet_Deduction_Detail_Information = (DataSet)ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"];
                SQL_MyDataSet_Earning_Detail_Information = (DataSet)ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"];

                for (int i = 0; i < grdSalaryHeadDeductionInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Deduction_Detail_Information.Tables[0].Rows[i][pconst_grdSalaryHeadDeductionInformation_Select] = (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    if ((grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                    {
                        SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadDeductionInformation_Select] = true;
                        SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadID] = (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text;
                        SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadCode] = (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadCode].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadCode].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadDeductionInformation_SalaryHead] = (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHead].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHead].Controls[0] as TextBox).Text;
                        varCheckForDeduction = true;
                    }
                }

                for (int i = 0; i < grdSalaryHeadEarningInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Earning_Detail_Information.Tables[0].Rows[i][pconst_grdSalaryHeadEarningInformation_Select] = (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    if ((grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                    {
                        SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadEarningInformation_Select] = true;
                        SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadID] = (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text;
                        SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadCode] = (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadCode].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadCode].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[i][pconst_grdSalaryHeadEarningInformation_SalaryHead] = (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHead].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHead].Controls[0] as TextBox).Text;
                        varCheckForEarning = true;
                    }
                }
                ViewState["HR_MAssignHeadToSalaryStructureEarning_Detail"] = SQL_MyDataSet_Earning_Detail_Information;
                ViewState["HR_MAssignHeadToSalaryStructureDeduction_Detail"] = SQL_MyDataSet_Deduction_Detail_Information;
                if (varCheckForEarning == false && varCheckForDeduction == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Earning_Detail_Information = null;
            }
        }

        #endregion

        protected void grdSalaryHeadEarningInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSalaryHeadEarningInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdSalaryHeadEarningInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        protected void grdSalaryHeadEarningInformation_PreRender(object source, EventArgs e)
        {

            if (Convert.ToBoolean(ViewState["AssignHeadToSalaryStructureEarning_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdSalaryHeadEarningInformation.Items.Count; i++)
                {
                    grdSalaryHeadEarningInformation.Items[i].Edit = true;
                }
                grdSalaryHeadEarningInformation.Rebind();
                ViewState["AssignHeadToSalaryStructureEarning_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdSalaryHeadEarningInformation, pconst_grdSalaryHeadEarningInformation_CreationDate, pconst_grdSalaryHeadEarningInformation_ModificationDate);

        }

        protected void imgbtnCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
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
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    //Set_Calendar_Property(sender, varSelectedDate);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //protected void calNewEffectiveFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceNewEffectiveFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calNewEffectiveFrom.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtNewEffectiveFrom.ID)
        //    {
        //        calNewEffectiveFrom.VisibleDate = varDate;
        //        calNewEffectiveFrom.SelectedDate = varDate;
        //    }


        //}
    }
}
