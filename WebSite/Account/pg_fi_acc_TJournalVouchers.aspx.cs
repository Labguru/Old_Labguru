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
using AjaxControlToolkit;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_TJournalVouchers : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_TJournalVouchers = 0;
        const byte pconstDataSet_Table_FI_aa_tjournalvoucherdetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Admin objWS_Admin;

        int pvarDataSet_RowCounter;

        const string pconst_grdJournalVoucherDetailInformation_Edit = "Edit";
        const string pconst_grdJournalVoucherDetailInformation_Delete = "Delete";
        const string pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID = "JournalVoucherDetailID";
        const string pconst_grdJournalVoucherDetailInformation_ReferenceID = "ReferenceID";
        const string pconst_grdJournalVoucherDetailInformation_JournalVoucherID = "JournalVoucherID";
        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode@";
        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount = "GeneralLedgerAccount$";
        const string pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency = "AllowOtherCurrency";
        const string pconst_grdJournalVoucherDetailInformation_DebitCreditID = "CreditDebitID#";
        const string pconst_grdJournalVoucherDetailInformation_Debit = "Debit";
        const string pconst_grdJournalVoucherDetailInformation_Credit = "Credit";
        const string pconst_grdJournalVoucherDetailInformation_DebitCredit = "CreditDebitID";
        const string pconst_grdJournalVoucherDetailInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdJournalVoucherDetailInformation_ReceiptRouteID = "ReceiptRouteID";
        const string pconst_grdJournalVoucherDetailInformation_ReceiptModeID = "ReceiptModeID";
        const string pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp = "ReceiptRouteID#";
        const string pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp = "ReceiptModeID#";
        const string pconst_grdJournalVoucherDetailInformation_InstrumentNumber = "InstrumentNumber";
        const string pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp = "InstrumentNumber#";
        const string pconst_grdJournalVoucherDetailInformation_InstrumentNumber1 = "InstrumentNumber1";
        const string pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp = "InstrumentNumber1#";
        const string pconst_grdJournalVoucherDetailInformation_InstrumentDate = "InstrumentDate";
        const string pconst_grdJournalVoucherDetailInformation_InstrumentDate_Comp = "InstrumentDate#";
        const string pconst_grdJournalVoucherDetailInformation_BankDate = "BankDate";
        const string pconst_grdJournalVoucherDetailInformation_Amount = "Amount#";
        const string pconst_grdJournalVoucherDetailInformation_ExchangeRate = "ExchangeRate#";
        const string pconst_grdJournalVoucherDetailInformation_BaseAmount = "BaseAmount";
        const string pconst_grdJournalVoucherDetailInformation_CostCenter = "CostCenter";
        const string pconst_grdJournalVoucherDetailInformation_Remark = "Remark";
        const string pconst_grdJournalVoucherDetailInformation_Remark1 = "Remark1";
        const string pconst_grdJournalVoucherDetailInformation_Createdby = "Createdby";
        const string pconst_grdJournalVoucherDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdJournalVoucherDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdJournalVoucherDetailInformation_ModificationDate = "ModificationDate";
        const string pconst_grdJournalVoucherDetailInformation_Hidden_Amount = "Hidden_Amount";
        const string pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount = "Hidden_BaseAmount";

        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_JournalVoucherDetailID = 2;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_JournalVoucherID = 4;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountID = 5;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountCode = 6;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccount = 7;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_AllowOtherCurrency = 8;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_DebitCreditID = 9;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CurrencyID = 10;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ExchangeRate = 11;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID = 12;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID = 13;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber = 14;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1 = 15;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate = 16;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_BankDate = 17;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Amount = 18;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_BaseAmount = 19;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CostCenter = 20;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Remark = 21;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Remark1 = 22;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Hidden_Amount = 23;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Hidden_BaseAmount = 24;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Createdby = 25;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CreationDate = 26;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ModifyBy = 27;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ModificationDate = 28;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingSystem.ErrorMessage = (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationunit.ErrorMessage = (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvJournalVoucherno.ErrorMessage = (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvJournalVoucherdate.ErrorMessage = (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet) == null ? null : (Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet).Tables[pconstDataSet_Table_TJournalVouchers]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet) == null ? null : (Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet).Tables[pconstDataSet_Table_TJournalVouchers]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            DataSet Sql_MyDataSet_Detail = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["JournalVoucherID"] = (Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet).Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["JournalVoucherID"].ToString();
                ViewState["ModuleReferenceID"] = (Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet).Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["OrganizationUnitID"] = (Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet).Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtJournalVoucherno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["JournalVoucherNo"].ToString();
                txtJournalVoucherdate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"].ToString()).ToShortDateString());
                Set_Calendar_Property(txtJournalVoucherdate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"].ToString()));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                txtReferenceEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"].ToString()).ToShortDateString());
                Set_Calendar_Property(txtReferenceEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"].ToString()));

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    txtReversalDate.Text = "";
                    Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                    Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());
                //lblCreationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblModificationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblAuthorizationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblReversedDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversedDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["JournalVoucherID"]), false);
                Sql_MyDataSet_Detail = (DataSet)Session["FI_ACC_TJournalVoucher_Detail"];
                ActivateRelatedButtons();
                if (Sql_MyDataSet_Detail.Tables[0].Rows.Count > 0)
                {
                    decimal varCreditSum = 0, varDebitSum = 0;
                    for (int i = 0; i < Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Count; i++)
                    {
                        if (Convert.ToByte(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[i][pconst_grdJournalVoucherDetailInformation_DebitCredit]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                        {
                            varCreditSum = varCreditSum + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[i][pconst_grdJournalVoucherDetailInformation_BaseAmount]);
                        }
                        if (Convert.ToByte(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[i][pconst_grdJournalVoucherDetailInformation_DebitCredit]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                        {
                            varDebitSum = varDebitSum + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[i][pconst_grdJournalVoucherDetailInformation_BaseAmount]);
                        }
                    }
                    txtDebitBaseamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDebitSum.ToString());
                    txtCreditbaseamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varCreditSum.ToString());
                }

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                //txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows.Count.ToString());
                //lblRecord_Top.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows.Count.ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherno);
                statusChanged();
                ActivateRelatedButtons();
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["FI_ACC_TJournalVouchers_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["JournalVoucherNo"] = txtJournalVoucherno.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtJournalVoucherdate.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReferenceEntryDate.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (txtReversalDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text);
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_ACC_TJournalVouchers_DataSet"] = Sql_MyDataSet;
                //Set_Reversal_Information();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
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
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            Set_Value_To_DateTime_Controls();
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
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtNumberingTypeDescription.Text = "";
                txtJournalVoucherno.Text = "";
                hdfJournalVoucherID.Value = "";
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                txtDebitBaseamount.Text = "";
                txtCreditbaseamount.Text = "";
                txtReferenceEntryDate.Text = "";
                txtJournalVoucherdate.Text = "";

                txtReversalNumber.Text = "";
                txtReversalDate.Text = "";
                txtReversalRemark.Text = "";
                ViewState["AuthorizationBy"] = 0;
                ViewState["AuthorizationDate"] = null;
                ViewState["JournalVoucherID"] = 0;
                ViewState["ModuleReferenceID"] = 0;
                //$$$ If code generation setting is automatic.
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["Detail_Info_Changed"] = false;
                lblJournalVoucherNo.Font.Bold = true;
                rqfvJournalVoucherno.Enabled = true;
                //*** Screen wise changes

                Set_Calendar_Property(txtJournalVoucherdate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtReferenceEntryDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

                ViewState["grdJournalVoucherDetailInformation_ItemsCount"] = 0;

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationunitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationunitdescription.Text = "";

                    cmbNumberingSystem.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationunit.Enabled = true;
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbNumberingSystem.SelectedValue = Convert.ToString(ViewState["DefaultNumberingSystemValue"]);
                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                }
                else
                {
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvJournalVoucherno.Enabled = false;
                }
                else
                {
                    rqfvJournalVoucherno.Enabled = true;
                }

                cmbNumberingSystem.Enabled = true;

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
                //lblRecord_Top.Text = "";
                //txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] = null;

                ViewState["ModuleReferenceID"] = 0;
                ViewState["JournalVoucherID"] = 0;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                statusChanged();
                ActivateRelatedButtons();
                Session["FI_ACC_TJournalVouchers_DataAdapter"] = null;
                Session["FI_ACC_TJournalVouchers_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["JournalVoucherID"]), false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varReferenceID,
                int varJournalVoucherID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdJournalVoucherDetailInformation);
                if (varJournalVoucherID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJournalVoucherDetailInformation);
                    Session["FI_ACC_TJournalVoucher_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["FI_ACC_TJournalVoucher_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varJournalVoucherID == 0 && varFromClearScreen == false)
                {
                    (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_TJournalVoucher_Detail_Original"] = (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_TJournalVouchers_Search_Detail_Information(objLogin_Information.LoginOrganizationUnitID, 0, varReferenceID, varJournalVoucherID);

                    Session["FI_ACC_TJournalVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_TJournalVoucher_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            //objWS_Logistic = new WS_DentaSoft.WS_Logistic();
            objWS_Common = new WS_DentaSoft.WS_Common();

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TJournalVoucher_Detail"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$ Check Privileges
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Check Privileges

                //Date Validations
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblJournalVoucherdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtJournalVoucherdate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReferenceEntryDate, lblJournalVoucherdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReferenceEntryDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtJournalVoucherdate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //Date Validations

                //$$ Reversal date Validation
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    if (txtReversalDate.Text == "")
                    {
                        ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)Session["FI_ACC_TJournalVouchers_DataSet"];

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblJournalVoucherdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtJournalVoucherdate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text))).Date, objLogin_Information.LoginReferenceID) == true)
                    {
                        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                //$$ Reversal date Validation

                //$$ Grid Validation
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdJournalVoucherDetailInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Grid Validation

                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[0], pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, pconst_grdJournalVoucherDetailInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Check Grid For Sufficient Row

                //Repeated Row Validation
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdJournalVoucherDetailInformation, (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdJournalVoucherDetailInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountID, pconst_grdJournalVoucherDetailInformation_ColIndex_CurrencyID) == false)
                //{
                //    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //$$ DebitCredit Validation

                decimal vatDebit = 0;
                decimal varCredit = 0;
                decimal varTotalDebitCredit = 0;
                vatDebit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCredit, pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false));
                varCredit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCredit, pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false));
                varTotalDebitCredit = vatDebit - varCredit;

                if (varTotalDebitCredit != 0)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ DebitCredit Validation

                // <<<<<<<<<<<cost center related validations

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == false)
                    {
                        int varJournalVoucherDetailID;
                        decimal varAmount;
                        varJournalVoucherDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID]);
                        varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1)]);

                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet).Tables.Contains(i.ToString()) == false)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers), Convert.ToInt32(ViewState["JournalVoucherID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varJournalVoucherDetailID,false);

                            if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                            {
                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet).Tables.Contains(i.ToString()) == true)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_Amount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                //>>>>>>>>>>>>>>>>>>>>>>>
                //Repeated Row Validation

                DataRow[] varDebitRow = ((Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Select("Delete = false and CreditDebitID = " + Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit)));
                DataRow[] varCreditRow = ((Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Select("Delete = false and CreditDebitID = " + Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit)));

                if (((varDebitRow.Length == 1) && (varCreditRow.Length != 1)) ||
                    ((varDebitRow.Length != 1) && (varCreditRow.Length == 1)) ||
                    ((varDebitRow.Length == 1) && (varCreditRow.Length == 1))
                    )
                {
                }
                else
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                {
                    //////////DataRow[] varDebitRow = ((Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Select("Delete = false and CreditDebitID = " + Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit)));
                    //////////DataRow[] varCreditRow = ((Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Select("Delete = false and CreditDebitID = " + Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit)));

                    //////////if (((varDebitRow.Length == 1) && (varCreditRow.Length != 1)) ||
                    //////////    ((varDebitRow.Length != 1) && (varCreditRow.Length == 1)) ||
                    //////////    ((varDebitRow.Length == 1) && (varCreditRow.Length == 1))
                    //////////    )
                    //////////{
                    //////////}
                    //////////else
                    //////////{
                    //////////    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    //////////    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //////////}

                    if (varDebitRow.Length == 1)
                    {
                        if (Convert.ToByte(varDebitRow[0]["CurrencyID"].ToString()) != objLogin_Information.LocalCurrencyID)
                        {
                            for (int i = 0; i < varCreditRow.Length; i++)
                            {
                                if ((Convert.ToByte(varDebitRow[0]["CurrencyID"].ToString()) != Convert.ToByte(varCreditRow[i]["CurrencyID"].ToString())) && Convert.ToByte(varCreditRow[i]["CurrencyID"].ToString()) != objLogin_Information.LocalCurrencyID)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }

                    if (varCreditRow.Length == 1)
                    {
                        if (Convert.ToByte(varCreditRow[0]["CurrencyID"].ToString()) != objLogin_Information.LocalCurrencyID)
                        {
                            for (int i = 0; i < varDebitRow.Length; i++)
                            {
                                if ((Convert.ToByte(varCreditRow[0]["CurrencyID"].ToString()) != Convert.ToByte(varDebitRow[i]["CurrencyID"].ToString())) && Convert.ToByte(varDebitRow[i]["CurrencyID"].ToString()) != objLogin_Information.LocalCurrencyID)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }

                    int varReturnValue = 0;
                    varReturnValue = objWS_Account.FI_ACC_TJournalVoucher_SavingValidations(Convert.ToInt32(hdfOrganizationunitID.Value));

                    //$$ Organization Unit Deactivate validation ***
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen:
                            {
                                ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                    //$$ Organization Unit Deactivate validation ***

                    //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***
                    //$$ Account Invalid User & Account Not Allowed Validation ***
                    if (grdJournalVoucherDetailInformation.Items.Count > 0)
                    {
                        for (int i = 0; i < (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            //switch (objWS_Account.Check_FI_ACC_TJournalVoucher(Convert.ToInt32((Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[i]["GeneralLedgerAccountID"].ToString()), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)))
                            //{
                            //    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                            //        {
                            //            ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //}

                            //$$ General Ledger Available Or Not
                            bool varReturn_Val = objWS_Account.Check_GL_Available(objLogin_Information.LoginCompanyID, Convert.ToInt32((Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[i]["GeneralLedgerAccountID"].ToString()), 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                            if (varReturn_Val == false)
                            {
                                ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //$$ General Ledger Available Or Not
                        }
                        int varOutputRowCounter = 0;
                        decimal varMinimumRate = 0;
                        decimal varMaximumRate = 0;
                        varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers,
                            (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail], true,
                            Convert.ToDateTime(txtJournalVoucherdate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtJournalVoucherdate.Text))), 0,
                            Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID),
                            Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0,
                            0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varOutputRowCounter, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varOutputRowCounter, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varOutputRowCounter, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varOutputRowCounter, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varOutputRowCounter, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }


                    }
                    //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***
                    //$$ Account Invalid User & Account Not Allowed Validation ***
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtJournalVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherno);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherdate);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtJournalVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherno);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherdate);
                }
            }
            else if (sender == txtJournalVoucherno)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtJournalVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherno);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherdate);
                }
            }
            else if (sender == txtJournalVoucherdate)
            {
                if (txtJournalVoucherdate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJournalVoucherdate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (txtReferenceEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (txtReferenceEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                }
            }
            else if (sender == txtReferenceEntryDate)
            {
                if (txtReferenceEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               int varReferenceID,
               int varJournalVoucherID,
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varReferenceID, varJournalVoucherID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJournalVoucherDetailInformation.DataSource = (DataSet)Session["FI_ACC_TJournalVoucher_Detail"];
                    grdJournalVoucherDetailInformation.VirtualItemCount = (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdJournalVoucherDetailInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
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
                lblJournalVoucherNo.Font.Bold = true;
                lblJournalVoucherNo.Font.Italic = true;
                rqfvJournalVoucherno.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblJournalVoucherNo.Font.Bold = false;
                lblJournalVoucherNo.Font.Italic = false;
                rqfvJournalVoucherno.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtJournalVoucherno, txtJournalVoucherno.ID, imgbtnJournalVoucherno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.JournalVoucher_Reversal);

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers);
        }
        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtJournalVoucherdate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtReferenceEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            Set_Calendar_Property(txtJournalVoucherdate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtReferenceEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

        }
        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["JournalVoucherID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        //#region Activate_Related_Buttons
        //private void ActivateRelatedButtons()
        //{
        //    //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["JournalVoucherID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers + "," + Convert.ToInt32(ViewState["OrganizationUnitID"]) + ")");            
        //    lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["JournalVoucherID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers + "," + Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) + ")");
        //}
        //#endregion

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TJournalVoucher_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdJournalVoucherDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Add(DataSet_Row);

                                Session["FI_ACC_TJournalVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdJournalVoucherDetailInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdJournalVoucherDetailInformation_Edit] = true;
                                Session["FI_ACC_TJournalVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJournalVoucherDetailInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TJournalVoucher_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_Delete].ToString()));
                    Session["FI_ACC_TJournalVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                }

                txtDebitBaseamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCredit, pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)).ToString());
                txtCreditbaseamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCredit, pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)).ToString());

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_DebitCreditID)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_DebitCreditID, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_CurrencyID)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_Amount)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_Amount, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_ExchangeRate)
                {
                    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_ExchangeRate, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        #region Update_Record
        private int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$$ If Screen is in edit mode then update record

                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)Session["FI_ACC_TJournalVouchers_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.FI_ACC_TJournalVouchers_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["JournalVoucherID"]),
                                        Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                        txtJournalVoucherno.Text.Trim(), Convert.ToDateTime(txtJournalVoucherdate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtJournalVoucherdate.Text))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtReferenceEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReferenceEntryDate.Text))), txtReversalNumber.Text.Trim(), Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text))),
                                        txtRemark.Text, txtReversalRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet),
                                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet).Copy()),
                                        ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet).Copy()));

                Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If update into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                    Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                
                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            string varJournalVoucherNo;
            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.FI_ACC_TJournalVouchers_Insert(Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                txtJournalVoucherno.Text.Trim(), Convert.ToDateTime(txtJournalVoucherdate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtJournalVoucherdate.Text))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtReferenceEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReferenceEntryDate.Text))), txtReversalNumber.Text.Trim(), Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text))), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                varFromAuthorized, (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet)), ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet).Copy()), out varJournalVoucherNo);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["JournalVoucherNo"] = varJournalVoucherNo;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;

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
                    Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                
                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, Convert.ToInt32(ViewState["JournalVoucherID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["FI_ACC_TJournalVouchers_DataSet"]).Tables[pconstDataSet_Table_TJournalVouchers].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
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

        protected void Reverse_Record()
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, (short)BL_Common.Common.Enum_SoftwareSubComponent.JournalVoucher_Reversal, 0, Convert.ToInt32(ViewState["JournalVoucherID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt16(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["FI_ACC_TJournalVouchers_DataSet"]).Tables[pconstDataSet_Table_TJournalVouchers].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["FI_ACC_TJournalVouchers_DataSet"]).Tables[pconstDataSet_Table_TJournalVouchers].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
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
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers), objLogin_Information.LoginLanguageID, true);
        }

        //protected void Set_Reversal_Information()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        pnlReversalInfo.Enabled = true;

        //        //btnLanguage_Top.Attributes.Remove("onclick");
        //        btnLanguage.Attributes.Remove("onclick");

        //        
        //    }
        //    else
        //    {
        //        dtpReversalDate.Text = "";
        //        txtReversalRemark.Text = "";
        //        pnlReversalInfo.Enabled = false;
        //    }
        //}

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers) + ",'" + ViewState["JournalVoucherID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers) + ",'" + ViewState["JournalVoucherID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers) + ",'" + ViewState["JournalVoucherID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //        //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers) + ",'" + ViewState["JournalVoucherID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //    }
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;

            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers) + ",'" + ViewState["JournalVoucherID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true," + varSituationID + ")", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTJournalVouchers);
                    
                    ViewState["OrganizationUnitID"] = 0;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["JournalVoucherID"] = 0;
                    ViewState["ModuleReferenceID"] = 0;
                    ViewState["AuthorizationBy"] = 0;
                    ViewState["AuthorizationDate"] = null;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["grdJournalVoucherDetailInformation_ItemsCount"] = 0;
                    ViewState["Detail_Info_Changed"] = false;

                    Set_Default_Value_In_Controls();
                    ViewState["DefaultNumberingSystemValue"] = cmbNumberingSystem.SelectedValue;
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();

                    Set_Operation_Button();
                    //Set_Reversal_Information();
                    ActivateRelatedButtons();

                    DataSet returnDataSet;
                    SqlDataAdapter returnDataAdapter;

                    if (objWS_Admin.Admin_USystemConfiguration_HRConfig_Search(out returnDataSet, out returnDataAdapter) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        hdfBankCashAccountInJV.Value = Convert.ToString(returnDataSet.Tables[0].Rows[0]["BankCashAccountInJV"]);
                    }
                    else
                    {
                        hdfBankCashAccountInJV.Value = "false";
                    }

                    if (Convert.ToBoolean(hdfBankCashAccountInJV.Value) == true)
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].Visible = true;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].Visible = true;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankDate].Visible = true;
                    }
                    else
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].Visible = false;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].Visible = false;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankDate].Visible = false;
                    }

                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_Remark1].Visible = false;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].Visible = false;
                    }

                    //Grid New Code
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["JournalVoucherID"]), true);
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtJournalVoucherno.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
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
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TJournal_voucher.rpt"));
            if (objWS_Report.Journal_Voucher(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(ViewState["JournalVoucherID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JournalVoucherID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            if (Page.IsValid)
            {
                int varError_Number = 0;

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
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
                                    varError_Number = Insert_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                }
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
                    SearchResult = objWS_Account.FI_ACC_TJournalVouchers_Search(0, 0, 0, 0, txtJournalVoucherno.Text.Trim(), objLogin_Information.NullDate,
                    "", objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.FI_ACC_TJournalVouchers_Search(0, Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), txtJournalVoucherno.Text.Trim(), Convert.ToDateTime(txtJournalVoucherdate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtJournalVoucherdate.Text))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtReferenceEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReferenceEntryDate.Text))), txtReversalNumber.Text.Trim(), Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text))), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_ACC_TJournalVouchers_DataSet"] = Sql_MyDataSet;
                    Session["FI_ACC_TJournalVouchers_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString());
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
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
        //        Sql_MyDataSet = (DataSet)Session["FI_ACC_TJournalVouchers_DataSet"];


        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        int varTotalCount = (Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Count;

        //        int varDeletedJournalVoucherID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["JournalVoucherID"]);
        //        int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["ModuleReferenceID"]);

        //        //$$$ If delete from dataset is successful
        //        if (Delete_From_DataSet(Sql_MyDataSet))
        //        {
        //            //*** Screen wise changes for parameter
        //            varError_Number = objWS_Account.FI_ACC_TJournalVouchers_Delete(varDeletedJournalVoucherID, varDeletedReferenceID);

        //            //$$$ If delete from database is successful
        //            if (varError_Number == 0)
        //            {
        //                Sql_MyDataSet.AcceptChanges();
        //                Session["FI_ACC_TJournalVouchers_DataSet"] = Sql_MyDataSet;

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
        //                }
        //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
        //            }
        //            //$$$ If delete from database is not successful
        //            else
        //            {
        //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
        //                }
        //                else
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //                }
        //                if (objLogin_Information.RoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
        //                {
        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
        //                }
        //                else
        //                {
        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //                }
        //            }
        //        }
        //        //$$$ If delete from dataset is not successful
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
        //            if (objLogin_Information.RoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        Sql_MyDataSet.RejectChanges();
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //        if (objLogin_Information.RoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //        }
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
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_ACC_TJournalVouchers_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_ACC_TJournalVouchers_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows.Count)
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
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
                                varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        #endregion

        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_TJournalVouchers_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TJournalVouchers].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((Session["FI_ACC_TJournalVouchers_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search Component

        protected void imgbtnJournalVoucherno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJournalVoucherno_textChanged(sender, e);
        }

        protected void txtJournalVoucherno_textChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtJournalVoucherno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJournalVoucherno.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, txtJournalVoucherno.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.One);

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfJournalVoucherID.Value = My_DataRow["ID"].ToString();
                    txtJournalVoucherno.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    Set_Focus_To_Next_Control(sender as Control);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
        }

        //protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    Set_Reversal_Information();
        //    Set_Focus_To_Next_Control(sender as Control);
        //}

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            statusChanged();
            btnLanguage.Attributes.Remove("onclick");

        }

        private void statusChanged()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReversalInfo.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReversalInfo.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReversalInfo.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
            }
            else
            {
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.SelectedValue = "";
                txtNumberingTypeDescription.Text = "";
            }
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Ten);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfJournalVoucherID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();

                ViewState["Search_From_TextChange"] = true;

                txtJournalVoucherno.Text = "";
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
        }

        #endregion

        #region  grid information

        protected void grdJournalVoucherDetailInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJournalVoucherDetailInformation.DataSource = (DataSet)Session["FI_ACC_TJournalVoucher_Detail"];
            }
        }

        protected void grdJournalVoucherDetailInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdJournalVoucherDetailInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJournalVoucherDetailInformation, (Session["FI_ACC_TJournalVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail], pconst_grdJournalVoucherDetailInformation_Edit, pconst_grdJournalVoucherDetailInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdJournalVoucherDetailInformation, pconst_grdJournalVoucherDetailInformation_ExchangeRate, pconst_grdJournalVoucherDetailInformation_Amount, pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_CreationDate, pconst_grdJournalVoucherDetailInformation_ModificationDate);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJournalVoucher_Row"];
                    txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }
        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsReceiptRouteID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReceiptRouteID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsReceiptModeID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReceiptModeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, 0, objLogin_Information.LoginLanguageID, true);
        }

        protected void grdJournalVoucherDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJournalVoucherDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (grdJournalVoucherDetailInformation.MasterTableView.IsItemInserted == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                }

                //(item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdJournalVoucherDetailInformation_BankDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdJournalVoucherDetailInformation_BankDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdJournalVoucherDetailInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdJournalVoucherDetailInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdJournalVoucherDetailInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdJournalVoucherDetailInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,false, Session, item, true, pconst_grdJournalVoucherDetailInformation_ExchangeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdJournalVoucherDetailInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                if (Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                    (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                }

                //if ((item[pconst_grdJournalVoucherDetailInformation_BankDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdJournalVoucherDetailInformation_BankDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdJournalVoucherDetailInformation_BankDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                if ((item[pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                {
                    (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                }

                if (objWS_Account.FI_ACC_TJournalVoucher_Check_BankCash(Convert.ToInt32(((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == true)
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp;

                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).Enabled = true;

                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank);
                    if (Convert.ToByte((item[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).SelectedValue) == 0)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque);
                    }
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp;
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp;
                        (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp].Controls[0] as TextBox).Enabled = true;
                    }
                    else
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                        (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = true;
                    }
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = false;

                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = true;
                }
                else if (objWS_Account.FI_ACC_TJournalVoucher_Check_BankCash(Convert.ToInt32(((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == true)
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp;

                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).Enabled = true;

                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash);
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash);

                    (item[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = false;

                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;

                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = false;
                }
                else
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID;

                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptModeID].Controls[0] as RadComboBox).Enabled = false;

                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptModeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    (item[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = true;

                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;

                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = false;
                }

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJournalVoucherDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdJournalVoucherDetailInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJournalVoucherDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox));
                }
                ViewState["RowIndex"] = grdJournalVoucherDetailInformation.Items.Count;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdJournalVoucherDetailInformation, pconst_grdJournalVoucherDetailInformation_ExchangeRate, pconst_grdJournalVoucherDetailInformation_Amount, pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_BankDate, pconst_grdJournalVoucherDetailInformation_CreationDate, pconst_grdJournalVoucherDetailInformation_ModificationDate);

                BL_Common.Grid_Common_Function.Set_ReceiptMode(item, Convert.ToByte((item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName);
                Receipt_Grid_ColomnChange(item, Convert.ToByte((item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), Convert.ToByte((item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue));
            }

            //if (e.Item is GridCommandItem)
            //{
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //    Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");

            //    hdfFixedColumnText1.Value = pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode + "," + pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        protected void grdJournalVoucherDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["FI_ACC_TJournalVoucher_Detail"] = null;
                Session["FI_ACC_TJournalVoucher_Detail"] = (Session["FI_ACC_TJournalVoucher_Detail_Original"] as DataSet).Copy();
                ViewState["TJournalVoucher_Detail_SerialNo"] = 0;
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
                    //$$$$ VALIDATION NOT REQUIRED : GRID IS NOT DEPEND OPON ORGANIZATION UNIT
                    //if (hdfOrganizationunitID.Value == "")
                    //{
                    //    ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    //    e.Canceled = true;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //}
                    //else
                    //{
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdJournalVoucherDetailInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                    //}
                }
            }
        }

        protected void grdJournalVoucherDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdJournalVoucher_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCurrency_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJournalVoucherDetailInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(DebitCredit);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Check_Currency);

                ((e.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbReceiptRoute_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbReceiptMode_SelectedIndexChanged);

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox), (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox), (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox));
            }
        }

        protected void cmbReceiptRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_ReceiptType(item, Convert.ToByte((item[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID].Controls[0] as RadComboBox).SelectedValue), pconst_grdJournalVoucherDetailInformation_ReceiptModeID);

            Receipt_Grid_ColomnChange(item, Convert.ToByte((sender as RadComboBox).SelectedValue), Convert.ToByte((item[pconst_grdJournalVoucherDetailInformation_ReceiptModeID].Controls[0] as RadComboBox).SelectedValue));

            (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
            (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Text = "";

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque).ToString();
            }
            else if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash).ToString();
            }
            else
            {
                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

            }
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox));
            }
        }

        protected void cmbReceiptMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp;
                    }
                    else
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                    }
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Enabled = true;
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = true;
                }
                else
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;

                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Enabled = false;
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = false;

                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Text = "";
                }
            }
            else
            {
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;

                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Enabled = false;
                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = false;

                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Text = "";
            }
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                if ((item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox));
                }

            }
        }

        private void Receipt_Grid_ColomnChange(GridEditableItem item, byte varReceiptRouteID, byte varReceiptModeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varReceiptRouteID == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                if (varReceiptModeID == 0)
                {
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque).ToString();
                }
                if (varReceiptModeID != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Enabled = true;
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp;
                        (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Enabled = true;
                    }
                    else
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                        (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Enabled = false;
                    }
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName].FindControl("txtInstrumentDate") as TextBox).Enabled = true;

                }
                else
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Enabled = false;
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Enabled = false;
                        (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Text = "";
                    }

                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName].FindControl("txtInstrumentDate") as TextBox).Enabled = false;
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName].FindControl("txtInstrumentDate") as TextBox).Text = "";

                }
            }
            else if (varReceiptRouteID == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                if (varReceiptModeID == 0)
                {
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash).ToString();
                }

                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;

                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Enabled = false;
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Enabled = false;
                    (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Text = "";
                }
                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName].FindControl("txtInstrumentDate") as TextBox).Enabled = false;
                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
                (item[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName].FindControl("txtInstrumentDate") as TextBox).Text = "";


            }

        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox;

            txtExchangeRate.Text = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(txtJournalVoucherdate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtJournalVoucherdate.Text))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }

            if (txtAmount.Text != "")
            {
                txtBaseAmt.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExchangeRate.Text.Trim()))).ToString());
            }
            else
            {
                txtBaseAmt.Text = "";
            }
        }

        protected void Check_Currency(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox;
            RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadTextBox txtRemark = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as RadTextBox;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (txtAmount.Text != "")
            {
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                txtBaseAmt.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExchangeRate.Text.Trim()))).ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
        }

        protected void DebitCredit(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            TextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

            //txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
            //if (txtAmount.Text != "")
            //{
            //    if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
            //    {
            //        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (-1)).ToString();
            //        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (-1)).ToString();
            //    }
            //    else if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
            //    {
            //        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (1)).ToString();
            //        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (1)).ToString();
            //    }
            //}
            if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox);
            }
            else if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox);
            }
        }

        protected void CalculateAmount(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            TextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadTextBox txtRemark = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as RadTextBox;
            RadTextBox txtRemark1 = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark1].Controls[0] as RadTextBox;
            RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

            txtBaseAmt.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtExchangeRate.Text.Trim()))).ToString());
            if (txtAmount.Text != "")
            {
                if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * (-1)).ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBaseAmt.Text)) * (-1)).ToString();
                }
                else if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * (1)).ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBaseAmt.Text)) * (1)).ToString();
                }
            }
            if ((sender as TextBox).ID == pconst_grdJournalVoucherDetailInformation_ExchangeRate.ToString())
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox);
            }
        }

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            RadComboBox cmbDebitCreditID = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), Convert.ToDateTime(txtJournalVoucherdate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtJournalVoucherdate.Text))), objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LocalCurrencyID : My_DataRow["CurrencyID"]);
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? false : My_DataRow["AllowOtherCurrency"]);
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());

            ViewState["ImageButtonClicked"] = false;

            if (Convert.ToByte((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
            else
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = false;
            }

            if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
            }
            if (((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitCreditID);
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdJournalVoucherDetailInformation, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }

            if (objWS_Account.FI_ACC_TJournalVoucher_Check_BankCash(Convert.ToInt32(((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == true)
            {
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).Enabled = true;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank);
                BL_Common.Grid_Common_Function.Set_ReceiptMode(varGridEditableItem, Convert.ToByte((varGridEditableItem[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName);
                Receipt_Grid_ColomnChange(varGridEditableItem, Convert.ToByte((varGridEditableItem[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), Convert.ToByte((varGridEditableItem[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue));
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque);

                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp;
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp;
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp].Controls[0] as TextBox).Enabled = true;
                }
                else
                {
                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = true;
                }
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp].Controls[0] as TextBox).Enabled = true;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = false;

                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = true;
            }
            else if (objWS_Account.FI_ACC_TJournalVoucher_Check_BankCash(Convert.ToInt32(((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == true)
            {
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).Enabled = true;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash);
                BL_Common.Grid_Common_Function.Set_ReceiptMode(varGridEditableItem, Convert.ToByte((varGridEditableItem[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName);
                Receipt_Grid_ColomnChange(varGridEditableItem, Convert.ToByte((varGridEditableItem[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), Convert.ToByte((varGridEditableItem[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue));
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash);

                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = false;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = false;
            }
            else
            {
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptModeID].Controls[0] as RadComboBox).Enabled = false;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptModeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = true;

                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = false;
            }

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }
        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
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
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            //{
            //    if (varSearchComponent.Length > 1)
            //    {
            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers), (Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtJournalVoucherno.Text = ViewState["JournalVoucherNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["JournalVoucherNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["JournalVoucherNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["JournalVoucherNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["JournalVoucherNo"];
                                }
                            }
                            ViewState["JournalVoucherNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationunitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationunitdescription);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationunitID.Value != "")
                                            {
                                                ViewState["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                ViewState["OrganizationUnit"] = txtOrganizationunitdescription.Text;
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                }
                                                else
                                                {
                                                    txtNumberingTypeDescription.Text = "";
                                                }
                                                Set_Numbering_System_ViewState();
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                cmbNumberingSystem.Items.Clear();
                                                cmbNumberingSystem.SelectedValue = "";
                                                txtNumberingTypeDescription.Text = "";
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    {
                                        objWS_Account = new WS_DentaSoft.WS_Account();
                                        if (varSearchComponent_Grid[2] == grdJournalVoucherDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJournalVoucher_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                            {
                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                }
                                                else if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate));
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                }
                                                else
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = false;
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                                }

                                                if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                                                }
                                                else
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox));

                                                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdJournalVoucherDetailInformation, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                                            }
                                            else
                                            {
                                                if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate));
                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                            }

                                            if (objWS_Account.FI_ACC_TJournalVoucher_Check_BankCash(Convert.ToInt32((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == true)
                                            {
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp;
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).Enabled = false;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).Enabled = true;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank);
                                                BL_Common.Grid_Common_Function.Set_ReceiptMode((e1.Item as GridEditableItem), Convert.ToByte(((e1.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName);
                                                Receipt_Grid_ColomnChange((e1.Item as GridEditableItem), Convert.ToByte(((e1.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), Convert.ToByte(((e1.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue));
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque);

                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp;
                                                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                                                {
                                                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp;
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1_Comp].Controls[0] as TextBox).Enabled = true;
                                                }
                                                else
                                                {
                                                    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = true;
                                                }
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentNumber_Comp].Controls[0] as TextBox).Enabled = true;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = false;

                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = true;
                                            }
                                            else if (objWS_Account.FI_ACC_TJournalVoucher_Check_BankCash(Convert.ToInt32((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == true)
                                            {
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp;
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).Enabled = false;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).Enabled = true;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash);
                                                BL_Common.Grid_Common_Function.Set_ReceiptMode((e1.Item as GridEditableItem), Convert.ToByte(((e1.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName);
                                                Receipt_Grid_ColomnChange((e1.Item as GridEditableItem), Convert.ToByte(((e1.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName].Controls[0] as RadComboBox).SelectedValue), Convert.ToByte(((e1.Item as GridEditableItem)[grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName].Controls[0] as RadComboBox).SelectedValue));
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptModeID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToString((byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash);

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = false;

                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox).Enabled = false;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = false;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = false;
                                            }
                                            else
                                            {
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptRouteID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptRouteID;
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_ReceiptModeID;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID].Controls[0] as RadComboBox).Enabled = false;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptModeID].Controls[0] as RadComboBox).Enabled = false;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptRouteID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptModeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CostCenter].FindControl("lnkbtnCostCenterDetail") as LinkButton).Enabled = true;

                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber1].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber1;
                                                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;

                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox).Enabled = false;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentNumber1].Controls[0] as TextBox).Enabled = false;
                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox).Enabled = false;
                                            }
                                            Session["grdJournalVoucher_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers:
                                    {
                                        if (varSearchComponent[2].ToString() == txtJournalVoucherno.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJournalVoucherID);
                                            varControlArrayList.Add(txtJournalVoucherno);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfJournalVoucherID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtJournalVoucherno);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            Clear_Page_Control();
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtReversalNumber);
                                            varControlArrayList.Add(txtReversalDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);

                                            ViewState["Search_From_TextChange"] = true;

                                            txtJournalVoucherno.Text = "";
                                            btnSearch_Click(sender, e);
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
            //    }
            //}
        }
        // cost center related code......

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varAccountID, varJournalVoucherDetailID;
            byte varDebitCreditID, varCurrencyID;
            decimal varAmount, varExchangeRate;

            varAccountID = Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
            varAmount = Convert.ToDecimal((item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox).Text));
            varJournalVoucherDetailID = Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID].Controls[0] as RadNumericTextBox).Text);
            varDebitCreditID = Convert.ToByte((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue);
            varCurrencyID = Convert.ToByte((item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue);
            varExchangeRate = Convert.ToDecimal((item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox).Text));

            if (varAccountID == 0)
            {
                ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox));
                }
                return;
            }
            else if (varDebitCreditID == 0)
            {
                ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox));
                return;
            }
            else if (varCurrencyID == 0)
            {
                ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                return;
            }
            else if (varExchangeRate == 0)
            {
                ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox));
                return;
            }
            else if (varAmount == 0)
            {
                ajxmngr.Alert((Session["FI_ACC_TJournalVouchers_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox));
                return;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers) + "," + Convert.ToInt32(ViewState["JournalVoucherID"]) + "," + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "," + varJournalVoucherDetailID + ",'" + Server.UrlEncode((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + varDebitCreditID + ",false)", true);
        }
        //>>>>>>.

        protected void calJournalVoucherdate_SelectionChanged(object sender, EventArgs e)
        {
            pceJournalVoucherdate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calJournalVoucherdate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtJournalVoucherdate);
        }

        protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalRemark);
        }

        protected void calReferenceEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReferenceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReferenceEntryDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtReferenceEntryDate);
        }

        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtJournalVoucherdate.ID)
            {
                calJournalVoucherdate.VisibleDate = varDate;
                calJournalVoucherdate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtReferenceEntryDate.ID)
            {
                calReferenceEntryDate.VisibleDate = varDate;
                calReferenceEntryDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtReversalDate.ID)
            {
                calReversalDate.VisibleDate = varDate;
                calReversalDate.SelectedDate = varDate;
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
                    Set_Focus_To_Next_Control(sender as TextBox);
                    Set_Calendar_Property(sender as TextBox, varSelectedDate);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calInstrumentDate_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceInstrumentDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceInstrumentDate");
            pceInstrumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox));
        }
        protected void txtInstrumentDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox));
                }
                (itm[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("calInstrumentDate") as Calendar).SelectedDate = varSelectedDate;
                (itm[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("calInstrumentDate") as Calendar).VisibleDate = varSelectedDate;
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }
        protected void calInstrumentDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdJournalVoucherDetailInformation_InstrumentDate].FindControl("txtInstrumentDate") as TextBox));

        }
    }
}
