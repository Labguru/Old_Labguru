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
    public partial class pg_rm_acc_TAdjustmentVoucher : System.Web.UI.Page 
    {
        #region Variable Declaration

        const byte pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher = 0;

        const byte pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit = 0;
        const byte pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit = 1;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdDebitDocumentInformation_Select = "Select";
        const string pconst_grdDebitDocumentInformation_SupplierAdjustmentVoucherDetailID = "SupplierAdjustmentVoucherDetailID";
        const string pconst_grdDebitDocumentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdDebitDocumentInformation_SupplierAdjustmentVoucherID = "SupplierAdjustmentVoucherID";
        const string pconst_grdDebitDocumentInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdDebitDocumentInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdDebitDocumentInformation_RefDocID = "RefDocID";
        const string pconst_grdDebitDocumentInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdDebitDocumentInformation_RefDocNo = "RefDocNo";
        const string pconst_grdDebitDocumentInformation_RefDocDate = "RefDocDate";
        const string pconst_grdDebitDocumentInformation_CurrencyID = "CurrencyID";
        const string pconst_grdDebitDocumentInformation_Currency = "Currency";
        const string pconst_grdDebitDocumentInformation_ExchangeRate = "ExchangeRate";
        const string pconst_grdDebitDocumentInformation_DocumentAmount = "DocumentAmount";
        const string pconst_grdDebitDocumentInformation_Amount = "Amount#";
        const string pconst_grdDebitDocumentInformation_BalanceAmount = "BalanceAmount";
        const string pconst_grdDebitDocumentInformation_BaseAmount = "BaseAmount";
        const string pconst_grdDebitDocumentInformation_TotalBaseAmount = "BaseAmount";
        const string pconst_grdDebitDocumentInformation_Createdby = "Createdby";
        const string pconst_grdDebitDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdDebitDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdDebitDocumentInformation_ModificationDate = "ModificationDate";

        const int pconst_grdDebitDocumentInformation_ColIndex_Select = 0;
        const int pconst_grdDebitDocumentInformation_ColIndex_SupplierAdjustmentVoucherDetailID = 1;
        const int pconst_grdDebitDocumentInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdDebitDocumentInformation_ColIndex_SupplierAdjustmentVoucherID = 3;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocSoftwareSubComponent = 5;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocID = 6;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocNo = 8;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocDate = 9;
        const int pconst_grdDebitDocumentInformation_ColIndex_CurrencyID = 10;
        const int pconst_grdDebitDocumentInformation_ColIndex_Currency = 11;
        const int pconst_grdDebitDocumentInformation_ColIndex_ExchangeRate = 12;
        const int pconst_grdDebitDocumentInformation_ColIndex_DocumentAmount = 13;
        const int pconst_grdDebitDocumentInformation_ColIndex_Amount = 14;
        const int pconst_grdDebitDocumentInformation_ColIndex_BalanceAmount = 15;
        const int pconst_grdDebitDocumentInformation_ColIndex_BaseAmount = 16;
        const int pconst_grdDebitDocumentInformation_ColIndex_Createdby = 17;
        const int pconst_grdDebitDocumentInformation_ColIndex_CreationDate = 18;
        const int pconst_grdDebitDocumentInformation_ColIndex_ModifyBy = 19;
        const int pconst_grdDebitDocumentInformation_ColIndex_ModificationDate = 20;

        const string pconst_grdCreditDocumentInformation_Select = "Select";
        const string pconst_grdCreditDocumentInformation_SupplierAdjustmentVoucherDetailID = "SupplierAdjustmentVoucherDetailID";
        const string pconst_grdCreditDocumentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdCreditDocumentInformation_SupplierAdjustmentVoucherID = "SupplierAdjustmentVoucherID";
        const string pconst_grdCreditDocumentInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdCreditDocumentInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdCreditDocumentInformation_RefDocID = "RefDocID";
        const string pconst_grdCreditDocumentInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdCreditDocumentInformation_RefDocNo = "RefDocNo";
        const string pconst_grdCreditDocumentInformation_RefDocDate = "RefDocDate";
        const string pconst_grdCreditDocumentInformation_CurrencyID = "CurrencyID";
        const string pconst_grdCreditDocumentInformation_Currency = "Currency";
        const string pconst_grdCreditDocumentInformation_ExchangeRate = "ExchangeRate";
        const string pconst_grdCreditDocumentInformation_PayTermID = "PayTermID";
        const string pconst_grdCreditDocumentInformation_PayTermCode = "PayTermCode";
        const string pconst_grdCreditDocumentInformation_PayTerm = "PayTerm";
        const string pconst_grdCreditDocumentInformation_DocumentAmount = "DocumentAmount";
        const string pconst_grdCreditDocumentInformation_Amount = "Amount#";
        const string pconst_grdCreditDocumentInformation_BalanceAmount = "BalanceAmount";
        const string pconst_grdCreditDocumentInformation_BaseAmount = "BaseAmount";
        const string pconst_grdCreditDocumentInformation_TotalBaseAmount = "BaseAmount";
        const string pconst_grdCreditDocumentInformation_Createdby = "Createdby";
        const string pconst_grdCreditDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdCreditDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdCreditDocumentInformation_ModificationDate = "ModificationDate";

        const int pconst_grdCreditDocumentInformation_ColIndex_Select = 0;
        const int pconst_grdCreditDocumentInformation_ColIndex_SupplierAdjustmentVoucherDetailID = 1;
        const int pconst_grdCreditDocumentInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdCreditDocumentInformation_ColIndex_SupplierAdjustmentVoucherID = 3;
        const int pconst_grdCreditDocumentInformation_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdCreditDocumentInformation_ColIndex_RefDocSoftwareSubComponent = 5;
        const int pconst_grdCreditDocumentInformation_ColIndex_RefDocID = 6;
        const int pconst_grdCreditDocumentInformation_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdCreditDocumentInformation_ColIndex_RefDocNo = 8;
        const int pconst_grdCreditDocumentInformation_ColIndex_RefDocDate = 9;
        const int pconst_grdCreditDocumentInformation_ColIndex_CurrencyID = 10;
        const int pconst_grdCreditDocumentInformation_ColIndex_Currency = 11;
        const int pconst_grdCreditDocumentInformation_ColIndex_ExchangeRate = 12;
        const int pconst_grdCreditDocumentInformation_ColIndex_PayTermID = 13;
        const int pconst_grdCreditDocumentInformation_ColIndex_PayTermCode = 14;
        const int pconst_grdCreditDocumentInformation_ColIndex_PayTerm = 15;
        const int pconst_grdCreditDocumentInformation_ColIndex_DocumentAmount = 16;
        const int pconst_grdCreditDocumentInformation_ColIndex_Amount = 17;
        const int pconst_grdCreditDocumentInformation_ColIndex_BalanceAmount = 18;
        const int pconst_grdCreditDocumentInformation_ColIndex_BaseAmount = 19;
        const int pconst_grdCreditDocumentInformation_ColIndex_Createdby = 20;
        const int pconst_grdCreditDocumentInformation_ColIndex_CreationDate = 21;
        const int pconst_grdCreditDocumentInformation_ColIndex_ModifyBy = 22;
        const int pconst_grdCreditDocumentInformation_ColIndex_ModificationDate = 23;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes              
                rqfvOrganizationUnit.ErrorMessage = (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAdjustmentVoucherNumber.ErrorMessage = (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvAdjustmentVoucherDate.ErrorMessage = (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvSupplier.ErrorMessage = (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvDebitDocCurrency.ErrorMessage = (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] == null ? null : (Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] == null ? null : (Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                pvarDataSet_RowCounter = varRowCounter;
                //*** Screen wise changes
                ViewState["SupplierAdjustmentVoucherID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SupplierAdjustmentVoucherID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;

                txtAdjustmentVoucherNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"]) == objLogin_Information.NullDate)
                {
                    dtpAdjustmentVoucherDate.SelectedDate = null;
                }
                else
                {
                    dtpAdjustmentVoucherDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                }

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["EntryDate"]) == objLogin_Information.NullDate)
                {
                    dtpEntryDate.SelectedDate = null;
                }
                else
                {
                    dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                }

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                Set_Numbering_System_ViewState();

                cmbNumberingType.Enabled = false;
                txtSupplierCode.ReadOnly = true;

                hdfSupplierID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                cmbDebitDocumentCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtRemarks.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == objLogin_Information.NullDate)
                {
                    dtpEntryDate.SelectedDate = null;
                }
                else
                {
                    dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                }

                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false, 0, 0);

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count.ToString();

                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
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
                Sql_MyDataSet = (Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationUnit"] = txtOrganizationUnit.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtAdjustmentVoucherNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpAdjustmentVoucherDate.SelectedDate;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingType.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SupplierID"] = hdfSupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplier.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbDebitDocumentCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == objLogin_Information.NullDate)
                {
                    dtpEntryDate.SelectedDate = null;
                }
                else
                {
                    dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                }

                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                Sql_MyDataSet.AcceptChanges();
                Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
               
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                ViewState["ReferenceID"] = 0;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                txtAdjustmentVoucherNumber.Text = "";
                dtpAdjustmentVoucherDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingType.Text = "";
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                cmbCreditDocumentCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtRemarks.Text = "";
                txtReversalNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                txtReversalRemark.Text = "";

                cmbCreditDocumentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCreditDocumentCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtDocumentNumberFrom.Text = "";
                txtDocumentNumberTo.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;
                dtpDocumentDateTo.SelectedDate = null;

                txtReversalNumber.Text = "";
                txtReversalRemark.Text = "";
                dtpReversalDate.SelectedDate = null;

                ViewState["Set_Edit_Delete_Column_Debit"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["SupplierAdjustmentVoucherID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;

                txtSupplierCode.ReadOnly = false;
                imgbtnSupplier.Enabled = true;

                txtOrganizationUnitCode.ReadOnly = false;
                rqfvSupplier.Enabled = true;

                cmbNumberingType.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false, 0, 0);

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["RM_Acc_TCutomerAdjustmentVoucher_DataAdapter"] = null;
                Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = null;
                Session["RM_Acc_TCutomerAdjustmentVoucher"] = null;

                SetLoginPurchasingOrganizationDetail();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, txtAdjustmentVoucherNumber, txtAdjustmentVoucherNumber.ID, imgbtnAdjustmentVoucherNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
        }

        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["SupplierAdjustmentVoucherID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["SupplierAdjustmentVoucherID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["SupplierAdjustmentVoucherID"].ToString() + "',0,0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["SupplierAdjustmentVoucherID"].ToString() + "',0,0,true,0)");
        //    }

        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["SupplierAdjustmentVoucherID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["SupplierAdjustmentVoucherID"].ToString() + "',0,0,true,0)", true);
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet
        //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSupplierAdjustmentVoucherID, int varReferenceID, bool varFromPageLoad, bool varGetDetail, byte varCreditDebitID, byte varCurrencyID)
        {
            try
            {
                if (Search_Detail_Information(varSupplierAdjustmentVoucherID, varReferenceID, varFromPageLoad, varGetDetail, varCreditDebitID, varCurrencyID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varGetDetail == true)
                    {
                        if (varCreditDebitID == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                        {
                            BL_Common.Grid_Common_Function.Clear_Grid(grdDebitDocumentInformation);

                            grdDebitDocumentInformation.DataSource = ((DataSet)Session["RM_Acc_TCutomerAdjustmentVoucherDetail"]).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit];
                            grdDebitDocumentInformation.VirtualItemCount = ((DataSet)Session["RM_Acc_TCutomerAdjustmentVoucherDetail"]).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit].Rows.Count;
                            grdDebitDocumentInformation.DataBind();
                        }
                        else
                        {
                            BL_Common.Grid_Common_Function.Clear_Grid(grdCreditDocumentInformation);

                            grdCreditDocumentInformation.DataSource = ((DataSet)Session["RM_Acc_TCutomerAdjustmentVoucherDetail"]).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit];
                            grdCreditDocumentInformation.VirtualItemCount = ((DataSet)Session["RM_Acc_TCutomerAdjustmentVoucherDetail"]).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit].Rows.Count;
                            grdCreditDocumentInformation.DataBind();
                        }
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Clear_Grid(grdDebitDocumentInformation);
                        BL_Common.Grid_Common_Function.Clear_Grid(grdCreditDocumentInformation);

                        grdDebitDocumentInformation.DataSource = ((DataSet)Session["RM_Acc_TCutomerAdjustmentVoucherDetail"]).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit];
                        grdDebitDocumentInformation.VirtualItemCount = ((DataSet)Session["RM_Acc_TCutomerAdjustmentVoucherDetail"]).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit].Rows.Count;
                        grdDebitDocumentInformation.DataBind();

                        grdCreditDocumentInformation.DataSource = ((DataSet)Session["RM_Acc_TCutomerAdjustmentVoucherDetail"]).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit];
                        grdCreditDocumentInformation.VirtualItemCount = ((DataSet)Session["RM_Acc_TCutomerAdjustmentVoucherDetail"]).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit].Rows.Count;
                        grdCreditDocumentInformation.DataBind();

                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSupplierAdjustmentVoucherID, int varReferenceID, bool varFromPageLoad, bool varGetDetail, byte varCreditDebit, byte varCurrencyID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varSupplierAdjustmentVoucherID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDebitDocumentInformation);
                    DataTable dt = new DataTable();
                    dt = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCreditDocumentInformation).Tables[0].Copy();
                    dt.TableName = "Table2";
                    SQL_MyDataSet_Detail_Information.Tables.Add(dt.Clone());

                    Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["RM_Acc_TCutomerAdjustmentVoucherDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varSupplierAdjustmentVoucherID == 0 && varFromPageLoad == false)
                {
                    (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit].Rows.Clear();
                    (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit].Rows.Clear();

                    Session["RM_Acc_TCutomerAdjustmentVoucherDetail_Original"] = (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    //*** Screen wise changes for parameter
                    if (varCreditDebit == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                    {
                        //SQL_MyDataSet_Detail_Information = objWS_Account.RM_Acc_TCutomerAdjustmentVoucher_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.RoleTypeID, 0, objLogin_Information.LoginUserID, 0, varReferenceID, varSupplierAdjustmentVoucherID, varGetDetail, varCreditDebit, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, txtDocumentNumberTo.Text, Convert.ToDateTime(dtpDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpDocumentDateFrom.SelectedDate), Convert.ToDateTime(dtpDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate : dtpDocumentDateTo.SelectedDate), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), varCurrencyID);
                        Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["RM_Acc_TCutomerAdjustmentVoucherDetail_Original"] = (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Copy();
                    }
                    else
                    {
                        //SQL_MyDataSet_Detail_Information = objWS_Account.RM_Acc_TCutomerAdjustmentVoucher_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.RoleTypeID, 0, objLogin_Information.LoginUserID, 0, varReferenceID, varSupplierAdjustmentVoucherID, varGetDetail, varCreditDebit, 0, 0, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), varCurrencyID);
                        Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["RM_Acc_TCutomerAdjustmentVoucherDetail_Original"] = (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Copy();
                    }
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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
               
                //BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
               // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDebitDocumentCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditDocumentCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditDocumentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Supplier_Adjusment_Voucher_Credit, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDebitDocumentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Supplier_Adjusment_Voucher_Debit, false, false);

        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Fill_Combo();
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbCreditDocumentCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            cmbDebitDocumentCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            Set_Value_To_DateTime_Controls();
            SetLoginPurchasingOrganizationDetail();
        }
        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpAdjustmentVoucherDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }
        #endregion

        #region SetLoginPurchasingOrganizationDetail

        private void SetLoginPurchasingOrganizationDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingType.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
            }
            else
            {
                try
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, false, txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                    hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                    txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                    txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

                    if (My_DataRow["ID"].ToString() == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                        }
                        else
                        {
                            txtNumberingType.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                        }
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganizationUnit.Enabled = false;
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                catch
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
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

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblAdjustmentVoucherNumber.Font.Bold = true;
                rqfvAdjustmentVoucherNumber.Enabled = true;
                if (txtAdjustmentVoucherNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                }
                else
                {
                    Setting_Focus_To_First_Possible_Control();
                }
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblAdjustmentVoucherDate.Font.Bold = false;
                rqfvAdjustmentVoucherDate.Enabled = false;
                Setting_Focus_To_First_Possible_Control();
            }
        }

        #region Setting_Focus_To_First_Possible_Control
        protected void Setting_Focus_To_First_Possible_Control()
        {

            //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && cmbNumberingType.SelectedValue != Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            //{
            if (dtpAdjustmentVoucherDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAdjustmentVoucherDate);
            }
            else if (dtpEntryDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            }
            else if (txtSupplierCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else if (cmbCreditDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentCurrency);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
            }
        }
        #endregion

        #region Component Search

        protected void imgbtnAdjustmentVoucherNumber_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, txtAdjustmentVoucherNumber.Text.Trim(), true, true, txtAdjustmentVoucherNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, 0, 0, 0, 0, txtAdjustmentVoucherNumber, 0, BL_Common.Common.Enum_SituationID.One);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfAdjustmentVoucherID.Value = My_DataRow["ID"].ToString();
                txtAdjustmentVoucherNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
        }

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnDocumentNumberFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentNumberFrom_TextChanged(sender, e);
        }

        protected void imgbtnDocumentNumberTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentNumberTo_TextChanged(sender, e);
        }
        protected void imgbtnDebitDocumentNumberTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDebitDocumentNumberTo_TextChanged(sender, e);
        }
        protected void imgbtnDebitDocumentNumberFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDebitDocumentNumberFrom_TextChanged(sender, e);
        }
        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_textChanged(sender, e);
        }

        #endregion

        #region Text Change

        protected void btnGetAllDebitDocumentDetails_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(cmbDebitDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentCurrency.SelectedValue));
        }

        protected void btnGetCreditDetails_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(cmbCreditDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentCurrency.SelectedValue));
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        txtNumberingType.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }

                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }
        protected void cmbCreditDocumentType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, txtDocumentNumberTo, txtDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, txtDocumentNumberFrom, txtDocumentNumberFrom.ID, imgbtnDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased, txtDocumentNumberTo, txtDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased, txtDocumentNumberFrom, txtDocumentNumberFrom.ID, imgbtnDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased, txtDocumentNumberTo, txtDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased, txtDocumentNumberFrom, txtDocumentNumberFrom.ID, imgbtnDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtDocumentNumberTo, txtDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtDocumentNumberFrom, txtDocumentNumberFrom.ID, imgbtnDocumentNumberFrom.ID, "", 0, "");
            }
        }
        protected void cmbDebitDocumentType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                pnlReversalInfo.Enabled = true;
                txtReversalNumber.Enabled = true;
                dtpReversalDate.Enabled = true;
                txtReversalRemark.Enabled = true;
                lblReversalNumber.Enabled = true;
                lblReversalDate.Enabled = true;
                lblReversalRemark.Enabled = true;
                lblReversalDate.Font.Bold = true;
            }
            else
            {

                txtReversalNumber.Enabled = false;
                dtpReversalDate.Enabled = false;
                txtReversalRemark.Enabled = false;
                lblReversalNumber.Enabled = true;
                lblReversalDate.Enabled = true;
                lblReversalRemark.Enabled = true;

            }
            btnLanguage_Top.Attributes.Remove("onclick");
            btnLanguage.Attributes.Remove("onclick");
            
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();
            cmbDebitDocumentCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtDocumentNumberFrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, 0, 0, 0, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), txtDocumentNumberFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            }
            else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtDocumentNumberFrom.Text.Trim(), true, true, txtDocumentNumberFrom.ID, out My_DataRow, 0, 0, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, false, BL_Common.Common.Enum_SituationID.One);
            }
            else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtDocumentNumberFrom.Text.Trim(), true, true, txtDocumentNumberFrom.ID, out My_DataRow, 0, 0, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, false, BL_Common.Common.Enum_SituationID.One);
            }
            else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtDocumentNumberFrom.Text.Trim(), true, true, txtDocumentNumberFrom.ID, out My_DataRow, 0, 0, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, false, BL_Common.Common.Enum_SituationID.One);
            }
            hdfDocumentNumberFromID.Value = My_DataRow["ID"].ToString();
            txtDocumentNumberFrom.Text = My_DataRow["TransactionNumber"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtDocumentNumberTo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbCreditDocumentType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, 0, 0, 0, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), txtDocumentNumberFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            }
            else if (cmbCreditDocumentType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtDocumentNumberFrom.Text.Trim(), true, true, txtDocumentNumberFrom.ID, out My_DataRow, 0, 0, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, false, BL_Common.Common.Enum_SituationID.One);
            }
            else if (cmbCreditDocumentType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtDocumentNumberFrom.Text.Trim(), true, true, txtDocumentNumberFrom.ID, out My_DataRow, 0, 0, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, false, BL_Common.Common.Enum_SituationID.One);
            }
            else if (cmbCreditDocumentType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtDocumentNumberFrom.Text.Trim(), true, true, txtDocumentNumberFrom.ID, out My_DataRow, 0, 0, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, false, BL_Common.Common.Enum_SituationID.One);
            }


            hdfDocumentNumberFromID.Value = My_DataRow["ID"].ToString();
            txtDocumentNumberFrom.Text = My_DataRow["TransactionNumber"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentCurrency);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtDebitDocumentNumberFrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, 0, 0, 0, Convert.ToInt16(cmbDebitDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentType.SelectedValue), txtDocumentNumberTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance))))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtDebitDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, 0, 0, objLogin_Information.LoginPurchaseOrganizationID, Convert.ToInt16(cmbDebitDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentType.SelectedValue), txtDebitDocumentNumberTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtDebitDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, 0, 0, objLogin_Information.LoginPurchaseOrganizationID, Convert.ToInt16(cmbDebitDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentType.SelectedValue), txtDebitDocumentNumberTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            }
            hdfDocumentNumberFromID.Value = My_DataRow["ID"].ToString();
            txtDocumentNumberFrom.Text = My_DataRow["TransactionNumber"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtDebitDocumentNumberTo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, 0, 0, 0, 0, txtDocumentNumberTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance))))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, 0, 0, objLogin_Information.LoginPurchaseOrganizationID, 0, txtDocumentNumberTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, 0, 0, objLogin_Information.LoginPurchaseOrganizationID, 0, txtDocumentNumberTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            }
            hdfDocumentNumberFromID.Value = My_DataRow["ID"].ToString();
            txtDocumentNumberFrom.Text = My_DataRow["TransactionNumber"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentCurrency);
            }
            ViewState["ImageButtonClicked"] = false;
        }
        protected void txtReversalNumber_textChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, 0, 0, 0, 0, txtReversalNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Ten);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfAdjustmentVoucherID.Value = My_DataRow["ID"].ToString();
                txtAdjustmentVoucherNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
        }

        #endregion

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    {
                       // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTAdjustmentVoucher);
                    }

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, hlnkHelp);
                    Set_Default_Value_In_Controls();
                    Set_Validator_Error_Message();

                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["Set_Edit_Delete_Column_Debit"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["SupplierAdjustmentVoucherID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["ConfirmationPostBack"] = false;

                    
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false, 0, 0);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDebitDocumentInformation, null);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varSupplierAdjustmentVoucherID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

             //string varTransactionnumberout = "";
            varSupplierAdjustmentVoucherID = 0;
            int varError_Number = 0;
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //try
            //{
            //    //*** Screen wise changes for parameters
            //    varError_Number = objWS_Account.RM_Acc_TCutomerAdjustmentVoucher_Insert(
            //                BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
            //                objLogin_Information.LoginCompanyID,
            //                objLogin_Information.LoginOrganizationID,
            //                objLogin_Information.LoginReferenceID,
            //                objLogin_Information.LoginLanguageID,
            //                Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
            //                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            //                Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
            //                txtAdjustmentVoucherNumber.Text.Trim(),
            //                Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAdjustmentVoucherDate.SelectedDate),
            //                txtReferenceEntryNumber.Text.Trim(),
            //                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            //                txtReversalNumber.Text.Trim(),
            //                Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate),
            //                Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
            //                Convert.ToByte(cmbDebitDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentCurrency.SelectedValue),
            //                txtRemarks.Text.Trim(), txtReversalRemark.Text.Trim(),
            //                (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet),
            //                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet).Copy()),
            //                out varTransactionnumberout);

            //    //$$$ If insert into database is sucessful
            //    if (varError_Number == 0)
            //    {
            //        if (varFromAuthorized)
            //        {
            //            cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
            //            ViewState["StatusID"] = cmbStatus.SelectedValue;
            //        }
            //        Clear_Page_Control(true);
            //        Set_Operation_Button();
            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varTransactionnumberout;
            //    }
            //    //$$$ If insert into database is not sucessful
            //    else
            //    {
            //        //$$$ If Unique Key Violation 
            //        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //        }
            //        else
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //        }
            //    }
            //}
            //catch
            //{
            //    varError_Number = -1;

            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
            //finally
            //{
            //    objWS_Account = null;
            //}
            return varError_Number;
        }
        #endregion

        #region Update_Record
        private int Update_Record(bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            //try
            //{
            //    varError_Number = objWS_Account.RM_Acc_TCutomerAdjustmentVoucher_Update(
            //            BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
            //            Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]),
            //            Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginLanguageID, txtAdjustmentVoucherNumber.Text.Trim(),
            //            Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAdjustmentVoucherDate.SelectedDate),
            //            txtReferenceEntryNumber.Text.Trim(),
            //            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            //            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
            //            Convert.ToByte(cmbDebitDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentCurrency.SelectedValue),
            //            txtRemarks.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
            //            (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet),
            //            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet).Copy())
            //            );

            //    if (varError_Number == 0)
            //    {
            //        if (varFromAuthorized)
            //        {
            //            cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
            //            ViewState["StatusID"] = cmbStatus.SelectedValue;
            //        }
            //        //$$$ If insert into dataset is sucessful
            //        if (Update_Into_DataSet())
            //        {
            //            Set_Control_Value_From_DataSet((Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
            //        }
            //        //$$$ If update into dataset is not sucessful
            //        else
            //        {
            //            Clear_Page_Control();
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            //        }
            //        Set_Operation_Button();
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

            //    }
            //    else
            //    {
            //        //$$$ If Unique Key Violation 
            //        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
            //        }
            //        //$$$ If Other than Unique Key Violation 
            //        else
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            //        }

            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //    }
            //}
            //catch
            //{
            //    varError_Number = -1;
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
            //finally
            //{
            //    objWS_Account = null;
            //}
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        //#region Authorize_Record

        //protected void Authorize_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, 0, false, 0, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());

        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //}

        //#endregion

        #region Reverse_Record

        protected void Reverse_Record()
        {
            //string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            //varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Reversal, 0, Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, null, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblAdjustmentVoucherNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Hold_Record

        protected void Hold_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldFailed)]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Release_Record

        protected void Release_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, Convert.ToInt32(ViewState["SupplierAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleasedSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleaseFailed)]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varSupplierAdjustmentVoucherID = 0;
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
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, out varSupplierAdjustmentVoucherID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true);
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            {
                                Reverse_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Hold:
                            {
                                Hold_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Release:
                            {
                                Release_Record();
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
                    int varSupplierAdjustmentVoucherID = 0;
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, out varSupplierAdjustmentVoucherID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //objWS_Account = new WS_MetaCube.WS_Account();

            //SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //DataSet Sql_MyDataSet = new DataSet();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //try
            //{
            //    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            //    if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
            //    {
            //        SearchResult = objWS_Account.RM_Acc_TCutomerAdjustmentVoucher_Search(
            //            BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
            //            objLogin_Information.OrganizationLanguageID,
            //            objLogin_Information.LoginLanguageID,
            //            objLogin_Information.LoginCompanyID,
            //            objLogin_Information.LoginPurchaseOrganizationID,
            //            objLogin_Information.RoleTypeID,
            //            objLogin_Information.LoginUserID,
            //            0,
            //            objLogin_Information.LoginReferenceID,
            //            0,
            //            0,
            //            0,
            //            txtAdjustmentVoucherNumber.Text.Trim(),
            //            Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAdjustmentVoucherDate.SelectedDate),
            //            "",
            //            objLogin_Information.NullDate,
            //            "",
            //            objLogin_Information.NullDate,
            //            0,
            //            0,
            //            "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);

            //        ViewState["Search_From_TextChange"] = false;
            //    }
            //    //Search_Component
            //    else
            //    {
            //        //*** Screen wise changes for parameter
            //        SearchResult = objWS_Account.RM_Acc_TCutomerAdjustmentVoucher_Search(
            //            BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
            //            objLogin_Information.OrganizationLanguageID,
            //            objLogin_Information.LoginLanguageID,
            //            objLogin_Information.LoginCompanyID,
            //            objLogin_Information.LoginPurchaseOrganizationID,
            //            objLogin_Information.RoleTypeID,
            //            objLogin_Information.LoginUserID,
            //            0,
            //            objLogin_Information.LoginReferenceID,
            //            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
            //            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            //            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
            //            txtAdjustmentVoucherNumber.Text.Trim(),
            //            Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAdjustmentVoucherDate.SelectedDate),
            //            txtReferenceEntryNumber.Text.Trim(),
            //            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            //            txtReversalNumber.Text.Trim(),
            //            Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate),
            //            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
            //            Convert.ToByte(cmbDebitDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentCurrency.SelectedValue),
            //            txtRemarks.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet,
            //            out SQL_MyDataAdapter);
            //    }
            //    //$$$ If in search system found records
            //    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = Sql_MyDataSet;
            //        Session["RM_Acc_TCutomerAdjustmentVoucher_DataAdapter"] = SQL_MyDataAdapter;

            //        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //        ViewState["ScreenInEditMode"] = true;

            //        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
            //        Set_Operation_Button();
            //        //cmbInvoiceCategory.Enabled = true;

            //        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            //    }
            //    //$$$ If in search system not found record
            //    else
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            //    }
            //}
            //catch
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            //}
            //finally
            //{
            //    objWS_Account = null;
            //    Sql_MyDataSet = null;
            //    SQL_MyDataAdapter = null;
            //}
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_Acc_TCutomerAdjustmentVoucher_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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

                Set_Control_Value_From_DataSet((Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Sql_MyDataSet = (DataSet)Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;

                    Set_Control_Value_From_DataSet((Session["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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

        #region Grid Events

        protected void grdDebitDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDebitDocumentInformation.DataSource = (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit];
            }
        }

        protected void grdDebitDocumentInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Debit"]) == true)
            {
                for (int i = 0; i < grdDebitDocumentInformation.Items.Count; i++)
                {
                    grdDebitDocumentInformation.Items[i].Edit = true;
                }
                ViewState["Set_Edit_Delete_Column_Debit"] = false;
                grdDebitDocumentInformation.Rebind();
            }
        }

        protected void grdDebitDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdDebitDocumentInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtDebitAmount_TextChanged);
            }
        }

        protected void txtDebitAmount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            TextBox txtDebitExchangeRate = varGridEditableItem[pconst_grdDebitDocumentInformation_ExchangeRate].Controls[0] as TextBox;
            RadNumericTextBox txtDebitAmount = varGridEditableItem[pconst_grdDebitDocumentInformation_Amount].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtDebitBaseAmount = varGridEditableItem[pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as RadNumericTextBox;

            txtDebitBaseAmount.Text = (Convert.ToDecimal(txtDebitExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDebitExchangeRate.Text.Trim()) * Convert.ToDecimal(txtDebitAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDebitAmount.Text.Trim())) + "";

        }

        protected void grdDebitDocumentInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0;
            decimal varTotalBaseAmount = 0;

            foreach (DataRow row in (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit].Rows)
            {
                if (Convert.ToBoolean(row[pconst_grdDebitDocumentInformation_Select]) == true)
                {
                    varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdDebitDocumentInformation_BaseAmount]);
                    varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row[pconst_grdDebitDocumentInformation_TotalBaseAmount]);
                }
            }

            if (e.Column.UniqueName == pconst_grdDebitDocumentInformation_Amount)
            {
                e.Result = varTotalAmount;
                ViewState["DebitTotalAmount"] = varTotalAmount;
            }
            if (e.Column.UniqueName == pconst_grdDebitDocumentInformation_BaseAmount)
            {
                e.Result = varTotalBaseAmount;
                txtDebitAmountAdjusted.Text = varTotalBaseAmount.ToString();
            }
        }

        protected void grdCreditDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCreditDocumentInformation.DataSource = (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit];
            }
        }

        protected void grdCreditDocumentInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Credit"]) == true)
            {
                for (int i = 0; i < grdCreditDocumentInformation.Items.Count; i++)
                {
                    grdCreditDocumentInformation.Items[i].Edit = true;
                }
                ViewState["Set_Edit_Delete_Column_Credit"] = false;
                grdCreditDocumentInformation.Rebind();
            }
        }

        protected void grdCreditDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCreditDocumentInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtCreditAmount_TextChanged);
            }
        }

        protected void txtCreditAmount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            TextBox txtCreditExchangeRate = varGridEditableItem[pconst_grdCreditDocumentInformation_ExchangeRate].Controls[0] as TextBox;
            RadNumericTextBox txtCreditAmount = varGridEditableItem[pconst_grdCreditDocumentInformation_Amount].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtCreditBaseAmount = varGridEditableItem[pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as RadNumericTextBox;

            txtCreditBaseAmount.Text = (Convert.ToDecimal(txtCreditExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditExchangeRate.Text.Trim()) * Convert.ToDecimal(txtCreditAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text.Trim())) + "";

        }

        protected void grdCreditDocumentInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0;
            decimal varTotalBaseAmount = 0;

            foreach (DataRow row in (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit].Rows)
            {
                if (Convert.ToBoolean(row[pconst_grdCreditDocumentInformation_Select]) == true)
                {
                    varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdCreditDocumentInformation_BaseAmount]);
                    varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row[pconst_grdCreditDocumentInformation_TotalBaseAmount]);
                }
            }

            if (e.Column.UniqueName == pconst_grdCreditDocumentInformation_Amount)
            {
                e.Result = varTotalAmount;
                ViewState["CreditTotalAmount"] = varTotalAmount;
            }

            if (e.Column.UniqueName == pconst_grdCreditDocumentInformation_BaseAmount)
            {
                e.Result = varTotalBaseAmount;
                txtCreditAmountAdjusted.Text = varTotalBaseAmount.ToString();
            }
        }
        #endregion

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                if (varSearchComponent.Length > 1)
                {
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
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher);
                                hdfSoftwareSubComponentID.Value = "";
                                return;
                            }
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                            {
                                if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                                {
                                    switch (Convert.ToInt16(varSearchComponent[1]))
                                    {
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                            {
                                                if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfOrganizationUnitID);
                                                    varControlArrayList.Add(txtOrganizationUnitCode);
                                                    varControlArrayList.Add(txtOrganizationUnit);
                                                    varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfOrganizationUnitID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                        {
                                                            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            Set_Numbering_System_ViewState();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingType.Items.Clear();
                                                        txtNumberingType.Text = "";

                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                            {
                                                if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfSupplierID);
                                                    varControlArrayList.Add(txtSupplierCode);
                                                    varControlArrayList.Add(txtSupplier);
                                                    varControlArrayList.Add(cmbDebitDocumentCurrency);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    if (hdfSupplierID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentCurrency);
                                                    }
                                                }

                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher:
                                            {
                                                if (varSearchComponent[2].ToString() == txtAdjustmentVoucherNumber.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfAdjustmentVoucherID);
                                                    varControlArrayList.Add(txtAdjustmentVoucherNumber);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                                    if (hdfAdjustmentVoucherID.Value != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == txtAdjustmentVoucherNumber.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfAdjustmentVoucherID);
                                                    varControlArrayList.Add(hdfAdjustmentVoucherID);
                                                    varControlArrayList.Add(txtReversalNumber);
                                                    varControlArrayList.Add(dtpReversalDate);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                                    if (hdfAdjustmentVoucherID.Value != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit:
                                            {
                                                if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfDebitDocumentNumberFromID);
                                                    varControlArrayList.Add(txtDebitDocumentNumberFrom);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfDocumentNumberFromID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                                                    }
                                                }
                                                else if (varSearchComponent[2].ToString() == txtDebitDocumentNumberTo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfDebitDocumentNumberTo);
                                                    varControlArrayList.Add(txtDebitDocumentNumberTo);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfDocumentNumberTo.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentCurrency);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                    }
                                                }
                                            }
                                            break;


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote:
                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
                                            {
                                                if (varSearchComponent[2].ToString() == txtDocumentNumberFrom.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfDocumentNumberFromID);
                                                    varControlArrayList.Add(txtDocumentNumberFrom);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfDocumentNumberFromID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                                                    }
                                                }
                                                else if (varSearchComponent[2].ToString() == txtDocumentNumberTo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfDocumentNumberTo);
                                                    varControlArrayList.Add(txtDocumentNumberTo);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfDocumentNumberTo.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentCurrency);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                                                    }
                                                }
                                            }
                                            break;







                                    }
                                    Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                    hdfSoftwareSubComponentID.Value = "";
                                }

                            }
                            break;
                    }

                }


            }

        }

        #endregion

        //#region btnSearchComponent_Click

        //protected void btnSearchComponent_Click(object sender, EventArgs e)
        //{
        //    if (hdfSearchComponent.Value != "")
        //    {
        //        string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
        //        if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
        //        {
        //            ViewState["SearchComponentButtonClicked"] = true;
        //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDebitDocumentInformation_Row"];
        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_ItemCode].Controls[0] as TextBox), e);
        //            }
        //            else
        //            {
        //                txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_Item].Controls[0] as TextBox), e);
        //            }
        //        }
        //    }
        //}
        //#endregion


    
    
    }
}