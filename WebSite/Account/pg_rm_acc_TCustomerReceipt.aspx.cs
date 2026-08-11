using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.Account
{
    public partial class pg_rm_acc_TCustomerReceipt : System.Web.UI.Page 
    {

        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt = 0;


        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvStatus.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                rqfvReceiptCategory.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCustomerReceiptNumber.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvReceiptDate.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqvfCustomerCode.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvPaymentRoute.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvReceiptAmount.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvBankCashCode.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvPayMode.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvPostingDate.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();

                rqfvInstrumentNumber.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvInstrumentDate.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvInstrumentAmount.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvMICRNo.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvBankName.ErrorMessage = (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                ////$$$ If code generation setting is automatic.

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvCustomerReceiptNumber.Enabled = false;
                }

                if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    rqfvPostingDate.Enabled = false;
                    rqfvBankCashCode.Enabled = false;
                }
                else
                {
                    rqfvPostingDate.Enabled = true;
                    rqfvBankCashCode.Enabled = true;
                }

                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    rqfvPostingDate.Enabled = false;

                    if (Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) && Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft))
                    {
                        rqfvInstrumentNumber.Enabled = true;
                        rqfvInstrumentDate.Enabled = true;
                        rqfvInstrumentAmount.Enabled = true;
                        rqfvMICRNo.Enabled = true;
                        rqfvBankName.Enabled = true;
                    }
                    else
                    {
                        rqfvInstrumentNumber.Enabled = false;
                        rqfvInstrumentDate.Enabled = false;
                        rqfvInstrumentAmount.Enabled = false;
                        rqfvMICRNo.Enabled = false;
                        rqfvBankName.Enabled = false;
                    }
                }
                else
                {
                    rqfvPostingDate.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
               
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] == null ? null : (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] == null ? null : (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["CustomerReceiptID"] = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerReceiptID"].ToString();
                ViewState["ReferenceID"] = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                cmbReceiptCategory.SelectedValue = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptCategorySoftwareSubComponentID"].ToString();
                cmbNumberingType.SelectedValue = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingDescription.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtCustomerReceiptNumber.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpReceiptDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                txtReferenceEntryNumber.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                if ((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceDocumentDate"].ToString() == "")
                {
                    dtpRefDocDate.SelectedDate = null;
                }
                else
                {
                    dtpRefDocDate.SelectedDate = Convert.ToDateTime(Convert.ToDateTime((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceDocumentDate"]));
                }
                hdfReceiptTypeID.Value = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptTypeUserDefineTypeID"].ToString();
                txtReceiptTypeCode.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptTypeUserDefineTypeCode"].ToString();
                txtReceiptTypeDescription.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptTypeUserDefineType"].ToString();
                hdfCustomerID.Value = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomerDescription.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                cmbPayCurrency.SelectedValue = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtExchangeRate.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtReceiptAmount.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReciptAmount"].ToString();
                cmbPaymentRoute.SelectedValue = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();
                hdfBankCashID.Value = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionID"].ToString();
                txtBankCashCode.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionCode"].ToString();
                txtBankCashDescription.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinition"].ToString();
                cmbPayMode.SelectedValue = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();
                if ((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PostingDate"].ToString() == "")
                {
                    dtpPostingDate.SelectedDate = null;
                }
                else
                {
                    dtpPostingDate.SelectedDate = Convert.ToDateTime(Convert.ToDateTime((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PostingDate"]));
                }
                txtParticulars.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtInstrumentNumber.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                if ((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"].ToString() == "")
                {
                    dtpInstrumentDate.SelectedDate = null;
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime(Convert.ToDateTime((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }

                txtInstrumentAmount.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentAmount"].ToString();
                txtMICRNo.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["MICRNumber"].ToString();
                txtBankName.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankName"].ToString();
                txtCharges.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Charge"].ToString();

                //Grid New Code
                ViewState["SetReadOnlyColumn"] = true;
                //Set_Grid_Value_From_DataSet((int)ViewState["CreditDebitID"], false);
                //Grid New Code

                lblCreatedBy.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count.ToString();
                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["StatusID"]));

                Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = false;
                cmbReceiptCategory.Enabled = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();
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
                /*if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                    grdItemInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["RM_ACC_TCustomerAdvanceReceipt_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_GateExitDetailID, pconst_grdItemInformation_Delete, (bool)ViewState["ScreenInEditMode"], false) == false)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString();
                    grdItemInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdItemInformation, (Session["RM_ACC_TCustomerAdvanceReceipt_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ColIndex_GateExitDetailID, pconst_grdItemInformation_ColIndex_Delete, false, pconst_grdItemInformation_ColIndex_ItemCode) == false)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                    grdItemInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }*/

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    cmbStatus.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (dtpReceiptDate.SelectedDate < objLogin_Information.LoginFinYearStartingDate || dtpReceiptDate.SelectedDate > objLogin_Information.LoginFinYearEndingDate)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    dtpReceiptDate.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((txtReceiptAmount.Text != "") && (txtReceiptAmount.Text != txtInstrumentAmount.Text) && (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)) && (Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft)))
                {
                    BL_Common.Error_Message.ShowAlert((Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
                Sql_MyDataSet = (DataSet)Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptCategorySoftwareSubComponentID"] = Convert.ToInt32(cmbReceiptCategory.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtCustomerReceiptNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpReceiptDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                if (dtpRefDocDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceDocumentDate"] = objLogin_Information.NullDate;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceDocumentDate"] = dtpRefDocDate.SelectedDate;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptTypeUserDefineTypeID"] = hdfReceiptTypeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptTypeUserDefineTypeCode"] = txtReceiptTypeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptTypeUserDefineType"] = txtReceiptTypeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerID"] = hdfCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbPayCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReciptAmount"] = txtReceiptAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionID"] = hdfBankCashID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionCode"] = txtBankCashCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinition"] = txtBankCashDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = cmbPayMode.SelectedValue;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PostingDate"] = dtpPostingDate.SelectedDate;
                if (dtpPostingDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PostingDate"] = objLogin_Information.NullDate;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PostingDate"] = dtpPostingDate.SelectedDate;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Remark"] = txtParticulars.Text;

                Sql_MyDataSet.AcceptChanges();
                Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
                objLogin_Information = null;
            }

            return varReturnVal;
        }

        #endregion

        //#region Delete_From_DataSet
        //protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        //{
        //    bool varReturnVal = true;
        //    try
        //    {
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter].Delete();
        //    }
        //    catch
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
        //        varReturnVal = false;
        //    }
        //    return varReturnVal;
        //}

        //#endregion

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbReceiptCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingDescription.Text = "";
                txtCustomerReceiptNumber.Text = "";
                dtpReceiptDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                dtpRefDocDate.SelectedDate = null;
                hdfReceiptTypeID.Value = "";
                txtReceiptTypeCode.Text = "";
                txtReceiptTypeDescription.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                cmbPayCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtReceiptAmount.Text = "";
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfBankCashID.Value = "";
                txtBankCashCode.Text = "";
                txtBankCashDescription.Text = "";
                txtAccountName.Text = "";
                txtAccountCode.Text = "";
                cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpPostingDate.SelectedDate = null;

                txtInstrumentNumber.Text = "";
                txtInstrumentAmount.Text = "";
                txtMICRNo.Text = "";
                txtBankName.Text = "";
                txtCharges.Text = "";
                dtpInstrumentDate.SelectedDate = null;

                txtParticulars.Text = "";

                //Grid New Code
                ViewState["CustomerReceiptID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;

                //Set_Grid_Value_From_DataSet((int)ViewState["CustomerReceiptID"], false);
                //Grid New Code

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = true;
                cmbReceiptCategory.Enabled = true;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["RM_ACC_TCustomerAdvanceReceipt_DataAdapter"] = null;
                Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                //{
                //    txtCustomerReceiptNumber.ReadOnly = true;
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                throw ex;
            }
        }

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


        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["METACUBEConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(query, conn);
            DataTable myDataTable = new DataTable();

            conn.Open();
            try
            {
                adapter.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }

            return myDataTable;
        }

        protected void grdDocumentDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdDocumentDetails.DataSource = GetDataTable("SELECT ProductName as [DocumentNumber], ProductName as [DocumentDate], ProductName as [Currency], ProductName as [DocumentAmount], ProductName as [TermNo], ProductName as [DueDate], ProductName as [OutstandingAmount], ProductName as [ReceivedAmountInReceiptCurrency], ProductName as [Discount], ProductName as [Panelty], ProductName as [FinanceBook], ProductName as [CostCenter], ProductName as [AdjustmentVoucher], ProductName as [DocumentType]  FROM Table_1");
        }

        protected void grdOtherAdjustment_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdOtherAdjustment.DataSource = GetDataTable("SELECT ProductName as [DocumentNumber], ProductName as [ReceiptType], ProductName as [AccountCode], ProductName as [DrCr], ProductName as [Amount], ProductName as [AccountDescription] FROM Table_1");
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbReceiptCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Customer_Receipt, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbReceiptCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptCategory.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, true, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPayMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDebitDocumentCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

        }


        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varCustomerReceiptNumber = "" + BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt + "," + Convert.ToByte(objLogin_Information.OrganizationLanguageID) + "," + Convert.ToByte(objLogin_Information.LoginLanguageID) + "," + Convert.ToInt16(objLogin_Information.LoginUserID) + ", 0," + Convert.ToInt32(objLogin_Information.LoginCompanyFinYearReferenceID) + ", 0, " + Convert.ToInt16(cmbReceiptCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptCategory.SelectedValue) + ", 0, " + "".ToString() + "," + Convert.ToDateTime(objLogin_Information.NullDate) + "," + "".ToString() + "," + Convert.ToDateTime(objLogin_Information.NullDate) + "," + Convert.ToDateTime(objLogin_Information.NullDate) + ", 0, 0, " + "".ToString() + ", 0, 0, 0, 0, " + Convert.ToDateTime(objLogin_Information.NullDate) + ", objLogin_Information.NullDate, " + "".ToString() + "," + Convert.ToDateTime(objLogin_Information.NullDate) + "," + "".ToString() + "," + "".ToString() + "," + "".ToString() + "";
            imgbtnCustomerReceiptNumber.Attributes.Add("onclick", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt) + ",'" + txtCustomerReceiptNumber.ID.ToString() + "','" + varCustomerReceiptNumber + "')");

            //string varReceiptType = "" + BL_Common.Common.Enum_SoftwareSubComponent.CustomerReceiptType + "," + objLogin_Information.OrganizationLanguageID + "," + objLogin_Information.LoginLanguageID + ", 0, " + "".ToString() + "," + "".ToString() + ", false, true";
            //imgbtnReceiptTypeCode.Attributes.Add("onclick", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + txtReceiptTypeCode.ID.ToString() + "','" + varReceiptType + "')");

            imgbtnCustomerCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) + ",'" + txtCustomerCode.ID.ToString() + "')");

            string varBankCash = "" + BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition + "," + Convert.ToByte(objLogin_Information.OrganizationLanguageID) + "," + Convert.ToByte(objLogin_Information.LoginLanguageID) + "," + "".ToString() + "," + "".ToString() + ", 0, 0, 0, false, true";
            imgbtnBankCashCode.Attributes.Add("onclick", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition) + ",'" + txtBankCashCode.ID.ToString() + "','" + varBankCash + "')");

            txtCustomerReceiptNumber.Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt) + ",'" + txtCustomerReceiptNumber.ID.ToString() + "','" + varCustomerReceiptNumber + "')");
            //txtReceiptTypeCode.Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + txtReceiptTypeCode.ID.ToString() + "','" + varReceiptType + "')");
            txtCustomerCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) + ",'" + txtCustomerCode.ID.ToString() + "')");
            txtBankCashCode.Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition) + ",'" + txtBankCashCode.ID.ToString() + "','" + varBankCash + "')");

        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] = null;
                Session["RM_ACC_TCustomerAdvanceReceipt_DataAdapter"] = null;
                Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                Session["GridEvent"] = null;
                //Session[hdfSessionName.Value] = null;

            }
        }
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpReceiptDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbPayCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, hlnkHelp);
                    txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                    txtCompanyDescription.Text = objLogin_Information.LoginCompany;
                    //hdfReceivingCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);

                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        imgbtnLanguageSetting.Visible = false;
                        imgbtnLanguageSetting_Top.Visible = false;
                    }
                    else
                    {
                        imgbtnLanguageSetting.Visible = true;
                        imgbtnLanguageSetting_Top.Visible = true;
                    }

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    Set_Component_Search_Attribute();
                    cmbNumberingType.Focus();
                    Fill_Combo();
                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    {
                        ViewState["AutomaticNumberingSystem"] = true;

                    }
                    else
                    {
                        ViewState["AutomaticNumberingSystem"] = false;

                    }
                    Set_Validator_Error_Message();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }


        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varCustomerReceiptID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            varCustomerReceiptID = 0;
            //string varTransactionnumberout;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //varError_Number = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Insert(
                //    //objLogin_Information.LoginCompanyFinYearReferenceID,
                //    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                //    Convert.ToInt16(cmbReceiptCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptCategory.SelectedValue),
                //    Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                //    txtCustomerReceiptNumber.Text.Trim(),
                //    Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceiptDate.SelectedDate),
                //    "", objLogin_Information.NullDate, txtReferenceEntryNumber.Text.Trim(),
                //    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                //    Convert.ToDateTime(dtpRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefDocDate.SelectedDate),
                //    Convert.ToInt32(hdfReceiptTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceiptTypeID.Value),
                //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                //    Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                //    Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim()),
                //    Convert.ToDecimal(txtReceiptAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReceiptAmount.Text.Trim()),
                //    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                //    Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
                //    Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                //    Convert.ToDateTime(dtpPostingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpPostingDate.SelectedDate),
                //    txtInstrumentNumber.Text.Trim(),
                //    Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInstrumentDate.SelectedDate),
                //    Convert.ToDecimal(txtInstrumentAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInstrumentAmount.Text.Trim()), txtMICRNo.Text.Trim(),
                //    txtBankName.Text.Trim(), Convert.ToDecimal(txtCharges.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCharges.Text.Trim()),
                //    txtParticulars.Text.Trim(),
                //    0, objLogin_Information.NullDate, 
                //    (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
                //    out varTransactionnumberout);

                
               // $$$ If insert into database is sucessful
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                            
                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionnumberout;
                    }
                    //$$$ If insert into database is not sucessful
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
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                        }
                    }
            }
            catch
            {
                varError_Number = -1;
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                
            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //varError_Number = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Update(
                //        Convert.ToInt32((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerReceiptID"].ToString()),
                //        Convert.ToInt32((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                //        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                //        Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceiptDate.SelectedDate),
                //        txtReferenceEntryNumber.Text.Trim(),
                //        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                //        Convert.ToDateTime(dtpRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefDocDate.SelectedDate),
                //        Convert.ToInt32(hdfReceiptTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceiptTypeID.Value),
                //        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                //        Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                //        Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim()),
                //        Convert.ToDecimal(txtReceiptAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReceiptAmount.Text.Trim()),
                //        Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                //        Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
                //        Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                //        Convert.ToDateTime(dtpPostingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpPostingDate.SelectedDate),
                //        txtInstrumentNumber.Text.Trim(),
                //        Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInstrumentDate.SelectedDate),
                //        Convert.ToDecimal(txtInstrumentAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInstrumentAmount.Text.Trim()), txtMICRNo.Text.Trim(),
                //        txtBankName.Text.Trim(), Convert.ToDecimal(txtCharges.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCharges.Text.Trim()),
                //        txtParticulars.Text.Trim(),
                //        varFromAuthorized);

                //$$$ If update into database is sucessful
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
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                }
                //$$$ If update into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                }
            }
            catch
            {
                varError_Number = -1;
            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }

        #endregion

        #region Clear_Record

        protected void Clear_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, Convert.ToInt32(ViewState["CustomerReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Authorize_Record

        protected void Authorize_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, Convert.ToInt32(ViewState["CustomerReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
            }
        }

        #endregion

        #region Reverse_Record

        protected void Reverse_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, Convert.ToInt32(ViewState["CustomerReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, false, 0, null, null) == 0)
            {
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
            }
        }

        #endregion



        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varCustomerReceiptID = 0;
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
                                    varError_Number = Insert_Record(false, out varCustomerReceiptID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Authorize_Record();
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            {
                                Reverse_Record();
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Clear_Record();
                            }
                            break;
                    }
                }
            }



            //if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    objWS_Account = new WS_MetaCube.WS_Account();

            //    string varTransactionnumberout;
            //    int varError_Number = 0;

            //    try
            //    {
            //        //$$$ If Screen is in edit mode then update record
            //        if ((bool)ViewState["ScreenInEditMode"] == true)
            //        {
            //            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            //            //*** Screen wise changes for parameters
            //            varError_Number = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Update(
            //            Convert.ToInt32((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerReceiptID"].ToString()),
            //            Convert.ToInt32((Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
            //            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
            //            Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceiptDate.SelectedDate),
            //            txtReferenceEntryNumber.Text.Trim(),
            //            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            //            Convert.ToDateTime(dtpRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefDocDate.SelectedDate),
            //            Convert.ToInt32(hdfReceiptTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceiptTypeID.Value),
            //            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
            //            Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
            //            Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim()),
            //            Convert.ToDecimal(txtReceiptAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReceiptAmount.Text.Trim()),
            //            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
            //            Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
            //            Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
            //            Convert.ToDateTime(dtpPostingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpPostingDate.SelectedDate),
            //            txtInstrumentNumber.Text.Trim(),
            //            Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInstrumentDate.SelectedDate),
            //            Convert.ToDecimal(txtInstrumentAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInstrumentAmount.Text.Trim()), txtMICRNo.Text.Trim(),
            //            txtBankName.Text.Trim(), Convert.ToDecimal(txtCharges.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCharges.Text.Trim()),
            //            txtParticulars.Text.Trim(),
            //            objLogin_Information.LoginUserID);

            //            //$$$ If update into database is sucessful
            //            if (varError_Number == 0)
            //            {
            //                //$$$ If insert into dataset is sucessful
            //                if (Update_Into_DataSet() == true)
            //                {
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
            //                }
            //                //$$$ If update into dataset is not sucessful
            //                else
            //                {
            //                    Clear_Page_Control(true);
            //                    Set_Operation_Button();

            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If update into database is not sucessful
            //            else
            //            {
            //                //$$$ If Unique Key Violation 
            //                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
            //                {
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
            //                }
            //                //$$$ If Other than Unique Key Violation 
            //                else
            //                {
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //                }
            //            }
            //        }

            //        //$$$ If Screen is in insert mode then insert record
            //        else
            //        {
            //            //*** Screen wise changes for parameters
            //            varError_Number = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Insert(
            //                BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt,
            //                objLogin_Information.LoginCompanyFinYearReferenceID,
            //                objLogin_Information.LoginLanguageID,
            //                Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
            //                Convert.ToInt16(cmbReceiptCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptCategory.SelectedValue),
            //                Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
            //                txtCustomerReceiptNumber.Text.Trim(),
            //                Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceiptDate.SelectedDate),
            //                "", objLogin_Information.NullDate, txtReferenceEntryNumber.Text.Trim(),
            //                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            //                Convert.ToDateTime(dtpRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefDocDate.SelectedDate),
            //                Convert.ToInt32(hdfReceiptTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceiptTypeID.Value),
            //                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
            //                Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
            //                Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim()),
            //                Convert.ToDecimal(txtReceiptAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReceiptAmount.Text.Trim()),
            //                Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
            //                Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
            //                Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
            //                Convert.ToDateTime(dtpPostingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpPostingDate.SelectedDate),
            //                txtInstrumentNumber.Text.Trim(),
            //                Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInstrumentDate.SelectedDate),
            //                Convert.ToDecimal(txtInstrumentAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInstrumentAmount.Text.Trim()), txtMICRNo.Text.Trim(),
            //                txtBankName.Text.Trim(), Convert.ToDecimal(txtCharges.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCharges.Text.Trim()),
            //                txtParticulars.Text.Trim(),
            //                objLogin_Information.LoginUserID,
            //                objLogin_Information.LoginUserID,
            //                (bool)ViewState["AutomaticNumberingSystem"],
            //                out varTransactionnumberout);

            //            //$$$ If insert into database is sucessful
            //            if (varError_Number == 0)
            //            {
            //                Clear_Page_Control();
            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionnumberout;
            //            }
            //            //$$$ If insert into database is not sucessful
            //            else
            //            {
            //                //$$$ If Unique Key Violation
            //                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
            //                {
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
            //                }
            //                //$$$ If Other than Unique Key Violation 
            //                else
            //                {
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //    }
            //    catch
            //    {
            //        //$$$ If Screen is in edit mode
            //        if ((bool)ViewState["ScreenInEditMode"] == true)
            //        {
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //        }
            //        //$$$ If Screen is in insert mode
            //        else
            //        {
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
            //        }
            //    }
            //    finally
            //    {
            //        objWS_Account = null;
            //    }
            //}
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varCustomerReceiptID = 0;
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
                                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, out varCustomerReceiptID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                //SearchResult = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Search(
                //    0,
                //    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                //    Convert.ToInt16(cmbReceiptCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptCategory.SelectedValue),
                //    Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                //    txtCustomerReceiptNumber.Text.Trim(),
                //    Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceiptDate.SelectedDate),
                //    "", objLogin_Information.NullDate, txtReferenceEntryNumber.Text.Trim(),
                //    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                //    Convert.ToInt32(hdfReceiptTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceiptTypeID.Value),
                //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                //    Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                //    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                //    Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
                //    Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                //    Convert.ToDateTime(dtpPostingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpPostingDate.SelectedDate),
                //    txtInstrumentNumber.Text.Trim(),
                //    Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInstrumentDate.SelectedDate),
                //    txtMICRNo.Text.Trim(),
                //    txtBankName.Text.Trim(),
                //    txtParticulars.Text.Trim(),out Sql_MyDataSet,
                //    out SQL_MyDataAdapter);

                //$$$ If in search system found records
                //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
               
                //    Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = Sql_MyDataSet;
                //    Session["RM_ACC_TCustomerAdvanceReceipt_DataAdapter"] = SQL_MyDataAdapter;

                //    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                //    ViewState["ScreenInEditMode"] = true;

                //    Set_Control_Value_From_DataSet();
                //    Set_Operation_Button();
                //    cmbReceiptCategory.Enabled = true;

                //    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                //}
                ////$$$ If in search system not found record
                //else
                //{
                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    objWS_Account = new WS_MetaCube.WS_Account();
        //    int varError_Number = 0;
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"];

        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count;

        //        int varDeletedCustomerReceiptID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerReceiptID"]);
        //        int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

        //        //$$$ If delete from dataset is successful
        //        if (Delete_From_DataSet(Sql_MyDataSet))
        //        {
        //            //*** Screen wise changes for parameter
        //            varError_Number = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Delete(varDeletedCustomerReceiptID, varReferenceID);

        //            //$$$ If delete from database is successful
        //            if (varError_Number == 0)
        //            {
        //                Sql_MyDataSet.AcceptChanges();
        //                Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = Sql_MyDataSet;

        //                //$$$ If only one record was present and that was deleted suceessfully.
        //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
        //                {
        //                    Clear_Page_Control();
        //                    Set_Operation_Button();
        //                }
        //                else
        //                {
        //                    //$$$ If last record was deleted and that was deleted suceessfully.
        //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
        //                    {
        //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
        //                    }
        //                    Set_Control_Value_From_DataSet();
        //                    Set_Navigate_Button();

        //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
        //                }
        //            }
        //            //$$$ If delete from database is not successful
        //            else
        //            {
        //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
        //                }
        //                else
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
        //                }
        //            }
        //        }
        //        //$$$ If delete from dataset is not successful
        //        else
        //        {
        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
        //        }
        //    }
        //    catch
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
        //    }
        //    finally
        //    {
        //        objWS_Account = null;
        //        Sql_MyDataSet = null;
        //    }
        //}

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TCustomerAdvanceReceipt_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }
        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
            txtAccountName.Text = "";
            txtAccountCode.Text = "";
            hdfBankCashID.Value = "";
            cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

            txtInstrumentNumber.Text = "";
            txtInstrumentAmount.Text = "";
            txtMICRNo.Text = "";
            txtBankName.Text = "";
            txtCharges.Text = "";
            dtpInstrumentDate.SelectedDate = null;

            if (cmbPaymentRoute.SelectedValue != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPayMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }

            if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtBankCashCode.Enabled = false;
                txtBankCashDescription.Enabled = false;
                imgbtnBankCashCode.Enabled = false;

                rqfvPostingDate.Enabled = false;
                rqfvBankCashCode.Enabled = false;
            }
            else
            {
                txtBankCashCode.Enabled = true;
                txtBankCashDescription.Enabled = true;
                imgbtnBankCashCode.Enabled = true;

                rqfvPostingDate.Enabled = true;
                rqfvBankCashCode.Enabled = true;
            }

            InstrumentInformation();

        }

        protected void cmbPayCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbPayCurrency.SelectedValue != "")
            {
                if (Convert.ToInt32(cmbPayCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                {
                    txtExchangeRate.Enabled = false;
                    txtExchangeRate.Text = "1";
                }
                else
                {
                    txtExchangeRate.Enabled = true;
                    txtExchangeRate.Text = "";
                }
            }
        }

        protected void cmbPayMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            InstrumentInformation();
        }

        protected void cmbReceiptCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            txtNumberingDescription.Text = "";

            if (cmbReceiptCategory.SelectedValue != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbReceiptCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptCategory.SelectedValue), objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyFinYearReferenceID, objLogin_Information.LoginUserID, 0, 0, false, true);
            }

        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "-1")
            {
                ////DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
                ////Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, "", true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, Convert.ToInt16(cmbReceiptCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptCategory.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyFinYearReferenceID, 0, Convert.ToInt32(cmbNumberingType.SelectedValue));
                ////txtNumberingDescription.Text = My_DataRow["Description"].ToString();

                Set_Numbering_System_ViewState();
            }
            else
            {
                txtNumberingDescription.Text = "";
                rqfvCustomerReceiptNumber.Enabled = true;
            }
        }

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingType.SelectedValue == Convert.ToString(BL_Common.Common.Enum_Auto_Common_NumberingType.Manual))
            {
                ViewState["AutomaticNumberingType"] = false;
                rqfvCustomerReceiptNumber.Enabled = true;
            }
            else
            {
                ViewState["AutomaticNumberingType"] = true;
                rqfvCustomerReceiptNumber.Enabled = false;
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCustomerCode.Text != "")
            {
                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //hdfCustomerID.Value = My_DataRow["ID"].ToString();
                //txtCustomerCode.Text = My_DataRow["Code"].ToString();
                //txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                //cmbPayCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            }
            else
            {
                txtCustomerDescription.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
            }
            txtCustomerCode.Focus();

        }

        protected void txtReceiptTypeCode_TextChanged(object sender, EventArgs e)
        {
            if (txtReceiptTypeCode.Text != "")
            {
                DataRow My_DataRow=null; DataSet My_DataSet = new DataSet();//SqlDataAdapter My_SqlDataAdapter;
               // Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReceiptTypeCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, BL_Common.Common.Enum_SoftwareSubComponent.CustomerReceiptType, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", txtReceiptTypeCode.Text.Trim(), false, true);
                hdfReceiptTypeID.Value = My_DataRow["ID"].ToString();
                txtReceiptTypeCode.Text = My_DataRow["Code"].ToString();
                txtReceiptTypeDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                txtReceiptTypeDescription.Text = "";
                hdfReceiptTypeID.Value = "";
                txtReceiptTypeCode.Text = "";
            }
            txtReceiptTypeCode.Focus();
        }

        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {
            if (txtBankCashCode.Text != "")
            {
                DataRow My_DataRow=null; DataSet My_DataSet = new DataSet();//SqlDataAdapter My_SqlDataAdapter;
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtBankCashCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtBankCashCode.Text.Trim(), 0, 0, 0, false, true);
                }
                else
                {
                  //  Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtBankCashCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtBankCashCode.Text.Trim(), 0, 0, 0, true, true);
                }

                hdfBankCashID.Value = My_DataRow["ID"].ToString();
                txtBankCashCode.Text = My_DataRow["Code"].ToString();
                txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                txtAccountCode.Text = My_DataRow["AccountCode"].ToString();
                txtAccountName.Text = My_DataRow["AccountName"].ToString();
            }
            else
            {
                txtBankCashDescription.Text = "";
                hdfBankCashID.Value = "";
                txtBankCashCode.Text = "";
                txtAccountCode.Text = "";
                txtAccountName.Text = "";
            }
            txtBankCashCode.Focus();
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList arr = new ArrayList();

            if (Session[BL_Common.Common.Const_Search_Component_Result_Session] != null)
            {
                string[] split = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                if (split.Length > 1)
                {

                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)
                    {
                        if (split[1].ToString() == txtCustomerReceiptNumber.ID.ToString())
                        {
                            arr.Add(txtCustomerReceiptNumber);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                        }
                    }

                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype)
                    {
                        if (split[1].ToString() == txtReceiptTypeCode.ID.ToString())
                        {
                            arr.Add(txtReceiptTypeCode);
                            arr.Add(txtReceiptTypeDescription);
                            arr.Add(hdfReceiptTypeID);
                        }
                    }

                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)
                    {
                        if (split[1].ToString() == txtCustomerCode.ID.ToString())
                        {
                            arr.Add(txtCustomerCode);
                            arr.Add(txtCustomerDescription);
                            arr.Add(hdfCustomerID);
                        }
                    }

                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)
                    {
                        if (split[1].ToString() == txtBankCashCode.ID.ToString())
                        {
                            arr.Add(txtBankCashCode);
                            arr.Add(txtBankCashDescription);
                            arr.Add(hdfBankCashID);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(null);
                            arr.Add(txtAccountCode);
                            arr.Add(txtAccountName);
                        }
                    }

                    BL_Common.Form_Common_Method.Get_Search_Component_Value((Session[BL_Common.Common.Const_Search_Component_Result_Session] as DataSet).Tables[0], arr, Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()));
                }

            }
            Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void grdOtherAdjustment_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem item in grdOtherAdjustment.Items)
                for (int i = 0; i <= 0; i++)
                {
                    item.Edit = true;
                }
            grdOtherAdjustment.Rebind();
        }

        #region InstrumentInformation
        protected void InstrumentInformation()
        {
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                rqfvPostingDate.Enabled = false;
                pnlInstrumentInformation.Enabled = true;

                if (Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft))
                {
                    rqfvInstrumentNumber.Enabled = true;
                    rqfvInstrumentDate.Enabled = true;
                    rqfvInstrumentAmount.Enabled = true;
                    rqfvMICRNo.Enabled = true;
                    rqfvBankName.Enabled = true;
                }
                else
                {
                    rqfvInstrumentNumber.Enabled = false;
                    rqfvInstrumentDate.Enabled = false;
                    rqfvInstrumentAmount.Enabled = false;
                    rqfvMICRNo.Enabled = false;
                    rqfvBankName.Enabled = false;
                }
            }
            else
            {
                rqfvPostingDate.Enabled = true;

                pnlInstrumentInformation.Enabled = false;
                txtInstrumentNumber.Text = "";
                txtInstrumentAmount.Text = "";
                txtMICRNo.Text = "";
                txtBankName.Text = "";
                txtCharges.Text = "";
                dtpInstrumentDate.SelectedDate = null;
            }
        }

        #endregion
    }
}
