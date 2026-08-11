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

namespace HR
{
    public partial class pg_hr_MAssignHeadToSalaryStructure : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MAssignHeadToSalaryStructure = 0;

        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvSalaryStructureCode.ErrorMessage = (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSalaryHeadCode.ErrorMessage = (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvValidFrom.ErrorMessage = (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCalculatorType.ErrorMessage = (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvCalculatorBasis.ErrorMessage = (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvRoundOffType.ErrorMessage = (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MAssignHeadToSalaryStructure_DataSet"] == null ? null : (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);

                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    cmbStatus.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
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
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + i, "" + i));
                }
            }
            cmbVersionno.SelectedValue = varVersionno.ToString();
            ViewState["Versionno"] = cmbVersionno.SelectedValue;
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
                ViewState["AssignHeadToSalaryStructureID"] = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["AssignHeadToSalaryStructureID"].ToString();

                hdfSalaryStructureID.Value = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryStructureID"].ToString();
                txtSalaryStructureCode.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryStructureCode"].ToString();
                txtSalaryStructure.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryStructure"].ToString();

                hdfSalaryHeadID.Value = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryHeadID"].ToString();
                txtSalaryHeadCode.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryHeadCode"].ToString();
                txtSalaryHead.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryHead"].ToString();

                hdfDependent.Value = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Dependent"].ToString();
                hdfIsOpen.Value = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["IsOpen"].ToString();

                cmbStatus.SelectedValue = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                cmbVersionno.SelectedValue = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["VersionNo"].ToString();
                ViewState["Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);

                txtPrintName.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["PrintName"].ToString();
                dtpValidFrom.SelectedDate = Convert.ToDateTime((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ValidFrom"]);

                if (Convert.ToDateTime((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ValidTo"]) == objLogin_Information.NullDate)
                {
                    dtpValidTo.SelectedDate = null;
                }
                else
                {
                    dtpValidTo.SelectedDate = Convert.ToDateTime((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ValidTo"]);
                }
                cmbCalculatorBasis.SelectedValue = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["CalculatorBasisID"].ToString();
                cmbCalculatorType.SelectedValue = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["CalculatorTypeID"].ToString();

                if (Convert.ToBoolean(hdfDependent.Value) == true)
                {
                    cmbCalculatorType.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatortype.Salary_Head).ToString();
                    cmbCalculatorType.Enabled = false;
                    cmbCalculatorBasis.Enabled = true;
                }
                else
                {
                    cmbCalculatorType.Enabled = true;
                    if (cmbCalculatorType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatortype.Every_Month).ToString())
                    {
                        cmbCalculatorBasis.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatorbasis.Independent)).ToString();
                        cmbCalculatorBasis.Enabled = false;
                    }
                    else
                    {
                        cmbCalculatorBasis.Enabled = true;
                    }
                }

                if (Convert.ToBoolean(hdfIsOpen.Value) == true)
                {
                    txtPrintName.ReadOnly = false;
                }
                else
                {
                    txtPrintName.ReadOnly = true;
                }

                hdfReferenceCalculatorID.Value = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ReferenceCalculatorID"].ToString();
                txtReferenceCalculatorCode.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ReferenceCalculatorCode"].ToString();
                txtReferenceCalculator.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ReferenceCalculator"].ToString();

                chkMapToExitPayRoll.Checked = Convert.ToBoolean((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["MapToExitPayRoll"]);
                chkCarryOver.Checked = Convert.ToBoolean((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["CarryOver"]);
                chkTaxable.Checked = Convert.ToBoolean((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Taxable"]);
                chkTaxProjection.Checked = Convert.ToBoolean((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["TaxProjection"]);

                txtNonTaxableUptoUnit.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["NonTaxableUpTo"].ToString();
                cmbNonTaxableUptoDurationTypeID.SelectedValue = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["NonTaxableUpToDurationID"].ToString();
                cmbRoundOffType.SelectedValue = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString();
                txtComments.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Comments"].ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString();



            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();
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
                Sql_MyDataSet = (Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["AssignHeadToSalaryStructureID"] = Convert.ToInt32(ViewState["AssignHeadToSalaryStructureID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryStructureID"] = Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryStructureCode"] = txtSalaryStructureCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryStructure"] = txtSalaryStructure.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryHeadID"] = Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryHeadCode"] = txtSalaryHeadCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["SalaryHead"] = txtSalaryHead.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Dependent"] = Convert.ToBoolean(hdfDependent.Value == "" ? false : Convert.ToBoolean(hdfDependent.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["IsOpen"] = Convert.ToBoolean(hdfIsOpen.Value == "" ? false : Convert.ToBoolean(hdfIsOpen.Value));

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["VersionNo"] = Convert.ToByte(ViewState["Versionno"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["PrintName"] = txtPrintName.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ValidFrom"] = dtpValidFrom.SelectedDate;
                if (dtpValidTo.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ValidTo"] = objLogin_Information.NullDate;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ValidTo"] = dtpValidTo.SelectedDate;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["CalculatorBasisID"] = Convert.ToInt32(cmbCalculatorBasis.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["CalculatorTypeID"] = Convert.ToInt32(cmbCalculatorType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ReferenceCalculatorID"] = Convert.ToInt32(hdfReferenceCalculatorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCalculatorID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ReferenceCalculatorCode"] = txtReferenceCalculatorCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["ReferenceCalculator"] = txtReferenceCalculator.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["MapToExitPayRoll"] = chkMapToExitPayRoll.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["CarryOver"] = chkCarryOver.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Taxable"] = chkTaxable.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["TaxProjection"] = chkTaxProjection.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["NonTaxableUpTo"] = Convert.ToDecimal(txtNonTaxableUptoUnit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNonTaxableUptoUnit.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["NonTaxableUpToDurationID"] = Convert.ToInt32(cmbNonTaxableUptoDurationTypeID.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["RoundTypeID"] = Convert.ToInt32(cmbRoundOffType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Comments"] = txtComments.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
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

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["AssignHeadToSalaryStructureID"] = 0;
                hdfSalaryStructureID.Value = "";
                txtSalaryStructureCode.Text = "";
                txtSalaryStructure.Text = "";
                hdfSalaryHeadID.Value = "";
                txtSalaryHeadCode.Text = "";
                txtSalaryHead.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                cmbVersionno.Items.Clear();
                cmbVersionno.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["Versionno"] = cmbVersionno.SelectedValue;
                txtPrintName.Text = "";
                txtPrintName.ReadOnly = false;
                dtpValidFrom.SelectedDate = null;
                dtpValidTo.SelectedDate = null;
                cmbCalculatorBasis.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCalculatorBasis.Enabled = true;
                cmbCalculatorType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCalculatorType.Enabled = true;
                hdfReferenceCalculatorID.Value = "";
                txtReferenceCalculatorCode.Text = "";
                txtReferenceCalculator.Text = "";
                chkMapToExitPayRoll.Checked = false;
                chkCarryOver.Checked = false;
                chkTaxable.Checked = false;
                chkTaxProjection.Checked = false;
                txtNonTaxableUptoUnit.Text = "";
                cmbNonTaxableUptoDurationTypeID.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRoundOffType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtComments.Text = "";
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_MAssignHeadToSalaryStructure_DataAdapter"] = null;
                Session["HR_MAssignHeadToSalaryStructure_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                txtSalaryStructureCode.Focus();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString(); throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Component_Search_Attribute()
        {
            imgbtnSalaryStructureCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryStructure) + ",'" + txtSalaryStructureCode.ID.ToString() + "')");
            imgbtnSalaryHeadCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead) + ",'" + txtSalaryHeadCode.ID.ToString() + "')");
        }

        #endregion

        #region Insert_Form_Method

        protected void Insert_Form_Method()
        {
           // BL_Common.Form_Common_Method.Insert_Form_Method((Session["MenuDataTable"] as DataTable), BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryStructure, txtSalaryStructureCode);
        }

        #endregion

        #region Page_PreLoad

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] = null;
                Session["HR_MAssignHeadToSalaryStructure_DataSet"] = null;
                Session["HR_MAssignHeadToSalaryStructure_DataAdapter"] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MAssignHeadToSalaryStructure_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    Set_Operation_Button();
                    Set_Component_Search_Attribute();
                    Insert_Form_Method();
                    lnkbtnLumpSum.Attributes.Add("OnClick", "Open_LumpSum()");
                    lnkbtnSalaryStructureLumpsum.Attributes.Add("OnClick", "Open_LumpSum_SalaryStructureWise()");
                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    Fill_Combo();
                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    txtSalaryStructureCode.Focus();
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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalculatorType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_calculatortype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalculatorBasis, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_calculatorbasis, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNonTaxableUptoDurationTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundOffType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void Set_Screen_Default_Information()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        protected void cmbCalculatorType_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            byte varSelectedValue = Convert.ToByte(cmbCalculatorType.SelectedValue);
            if (varSelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatortype.Every_Month))
            {
                cmbCalculatorBasis.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatorbasis.Independent)).ToString();
                cmbCalculatorBasis.Enabled = false;
            }
            else
            {
                cmbCalculatorBasis.Enabled = true;
            }
        }

        #region Insert_Record

        private int Insert_Record(bool varFromPendingAuthorization, bool varFromAuthorized, out int varAssignHeadToSalryStructureID)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            varAssignHeadToSalryStructureID = 0;
            int varError_Number = 0;

            try
            {
                varError_Number = objWS_HR.HR_MAssignHeadToSalaryStructure_Insert(
                    Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value), Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1), txtPrintName.Text.Trim(),
                    Convert.ToDateTime(dtpValidFrom.SelectedDate), Convert.ToDateTime(dtpValidTo.SelectedDate == null ? objLogin_Information.NullDate : dtpValidTo.SelectedDate),
                    Convert.ToByte(cmbCalculatorBasis.SelectedValue), Convert.ToByte(cmbCalculatorType.SelectedValue), Convert.ToInt32(hdfReferenceCalculatorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCalculatorID.Value),
                    chkMapToExitPayRoll.Checked, chkCarryOver.Checked, chkTaxable.Checked, chkTaxProjection.Checked, Convert.ToDecimal(txtNonTaxableUptoUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNonTaxableUptoUnit.Text.Trim()),
                    Convert.ToByte(cmbNonTaxableUptoDurationTypeID.SelectedValue), Convert.ToByte(cmbRoundOffType.SelectedValue), txtComments.Text, out varAssignHeadToSalryStructureID, varFromAuthorized);
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromPendingAuthorization == false)
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromPendingAuthorization == false)
                        {
                            BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
            }

            catch
            {
                varError_Number = -1;
                if (varFromPendingAuthorization == false)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varError_Number = 0;
            try
            {
                varError_Number = objWS_HR.HR_MAssignHeadToSalaryStructure_Update(Convert.ToInt32(ViewState["AssignHeadToSalaryStructureID"]), Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value),
                    Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value), Convert.ToByte(cmbStatus.SelectedValue), txtPrintName.Text.Trim(), Convert.ToDateTime(dtpValidFrom.SelectedDate),
                    Convert.ToDateTime(dtpValidTo.SelectedDate == null ? objLogin_Information.NullDate : dtpValidTo.SelectedDate), Convert.ToByte(cmbCalculatorBasis.SelectedValue), Convert.ToByte(cmbCalculatorType.SelectedValue),
                    Convert.ToInt32(hdfReferenceCalculatorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCalculatorID.Value), chkMapToExitPayRoll.Checked, chkCarryOver.Checked, chkTaxable.Checked,
                    chkTaxProjection.Checked, Convert.ToDecimal(txtNonTaxableUptoUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNonTaxableUptoUnit.Text.Trim()),
                    Convert.ToByte(cmbNonTaxableUptoDurationTypeID.SelectedValue), Convert.ToByte(cmbRoundOffType.SelectedValue), txtComments.Text, varFromAuthorized);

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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                    }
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
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, Convert.ToInt32(ViewState["AssignHeadToSalaryStructureID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString();
            }
        }

        #endregion

        #region Authorize_Record

        protected void Authorize_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, Convert.ToInt32(ViewState["AssignHeadToSalaryStructureID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString();
            }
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
                    true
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

        protected int Amend_Record(bool varFromAuthorized)
        {
            int varAssignHeadToSalryStructureID = 0;
            int varError_Number = 0;

            try
            {
                if (Check_For_Change() == true)
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varAssignHeadToSalryStructureID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["AssignHeadToSalryStructureID"] = varAssignHeadToSalryStructureID;
                        ViewState["Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["Versionno"]));
                            Set_Control_Value_From_DataSet();

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString();
                            }
                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString();
                            }
                        }
                    }
                }
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString();
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                }
                else
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {

            }
            return varError_Number;
        }

        protected void cmbVersionno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbVersionno.SelectedValue == ViewState["Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["Versionno"]));
                Set_Control_Value_From_DataSet();
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    //*** Screen wise changes for parameter
                    Sql_MyDataSet = (objWS_HR.HR_MAssignHeadToSalaryStructure_Search(
                        0, Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value), Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value), 0, Convert.ToByte(cmbVersionno.SelectedValue), true, "", objLogin_Information.NullDate,
                        objLogin_Information.NullDate, 0, 0, 0, 0, "", out SQL_MyDataAdapter));

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;
                        pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"]));
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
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
                        Session["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Version_Combo(Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"]));
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_HR.HR_MAssignHeadToSalaryStructure_Search(0, Convert.ToInt32(hdfSalaryStructureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryStructureID.Value),
                    Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value), Convert.ToByte(cmbStatus.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), false, txtPrintName.Text.Trim(), Convert.ToDateTime(dtpValidFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpValidFrom.SelectedDate),
                    Convert.ToDateTime(dtpValidTo.SelectedDate == null ? objLogin_Information.NullDate : dtpValidTo.SelectedDate), Convert.ToByte(cmbCalculatorBasis.SelectedValue), Convert.ToByte(cmbCalculatorType.SelectedValue), Convert.ToInt32(hdfReferenceCalculatorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCalculatorID.Value), Convert.ToByte(cmbRoundOffType.SelectedValue),
                    txtComments.Text.Trim(), out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["HR_MAssignHeadToSalaryStructure_DataSet"] = Sql_MyDataSet;
                    Session["HR_MAssignHeadToSalaryStructure_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"]));
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varAssignHeadToSalaryStructureID = 0;
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varAssignHeadToSalaryStructureID);
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Versioned)
                                {
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(false);
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Authorize_Record();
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

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varAssignHeadToSalaryStructureID = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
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
                                varError_Number = Insert_Record(false, true, out varAssignHeadToSalaryStructureID);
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
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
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


        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Version_Combo(Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet();

                Set_Navigate_Button();
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"]));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

                Set_Version_Combo(Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"]));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MAssignHeadToSalaryStructure_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;

                    Set_Version_Combo(Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                    Set_Control_Value_From_DataSet();

                    Set_Navigate_Button();
                    //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte((Session["HR_MAssignHeadToSalaryStructure_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MAssignHeadToSalaryStructure].Rows[pvarDataSet_RowCounter]["StatusID"]));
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
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList arr = new ArrayList();

            if (Session[BL_Common.Common.Const_Search_Component_Result_Session] != null)
            {
                string[] split = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                if (split.Length > 1)
                {
                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryStructure)
                    {
                        if (split[1].ToString() == txtSalaryStructureCode.ID.ToString())
                        {
                            arr.Add(txtSalaryStructureCode);
                            arr.Add(txtSalaryStructure);
                            arr.Add(hdfSalaryStructureID);
                        }
                    }
                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)
                    {
                        if (split[1].ToString() == txtSalaryHeadCode.ID.ToString())
                        {
                            arr.Add(txtSalaryHeadCode);
                            arr.Add(txtSalaryHead);
                            arr.Add(hdfSalaryHeadID);
                        }
                    }
                    BL_Common.Form_Common_Method.Get_Search_Component_Value((Session[BL_Common.Common.Const_Search_Component_Result_Session] as DataSet).Tables[0], arr, Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()));
                }
                Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                hdfSoftwareSubComponentID.Value = "";
            }
        }

        protected void txtReferenceCalculatorCode_TextChanged(object sender, EventArgs e)
        {
            if (txtReferenceCalculatorCode.Text != "")
            {
                DataRow dr = null;
                DataSet My_DataSet = new DataSet();
                //SqlDataAdapter My_SqlDataAdapter;
                //if (cmbCalculatorType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatortype.Lumpsum).ToString())
                //{
                //    Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLumpsumDefine, txtReferenceCalculatorCode.Text, true, ref My_DataSet, out dr, out My_SqlDataAdapter);
                //}
                //else if (cmbCalculatorType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatortype.Salary_Structure_Lumpsum).ToString())
                //{
                //    Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLumpsumDefineSalaryStructurewise, txtReferenceCalculatorCode.Text, true, ref My_DataSet, out dr, out My_SqlDataAdapter);
                //}
                //else
                //{
                //    dr = null;
                //}
                hdfReferenceCalculatorID.Value = dr["ID"].ToString();
                txtReferenceCalculatorCode.Text = dr["Code"].ToString();
                txtReferenceCalculator.Text = dr["Description"].ToString();
            }
            else
            {
                hdfReferenceCalculatorID.Value = "";
                txtReferenceCalculatorCode.Text = "";
                txtReferenceCalculator.Text = "";
                txtReferenceCalculatorCode.Focus();
            }
        }

        protected void txtSalaryStructureCode_TextChanged(object sender, EventArgs e)
        {
            if (txtSalaryStructureCode.Text != "")
            {
                //DataRow dr;
                //DataSet My_DataSet = new DataSet();
                //SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryStructure, txtSalaryStructureCode.Text, true, ref My_DataSet, out dr, out My_SqlDataAdapter);
                //hdfSalaryStructureID.Value = dr["ID"].ToString();
                //txtSalaryStructureCode.Text = dr["Code"].ToString();
                //txtSalaryStructure.Text = dr["Description"].ToString();
            }
            else
            {
                hdfSalaryStructureID.Value = "";
                txtSalaryStructureCode.Text = "";
                txtSalaryStructureCode.Focus();
                txtSalaryStructure.Text = "";
            }
        }

        protected void txtSalaryHeadCode_TextChanged(object sender, EventArgs e)
        {
            if (txtSalaryHeadCode.Text != "")
            {
                DataRow dr = null;
                DataSet My_DataSet = new DataSet();
                //SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtSalaryHeadCode.Text, true, ref My_DataSet, out dr, out My_SqlDataAdapter);
                hdfSalaryHeadID.Value = dr["ID"].ToString();
                txtSalaryHeadCode.Text = dr["Code"].ToString();
                txtSalaryHead.Text = dr["Description"].ToString();
                hdfDependent.Value = dr["Dependent"].ToString();
                hdfIsOpen.Value = dr["IsOpen"].ToString();
                txtPrintName.Text = txtSalaryHead.Text;
                if (hdfSalaryHeadID.Value != "" || hdfSalaryHeadID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (Convert.ToBoolean(hdfDependent.Value) == true)
                    {
                        cmbCalculatorType.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatortype.Salary_Head).ToString();
                        cmbCalculatorType.Enabled = false;
                        cmbCalculatorBasis.Enabled = true;
                    }
                    else
                    {
                        cmbCalculatorType.Enabled = true;
                        if (cmbCalculatorType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatortype.Every_Month).ToString())
                        {
                            cmbCalculatorBasis.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Auto_hr_calculatorbasis.Independent)).ToString();
                            cmbCalculatorBasis.Enabled = false;
                        }
                        else
                        {
                            cmbCalculatorBasis.Enabled = true;
                        }
                    }
                    if (Convert.ToBoolean(hdfIsOpen.Value) == true)
                    {
                        txtPrintName.ReadOnly = false;
                    }
                    else
                    {
                        txtPrintName.ReadOnly = true;
                    }
                }
            }
            else
            {
                hdfSalaryHeadID.Value = "";
                txtSalaryHeadCode.Text = "";
                txtSalaryHeadCode.Focus();
                txtSalaryHead.Text = "";
                hdfDependent.Value = "";
            }
        }
    }
}
