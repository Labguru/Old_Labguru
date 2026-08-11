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

namespace DentaSoft.HR
{
    public partial class pg_hr_MSalaryHead : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_msalaryhead = 0;
        const byte pconstDataSet_Table_HR_msalaryhead_GLMapping = 0;
        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

  
        const string pconst_grdAccountDefinationInformation_Edit = "Edit";
        const string pconst_grdAccountDefinationInformation_Delete = "Delete";
        const string pconst_grdAccountDefinationInformation_SalaryHeadMappingID = "SalaryHeadMappingID";
        const string pconst_grdAccountDefinationInformation_SalaryHeadID = "SalaryHeadID";
        const string pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID = "AccountDefinationUsageTypeID";
        const string pconst_grdAccountDefinationInformation_AccountDefinationUsageType = "AccountDefinationUsageType";
        const string pconst_grdAccountDefinationInformation_ChartOfAccountID = "ChartOfAccountID#";
        const string pconst_grdAccountDefinationInformation_ChartOfAccountCode = "ChartOfAccountCode@";
        const string pconst_grdAccountDefinationInformation_ChartOfAccount = "ChartOfAccount$";
        const string pconst_grdAccountDefinationInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdAccountDefinationInformation_Currency = "Currency@";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountDefinationInformation_CreditDebitID = "CreditDebitID";
        const string pconst_grdAccountDefinationInformation_CreditDebit = "CreditDebit";
        const string pconst_grdAccountDefinationInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdAccountDefinationInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdAccountDefinationInformation_Remarks = "Remarks";
        const string pconst_grdAccountDefinationInformation_Createdby = "Createdby";
        const string pconst_grdAccountDefinationInformation_CreationDate = "CreationDate";
        const string pconst_grdAccountDefinationInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAccountDefinationInformation_ModificationDate = "ModificationDate";
       

        const int pconst_grdAccountDefinationInformation_ColIndex_Edit = 0;
        const int pconst_grdAccountDefinationInformation_ColIndex_Delete = 1;
        const int pconst_grdAccountDefinationInformation_ColIndex_SalaryHeadMappingID = 2;
        const int pconst_grdAccountDefinationInformation_ColIndex_SalaryHeadID = 3;
        const int pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageTypeID = 4;
        const int pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageType = 5;
        const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID = 6;
        const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountCode = 7;
        const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccount = 8;
        const int pconst_grdAccountDefinationInformation_ColIndex_CreditDebitID = 9;
        const int pconst_grdAccountDefinationInformation_ColIndex_CreditDebit = 10;
        const int pconst_grdAccountDefinationInformation_ColIndex_CurrencyID = 11;
        const int pconst_grdAccountDefinationInformation_ColIndex_Currency = 12;
        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID = 13;
        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountCode = 14;
        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccount = 15;
        const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom = 16;
        const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo = 17;
        const int pconst_grdAccountDefinationInformation_ColIndex_Createdby = 18;
        const int pconst_grdAccountDefinationInformation_ColIndex_CreationDate = 19;
        const int pconst_grdAccountDefinationInformation_ColIndex_ModifyBy = 20;
        const int pconst_grdAccountDefinationInformation_ColIndex_ModificationDate = 21;
        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvSalaryHeadCode.ErrorMessage = (ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSalaryheaddescription.ErrorMessage = (ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvPayelement.ErrorMessage = (ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCashFlowPosting.ErrorMessage = (ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["HR_msalaryhead_DataSet"] == null ? null : (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                ViewState["SalaryHeadID"] = 0;

                txtSalaryHeadCode.Text = "";
                txtSalaryHeadDescription.Text = "";
                txtPrintName.Text = "";
                txtPayelementCode.Text = "";
                txtPayelementdiscription.Text = "";
                hdfpayelement.Value = "";
                cmbCashFlowPosting.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCashFlowPosting.Enabled = true;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] = null;
                chkIsBasicSalary.Checked = false;
                chkEndofservice.Checked = false;
                chkEndofservice.Enabled = true;
                optOpen.Checked = true;
                optCalculation.Checked = false;
                optDependent.Checked = false;
                cmbBasis.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtAmtPerc.Text = "";
                txtComments.Text = "";
                chkEndofservice.Font.Bold = false;
                chkEndofservice.Checked = false;

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_msalaryhead_DataAdapter"] = null;
                ViewState["HR_msalaryhead_DataSet"] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] = null;

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet((int)ViewState["SalaryHeadID"], true);
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Search_Default_salaryHeadClassification();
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["HR_msalaryhead_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Code"] = txtSalaryHeadCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Description"] = txtSalaryHeadDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["PrintName"] = txtPrintName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["CashflowpostingID"] = cmbCashFlowPosting.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["IsBasicSalary"] = chkIsBasicSalary.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Endofservice"] = chkEndofservice.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["IsOpen"] = optOpen.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["IsCalculation"] = optCalculation.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Dependent"] = optDependent.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["BasisID"] = cmbBasis.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Value"] = txtAmtPerc.Text == "" ? "0" : txtAmtPerc.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Comment"] = txtComments.Text.Trim();
                //*** Screen wise changes
                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_msalaryhead_DataSet"] = Sql_MyDataSet;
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

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["SalaryHeadID"] = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["SalaryHeadID"].ToString();

                txtSalaryHeadCode.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtSalaryHeadDescription.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtPrintName.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["PrintName"].ToString();
                cmbCashFlowPosting.SelectedValue = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["CashflowpostingID"].ToString();
                cmbCashFlowPosting.Enabled = false;

                chkIsBasicSalary.Checked = Convert.ToBoolean((ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["IsBasicSalary"]);
                chkEndofservice.Checked = Convert.ToBoolean((ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Endofservice"]);
                chkEndofservice.Enabled = false;
                optOpen.Checked = Convert.ToBoolean((ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["IsOpen"]);
                optCalculation.Checked = Convert.ToBoolean((ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["IsCalculation"]);
                optDependent.Checked = Convert.ToBoolean((ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Dependent"]);

                hdfpayelement.Value = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["SalaryheadClassificationUserDefineTypeID"].ToString();
                txtPayelementCode.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["SalaryheadClassificationUserDefineTypeCode"].ToString();
                txtPayelementdiscription.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["SalaryheadClassificationUserDefineType"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] = null;

                cmbBasis.SelectedValue = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["BasisID"].ToString();
                txtAmtPerc.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Value"].ToString();
                txtComments.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Comment"].ToString();
                lblCreatedBy.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows.Count.ToString());

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalaryHeadID"]), false);

                ActivateRelatedButtons();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(int varButton)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_HR = new WS_MetaCube.WS_HR();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] as DataSet);
            //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead), Convert.ToInt32(ViewState["SalaryHeadID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] = SQL_MyDataSet_MultiLanguage_Information;
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (Convert.ToInt32(hdfpayelement.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfpayelement.Value) != Convert.ToInt32((ViewState["HR_msalaryhead_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["SalaryHeadID"].ToString()))
                {
                    if (objWS_Admin.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_HR_MSalaryHeadClassification, Convert.ToInt32(hdfpayelement.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfpayelement.Value)) == true)
                    {
                        ajxmngr.Alert((ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayelementCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            } 

            else
            {
                if (objWS_Admin.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_HR_MSalaryHeadClassification, Convert.ToInt32(hdfpayelement.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfpayelement.Value)) == true)
                {
                    ajxmngr.Alert((ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayelementCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            //DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] as DataSet);
            //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead), Convert.ToInt32(ViewState["SalaryHeadID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] = SQL_MyDataSet_MultiLanguage_Information;


            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information(( ViewState["HR_MSalaryHead_GLMapping"] as DataSet).Tables[0], pconst_grdAccountDefinationInformation_GeneralLedgerAccountID, pconst_grdAccountDefinationInformation_Delete, false) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if ((bool)ViewState["ScreenInEditMode"] == false)
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdAccountDefinationInformation, ( ViewState["HR_MSalaryHead_GLMapping"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead_GLMapping], pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom, pconst_grdAccountDefinationInformation_EffectiveFrom, pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo, pconst_grdAccountDefinationInformation_EffectiveTo, pconst_grdAccountDefinationInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID, pconst_grdAccountDefinationInformation_ColIndex_CurrencyID, pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            DataSet Sql_MyDataSet = new DataSet();

            Sql_MyDataSet = (DataSet)ViewState["HR_msalaryhead_DataSet"];
            if (Sql_MyDataSet != null && varButton == 1)
            {
                int varDeletedPurchaseTypeID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["SalaryHeadID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["SalaryHeadID"]);
                bool varReturnValue;

          
                varReturnValue = objWS_HR.HR_MSalaryHead_SavingValidations(varDeletedPurchaseTypeID, objLogin_Information.LoginUserID, 1);

                if (varReturnValue == true)
                {
                    ajxmngr.Alert("Reference Of This Record Exists, Can Not Delete.");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_MultiLanguage_Attribute
        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtSalaryHeadCode, txtSalaryHeadCode.ID, imgbtnSearchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPayelementCode, txtPayelementCode.ID, imgpayelement.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_HR_MSalaryHeadClassification);

        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead) + ",'" + ViewState["SalaryHeadID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead) + ",'" + ViewState["SalaryHeadID"].ToString() + "',0,0,true,0)", true);
        }

        #endregion

        #region Search_Default_job_Responsiblity

        private void Search_Default_salaryHeadClassification()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_HR_MSalaryHeadClassification, "", false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfpayelement.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtPayelementCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtPayelementdiscription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfpayelement.Value = "";
                txtPayelementCode.Text = "";
                txtPayelementdiscription.Text = "";
            }
        }


        #endregion

        protected void optOpen_OnCheckedChanged(object sender, EventArgs e)
        {
            if (optOpen.Checked == true)
            {
                optDependent.Checked = false;
                optCalculation.Checked = false;
            }
        }
        protected void optCalculation_OnCheckedChanged(object sender, EventArgs e)
        {
            if (optCalculation.Checked == true)
            {
                optOpen.Checked = false;
                optDependent.Checked = false;
            }
        }
        protected void optDependent_OnCheckedChanged(object sender, EventArgs e)
        {

            if (optDependent.Checked == true)
            {
                optOpen.Checked = false;
                optCalculation.Checked = false;
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this, true);
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                    //SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead);
                    ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    //     BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMSalaryHead);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["SalaryHeadID"] = 0;
                    optOpen.Checked = true;
                    set_Link_Button_Information();
                    Fill_Combo();
                    Search_Default_salaryHeadClassification();
                    Set_Component_Search_Attribute();
                    Set_Validator_Error_Message();

                    Set_Operation_Button();
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvSalaryHeadCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
                        }
                    }
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalaryHeadID"]), true);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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

        #region Fill Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCashFlowPosting, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_cashflowpostings, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }
        #endregion

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtSalaryHeadCode.Text.Trim(), true, true, txtSalaryHeadCode.ID, out My_DataRow);

            ViewState["SalaryHeadID"] = My_DataRow["ID"].ToString();
            txtSalaryHeadCode.Text = My_DataRow["Code"].ToString();
            txtSalaryHeadDescription.Text = My_DataRow["Description"].ToString();
            if (txtSalaryHeadCode.Text != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
            }

        }

        protected void imgpayelement_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayelementCode_OnTextChanged(sender, e);

        }
        protected void txtPayelementCode_OnTextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            ///BL_Common.Common.Enum_SoftwareSubComponent.UDT_HR_MSalaryHeadClassification---------I HAVE HARD CODED THE NUMBER FOR THE TIME BEGIN ITS 9099
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPayelementCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayelementCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_HR_MSalaryHeadClassification, txtPayelementCode.Text.Trim(), true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfpayelement.Value = My_DataRow["ID"].ToString();
            txtPayelementCode.Text = My_DataRow["Code"].ToString();
            txtPayelementdiscription.Text = My_DataRow["Description"].ToString();
            if (hdfpayelement.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPrintName);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayelementCode);
            }
        }

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnSalaryHeadCalculationValues.Attributes.Add("OnClick", "Open_CalculationValues(" + Convert.ToInt32(ViewState["SalaryHeadID"]) + ")");
            }
            else
            {
                lnkbtnSalaryHeadCalculationValues.Attributes.Remove("OnClick");
            }
            set_Link_Button_Information();
        }


        private void DeActivateRelatedButtons()
        {
            lnkbtnSalaryHeadCalculationValues.Attributes.Remove("Onclick");
        }

        #region Operation Button Events

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnSalaryHeadCalculationValues.Enabled = true;
            }
            else
            {
                DeActivateRelatedButtons();
                lnkbtnSalaryHeadCalculationValues.Enabled = false;
            }
        }

        #endregion


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                string varSalaryCode;
                int varSalaryHeadID;
                int varError_Number = 0;

                if (Saving_Validation(0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["HR_msalaryhead_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters

                            varError_Number = objWS_HR.HR_MSalaryHead_Update(Convert.ToInt32(ViewState["SalaryHeadID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalaryHeadID"]), txtSalaryHeadCode.Text.Trim(), txtSalaryHeadDescription.Text.Trim(), txtPrintName.Text.Trim(), Convert.ToByte(cmbCashFlowPosting.SelectedValue), chkIsBasicSalary.Checked, chkEndofservice.Checked, optOpen.Checked, optCalculation.Checked, optDependent.Checked, Convert.ToInt32(hdfpayelement.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfpayelement.Value),
                               Convert.ToByte(cmbBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBasis.SelectedValue), Convert.ToDecimal(txtAmtPerc.Text.Trim()=="" ? "0" : txtAmtPerc.Text), txtComments.Text.Trim(), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] as DataSet).Copy()), (bool)ViewState["AutomaticNumberingSystem"]
                               , ( ViewState["HR_MSalaryHead_GLMapping"] as DataSet));

                            Sql_MyDataSet = null;


                            //$$$ If insert into dataset is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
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
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_HR.HR_MSalaryHead_Insert(txtSalaryHeadCode.Text.Trim(), txtSalaryHeadDescription.Text.Trim(), txtPrintName.Text.Trim(), Convert.ToByte(cmbCashFlowPosting.SelectedValue), chkIsBasicSalary.Checked, chkEndofservice.Checked, optOpen.Checked, optCalculation.Checked, optDependent.Checked, Convert.ToInt32(hdfpayelement.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfpayelement.Value), Convert.ToByte(cmbBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBasis.SelectedValue), Convert.ToDecimal(txtAmtPerc.Text.Trim() == "" ? "0" : txtAmtPerc.Text), txtComments.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)] as DataSet)),  ( ViewState["HR_MSalaryHead_GLMapping"] as DataSet), out varSalaryCode, out varSalaryHeadID);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true);
                                ViewState["SalaryHeadID"] = varSalaryHeadID;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varSalaryCode;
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                    }
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_HR = null;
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

            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    //*** Screen wise changes for parameter
                    //SearchResult = objWS_HR.HR_MSalaryHead_Search(0, txtSalaryHeadCode.Text.Trim(), "", "", 0, false,false, false, false, false, 0, "", false,0, "",  out SQL_MyDataAdapter, out Sql_MyDataSet);
                    SearchResult = objWS_HR.HR_MSalaryHead_Search(Convert.ToInt32(ViewState["SalaryHeadID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalaryHeadID"].ToString()), txtSalaryHeadCode.Text.Trim(), txtSalaryHeadDescription.Text.Trim(), txtPrintName.Text.Trim(), Convert.ToByte(cmbCashFlowPosting.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCashFlowPosting.SelectedValue), chkIsBasicSalary.Checked, chkEndofservice.Checked, optOpen.Checked, optCalculation.Checked, optDependent.Checked, Convert.ToInt32(hdfpayelement.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfpayelement.Value), Convert.ToByte(cmbBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBasis.SelectedValue), Convert.ToDecimal(txtAmtPerc.Value), txtComments.Text.Trim(), false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    //ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_MSalaryHead_Search(Convert.ToInt32(ViewState["SalaryHeadID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalaryHeadID"].ToString()), txtSalaryHeadCode.Text.Trim(), txtSalaryHeadDescription.Text.Trim(), txtPrintName.Text.Trim(), Convert.ToByte(cmbCashFlowPosting.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCashFlowPosting.SelectedValue), chkIsBasicSalary.Checked, chkEndofservice.Checked, optOpen.Checked, optCalculation.Checked, optDependent.Checked, Convert.ToInt32(hdfpayelement.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfpayelement.Value), Convert.ToByte(cmbBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBasis.SelectedValue), Convert.ToDecimal(txtAmtPerc.Value), txtComments.Text.Trim(), false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["HR_msalaryhead_DataSet"] = Sql_MyDataSet;
                    Session["HR_msalaryhead_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    set_Link_Button_Information();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                    set_Link_Button_Information();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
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
            if (Saving_Validation(1) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        Sql_MyDataSet = (DataSet)ViewState["HR_msalaryhead_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows.Count;

                        int varDeletedSalaryHeadID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows[pvarDataSet_RowCounter]["SalaryHeadID"]; ;

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_HR.HR_MSalaryHead_Delete(varDeletedSalaryHeadID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["HR_msalaryhead_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                }
                                else
                                {
                                    //$$$ If last record was deleted and that was deleted suceessfully.
                                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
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
                                }
                                else
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                    catch
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_HR = null;
                        Sql_MyDataSet = null;
                    }

                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            //$$$ If Screen in edit mode
            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_msalaryhead_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["HR_msalaryhead_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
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
                set_Link_Button_Information();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        #endregion

        #region Navigate Button Events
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_msalaryhead_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_msalaryhead].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalaryHeadCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalaryHeadID);
                                            varControlArrayList.Add(txtSalaryHeadCode);
                                            varControlArrayList.Add(txtSalaryHeadDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            if (txtSalaryHeadCode.Text != "")
                                            {
                                                ViewState["SalaryHeadID"] = hdfSalaryHeadID.Value.ToString();
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayelementCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfpayelement);
                                            varControlArrayList.Add(txtPayelementCode);
                                            varControlArrayList.Add(txtPayelementdiscription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfpayelement.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayelementCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPrintName);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    {
                                        
                                        if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_EffectiveFrom].Controls[0] as RadDatePicker));

                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdAccountDefinationInformation_Row"] = null;
                                        }
                                    }

                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                    {

                                        if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_ChartOfAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox));
                                                }
                                                else
                                                {                                                    
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdAccountDefinationInformation_Row"] = null;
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void cmbCashFlowPosting_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            if (Convert.ToByte(cmbCashFlowPosting.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_hr_cashflowposting.Earning_Deduction)
            {
                chkEndofservice.Font.Bold = true;
                chkEndofservice.Checked = true;

            }
            else
            {
                chkEndofservice.Font.Bold = false;
                chkEndofservice.Checked = false;

            }
        }

        protected void chkEndofservice_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEndofservice.Checked == true)
            {
                cmbCashFlowPosting.SelectedValue = ((byte)BL_Common.Common.Enum_Auto_hr_cashflowposting.Earning_Deduction).ToString();
                chkEndofservice.Font.Bold = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                cmbCashFlowPosting.SelectedValue = "";
                chkEndofservice.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCashFlowPosting);
            }

        }

        protected void grdAccountDefinationInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAccountDefinationInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccountDefinationInformation, (ViewState["HR_MSalaryHead_GLMapping"] as DataSet).Tables[pconstDataSet_Table_HR_msalaryhead_GLMapping], pconst_grdAccountDefinationInformation_Edit, pconst_grdAccountDefinationInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdAccountDefinationInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountDefinationInformation.DataSource = ((DataSet)ViewState["HR_MSalaryHead_GLMapping"]);
            }
        }
        protected void grdAccountDefinationInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAccountDefinationInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbUsage_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCreditDebit_SelectedIndexChanged);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdGeneralLedgerAccountCode_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdGeneralLedgerAccountCode_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
                }
            }
        }
        protected void grdAccountDefinationInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if ((item[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (item[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                    (item[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccountCode;
                    (item[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccount;
                }
                if ((item[pconst_grdAccountDefinationInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "0")
                {
                    (item[pconst_grdAccountDefinationInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    //(item[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadNumericTextBox).Text = "49";
                }
                (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdAccountDefinationInformation_Remarks].Controls[0] as TextBox));

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            //New code---------
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }


        protected void grdAccountDefinationInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["HR_MSalaryHead_GLMapping"] = null;
                ViewState["HR_MSalaryHead_GLMapping"] = (ViewState["HR_MSalaryHead_GLMapping_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_FI_ACC_MTCDAccountDefination"] = true;
                        grdAccountDefinationInformation.Rebind();
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (txtSalaryHeadCode.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Code");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryHeadCode);
                        e.Canceled = true;
                    }

                    if ((grdAccountDefinationInformation.EditItems.Count != 0) || (grdAccountDefinationInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdAccountDefinationInformation.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MSalaryHead_GLMapping"];
                ViewState["HR_MSalaryHead_GLMapping"] = SQL_MyDataSet_Detail_Information;
            }
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MSalaryHead_GLMapping"];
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
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdAccountDefinationInformation_Delete] = false;
                            DataSet_Row[pconst_grdAccountDefinationInformation_SalaryHeadMappingID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            ViewState["HR_MSalaryHead_GLMapping"] = SQL_MyDataSet_Detail_Information;
                            grdAccountDefinationInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdAccountDefinationInformation_Edit] = true;
                            ViewState["HR_MSalaryHead_GLMapping"] = SQL_MyDataSet_Detail_Information;
                        }

                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountDefinationInformation.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MSalaryHead_GLMapping"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete].ToString()));
                    ViewState["HR_MSalaryHead_GLMapping"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_ChartOfAccountID)
                {
                    ajxmngr.Alert((ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_ChartOfAccountCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_ChartOfAccount);
                    }
                }

                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_CurrencyID)
                {
                    ajxmngr.Alert("Please Provide Currency ID");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_CurrencyID);
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert("Please Provide General Ledger Account.");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_GeneralLedgerAccount);
                    }
                }
                //if (varColumnUniqueName == pconst_grdAccountDefinationInformation_CreditDebitID)
                //{
                //    ajxmngr.Alert((ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_CreditDebitID);

                //}
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide Effective From Date.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_EffectiveFrom);

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        protected void cmbUsage_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
            }
        }
        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccountCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
                }
            }
        }

        protected void txtgrdGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text);
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow,
                        BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginCompanyID,
                        (sender as TextBox).Text,
                        Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text),
                        0,
                       false,
                        0,
                        0,
                        0
                        );//BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable,


                    if (My_DataRow != null)
                    {
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                    }
                }
            }
            else
            {
                if (Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue) == 0)
                {
                    ajxmngr.Alert((ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox));
                }
                else if ((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    ajxmngr.Alert((ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox));
                }
                else if (Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue) == 0)
                {
                    ajxmngr.Alert((ViewState["HR_msalaryhead_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_CurrencyID].Controls[0] as RadComboBox));
                }
            }

            if ((varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_EffectiveFrom].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }
        protected void cmbCreditDebit_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_CurrencyID].Controls[0] as RadComboBox));
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                    txtgrdGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }

        private void Set_Grid_Value_From_DataSet(int varTCDAccountDefinationID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varTCDAccountDefinationID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAccountDefinationInformation.DataSource = (DataSet)ViewState["HR_MSalaryHead_GLMapping"];
                    grdAccountDefinationInformation.VirtualItemCount = (ViewState["HR_MSalaryHead_GLMapping"] as DataSet).Tables[0].Rows.Count;

                    grdAccountDefinationInformation.CurrentPageIndex = 0;
                    grdAccountDefinationInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varTCDAccountDefinationID, bool varFromPageLoad)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDefinationInformation);
                if (varTCDAccountDefinationID == 0 && varFromPageLoad == true)
                {
                    ViewState["HR_MSalaryHead_GLMapping"] = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountDefinationInformation);
                    ViewState["HR_MSalaryHead_GLMapping_Original"] = (ViewState["HR_MSalaryHead_GLMapping"] as DataSet).Copy();
                }
                else if (varTCDAccountDefinationID == 0 && varFromPageLoad == false)
                {
                    (ViewState["HR_MSalaryHead_GLMapping"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["HR_MSalaryHead_GLMapping_Original"] = (ViewState["HR_MSalaryHead_GLMapping"] as DataSet).Copy();
                }
                else
                {

                    objWS_HR = new WS_MetaCube.WS_HR();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MSalaryHead_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, varTCDAccountDefinationID, objLogin_Information.LoginCompanyChartOfAccountID);

                    ViewState["HR_MSalaryHead_GLMapping"] = SQL_MyDataSet_Detail_Information;
                    ViewState["HR_MSalaryHead_GLMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit);
        }
        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }
        protected void dsUsageAccountType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsUsageAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype, (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination, objLogin_Information.LoginLanguageID, true);
        }
    }
}
