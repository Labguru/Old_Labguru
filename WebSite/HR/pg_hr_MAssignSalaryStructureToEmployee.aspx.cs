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
using DentaSoft;

namespace HR
{
    public partial class pg_hr_MAssignSalaryStructureToEmployee : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee = 0;

        const string pconst_grdSalaryHeadEarningInformation_EmployeeID = "EmployeeID";
        const string pconst_grdSalaryHeadEarningInformation_SalaryHeadID = "SalaryHeadID";
        const string pconst_grdSalaryHeadEarningInformation_SalaryHeadCode = "SalaryHeadCode";
        const string pconst_grdSalaryHeadEarningInformation_SalaryHead = "SalaryHead";
        const string pconst_grdSalaryHeadEarningInformation_Amount = "Amount";
        const string pconst_grdSalaryHeadEarningInformation_Createdby = "Createdby";
        const string pconst_grdSalaryHeadEarningInformation_CreationDate = "CreationDate";
        const string pconst_grdSalaryHeadEarningInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSalaryHeadEarningInformation_ModificationDate = "ModificationDate";
        const string pconst_grdSalaryHeadEarningInformation_Amount_Old = "Amount_Old";

        const int pconst_grdSalaryHeadEarningInformation_ColIndex_EmployeeID = 0;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_SalaryHeadID = 1;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_SalaryHeadCode = 2;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_SalaryHead = 3;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_Amount = 4;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_Createdby = 5;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_CreationDate = 6;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_ModifyBy = 7;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_ModificationDate = 8;
        const int pconst_grdSalaryHeadEarningInformation_ColIndex_Amount_Old = 9;

        const string pconst_grdSalaryHeadDeductionInformation_EmployeeID = "EmployeeID";
        const string pconst_grdSalaryHeadDeductionInformation_SalaryHeadID = "SalaryHeadID";
        const string pconst_grdSalaryHeadDeductionInformation_SalaryHeadCode = "SalaryHeadCode";
        const string pconst_grdSalaryHeadDeductionInformation_SalaryHead = "SalaryHead";
        const string pconst_grdSalaryHeadDeductionInformation_Amount = "Amount";
        const string pconst_grdSalaryHeadDeductionInformation_Createdby = "Createdby";
        const string pconst_grdSalaryHeadDeductionInformation_CreationDate = "CreationDate";
        const string pconst_grdSalaryHeadDeductionInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSalaryHeadDeductionInformation_ModificationDate = "ModificationDate";
        const string pconst_grdSalaryHeadDeductionInformation_Amount_Old = "Amount_Old";

        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_EmployeeID = 0;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_SalaryHeadID = 1;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_SalaryHeadCode = 2;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_SalaryHead = 3;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_Amount = 4;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_Createdby = 5;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_CreationDate = 6;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_ModifyBy = 7;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_ModificationDate = 8;
        const int pconst_grdSalaryHeadDeductionInformation_ColIndex_Amount_Old = 9;

        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvEmployeeCode.ErrorMessage = (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSalaryStructureCode.ErrorMessage = (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqftxtNewEffectiveFrom.ErrorMessage = (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] == null ? null : (Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] == null ? null : (Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, false);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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

            DataSet SQL_MyDataSet_Earning_Detail_Information;
            SQL_MyDataSet_Earning_Detail_Information = (Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"] as DataSet);

            DataSet SQL_MyDataSet_Deduction_Detail_Information;
            SQL_MyDataSet_Deduction_Detail_Information = (Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"] as DataSet);


            //bool varOutputState = true;

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date != objLogin_Information.ServerDate.Date)
                {
                    ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,dtpNewEffectiveFrom  );
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEffectiveFrom.Text)).Date)                        
                        {
                            ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date != objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Versioned))
                        //{
                        //    if (txtNewEffectiveFrom.Text == txtEffectiveFrom.Text)
                        //    {
                        //        ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}

                        //if (cmbVersionno.Items.Count > 0)
                        //{
                        //    if (BL_Common.Form_Common_Method.Check_EffectiveFrom_Clash((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, Convert.ToDateTime(txtNewEffectiveFrom.Text), 0, out varOutputState) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        //    {
                        //        if (varOutputState == true)
                        //        {
                        //            ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //        }
                        //        else
                        //        {
                        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryStructureCode);
                        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //        }
                        //    }
                        //}
                        //if (Convert.ToBoolean((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                        //{
                        //    if (Convert.ToInt32(ViewState["SalaryStructureID"]) == Convert.ToInt32(hdfSalaryStructureID.Value))
                        //    {
                        //        if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                        //        {
                        //            ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryStructureCode);
                        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //        }
                        //    }
                        //}
                        //else
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Privilege_Fail_Update]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}


                        //if (Convert.ToDateTime(txtNewEffectiveFrom.Text).ToShortDateString() != Convert.ToDateTime(objLogin_Information.ServerDate).ToShortDateString())
                        //{
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                        //    ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }
                    else
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() )).Date <= Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEffectiveFrom.Text)).Date)
                        {
                            ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom );
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())).Date != objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    // FOR SALARY HEAD EARNING
                    for (int i = 0; i < SQL_MyDataSet_Earning_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Earning_Detail_Information.Tables[0].Rows[i][pconst_grdSalaryHeadEarningInformation_Amount]) == 0)
                        {
                            ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSalaryHeadEarningInformation, i, pconst_grdSalaryHeadEarningInformation_Amount);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }


                     //FOR SALARY HEAD DEDUCTION
                    for (int i = 0; i < SQL_MyDataSet_Deduction_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Deduction_Detail_Information.Tables[0].Rows[i][pconst_grdSalaryHeadDeductionInformation_Amount]) == 0)
                        {
                            ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSalaryHeadDeductionInformation, i, pconst_grdSalaryHeadDeductionInformation_Amount);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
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
                ViewState["EmployeeID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EmployeeID"].ToString();

                hdfEmployeeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EmployeeID"].ToString();
                txtEmployeeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EmployeeCode"].ToString();
                txtEmployeeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["Employee"].ToString();

                hdfSalaryStructureID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["SalaryStructureID"].ToString();
                ViewState["SalaryStructureID"] = hdfSalaryStructureID.Value;
                txtSalaryStructureCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["SalaryStructureCode"].ToString();
                txtSalaryStructure.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["SalaryStructure"].ToString();

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["VersionNo"].ToString();

                ViewState["VersionNo"] = cmbVersionno.SelectedValue;

                txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EffectiveFrom"]).ToShortDateString());
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EffectiveFrom"] == DBNull.Value)
                {
                    //txtNewEffectiveFrom.Text = "";
                    dtpNewEffectiveFrom.SelectedDate = null;
                 //   Set_Calendar_Property(txtNewEffectiveFrom, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EffectiveFrom"]);
                   // txtNewEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EffectiveFrom"]).ToShortDateString());
                   // Set_Calendar_Property(txtNewEffectiveFrom, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EffectiveFrom"]));
                }

                Set_Grid_Value_From_Earning_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), false);
                Set_Grid_Value_From_Deduction_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), false);

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["ModificationDate"].ToString());
                lblActivatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["ActivatedBy"].ToString();
                lblActivationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["ActivationDate"].ToString());

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count.ToString());
                    lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count.ToString());
                }
                

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
                Sql_MyDataSet = (Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["EmployeeID"] = Convert.ToInt32(ViewState["EmployeeID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["SalaryStructureID"] = Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["SalaryStructureCode"] = txtSalaryStructureCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["SalaryStructure"] = txtSalaryStructure.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() ));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["VersionNo"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MAssignSalaryStructureToEmployee_DataSet"] = Sql_MyDataSet;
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
                ViewState["EmployeeID"] = 0;
                ViewState["SalaryStructureID"] = 0;
                ViewState["VersionNo"] = 0;
                ViewState["UpdateReferenceData"] = false;

                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";

                hdfSalaryStructureID.Value = "";
                txtSalaryStructureCode.Text = "";
                txtSalaryStructure.Text = "";

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                cmbVersionno.Items.Clear();
                cmbVersionno.SelectedValue = "";

                txtEffectiveFrom.Text = "";
                //txtNewEffectiveFrom.Text = "";
                dtpNewEffectiveFrom.SelectedDate = null;
                //*** Screen wise changes
                //Set_Calendar_Property(txtNewEffectiveFrom, objLogin_Information.ServerDate);
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblActivatedBy.Text = "";
                lblActivationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                Set_Grid_Value_From_Earning_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), true);
                Set_Grid_Value_From_Deduction_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), true);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_MAssignSalaryStructureToEmployee_DataAdapter"] = null;
                Session["HR_MAssignSalaryStructureToEmployee_DataSet"] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        #endregion

        #region Search_Detail_Earning_Information //Grid New MinimumQuantity

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Earning_Information(int varEmployeeID, int varSalaryStructureID, byte varVersionNo, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalaryHeadEarningInformation);
                    Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail_Origin"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MAssignSalaryStructureToEmployee_Search_Earning_Detail_Information(varEmployeeID, varSalaryStructureID, varVersionNo);

                    Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Deduction_Information(int varEmployeeID, int varSalaryStructureID, byte varVersionNo, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalaryHeadDeductionInformation);
                    Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MAssignSalaryStructureToEmployee_Search_Deduction_Detail_Information(varEmployeeID, varSalaryStructureID, varVersionNo);

                    Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_Earning_DataSet(int varEmployeeID, int varSalaryStructureID, byte varVersionNo, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Earning_Information(varEmployeeID, varSalaryStructureID, varVersionNo, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalaryHeadEarningInformation.DataSource = (DataSet)Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"];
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

        private void Set_Grid_Value_From_Deduction_DataSet(int varEmployeeID, int varSalaryStructureID, byte varVersionNo, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Deduction_Information(varEmployeeID, varSalaryStructureID, varVersionNo, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalaryHeadDeductionInformation.DataSource = (DataSet)Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"];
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

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                    // 
                    //SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee);
                    Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMAssignHeadSalaryStructure);
                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["EmployeeID"] = 0;
                    ViewState["SalaryStructureID"] = 0;
                    ViewState["VersionNo"] = 0;

                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    Fill_Combo();

                    Set_Grid_Value_From_Earning_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), true);
                    Set_Grid_Value_From_Deduction_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), true);

                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, objLogin_Information.LoginLanguageID, true);
        }

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
           // txtNewEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, objLogin_Information.ServerDate.ToShortDateString());
            dtpNewEffectiveFrom.SelectedDate= Convert.ToDateTime(  objLogin_Information.ServerDate);
         //   dtpNewEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[varRowCounter]["EffectiveFrom"]);
            //Set_Calendar_Property(txtNewEffectiveFrom, objLogin_Information.ServerDate);
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployeeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, txtSalaryStructureCode, txtSalaryStructureCode.ID, imgbtnSalaryStructureCode.ID, "", 0, "");
        }
        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromActivated)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;

            try
            {
                varError_Number = objWS_HR.HR_MAssignSalaryStructureToEmployee_Insert(
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() )), objLogin_Information.NullDate,
                    (Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"] as DataSet),
                    (Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"] as DataSet),
                    varFromAmendment, varFromActivated, Convert.ToBoolean(ViewState["UpdateReferenceData"]),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));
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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                varError_Number = objWS_HR.HR_MAssignSalaryStructureToEmployee_Update(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value),
                Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue),
                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() )), objLogin_Information.NullDate, varFromActivated, Convert.ToBoolean(ViewState["UpdateReferenceData"]),
                (Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"] as DataSet),
                (Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"] as DataSet),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));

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
                        Set_Control_Value_From_DataSet((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, Convert.ToInt32(ViewState["EmployeeID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter].Delete();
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
                //bool varCheckForDeduction = false;

                SQL_MyDataSet_Deduction_Detail_Information = (DataSet)Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"];
                SQL_MyDataSet_Earning_Detail_Information = (DataSet)Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"];

                if (Convert.ToInt32((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["SalaryStructureID"]) != Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value))
                {
                    varCheckForEarning = true;
                }

                for (int i = 0; i < SQL_MyDataSet_Deduction_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (
                            Convert.ToDecimal(SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadDeductionInformation_Amount]) != Convert.ToDecimal(SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadDeductionInformation_Amount_Old])
                       )
                    {
                        varCheckForEarning = true;
                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Earning_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (
                            Convert.ToDecimal(SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadEarningInformation_Amount]) != Convert.ToDecimal(SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadEarningInformation_Amount_Old])
                       )
                    {
                        varCheckForEarning = true;
                    }
                }

                if
                (
                    varCheckForEarning == true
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
            ViewState["VersionNo"] = cmbVersionno.SelectedValue;
            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                    SearchResult = objWS_HR.HR_MAssignSalaryStructureToEmployee_Search(
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), 0, 0, Convert.ToByte(cmbVersionno.SelectedValue), true,
                        objLogin_Information.NullDate,
                        objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        #region Version_Record

        protected int Version_Record(object sender, bool varFromActivated)
        {

            int varError_Number = 0;
            int varError_Number2 = 0;

            try
            {
                if ((bool)ViewState["UpdateReferenceData"] == true)
                {
                    varError_Number = Insert_Record(true, varFromActivated);


                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                    Set_Version_Record(sender, varFromActivated, varError_Number, out varError_Number2);

                    ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                }
                else if ((Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true))
                {
                    varError_Number = Insert_Record(true, varFromActivated);

                    //$$$ If amendment is sucessful


                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                    Set_Version_Record(sender, varFromActivated, varError_Number, out varError_Number2);

                    ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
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

            return varError_Number;
        }

        protected int Set_Version_Record(object sender, bool varFromActivated, int varErrNo1, out int varErrNo2)
        {
            varErrNo2 = 0;
            if (varErrNo1 == 0)
            {

                if (Update_Into_DataSet() == true)
                {
                    Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                    Set_Control_Value_From_DataSet((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    ViewState["StatusID"] = varFromActivated ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);

                    if (varFromActivated)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activated_Created_Successfully]["Description"].ToString();
                    }
                    else
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)).ToString();
                        lblMessage.Text = "Version Created Successfully.";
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
                if (varErrNo1 == BL_Common.Common.Const_Unique_Key_Violation)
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
            return varErrNo2;
        }

        #endregion

        #region Operation Button

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        //int varEmployeeID = 0;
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
                                        varError_Number = Insert_Record(false, false);
                                    }
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                                {
                                    Update_Record(sender, true);
                                    if (varError_Number == 0)
                                    {
                                        //lblMessage.Text = (Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryStructureCode);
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
            }
        }

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        //int varEmployeeID = 0;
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
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString();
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
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString();
                                    }
                                }
                                break;
                        }
                    }
                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MAssignSalaryStructureToEmployee_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MAssignSalaryStructureToEmployee_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Version_Combo(Convert.ToByte((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                        Set_Control_Value_From_DataSet((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    objWS_HR = new WS_MetaCube.WS_HR();
            //    int varError_Number = 0;
            //    DataSet Sql_MyDataSet = new DataSet();
            //    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //    try
            //    {

            //        Sql_MyDataSet = (DataSet)Session["HR_MAssignSalaryStructureToEmployee_DataSet"];
            //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count;
            //        int varDeletedEmployeeID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["EmployeeID"];
            //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //        {
            //            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //            //$$$ If delete from dataset is successful
            //            if (Delete_From_DataSet(Sql_MyDataSet))
            //            {
            //                //*** Screen wise changes for parameter
            //                varError_Number = objWS_HR.HR_MAssignSalaryStructureToEmployee_Delete(varDeletedEmployeeID);
            //                //$$$ If delete from database is successful
            //                if (varError_Number == 0)
            //                {
            //                    Sql_MyDataSet.AcceptChanges();
            //                    Session["HR_MAssignSalaryStructureToEmployee_DataSet"] = Sql_MyDataSet;
            //                    //$$$ If only one record was present and that was deleted suceessfully.
            //                    if (cmbVersionno.Items.Count == 0)
            //                    {
            //                        if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                        {
            //                            Clear_Page_Control();
            //                            Set_Operation_Button();
            //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                        }
            //                        else
            //                        {
            //                            //$$$ If last record was deleted and that was deleted suceessfully.
            //                            if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                            {
            //                                ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                            }
            //                            Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
            //                            Set_Operation_Button();
            //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                        }
            //                    }
            //                    else
            //                    {
            //                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            //                        SearchResult = objWS_HR.HR_MAssignSalaryStructureToEmployee_Search(0, 0, 0, 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);
            //                        Session["HR_MAssignSalaryStructureToEmployee_DataSet"] = Sql_MyDataSet;
            //                        //$$$ If in search system found records
            //                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //                        {
            //                            Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, true);
            //                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
            //                            Set_Operation_Button();
            //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                        }
            //                        //$$$ If in search system not found record
            //                        else
            //                        {
            //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            //                        }
            //                    }
            //                }
            //                else
            //                {
            //                    if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                    {
            //                        Sql_MyDataSet.RejectChanges();
            //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
            //                    }
            //                    else
            //                    {
            //                        Sql_MyDataSet.RejectChanges();
            //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //                    }
            //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            //                }
            //            }
            //            else
            //            {
            //                Sql_MyDataSet.RejectChanges();
            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            //            }
            //        }
            //    }
            //    catch
            //    {
            //        Sql_MyDataSet.RejectChanges();
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            //    }
            //    finally
            //    {
            //        objWS_HR = null;
            //        Sql_MyDataSet = null;
            //    }
            //}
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
                    SearchResult = objWS_HR.HR_MAssignSalaryStructureToEmployee_Search(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), 0, 0, 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_MAssignSalaryStructureToEmployee_Search(0, Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value),
                        Convert.ToByte(cmbStatus.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), false, Convert.ToDateTime(txtEffectiveFrom.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEffectiveFrom.Text))),
                        Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate.ToString()   == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString() ))), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                Set_Grid_Value_From_Earning_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), false);
                Set_Grid_Value_From_Deduction_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), false);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_MAssignSalaryStructureToEmployee_DataSet"] = Sql_MyDataSet;
                    Session["HR_MAssignSalaryStructureToEmployee_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);

                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        #endregion

        #region Nevigation Button

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Version_Combo(Convert.ToByte((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                Set_Version_Combo(Convert.ToByte((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                Sql_MyDataSet = (DataSet)Session["HR_MAssignSalaryStructureToEmployee_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Version_Combo(Convert.ToByte((Session["HR_MAssignSalaryStructureToEmployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }
        #endregion

        #region Text Change

        protected void imgbtnSalaryStructureCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalaryStructureCode_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            DataRow SQL_MyDataRow = null;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out SQL_MyDataRow);
           //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out SQL_MyDataRow);
            hdfEmployeeID.Value = SQL_MyDataRow["ID"].ToString();
            txtEmployeeCode.Text = SQL_MyDataRow["Code"].ToString();
            txtEmployeeDescription.Text = SQL_MyDataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (SQL_MyDataRow["ID"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                Clear_Control_Employee_Change();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void Clear_Control_Employee_Change()
        {
            ViewState["SalaryStructureID"] = 0;
            ViewState["VersionNo"] = 0;
            ViewState["UpdateReferenceData"] = false;

            hdfSalaryStructureID.Value = "";
            txtSalaryStructureCode.Text = "";
            txtSalaryStructure.Text = "";

            cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            ViewState["StatusID"] = cmbStatus.SelectedValue;

            cmbVersionno.Items.Clear();
            cmbVersionno.SelectedValue = "";

            txtEffectiveFrom.Text = "";
            //txtNewEffectiveFrom.Text = "";
            dtpNewEffectiveFrom.SelectedDate = null;
            //*** Screen wise changes

            lblCreatedBy.Text = "";
            lblCreationDate.Text = "";
            lblModifyBy.Text = "";
            lblModificationDate.Text = "";
            lblActivatedBy.Text = "";
            lblActivationDate.Text = "";

            lblRecord.Text = "";
            txtRecord.Text = "";
            lblRecord_Top.Text = "";
            txtRecord_Top.Text = "";
            Set_Screen_Default_Information();

            Set_Grid_Value_From_Earning_DataSet(0, 0, 0, true);
            Set_Grid_Value_From_Deduction_DataSet(0, 0, 0, true);
        }
        protected void txtSalaryStructureCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value != "")
            {
                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true
                    && (((Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count > 0)) || ((Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows.Count > 0))
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_SalaryStructure"] = true;
                    return;
                }

                Search_SalaryStructure();
            }
            else
            {
                ajxmngr.Alert((Session["HR_MAssignSalaryStructureToEmployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void Search_SalaryStructure()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, txtSalaryStructureCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalaryStructureCode.ID, out My_DataRow,
                                0, objLogin_Information.NullDate, false, true, txtSalaryStructureCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            hdfSalaryStructureID.Value = My_DataRow["ID"].ToString();
            txtSalaryStructureCode.Text = My_DataRow["Code"].ToString();
            txtSalaryStructure.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                ViewState["UpdateReferenceData"] = true;
            }
            else
            {
                ViewState["UpdateReferenceData"] = false;
            }

            if (hdfSalaryStructureID.Value != "")
            {
                ViewState["SalaryStructureID"] = hdfSalaryStructureID.Value;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadEarningInformation);
            }
            else
            {
                ViewState["SalaryStructureID"] = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryStructureCode);
            }

            Set_Grid_Value_From_Earning_DataSet(0, Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), false);
            Set_Grid_Value_From_Deduction_DataSet(0, Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), false);
        }

        #endregion

        #region Grid Event

        protected void grdSalaryHeadDeductionInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalaryHeadDeductionInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalaryHeadDeductionInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdSalaryHeadDeductionInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                //(item[pconst_grdSalaryHeadDeductionInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSalaryHeadDeductionInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdSalaryHeadDeductionInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSalaryHeadDeductionInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, item, grdSalaryHeadDeductionInformation, pconst_grdSalaryHeadDeductionInformation_Amount, pconst_grdSalaryHeadDeductionInformation_CreationDate, pconst_grdSalaryHeadDeductionInformation_ModificationDate);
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

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdSalaryHeadEarningInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                //(item[pconst_grdSalaryHeadEarningInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSalaryHeadEarningInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdSalaryHeadEarningInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSalaryHeadEarningInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, item, grdSalaryHeadEarningInformation, pconst_grdSalaryHeadEarningInformation_Amount, pconst_grdSalaryHeadEarningInformation_CreationDate, pconst_grdSalaryHeadEarningInformation_ModificationDate); 
            }
        }

        protected void grdSalaryHeadDeductionInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalaryHeadDeductionInformation.DataSource = (DataSet)Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"];
            }
        }

        protected void grdSalaryHeadEarningInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalaryHeadEarningInformation.DataSource = (DataSet)Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"];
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
        }

        protected void grdSalaryHeadEarningInformation_ItemCreated(object source, GridItemEventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdSalaryHeadEarningInformation, pconst_grdSalaryHeadEarningInformation_Amount);
            }
        }

        protected void grdSalaryHeadDeductionInformation_ItemCreated(object source, GridItemEventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdSalaryHeadDeductionInformation, pconst_grdSalaryHeadDeductionInformation_Amount);
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Deduction_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Earning_Detail_Information = new DataSet();
            bool varCheckForEarning = false;
         
            try
            {
                SQL_MyDataSet_Deduction_Detail_Information = (DataSet)Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"];
                SQL_MyDataSet_Earning_Detail_Information = (DataSet)Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"];

                for (int i = 0; i < grdSalaryHeadDeductionInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadID] = (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadCode] = (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHeadCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadDeductionInformation_SalaryHead] = (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_SalaryHead].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Deduction_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadDeductionInformation_Amount] = (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdSalaryHeadDeductionInformation.Items[i][pconst_grdSalaryHeadDeductionInformation_Amount].Controls[0] as TextBox).Text);

                    varCheckForEarning = true;
                }

                for (int i = 0; i < grdSalaryHeadEarningInformation.Items.Count; i++)
                {

                    SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadEarningInformation_Amount] = (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_Amount].Controls[0] as TextBox).Text);
                    SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadID] = (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadCode] = (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHeadCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Earning_Detail_Information.Tables[pconstDataSet_Table_HR_MAssignSalaryStructureToEmployee].Rows[i][pconst_grdSalaryHeadEarningInformation_SalaryHead] = (grdSalaryHeadEarningInformation.Items[i][pconst_grdSalaryHeadEarningInformation_SalaryHead].Controls[0] as TextBox).Text;

                    varCheckForEarning = true;
                }

                Session["HR_MAssignSalaryStructureToEmployeeEarning_Detail"] = SQL_MyDataSet_Earning_Detail_Information;
                Session["HR_MAssignSalaryStructureToEmployeeDeduction_Detail"] = SQL_MyDataSet_Deduction_Detail_Information;
                if ( varCheckForEarning == false)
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

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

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
                //Exit
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SalaryStructure"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_Earning_DataSet(0, 0, Convert.ToByte(ViewState["VersionNo"]), false);
                                Set_Grid_Value_From_Deduction_DataSet(0, 0, Convert.ToByte(ViewState["VersionNo"]), false);
                                Search_SalaryStructure();
                            }
                            else
                            {
                                txtSalaryStructureCode.Text = Convert.ToString(ViewState["SalaryStructureCode"]);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryStructureCode);
                            ViewState["ConfirmationPostBack_SalaryStructure"] = false;
                            hdfSoftwareSubComponentID.Value = "";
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployeeDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfEmployeeID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                            }
                                            else
                                            {
                                                Clear_Control_Employee_Change();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalaryStructureCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalaryStructureID);
                                            varControlArrayList.Add(txtSalaryStructureCode);
                                            varControlArrayList.Add(txtSalaryStructure);

                                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                                            {
                                                ViewState["UpdateReferenceData"] = true;
                                            }
                                            else
                                            {
                                                ViewState["UpdateReferenceData"] = false;
                                            }
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);

                                            if (hdfSalaryStructureID.Value != "")
                                            {
                                                ViewState["SalaryStructureID"] = hdfSalaryStructureID.Value;
                                                ViewState["SalaryStructureCode"] = txtSalaryStructureCode.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadEarningInformation);
                                            }
                                            else
                                            {
                                                ViewState["SalaryStructureID"] = 0;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryStructureCode);
                                            }

                                            Set_Grid_Value_From_Earning_DataSet(0, Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), false);
                                            Set_Grid_Value_From_Deduction_DataSet(0, Convert.ToInt32(ViewState["SalaryStructureID"]), Convert.ToByte(ViewState["VersionNo"]), false);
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

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtNewEffectiveFrom.ID)
        //    {
        //        calNewEffectiveFrom.VisibleDate = varDate;
        //        calNewEffectiveFrom.SelectedDate = varDate;
        //    }
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            //Set_Focus_To_Next_Control(sender);

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            Set_Calendar_Property(sender, varSelectedDate);
                    
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calNewEffectiveFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceNewEffectiveFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calNewEffectiveFrom.SelectedDate.ToShortDateString()));
            
        //}
    }
}