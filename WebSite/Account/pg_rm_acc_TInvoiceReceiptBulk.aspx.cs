using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI.Grid;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using System.Text.RegularExpressions;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;


namespace DentaSoft.Account
{
    public partial class pg_rm_acc_TInvoiceReceiptBulk : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_TInvoiceReceipt = 0;
        const byte pconstDataSet_Table_TInvoiceReceiptDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        WS_DentaSoft.WS_Reports objWS_Report;
        //sudhir
        const string pconst_grdInvoiceDetail_Edit = "Edit";
        const string pconst_grdInvoiceDetail_Delete = "Delete";
        const string pconst_grdInvoiceDetail_InvoiceReceiptDetailID = "InvoiceReceiptDetailID";
        const string pconst_grdInvoiceDetail_ReferenceID = "ReferenceID";
        const string pconst_grdInvoiceDetail_InvoiceReceiptID = "InvoiceReceiptID";
        const string pconst_grdInvoiceDetail_PartyNature = "PartyNature#";
        const string pconst_grdInvoiceDetail_InvoiceCategory = "InvoiceCategory#";
        const string pconst_grdInvoiceDetail_ReceiptCategory = "ReceiptCategory#";
        const string pconst_grdInvoiceDetail_PartyID = "PartyID#";
        const string pconst_grdInvoiceDetail_PartyCode = "PartyCode";
        const string pconst_grdInvoiceDetail_Party = "Party";
        const string pconst_grdInvoiceDetail_InvoiceNo = "InvoiceNo#";
        const string pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdInvoiceDetail_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdInvoiceDetail_RefDocID = "RefDocID";
        const string pconst_grdInvoiceDetail_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdInvoiceDetail_RefDocNo = "RefDocNo";
        const string pconst_grdInvoiceDetail_RefDocDate = "RefDocDate";
        const string pconst_grdInvoiceDetail_RefDocDueDate = "RefDocDueDate";
        const string pconst_grdInvoiceDetail_RefDocAmount = "RefDocAmount";
        const string pconst_grdInvoiceDetail_RefDocBalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdInvoiceDetail_Amount = "Amount#";
        const string pconst_grdInvoiceDetail_AdjustedAmount = "AdjustedAmount";
        const string pconst_grdInvoiceDetail_TotalBillDiscountAmount = "TotalBillDiscountAmount";
        const string pconst_grdInvoiceDetail_SalesOrganizationID = "SalesOrganizationID";
        const string pconst_grdInvoiceDetail_DistributionChannelID = "DistributionChannelID";
        const string pconst_grdInvoiceDetail_PenaltyAmount = "PenaltyAmount";
        const string pconst_grdInvoiceDetail_IsTrustedCustomer = "IsTrustedCustomer";
        const string pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID = "EmployeeDeductionAccountDefinationID";
        const string pconst_grdInvoiceDetail_IsAdvance = "IsAdvance";
        const string pconst_grdInvoiceDetail_AdvanceAmount = "AdvanceAmount";
        const string pconst_grdInvoiceDetail_AdvanceNo = "AdvanceNo";
        const string pconst_grdInvoiceDetail_CostCenter = "CostCenter";
        const string pconst_grdInvoiceDetail_Remark = "Remark";
        const string pconst_grdInvoiceDetail_Remark1 = "Remark1";
        const string pconst_grdInvoiceDetail_Createdby = "Createdby";
        const string pconst_grdInvoiceDetail_CreationDate = "CreationDate";
        const string pconst_grdInvoiceDetail_ModifyBy = "ModifyBy";
        const string pconst_grdInvoiceDetail_ModificationDate = "ModificationDate";
        const string pconst_grdInvoiceDetail_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";

        const string pconst_grdCostCenterDetail_Delete = "Delete";

        const int pconst_grdInvoiceDetail_ColIndex_Edit = 0;
        const int pconst_grdInvoiceDetail_ColIndex_Delete = 1;
        const int pconst_grdInvoiceDetail_ColIndex_InvoiceReceiptDetailID = 2;
        const int pconst_grdInvoiceDetail_ColIndex_ReferenceID = 3;
        const int pconst_grdInvoiceDetail_ColIndex_InvoiceReceiptID = 4;
        const int pconst_grdInvoiceDetail_ColIndex_PartyNature = 5;
        const int pconst_grdInvoiceDetail_ColIndex_InvoiceCategory = 6;
        const int pconst_grdInvoiceDetail_ColIndex_ReceiptCategory = 7;
        const int pconst_grdInvoiceDetail_ColIndex_PartyID = 8;
        const int pconst_grdInvoiceDetail_ColIndex_PartyCode = 9;
        const int pconst_grdInvoiceDetail_ColIndex_Description = 10;
        const int pconst_grdInvoiceDetail_ColIndex_InvoiceNo = 11;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocSoftwareSubComponentID = 12;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocSoftwareSubComponent = 13;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocID = 14;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocReferenceID = 15;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocNo = 16;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocDate = 17;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocDueDate = 18;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocAmount = 19;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocBalanceAmount = 20;
        const int pconst_grdInvoiceDetail_ColIndex_Amount = 21;
        const int pconst_grdInvoiceDetail_ColIndex_AdjustedAmount = 22;
        const int pconst_grdInvoiceDetail_ColIndex_TotalBillDiscountAmount = 23;
        const int pconst_grdInvoiceDetail_ColIndex_SalesOrganizationID = 24;
        const int pconst_grdInvoiceDetail_ColIndex_DistributionChannelID = 25;
        const int pconst_grdInvoiceDetail_ColIndex_PenaltyAmount = 26;
        const int pconst_grdInvoiceDetail_ColIndex_IsTrustedCustomer = 27;
        const int pconst_grdInvoiceDetail_ColIndex_EmployeeDeductionAccountDefinationID = 28;
        const int pconst_grdInvoiceDetail_ColIndex_IsAdvance = 29;
        const int pconst_grdInvoiceDetail_ColIndex_AdvanceAmount = 30;
        const int pconst_grdInvoiceDetail_ColIndex_AdvanceNo = 31;
        const int pconst_grdInvoiceDetail_ColIndex_CostCenter = 32;
        const int pconst_grdInvoiceDetail_ColIndex_Remark = 33;
        const int pconst_grdInvoiceDetail_ColIndex_Remark1 = 34;
        const int pconst_grdInvoiceDetail_ColIndex_Createdby = 35;
        const int pconst_grdInvoiceDetail_ColIndex_CreationDate = 36;
        const int pconst_grdInvoiceDetail_ColIndex_ModifyBy = 37;
        const int pconst_grdInvoiceDetail_ColIndex_ModificationDate = 38;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocDetailID = 39;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationunit.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDetailOrganizationunit.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvInvoiceno.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvInvoicedate.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvPaymentMode.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvDetailPaymentMode.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvInstrumentDate.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvAmount.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvBankCashCode.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                rqfvPaymentRoute.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                rqfvDetailPaymentRoute.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] as DataSet) == null ? null : (ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_TInvoiceReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] as DataSet) == null ? null : (ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_TInvoiceReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;
                ViewState["UpdateReferenceData"] = false;

                //*** Screen wise changes
                ViewState["InvoiceReceiptID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["InvoiceReceiptID"].ToString();
                ViewState["ModuleReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["CustomerAdvanceReceiptID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceReceiptID"].ToString();
                ViewState["CustomerAdvanceReceiptRefID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceReceiptRefID"].ToString();
                ViewState["CustomerAdvanceReceiptDetailID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceReceiptDetailID"].ToString();

                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtInvoiceNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();

                dtpInvoiceDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();
                //>>
                //Set_Calendar_Property(dtpInvoiceDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TransactionDate"]));
                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpReferenceEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]));


                cmbPaymentRoute.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();
                cmbPaymentMode.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                cmbPaymentMode.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();

                hdfSalesManID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["SalesManID"].ToString();
                txtSalesManCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["SalesManCode"].ToString();
                txtSalesMan.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["SalesMan"].ToString();
                ViewState["SalesMan"] = txtSalesManCode.Text.Trim();

                cmbNumberingSystem_Adv.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem_Adv, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    hdfBankCashID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                    txtBankCashCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                    txtBankCash.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();
                }
                else
                {
                    hdfBankCashID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                    txtBankCashCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                    txtBankCash.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                }

                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;

                txtInstrumentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                chkIsPDC.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["IsPDC"].ToString());
                txtPartyBankname.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["PartyBankname"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"] == DBNull.Value)
                {
                    dtpInstrumentDate.SelectedDate = null;
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                    //Set_Calendar_Property(dtpInstrumentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDate"] == DBNull.Value)
                {
                    txtBankDate.SelectedDate = null;
                }
                else
                {
                    txtBankDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDate"]);
                    //txtBankDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDate"]).ToString("dd-MM-yyyy"));
                }
                if (txtBankDate.SelectedDate == null)
                {
                    dtpInvoiceDate.Enabled = true;
                }
                else
                {
                    dtpInvoiceDate.Enabled = false;
                }
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["Amount"].ToString());
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["AdjustedAmount"].ToString();
                txtTotalDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TotalDiscountAmount"].ToString();
                txtBankCharges.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankCharges"].ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                Set_Reversal_Information(false);
                ActivateRelatedButtons();
                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                //SetInvoiceCategoryControls(false);
                //SetPaymentCategory(false);
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, false);
                txtTotalAmount.Text = txtAmount.Text;
                ViewState["Set_Edit_Delete_Column"] = true;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows.Count.ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows.Count.ToString());
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            finally
            {
                Sql_MyDataSet = null;
                objLogin_Information = null;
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtInvoiceNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TransactionDate"] = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())));
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())));
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["SalesManID"] = Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["SalesManCode"] = txtSalesManCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["SalesMan"] = txtSalesMan.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                //if (txtBankDate.Text == "")
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDate"] = DBNull.Value;
                //}
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.Text));
                //}


                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = cmbPaymentMode.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;

                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailID"] = Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCashCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBankCash.Text.Trim();

                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailID"] = 0;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = "";
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetail"] = "";
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailID"] = 0;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = "";
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankDetail"] = "";

                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailID"] = Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtBankCashCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtBankCash.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["PartyBankname"] = txtPartyBankname.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["IsPDC"] = chkIsPDC.Checked;
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["BankCharges"] = txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["Amount"] = txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["AdjustedAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["TotalDiscountAmount"] = txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalDiscountAmount.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] = Sql_MyDataSet;
                Set_Reversal_Information(false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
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
                if (cmbNumberingSystem.Items.Count == 1 && cmbNumberingSystem.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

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

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem_Adv, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Adv_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //txtNumberingTypeDescription.Text = (cmbNumberingSystem_Adv.Items[cmbNumberingSystem_Adv.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    //Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }

            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpReferenceEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbPaymentRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.ReadOnly = true;
            paymentMode();
            SetPaymentModeControls(false);
            Set_Default_OU_Value();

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
                ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                ActivateRelatedButtons();
                txtNumberingTypeDescription.Text = "";
                txtInvoiceNo.Text = "";
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                dtpReferenceEntryDate.SelectedDate = null;
                dtpInvoiceDate.SelectedDate = null;
                hdfBankCashID.Value = "";
                txtBankCashCode.Text = "";
                txtBankCash.Text = "";
                txtBankDate.SelectedDate = null;
                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                ViewState["InvoiceReceiptID"] = 0;
                ViewState["CustomerAdvanceReceiptID"] = 0;
                ViewState["CustomerAdvanceReceiptRefID"] = 0;
                ViewState["CustomerAdvanceReceiptDetailID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                //$$$ If code generation setting is automatic.
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["Detail_Info_Changed"] = false;
                lblInvoiceNo.Font.Bold = true;
                rqfvInvoiceno.Enabled = true;
                //*** Screen wise changes
                ViewState["SalesMan"] = "";
                ViewState["UpdateReferenceData"] = false;
                cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtInstrumentNumber.Text = "";
                chkIsPDC.Checked = false;
                txtPartyBankname.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtTotalDiscountAmount.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                ViewState["grdInvoiceDetail_ItemsCount"] = 0;
                txtBankCharges.Text = "";
                txtNetPayment.Text = "";
                txtTotalAmount.Text = "";
                hdfSalesManID.Value = "";
                txtSalesMan.Text = "";
                txtSalesManCode.Text = "";
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_OU_Value();
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }
                dtpInvoiceDate.Enabled = true;
                cmbNumberingSystem.Enabled = true;
                SetPaymentModeControls(false);
                //SetPaymentCategory(false);

                Set_Reversal_Information(false);
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                rqfvReversalDate.Enabled = false;
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["RM_ACC_TInvoiceReceipt_Bulk_DataAdapter"] = null;
                ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, false);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] = null;
                if (Convert.ToInt32(ViewState["InvoiceReceiptID"].ToString() == "" ? "0" : ViewState["InvoiceReceiptID"].ToString()) == 0)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdInvoiceDetail);
                }
                //(ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                //grdInvoiceDetail.DataSource = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet);
                //grdInvoiceDetail.DataBind();

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Clear_Page_Control_After_Confirmation

        private void Clear_Page_Control_After_Confirmation()
        {
            txtInstrumentNumber.Text = "";
            dtpInstrumentDate.SelectedDate = null;

            txtAmount.Text = "";
            txtNetPayment.Text = "";

            txtTotalAmount.Text = "";
            (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
            grdInvoiceDetail.DataSource = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet);
            grdInvoiceDetail.DataBind();

            lblCreatedBy.Text = "";
            lblCreationDate.Text = "";
            lblModificationDate.Text = "";
            lblModifyBy.Text = "";

            lblAuthorizedBy.Text = "";
            lblAuthorizationDate.Text = "";
            lblReversedBy.Text = "";
            lblReversedDate.Text = "";

            lblRecord.Text = "";
            txtRecord.Text = "";
            lblRecord_Top.Text = "";
            txtRecord_Top.Text = "";
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
                int varInvoiceReceiptID,
                int varReferenceID,
                byte varSituationID,
                int varRefDocSoftwareSubComponentID,
                bool varFromPageLoad
           )
        {
            try
            {
                if (Search_Detail_Information(varInvoiceReceiptID, varReferenceID, varSituationID, varRefDocSoftwareSubComponentID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceDetail.DataSource = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"];
                    grdInvoiceDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varInvoiceReceiptID,
                int varReferenceID,
                byte varSituationID,
                int varRefDocSoftwareSubComponentID,
                bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varInvoiceReceiptID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceDetail);
                    ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varInvoiceReceiptID == 0 && varFromPageLoad == false && varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset_Original"] = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    returnVal = objWS_Account.RM_ACC_TInvoiceReceipt_Search_Detail_Information_bulk(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, varReferenceID, varInvoiceReceiptID, varSituationID, Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    0,
                    0,
                    0,
                    Convert.ToInt32(0),
                    "",
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value) : 0,
                    Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? 0 : Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
                    varRefDocSoftwareSubComponentID,
                    "",
                    "",
                    objLogin_Information.NullDate,
                    objLogin_Information.NullDate,
                    objLogin_Information.NullDate,
                    objLogin_Information.NullDate,
                    Convert.ToDecimal(0),
                    Convert.ToDecimal(0),
                    out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;

                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
                objLogin_Information = null;
            }
            return returnVal;
        }

        #endregion

        private void CheckForExistingDataAndAddNew(DataSet SQL_MyDataSet_Detail_Information)
        {
            DataRow dr_Old;
            DataRow[] dr_New = null;
            short varRefDocSoftwareSubComponentID;
            int varRefDocId, varRefDocRefID;
            DataSet SQL_MyDataSet_Detail_Information_Old = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)//&& SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varRefDocSoftwareSubComponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID]);
                    varRefDocId = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocID]);
                    varRefDocRefID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocReferenceID]);

                    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocID=" + varRefDocId + " and RefDocReferenceID=" + varRefDocRefID).Length == 0)
                    {
                        dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocID=" + varRefDocId + " and RefDocReferenceID=" + varRefDocRefID);
                        dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
                        for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
                        {
                            dr_Old[j] = dr_New[0].ItemArray[j];
                        }
                        SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
                    }
                }
                ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = SQL_MyDataSet_Detail_Information_Old;
            }
            else
            {
                ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
            }


        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"];
            decimal varTotalAmount = 0;//, varTotalDiscountAmount = 0, varTotalAdjustedAmount = 0;
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0], pconst_grdInvoiceDetail_PartyCode, pconst_grdInvoiceDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdInvoiceDetail, (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdInvoiceDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdInvoiceDetail_ColIndex_PartyNature, pconst_grdInvoiceDetail_ColIndex_InvoiceCategory, pconst_grdInvoiceDetail_ColIndex_ReceiptCategory, pconst_grdInvoiceDetail_ColIndex_PartyID, pconst_grdInvoiceDetail_ColIndex_RefDocNo) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //.. Allow Future Tran. Date Start
                if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblReferenceEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //End
                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(2) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet);

                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk), Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] = SQL_MyDataSet_MultiLanguage_Information;

                //if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate != null)
                //{
                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblInstrumentDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, hdfOUCalendarStartingDate.Value))), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                if (("2" == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, hdfOUCalendarStartingDate.Value))), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    objWS_Account = new WS_DentaSoft.WS_Account();
                    string varReturnValue = "";
                    varReturnValue = objWS_Account.RM_ACC_TInvoiceReceipt_Bulk_SavingValidations_Reverse(Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]));

                    //switch (varReturnValue)
                    //{

                    //    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                    //        {
                    //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());

                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //}
                    if (varReturnValue != "")
                    {
                        ajxmngr.Alert(varReturnValue);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Form_Common_Method.Check_InvoiveReciept_NumberingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt_reversal), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? "0" : hdfOrganizationunitID.Value)) == true && Convert.ToBoolean(ViewState["IsAdvance"].ToString()) == true)
                    {
                        ajxmngr.Alert("Customer Advance Receipt Numbering System Not Available For Reversal");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave_Top);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (Convert.ToDecimal(txtAmount.Text == "" ? "0" : txtAmount.Text) == 0)
                {
                    ajxmngr.Alert("Please Provide Received Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Delete]) == false)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]) == 0)
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Amount, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]);
                    }
                }
                if (Convert.ToDecimal(txtAmount.Text) != varTotalAmount)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                ///-------------------
                if (("2" != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))) && (("2" != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled)))))
                {
                    //$$ DebitCredit Validation
                    // if session null then it will search the data and then validate
                    //if (Convert.ToInt16(cmbPartyNature.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                    if (Convert.ToInt16(3017) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                    {
                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] == null)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk), Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, false);

                            if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                            {
                                // Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] =SQL_MyDataSet_Detail_Information;
                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdInvoiceDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] != null)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet).Tables[0.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdInvoiceDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                //$$ Date Validations & Amount Validations***
                if (("2" == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                {
                    //Date Validations
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varReturnValue = 0;
                    varReturnValue = objWS_Account.RM_ACC_TInvoiceReceipt_SavingValidations(0,
                        Convert.ToByte(cmbPaymentRoute.SelectedValue),
                        Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value) : 0,
                        Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? 0 : Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                        0,
                        objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]),
                        Convert.ToByte(objLogin_Information.LocalCurrencyID),
                        0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text.Trim()),
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
);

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
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    objWS_Account = new WS_DentaSoft.WS_Account();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyNature"]) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Delete]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_InvoiceReceiptDetailID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_InvoiceReceiptDetailID].ToString()) == 0 && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"]) != 12199)
                            {
                                varReturnValue = 0;
                                varReturnValue = objWS_Account.RM_ACC_TInvoiceReceipt_SavingValidations_Detail_Bulk(objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["InvoiceReceiptID"]),
                                Convert.ToInt32(ViewState["ModuleReferenceID"]),
                                Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocReferenceID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocDetailID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocDetailID].ToString()),
                                Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocAmount]),
                                Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]),
                                 Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocBalanceAmount"]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_SalesOrganizationID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_DistributionChannelID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_PenaltyAmount]),
                                Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_IsTrustedCustomer]),
                                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue),
                                Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)),
                                Convert.ToInt32(0),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID]),
                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
);
                                if (varReturnValue != 0)
                                {
                                    switch (varReturnValue)
                                    {

                                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }

                                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }

                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Amount, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive:
                                            {
                                                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Edit, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                    }
                                }
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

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
                lblInvoiceNo.Font.Bold = true;
                lblInvoiceNo.Font.Italic = true;
                rqfvInvoiceno.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblInvoiceNo.Font.Bold = false;
                lblInvoiceNo.Font.Italic = false;
                rqfvInvoiceno.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
            }
            Set_Focus_To_Next_Possible_Control(txtOrganizationUnitCode);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            if (cmbPaymentRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (cmbPaymentRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_reversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesManCode, txtSalesManCode.ID, imgbtnSalesManCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk);

        }

        private int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                //$$$ If Screen is in edit mode then update record

                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"];
                decimal IsAdvanceAmt = 0;
                //Get_IsAdvanceAmt((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet));
                DateTime varInstrumentdate = Convert.ToDateTime(Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) || (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit)) ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))));
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.RM_ACC_TInvoiceReceipt_Bulk_Update(Convert.ToInt32(ViewState["InvoiceReceiptID"].ToString()), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString()),
                                                                                txtInvoiceNo.Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate.ToString()), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate.ToString()), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpReversalDate.SelectedDate.ToString())),
                                                                                Convert.ToInt32(hdfSalesManID.Value == "" ? "0" : hdfSalesManID.Value), Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                                                                                Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                                                                                Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value) : 0,
                                                                                Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? 0 : Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
                                                                                txtInstrumentNumber.Text.Trim(),
                                                                                varInstrumentdate,
                                                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                                                Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text.Trim()),
                                                                                Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                                                                                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim()),
                                                                                Convert.ToDecimal(txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalDiscountAmount.Text.Trim()),
                                                                                Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text.Trim()),
                                                                                0,
                                                                                0,
                                                                                txtRemark.Text, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, txtPartyBankname.Text.Trim(),
                                                                                Convert.ToBoolean(ViewState["UpdateReferenceData"]), (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet),
                                                                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet).Copy()),
                                                                                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet).Copy()),
                                                                                ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet)),
                                                                                Convert.ToBoolean(ViewState["IsAdvance"]), IsAdvanceAmt, Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"].ToString() == "0" ? "0" : ViewState["CustomerAdvanceReceiptID"].ToString()), Convert.ToInt32(ViewState["CustomerAdvanceReceiptRefID"].ToString() == "0" ? "0" : ViewState["CustomerAdvanceReceiptRefID"].ToString()),
                                                                                Convert.ToInt32(ViewState["CustomerAdvanceReceiptDetailID"].ToString() == "0" ? "0" : ViewState["CustomerAdvanceReceiptDetailID"].ToString()),
                                                                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                                                                Convert.ToByte(2),
                                                                                Convert.ToInt32(cmbNumberingSystem_Adv.SelectedValue == "" ? "0" : cmbNumberingSystem_Adv.SelectedValue),
                                                                                txtReversalNumber.Text,
                                                                                Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate),
                                                                             chkIsPDC.Checked
                                                                            );

                Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    //$$$ If update into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button, out string varTransactionNumber)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            varTransactionNumber = "";
            DateTime varInstrumentdate = Convert.ToDateTime(Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) || (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit)) ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))));
            decimal IsAdvanceAmt = Get_IsAdvanceAmt((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet));
            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters

                varError_Number = objWS_Account.RM_ACC_TInvoiceReceipt_bulk_Insert(Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    2,
                    txtInvoiceNo.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())),
                    txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), Convert.ToByte(cmbPaymentRoute.SelectedValue), Convert.ToByte(cmbPaymentMode.SelectedValue),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value) : 0,
                    Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? 0 : Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
                    txtInstrumentNumber.Text.Trim(), varInstrumentdate,
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text.Trim()),
                    Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim()),
                    Convert.ToDecimal(txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalDiscountAmount.Text.Trim()),
                    Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text.Trim()),
                    0,
                    0,
                    txtRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, txtPartyBankname.Text.Trim(), (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet)),
                    ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet).Copy()),
                    ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet))
                    , out varTransactionNumber, Convert.ToBoolean(ViewState["IsAdvance"].ToString()), IsAdvanceAmt, Convert.ToInt32(cmbNumberingSystem_Adv.SelectedValue == "" ? "0" : cmbNumberingSystem_Adv.SelectedValue), Convert.ToInt32(hdfSalesManID.Value == "" ? "0" : hdfSalesManID.Value), chkIsPDC.Checked
                    );

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["InvoiceReceiptNo"] = varTransactionNumber;
                    //BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    //ViewState["ConfirmationPostBack_Save"] = true;

                    ViewState["Search_From_TextChange"] = true;
                    txtInvoiceNo.Text = varTransactionNumber;
                    btnSearch_Click(null, null);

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
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        protected void txtBankCharges_TextChanged(object sender, EventArgs e)
        {
            txtNetPayment.Text = Convert.ToString(Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text));
        }

        //protected void txtAmount_TextChanged(object sender, EventArgs e)
        //{
        //    txtNetPayment.Text = Convert.ToString(Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text));

        //    if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType || txtAmount.Text == "")
        //    {
        //        if (grdInvoiceDetail.Items.Count != 0)
        //        {
        //            btnAutoAdjust_Click(sender, e);
        //        }
        //    }

        //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdInvoiceDetail.ID, txtAmount.ID, true);
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
        //}

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_reversal, 0, Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt16(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString());
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[pconstDataSet_Table_TInvoiceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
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


        protected void Reverse_Record_Customer_Advc(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt_reversal, 0,
                Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["CustomerAdvanceReceiptRefID"]), 0, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account,
                BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[0].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[0].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[0].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate.ToString();
                ((DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"]).Tables[0].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                //ajxmngr.Alert(lblCustomerAdvanceNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        }
        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }
        protected void Set_Reversal_Information(bool varSetFocus)
        {
        }
        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk) + ",'" + ViewState["InvoiceReceiptID"].ToString() + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "',0,true," + varSituationID + ")", true);
        }

        #region Activate_Related_Buttons

        private void SetRelatedButtonsAttributes()
        {
            lnkbtnCustomerAdvance.Attributes.Add("OnClick", "Open_Customer_Advance()");
            lnkbtnCustomerDebitCreditNote.Attributes.Add("OnClick", "Open_Customer_DebitCredit_Note()");
            lnkbtnCustomerAdjustmentVoucher.Attributes.Add("OnClick", "Open_Customer_AdjustmentVoucher()");
            ActivateDeactivateRelatedButtons();
        }

        private void ActivateDeactivateRelatedButtons()
        {
            string varUrl_Advance = "";
            short varSoftwareSubComponentID_Advance = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Advance, ref varUrl_Advance);

            if (varUrl_Advance != "")
            {
                lnkbtnCustomerAdvance.Enabled = true;
            }
            else
            {
                lnkbtnCustomerAdvance.Enabled = false;
                lnkbtnCustomerAdvance.Attributes.Remove("OnClick");
            }

            string varUrl_Note = "";
            short varSoftwareSubComponentID_Note = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Note, ref varUrl_Note);

            if (varUrl_Note != "")
            {
                lnkbtnCustomerDebitCreditNote.Enabled = true;
            }
            else
            {
                lnkbtnCustomerDebitCreditNote.Enabled = false;
                lnkbtnCustomerDebitCreditNote.Attributes.Remove("OnClick");
            }

            string varUrl_Voucher = "";
            short varSoftwareSubComponentID_Voucher = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Voucher, ref varUrl_Voucher);

            if (varUrl_Voucher != "")
            {
                lnkbtnCustomerAdjustmentVoucher.Enabled = true;
            }
            else
            {
                lnkbtnCustomerAdjustmentVoucher.Enabled = false;
                lnkbtnCustomerAdjustmentVoucher.Attributes.Remove("OnClick");
            }
        }

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["InvoiceReceiptID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk + "," + 0 + ")");
                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtInvoiceNo.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "INVOICE RECEIPT DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.InvoiceReceipt;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["InvoiceReceiptID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["InvoiceReceiptID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["grdInvoiceDetail_ItemsCount"] = 0;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["ConfirmationPostBack_PartyNature"] = false;
                    // 
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["CustomerAdvanceReceiptID"] = 0;
                    ViewState["CustomerAdvanceReceiptRefID"] = 0;
                    ViewState["CustomerAdvanceReceiptDetailID"] = 0;

                    ViewState["SalesMan"] = "";
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_Reversal_Information(false);
                    ActivateRelatedButtons();
                    SetRelatedButtonsAttributes();
                    // BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmInvoicePayment, 12084, 2, "Ar", "Metacube", "Common_i18N");
                    // BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmInvoicePayment, 12084, 2, "Ar", "Metacube_Old", "Common_i18N");
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdInvoiceDetail.Columns[pconst_grdInvoiceDetail_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdInvoiceDetail.Columns[pconst_grdInvoiceDetail_ColIndex_Remark1].Visible = false;
                    }
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, true);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    btnAccountEffect.Visible = false;
                    btnAccountEffect_Top.Visible = false;

                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    }

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtInvoiceNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    Page_Locking_Setup();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objLogin_Information = null;
                    objWS_Account = null;
                }
            }
        }

        #region Operation Button

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TInvoice_receipt_Bulk.rpt"));
            if (objWS_Report.Invoice_Receipt_Bulk(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(ViewState["InvoiceReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }

        protected void lnkbtnSMCollection_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) != objLogin_Information.NullDate)
            {
                if (Convert.ToInt32(0) != 0)
                {
                    objWS_Report = new WS_DentaSoft.WS_Reports();

                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_Salesman_Collection.rpt"));
                    //if (objWS_Report.Salesman_Collection(Session, this, myReportDocument, Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToInt32(0), txtSalesManCode.Text, txtSalesMan.Text, txtOrganizationunitdescription.Text) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    //    return;
                    //}
                }
                else
                {

                }
            }
            else
            {

            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            string varTransactionNumber = "";
            if (Page.IsValid)
            {
                int varError_Number = 0;
                txtCalculateAmount(null, null);
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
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
                        varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.Save, out varTransactionNumber);
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.RM_ACC_TInvoiceReceipt_Search_bulk(0, 0, 0, 0, txtInvoiceNo.Text == "" ? "" : txtInvoiceNo.Text.Trim(), objLogin_Information.NullDate,
                "", objLogin_Information.NullDate, txtReversalNumber.Text == "" ? "" : txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, 0, 0, "", 0, 0, 0, 0, "", objLogin_Information.NullDate, 0, 0, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.RM_ACC_TInvoiceReceipt_Search_bulk(0, Convert.ToByte(2), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    txtInvoiceNo.Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString()))), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), 0,
                    0,
                    0,
                    0,
                    Convert.ToInt32(0),
                    "",
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value) : 0,
                    Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) ? 0 : Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value),
                    txtInstrumentNumber.Text.Trim(),
                    Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    0,
                    txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] = Sql_MyDataSet;
                    Session["RM_ACC_TInvoiceReceipt_Bulk_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Account = null;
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
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TInvoiceReceipt_Bulk_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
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
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    //int varInvoiceReceiptID = 0;
                    string varTransactionNumber = "";
                    switch (Convert.ToByte(2))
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
                                varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, out varTransactionNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionNumber;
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), false);
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        #endregion

        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoiceReceipt].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search Component

        protected void imgbtnInvoiceNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInvoiceNo_textChanged(sender, e);
        }

        protected void txtInvoiceNo_textChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, txtInvoiceNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, txtInvoiceNo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                txtReversalNumber.Text = "";
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtInvoiceNo.Text = My_DataRow["Transactionnumber"].ToString();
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

        protected void txtSalesManCodeSearch_TextChanged(object sender, EventArgs e)
        {

        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfOrganizationunitID.Value != "" && grdInvoiceDetail.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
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
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void imgbtnBankCashCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCashCode_TextChanged(sender, e);
        }

        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                txtBankCashCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            if (Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Receipt route");
                txtBankCashCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            DataRow My_DataRow;
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text.Trim(), false, false, Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(), Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
            }
            hdfBankCashID.Value = My_DataRow["ID"].ToString();
            txtBankCashCode.Text = My_DataRow["Code"].ToString();
            txtBankCash.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() != "")
            {
                Set_Focus_To_Next_Possible_Control(txtBankCashCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
            }
        }
        #endregion

        #region  grid information

        protected void grdInvoiceDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceDetail.DataSource = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"];
            }
        }

        protected void grdInvoiceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            ViewState["Set_Edit_Delete_Column"] = true;
            grdInvoiceDetail.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
        }

        protected void grdInvoiceDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdInvoiceDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceDetail, (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0], pconst_grdInvoiceDetail_Edit, pconst_grdInvoiceDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdInvoiceDetail,
                    pconst_grdInvoiceDetail_Amount,
                    pconst_grdInvoiceDetail_CreationDate,
                    pconst_grdInvoiceDetail_ModificationDate);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] == grdInvoiceDetail.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];

                        txtPartyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), e);
                    }
                    else if (Convert.ToInt16(varGridSearchComponent[3] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];

                        txtPartyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), e);
                    }
                    else if (Convert.ToInt16(varGridSearchComponent[3] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];

                        txtPartyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), e);
                    }
                    else if (Convert.ToInt16(varGridSearchComponent[3] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];

                        txtPartyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        protected void grdInvoiceDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varAmount = 0;
            if ((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdInvoiceDetail_Delete]) == false)
                    {
                        varAmount = varAmount + Convert.ToDouble(row["Amount"]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdInvoiceDetail_Amount)
            {
                e.Result = varAmount;
            }
            if (varAmount > 0)
            {
                txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAmount.ToString());
            }
        }


        protected void grdInvoiceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceDetail, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, true, Session, item, true, pconst_grdInvoiceDetail_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                int varInvoiceReceiptID = Convert.ToInt16((item[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text);

                if ((item[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked == false)
                {
                    (item[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                    (item[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Enabled = false;
                }
                (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = false;
                (item[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Employee").Visible = false;
                (item[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Supplier").Visible = false;
                (item[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).Height = 50;
                (item[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                short varInvoiceCategory = 0;

                varInvoiceCategory = Convert.ToInt16((item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text);
                if (varInvoiceCategory == (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)
                {
                    (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                ViewState["RowIndex"] = grdInvoiceDetail.Items.Count;
                if ((item[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                }
                else
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                    combo.Text = (item[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text;
                }
                if ((item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedIndex >= 0 && (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedValue != "12160")
                {
                    (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).Items.Remove((item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedIndex);
                }
                if ((item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedIndex >= 0 && (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedValue != "12160")
                {
                    (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).Items.Remove((item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedIndex);
                }
                (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedValue = "12160";
                (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).Enabled = false;

                if ((item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "12013" && (item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "3046";
                }

                //(item[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).Enabled = false;
                //(item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;

                //(item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).Enabled = false;
                //(item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;
                //if ((item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate != null)
                //{
                //    (item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate.ToString());
                //}
                //if ((item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate != null)
                //{
                //    (item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate);
                //}

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, item, grdInvoiceDetail,
                  pconst_grdInvoiceDetail_RefDocDate,
                  pconst_grdInvoiceDetail_RefDocDueDate,
                  pconst_grdInvoiceDetail_RefDocAmount,
                  pconst_grdInvoiceDetail_RefDocBalanceAmount,
                  pconst_grdInvoiceDetail_Amount,
                  pconst_grdInvoiceDetail_CreationDate,
                  pconst_grdInvoiceDetail_ModificationDate);

                (item[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdInvoiceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), (item[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdInvoiceDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName))
            {
                if (
                    //(Convert.ToDecimal(grdInvoiceDetail.Items[e.Item.ItemIndex][pconst_grdInvoiceDetail_RefDocBalanceAmount].Text == "" ? "0" : grdInvoiceDetail.Items[e.Item.ItemIndex][pconst_grdInvoiceDetail_RefDocBalanceAmount].Text) <= 0) && 
                    ((e.CommandName == RadGrid.EditCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Editing Not Allowed as it creates Mismatch in Outstanding Amount.Please delete the entry and Insert again");
                    return;
                }
            }
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = null;
                ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset_Original"] as DataSet).Copy();
                ViewState["TCustomerDebitCreditNoteWOInvoice_Detail_SerialNo"] = 0;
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
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdInvoiceDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;
                    RadComboBox combo = (RadComboBox)e.Item.FindControl("cmbInvoiceNo");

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
                            //if (combo.SelectedValue == "0")
                            //{
                            //    ajxmngr.Alert("Please Provide Invoice No.");
                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                            //    e.Canceled = true;
                            //    return;
                            //}
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdInvoiceDetail_Delete] = false;
                                DataSet_Row[pconst_grdInvoiceDetail_InvoiceReceiptDetailID] = 0;
                                DataSet_Row["InvoiceNo"] = combo.Text;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row["InvoiceNo"] = combo.Text;
                                DataSet_Row[pconst_grdInvoiceDetail_Edit] = true;
                                ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInvoiceDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceDetail_Delete].ToString()));
                    ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdInvoiceDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceDetail_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).TextChanged += new EventHandler(txtDetailAmount_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).CheckedChanged += new EventHandler(ChkIsAdvance_CheckedChanged);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceDetail, pconst_grdInvoiceDetail_Amount);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPartyCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceDetail.ID);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbPartyNature_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbReceiptCategory_SelectedIndexChanged);
            }
        }

        protected void ChkIsAdvance_CheckedChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["IsAdvance"] = false;
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked)
            {
                ViewState["IsAdvance"] = true;
                (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text) - Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text)).ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "0";
            }
        }

        protected void txtDetailAmount_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            RadComboBox combo = (RadComboBox)varGridEditableItem.FindControl("cmbInvoiceNo");
            if (Convert.ToInt16((varGridEditableItem[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                if (combo.SelectedValue == "" || combo.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Provide Invoice No.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                    return;
                }
            }
            if (Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != 12199)
            {
                if ((varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text != "" && Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text) > 0)
                {
                    if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text) > Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text))
                    {
                        (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = true;
                        (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Enabled = false;
                        (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text) - Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text)).ToString();
                    }
                    else if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text) == Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text))
                    {
                        (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                        (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Enabled = false;
                        (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "0";
                    }
                    else if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text) < Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text))
                    {
                        (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                        (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Enabled = false;
                        (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "0";
                    }
                    if ((varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked)
                    {
                        ViewState["IsAdvance"] = true;
                    }
                    else
                    {
                        ViewState["IsAdvance"] = false;
                    }
                    txtCalculateAmount(sender, e);
                }
                else
                {
                    (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Enabled = false;
                    (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "0";
                    if ((varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked)
                    {
                        ViewState["IsAdvance"] = true;
                    }
                    else
                    {
                        ViewState["IsAdvance"] = false;
                    }
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = true;
                (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Enabled = false;
                (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text)).ToString();
                if ((varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked)
                {
                    ViewState["IsAdvance"] = true;
                }
                else
                {
                    ViewState["IsAdvance"] = false;
                }
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox));
        }

        protected void txtCalculateAmount(object sender, EventArgs e)
        {
            decimal varTotalAmount = 0;
            foreach (DataRow row in (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows)
            {
                if (Convert.ToBoolean(row["Delete"]) == false)
                {
                    varTotalAmount = varTotalAmount + Convert.ToDecimal(row["Amount"]);
                }
            }
            txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
        }

        #endregion

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
        }

        protected void cmbInvoiceSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Set_Attribute_ForInvoiceSubCategory(false);
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdInvoiceDetail.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Currency"] = true;
                return;
            }
            if (Convert.ToInt32(hdfBankCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashID.Value) != 0)
            {
                //hdfBankCashID.Value = "";
                //txtBankCashCode.Text = "";
                //txtBankCash.Text = "";
            }
            currencyChange();
            ViewState["Currency"] = cmbCurrency.SelectedValue;

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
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
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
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

            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten));
            txtInvoiceNo.Text = "";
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

        protected void txtPartyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            if (hdfOrganizationunitID.Value == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            if (Convert.ToInt16((varGridEditableItem[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()), out My_DataRow);
                //cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            }
            else if (Convert.ToInt16((varGridEditableItem[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, (sender as TextBox).Text.ToString(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                //cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            }
            else if (Convert.ToInt16((varGridEditableItem[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()), out My_DataRow, 1, 0, 0,objLogin_Information.LoginOrganizationID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            }
            else if (Convert.ToInt16((varGridEditableItem[pconst_grdInvoiceDetail_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
            (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()),
            out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
            (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID,
            BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);

                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = Convert.ToBoolean(false);
                (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = 0.ToString();

            }

            (varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            //ViewState["Currency"] = cmbCurrency.SelectedValue;
            ViewState["SearchComponentButtonClicked"] = false;
            ViewState["PartyCode"] = My_DataRow["Code"].ToString();
            ViewState["PartyID"] = My_DataRow["ID"].ToString();
            ViewState["PartyDescription"] = My_DataRow["Description"].ToString();
            RadComboBox combo = (RadComboBox)varGridEditableItem.FindControl("cmbInvoiceNo");
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                combo.Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = null;
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                combo.Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = null;
            }
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
            }
            currencyChange();
            if ((varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                if (Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == 12199)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                    combo.SelectedValue = "1";
                    cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                }
            }
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdInvoiceDetail.ID, (sender as Control).ID, true);
            ViewState["Currency"] = cmbCurrency.SelectedValue;
        }

        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbPaymentMode.Items.Clear();
            paymentMode();
            SetPaymentModeControls(true);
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

            txtBankCashCode.Text = "";
            txtBankCash.Text = "";
            hdfBankCashID.Value = "";

        }

        protected void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetPaymentModeControls(true);
        }

        private void SetPaymentModeControls(bool varSetFocus)
        {
            Set_Atribute_For_Search_Component_And_Link_Window();
            if (cmbPaymentMode.SelectedValue != "" && cmbPaymentMode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
                {
                    rqfvInstrumentNumber.Enabled = false;
                    rqfvInstrumentDate.Enabled = false;
                    //rqfvPartyBankname.Enabled = false;

                    lblInstrumentNumber.Font.Bold = false;
                    lblInstrumentDate.Font.Bold = false;
                    lblPartyBankname.Font.Bold = false;

                    txtInstrumentNumber.Text = "";
                    txtPartyBankname.Text = "";
                    txtPartyBankname.ReadOnly = true;
                    dtpInstrumentDate.SelectedDate = null;
                    txtInstrumentNumber.ReadOnly = true;
                    chkIsPDC.Checked = false;
                    chkIsPDC.Enabled = false;
                    dtpInstrumentDate.Enabled = true;
                    txtBankCharges.Text = "";
                    txtBankCharges.Enabled = false;

                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                    }
                }
                else
                {
                    if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        rqfvInstrumentNumber.Enabled = false;
                        rqfvInstrumentDate.Enabled = false;
                        //rqfvPartyBankname.Enabled = false;
                        lblPartyBankname.Font.Bold = false;
                        lblInstrumentNumber.Font.Bold = false;
                        lblInstrumentDate.Font.Bold = false;

                        txtInstrumentNumber.Text = "";
                        txtPartyBankname.Text = "";
                        txtPartyBankname.ReadOnly = true;
                        dtpInstrumentDate.SelectedDate = null;
                        txtInstrumentNumber.ReadOnly = true;
                        chkIsPDC.Checked = false;
                        chkIsPDC.Enabled = false;
                        dtpInstrumentDate.Enabled = true;

                    }
                    else
                    {
                        rqfvInstrumentNumber.Enabled = true;
                        rqfvInstrumentDate.Enabled = true;

                        //rqfvPartyBankname.Enabled = true;
                        lblPartyBankname.Font.Bold = false;

                        lblInstrumentNumber.Font.Bold = true;
                        lblInstrumentDate.Font.Bold = true;
                        txtPartyBankname.ReadOnly = false;
                        txtInstrumentNumber.ReadOnly = false;
                        dtpInstrumentDate.Enabled = true;
                        txtAdjustmentAmount.Text = "";
                        chkIsPDC.Checked = false;
                        chkIsPDC.Enabled = true;
                        txtTotalDiscountAmount.Text = "";
                    }
                    //Set_MultiLanguage_Attribute(Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.InvoicePaymentReceipt_PaymentMode));
                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                    }
                    txtNetPayment.Text = Convert.ToString(Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text));
                    txtBankCharges.Enabled = true;
                }
            }
            else
            {
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;

                //rqfvPartyBankname.Enabled = false;
                lblPartyBankname.Font.Bold = false;


                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;

                txtInstrumentNumber.Text = "";

                dtpInstrumentDate.SelectedDate = null;
                txtAmount.Text = "";
                txtPartyBankname.ReadOnly = true;
                txtPartyBankname.Text = "";
                txtInstrumentNumber.ReadOnly = true;
                chkIsPDC.Checked = false;
                chkIsPDC.Enabled = false;
                dtpInstrumentDate.Enabled = true;
                txtAdjustmentAmount.Text = "";
                txtTotalDiscountAmount.Text = "";

                txtBankCharges.Enabled = false;
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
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



        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });



            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk), (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }

                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.CallingCodeBehindEvent:
                    {
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];
                        if (e1 != null)
                        {
                            txtCalculateAmount(sender, e);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID, false);
                        }


                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtInvoiceNo.Text = ViewState["InvoiceReceiptNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["InvoiceReceiptNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceReceiptNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control_After_Confirmation();
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["InvoiceReceiptNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceReceiptNo"];
                                }
                            }
                            ViewState["InvoiceReceiptNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {

                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PartyNature"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                            }
                            else
                            {
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);

                            ViewState["ConfirmationPostBack_PartyNature"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerCategory"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                //SetInvoiceCategoryControls(false);
                            }
                            else
                            {
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_CustomerCategory"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OneTimeRegular"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                //cmbOneTimeRegular_SelectedIndexChanged(sender, e);
                            }
                            else
                            {
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_OneTimeRegular"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PartyName"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                //txtPartyName_TextChanged(sender, e);
                            }
                            else
                            {
                            }
                            ViewState["ConfirmationPostBack_PartyName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbPaymentTo.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, true);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk)] = null;
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentTo);
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SalesMan"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                txtSalesManCode_TextChanged(sender, e);
                            }
                            else
                            {
                            }
                            ViewState["ConfirmationPostBack_SalesMan"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Currency"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }
                                (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.Rebind();
                                hdfBankCashID.Value = "";
                                txtBankCashCode.Text = "";
                                txtBankCash.Text = "";
                                cmbCurrency_SelectedIndexChanged(sender, e);

                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtBankCashCode.ID, false);

                            }
                            else
                            {
                                cmbCurrency.SelectedValue = ViewState["Currency"].ToString();
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                            ViewState["ConfirmationPostBack_Currency"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID, false);
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk);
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
                            if (varSearchComponent.Length > 1)
                            {

                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationunitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationunitdescription);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOrganizationunitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankCashID);
                                                varControlArrayList.Add(txtBankCashCode);
                                                varControlArrayList.Add(txtBankCash);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfBankCashID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Possible_Control(txtBankCashCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankCashID);
                                                varControlArrayList.Add(txtBankCashCode);
                                                varControlArrayList.Add(txtBankCash);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfBankCashID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Possible_Control(txtBankCashCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdInvoiceDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdInvoiceDetail_PartyCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_36, varSearchComponent.Length);

                                                        hdfSoftwareSubComponentID.Value = "";
                                                        RadComboBox combo = (RadComboBox)(e1.Item as GridEditableItem).FindControl("cmbInvoiceNo");
                                                        if (((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                                                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                                                            combo.Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = null;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                                                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = null;
                                                            ViewState["PartyCode"] = ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox).Text;
                                                            ViewState["PartyID"] = ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text;
                                                            ViewState["PartyDescription"] = ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox).Text;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesManCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesManID);
                                                varControlArrayList.Add(txtSalesManCode);
                                                varControlArrayList.Add(txtSalesMan);
                                                ViewState["SalesMan"] = txtSalesManCode.Text.Trim();
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfSalesManID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Possible_Control(grdInvoiceDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdInvoiceDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdInvoiceDetail_PartyCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_InvoiceNo].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdInvoiceDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdInvoiceDetail_PartyCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                        {
                                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID, false);
                                            //if (hdfSearchComponent.Value != "")
                                            //{
                                            //if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            //{
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdInvoiceDetail_PartyCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox);

                                                //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.None);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);


                                                if (((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = 0.ToString();
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = 0.ToString();
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = Convert.ToBoolean(false);
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = 0.ToString();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox));
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdInvoiceDetail, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox).Text);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdInvoiceDetail_Row"] = null;
                                            //}
                                            //}
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TSundryReceipt:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TSupplierAdvace_Receipt:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:
                                        {

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote:
                                        {

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv:
                                        {

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv:
                                        {

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale:
                                        {

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                                        {

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                                        {

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale:
                                        {

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                                        {

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt:
                                        {

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtInvoiceNo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                if (txtInvoiceNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtReversalNumber);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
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
                        }
                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
            hdfSearchComponent.Value = "";
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varSundryPaymentDetailID, varPartyID;
            byte varDebitCreditID = 0;
            decimal varAmount;
            varAmount = Convert.ToDecimal((item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text));
            varSundryPaymentDetailID = Convert.ToInt32((item[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text);
            //varDebitCreditID = Convert.ToByte((item[pconst_grdCostCenterDetail_CreditDebitID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdCostCenterDetail_CreditDebitID].Controls[0] as RadComboBox).SelectedValue);
            varPartyID = Convert.ToInt32((item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text);
            if (varPartyID == 0)
            {
                ajxmngr.Alert("Please Provide Party Code.");
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
                }
                return;
            }
            if (varAmount == 0)
            {
                ajxmngr.Alert("Please Provide Amount");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox));
                return;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk) + "," + Convert.ToInt32(ViewState["InvoiceReceiptID"]) + "," + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "," + varSundryPaymentDetailID + ",'" + Server.UrlEncode((item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + varDebitCreditID + ",false)", true);
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + "," + Convert.ToInt32(ViewState["SundryPaymentID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varSundryPaymentDetailID + ",'" + Server.UrlEncode((item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + varDebitCreditID + ",false)", true);
        }

        protected void Set_Focus_To_Next_Possible_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtInvoiceNo.Text == "" && Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtInvoiceNo.Text == "" && Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
            }
            else if (sender == dtpInvoiceDate)
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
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
                else if (txtExchangeRate.ReadOnly == false && txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (lblInstrumentNumber.Font.Bold == true && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (lblPartyBankname.Font.Bold == true && txtPartyBankname.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyBankname);
                }
                else if (lblInstrumentDate.Font.Bold == true && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
            }
            else if (sender == dtpReferenceEntryDate)
            {
                if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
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
                else if (txtExchangeRate.ReadOnly == false && txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (lblInstrumentNumber.Font.Bold == true && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (lblPartyBankname.Font.Bold == true && txtPartyBankname.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyBankname);
                }
                else if (lblInstrumentDate.Font.Bold == true && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
            }
            else if (sender == txtBankCashCode)
            {
                if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (lblInstrumentNumber.Font.Bold == true && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (lblPartyBankname.Font.Bold == true && txtPartyBankname.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyBankname);
                }
                else if (lblInstrumentDate.Font.Bold == true && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
            }
            else if (sender == dtpInstrumentDate)
            {
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
            }
            else if (sender == dtpReversalDate)
            {
                if (dtpReversalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalRemark);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    //Set_Calendar_Property(sender, varSelectedDate);
                    Set_Focus_To_Next_Possible_Control(sender);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void btnAutoAdjust_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType || txtAmount.Text == "")
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                    return;
                }
                if (grdInvoiceDetail.Items.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return;
                }

                SQL_MyDataSet_Detail_Information = (ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] as DataSet);
                decimal varAdjustedAmount = 0, varBalanceCanBeAdjust = 0;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Edit] = false;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount] = 0;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_IsAdvance] = false;
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) > varAdjustedAmount)
                    {
                        if (varBalanceCanBeAdjust > 0)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount] = varBalanceCanBeAdjust - (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount])) < 0 ? varBalanceCanBeAdjust : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount];
                        }
                        else
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount]) > Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) ? Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) : Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount]);
                        }

                        varAdjustedAmount = varAdjustedAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]);
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Edit] = true;
                        varBalanceCanBeAdjust = Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) - varAdjustedAmount;
                    }
                }
                txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAdjustedAmount.ToString());
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["RM_ACC_TInvoiceReceipt_Bulk_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                grdInvoiceDetail.Rebind();
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAutoAdjust);
            }

        }

        public decimal Get_IsAdvanceAmt(DataSet MyDataSet)
        {
            decimal varIsAdvAmount = 0;
            decimal varBalanceAmount = 0;
            decimal varAmount = 0;

            for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(MyDataSet.Tables[0].Rows[i][pconst_grdInvoiceDetail_Delete].ToString()) == false)
                {
                    if (Convert.ToBoolean(MyDataSet.Tables[0].Rows[i][pconst_grdInvoiceDetail_IsAdvance].ToString()))
                    {
                        varBalanceAmount = varBalanceAmount + Convert.ToDecimal(MyDataSet.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount].ToString());
                        varAmount = varAmount + Convert.ToDecimal(MyDataSet.Tables[0].Rows[i]["Amount"].ToString());
                    }
                }
            }
            varIsAdvAmount = varAmount - varBalanceAmount;
            return varIsAdvAmount;
        }

        protected void btnOpenGL_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            short varSoftwareSubComponent = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement);
            short varReportTypeID = 1;
            bool varShowPhaseWise = true;
            bool varIsConsolidated = false;
            bool varIsLedgerStatement = true;
            byte varNatureOfBusinessID = 0;
            string varNatureOfBusiness = "";
            int varChartofaccountID = 0;
            string varChartofaccountCode = "";
            string varChartofaccount = "";
            int varCompanyID = 0;
            string varCompanyCode = "";
            string varCompany = "";
            byte varCurrencyID = 0;
            int varGLAccountGroupID = 0;
            string varGLAccountGroupCode = "";
            string varGLAccountGroup = "";
            int varGLAccountID = 0;
            string varGLAccountCode = "";
            string varGLAccount = "";
            byte varSelectionType = 1;
            string varSelection = "Select Single";
            DateTime varFromDate;
            DateTime varToDate;
            bool varIsAccountGroup = false;
            bool varIsLedgerGroup = false;
            bool varIncludeZeroBalance = true;
            bool varIndividualPages = false;
            bool varDisplayInformationInLocalCurrency = false;
            string varLedger_Stmt_Acct_ActyDataSetName = "NewDataSet";
            string varLedger_Stmt_Acct_ActyTableName = "Table1";
            DataSet varLedger_Stmt_Acct_ActyxmlText = null;
            int varOrderBy = 1;
            bool varShowRemarksParticular = false;
            int varOrganizationunitID = 0;
            varFromDate = DateTime.Now.AddDays(-365);
            varToDate = DateTime.Now;
            varCurrencyID = Convert.ToByte(cmbCurrency.SelectedValue);
            varChartofaccountID = Convert.ToInt32(objLogin_Information.LoginCompanyChartOfAccountID.ToString());
            varCompanyID = Convert.ToInt32(objLogin_Information.LoginCompanyID.ToString());

            WS_DentaSoft.WS_Reports objWS_Report;
            objWS_Report = new WS_DentaSoft.WS_Reports();

            varOrganizationunitID = Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement.rpt"));
            if (objWS_Report.Ledger_Statement_Detail_Account_Activity_New(Session, this, myReportDocument,
            varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness,
            varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID,
            varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate,
            varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName,
            varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText, varOrderBy,varShowRemarksParticular, varOrganizationunitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnOpenGL);
                return;
            }
        }

        protected void lnkbtnAdvanceNo_Click(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;

            string varCustAdvNo;
            varCustAdvNo = (sender as LinkButton).Text;
            if (varCustAdvNo != "")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_CustomerAdvanceReceipt('" + varCustAdvNo + "');", true);
            }
        }

        protected void dsPartyNatureID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPartyNatureID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Receipt_PartyType, false, false);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPartyNatureID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.SundryPayment_BulkOther, false, true);
        }

        protected void dsInvoiceCategory_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsInvoiceCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.InvoiceReceipt_Customer_Category, false, false);
        }
        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Reversal_Information(true);
        }

        protected void dsReceiptCategory_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReceiptCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.LoginLanguageID, false);
        }

        protected void cmbInvoiceNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            if ((sender as RadComboBox).SelectedValue == "" && (sender as RadComboBox).SelectedValue != "1" && Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != 12199)
            {
                ajxmngr.Alert("Please Provide Valid Invoice No.");
                (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (sender as RadComboBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
                return;
            }
            if ((sender as RadComboBox).SelectedValue != "0" && (sender as RadComboBox).SelectedValue != "1" && Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != 12199)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                returnVal = objWS_Account.RM_ACC_TInvoiceReceipt_Invoice_bulk(Convert.ToInt32((sender as RadComboBox).SelectedValue), (sender as RadComboBox).Text, Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, 0, out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                {
                    (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["InvoiceReceiptDetailID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ReferenceID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["InvoiceReceiptID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocSoftwareSubComponent"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocNo"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocDate"].ToString());
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocAmount"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocBalanceAmount"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Amount"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["AdjustedAmount"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["SalesOrganizationID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DistributionChannelID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["PenaltyAmount"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["IsTrustedCustomer"].ToString());
                    (varGridEditableItem[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["EmployeeDeductionAccountDefinationID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Remark"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Remark1"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Createdby"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["CreationDate"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ModifyBy"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ModificationDate"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocDetailID"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["IsAdvance"].ToString());
                    (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["AdvanceAmount"].ToString();
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocDueDate"].ToString());
                    if ((varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox));
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    (sender as RadComboBox).SelectedValue = "0";
                    if ((varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text == "")
                    {
                        ajxmngr.Alert("Provide Invoice No. is already Used.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
                    }
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = 1.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = 1.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = 1.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = 12023.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "Customer Advance Receipt";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = 1.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginReferenceID.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = "RefDocNo";
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate;
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = 1.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = Convert.ToBoolean(true);
                (varGridEditableItem[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = objLogin_Information.LoginUser;
                (varGridEditableItem[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = objLogin_Information.ServerDate.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = objLogin_Information.LoginUser;
                (varGridEditableItem[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = objLogin_Information.ServerDate.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = 1.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = Convert.ToBoolean(true);
                (varGridEditableItem[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate;
                if ((varGridEditableItem[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox));
                }
            }
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdInvoiceDetail_PartyNature)
                {
                    ajxmngr.Alert("Please Provide Party Nature");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, varItemIndex, pconst_grdInvoiceDetail_PartyNature, false);
                }
                if (varColumnUniqueName == pconst_grdInvoiceDetail_InvoiceCategory)
                {
                    ajxmngr.Alert("Please Provide Invoice Category");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, varItemIndex, pconst_grdInvoiceDetail_InvoiceCategory, false);
                }
                if (varColumnUniqueName == pconst_grdInvoiceDetail_ReceiptCategory)
                {
                    ajxmngr.Alert("Please Provide Receipt Category");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, varItemIndex, pconst_grdInvoiceDetail_ReceiptCategory, false);
                }
                if (varColumnUniqueName == pconst_grdInvoiceDetail_PartyID)
                {
                    ajxmngr.Alert("Please Provide Party Code");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, varItemIndex, pconst_grdInvoiceDetail_PartyCode, false);
                }
                if (varColumnUniqueName == pconst_grdInvoiceDetail_InvoiceNo)
                {
                    ajxmngr.Alert("Please Select Invoice No.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, varItemIndex, pconst_grdInvoiceDetail_InvoiceNo, false);
                }
                if (varColumnUniqueName == pconst_grdInvoiceDetail_Amount)
                {
                    ajxmngr.Alert("Please Provide Amount");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, varItemIndex, pconst_grdInvoiceDetail_Amount, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }
        protected void imgbtnSalesManCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesManCode_TextChanged(sender, e);
        }
        protected void txtSalesManCode_TextChanged(object sender, EventArgs e)
        {

            if (hdfOrganizationunitID.Value == "")
            {
                txtSalesManCode.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtSalesManCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesManCode.ID, out My_DataRow, 3, 0, 0);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtSalesManCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesManCode.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );
            ViewState["ImageButtonClicked"] = false;
            hdfSalesManID.Value = My_DataRow["ID"].ToString();
            txtSalesManCode.Text = My_DataRow["Code"].ToString();
            txtSalesMan.Text = My_DataRow["Description"].ToString();
            ViewState["SalesMan"] = txtSalesManCode.Text.Trim();
            if (hdfSalesManID.Value != "")
            {
                Set_Focus_To_Next_Possible_Control(txtSalesManCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_Account objWS_Account;
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            string varReturnValue = "";
            varReturnValue = objWS_Account.RM_ACC_TInvoiceReceipt_Bulk_SavingValidations_Reverse(Convert.ToInt32(ViewState["InvoiceReceiptID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]));
            if (varReturnValue != "")
            {
                ajxmngr.Alert(varReturnValue);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                return;
            }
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
                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[0].Rows.Count;

                    int varDeletedInvoiceReceiptID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[(int)ViewState["DataSet_RowCounter"]]["InvoiceReceiptID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);


                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.InvoiceReceipt_Bulk_Delete(varDeletedInvoiceReceiptID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["RM_ACC_TInvoiceReceipt_Bulk_DataSet"] = Sql_MyDataSet;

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
                                Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                }
            }
        }
        protected void cmbPartyNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            RadComboBox cmbInvoiceNo = (RadComboBox)item.FindControl("cmbInvoiceNo");
            if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdInvoiceDetail.ID);
                cmbInvoiceNo.Enabled = true;
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "3046";
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = false;//Attributes.Remove("Other");
            }
            else if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdInvoiceDetail.ID);
                cmbInvoiceNo.Enabled = true;
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "3046";
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = false;//Attributes.Remove("Other");
                (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedValue = "12160";
                (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).Enabled = false;
            }
            else if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdInvoiceDetail.ID);
                cmbInvoiceNo.Enabled = true;
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "3046";
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = false;//Attributes.Remove("Other");
            }
            else if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceDetail_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdInvoiceDetail.ID);
                cmbInvoiceNo.Enabled = false;
                cmbInvoiceNo.Text = "";
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "12069";
                (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = 0.ToString();
                (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = 0.ToString();
                (item[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = Convert.ToBoolean(false);
                (item[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = 0.ToString();
                (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).SelectedValue = "12069";
                (item[pconst_grdInvoiceDetail_InvoiceCategory].Controls[0] as RadComboBox).Enabled = false;
            }
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
            }
            (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox).Text = "";
            (item[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox).Text = "";
            (item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text = "0";
            RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
            BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
        }
        protected void cmbReceiptCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as RadComboBox).SelectedValue == "3046")
            {
                (item[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = (item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate;
                (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = false;
                (item[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = (item[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text;
                (item[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                (item[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = (item[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text;
                (item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = (item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
            }
            else
            {
                (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_Party].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text = "0";
                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdInvoiceDetail_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdInvoiceDetail_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, 0,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));

                (item[pconst_grdInvoiceDetail_InvoiceReceiptDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_InvoiceReceiptID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponent].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocNo].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_PenaltyAmount].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_IsTrustedCustomer].Controls[0] as CheckBox).Checked = false;
                (item[pconst_grdInvoiceDetail_EmployeeDeductionAccountDefinationID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_Createdby].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_ModifyBy].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceDetail_IsAdvance].Controls[0] as CheckBox).Checked = false;
                (item[pconst_grdInvoiceDetail_AdvanceAmount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInvoiceDetail_PartyCode].Controls[0] as TextBox));
            }
        }
        protected void lnkbtnVoucher_Click(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            string varCustAdvNo;
            varCustAdvNo = (sender as LinkButton).Text;
            if (varCustAdvNo != "")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TVoucher();", true);
            }
        }
        protected void cmbNumberingSystem_Adv_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Adv_Type_Defined()
        {
            if (cmbNumberingSystem_Adv.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (cmbNumberingSystem_Adv.Items.Count == 1 && cmbNumberingSystem_Adv.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk, txtInvoiceNo.Text, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information;


                DataTable table;
                table = SQL_MyDataSet_Detail_Information.Tables[0];
                object sumObject, sumObject1;
                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject), 2)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1), 2)).ToString();

                grdAccountEffect.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void dtpInvoiceDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //Check for Lock setup
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page_Locking_Setup();
            //
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (dtpInvoiceDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk), Convert.ToInt32(objLogin_Information.LoginUserID), dtpInvoiceDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpInvoiceDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["RM_ACC_TInvoiceReceipt_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
            }
        }

    }
}