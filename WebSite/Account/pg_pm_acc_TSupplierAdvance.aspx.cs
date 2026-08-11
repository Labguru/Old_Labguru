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
using CrystalDecisions.CrystalReports.Engine;
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TSupplierAdvance : System.Web.UI.Page
    {
        //WS_MetaCube.WS_Account objWS_Account;
        //int pvarDataSet_RowCounter;
        //const byte pconstDataSet_Table_PM_acc_TSupplierAdvance = 0;

        #region Varibles_Declaration

        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        const byte pconstDataSet_Table_PM_acc_TSupplierAdvance = 0;
        const byte pconstDataSet_Table_PM_acc_TSupplierAdvanceDetail = 0;
        //*** Changes required if module is different

        int pvarDataSet_RowCounter;
        const string pconst_grdDocumentInformation_Select = "Select";
        const string pconst_grdDocumentInformation_SupplierAdvanceDetailID = "SupplierAdvanceDetailID";
        const string pconst_grdDocumentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdDocumentInformation_SupplierAdvanceID = "SupplierAdvanceID";
        const string pconst_grdDocumentInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdDocumentInformation_RefDocID = "RefDocID";
        const string pconst_grdDocumentInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdDocumentInformation_RefDocNo = "RefDocNo";
        const string pconst_grdDocumentInformation_RefDocDate = "RefDocDate";
        const string pconst_grdDocumentInformation_RefDocAmount = "RefDocAmount";
        const string pconst_grdDocumentInformation_AdvancePaid = "AdvancePaid";
        const string pconst_grdDocumentInformation_PayAmount = "PayAmount#";
        const string pconst_grdDocumentInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdDocumentInformation_Remark = "Remark";
        const string pconst_grdDocumentInformation_Remark1 = "Remark1";
        const string pconst_grdDocumentInformation_Createdby = "Createdby";
        const string pconst_grdDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdDocumentInformation_ModificationDate = "ModificationDate";

        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCostCenterDetail_Amount = "Amount";

        const int pconst_grdDocumentInformation_ColIndex_Select = 0;
        const int pconst_grdDocumentInformation_ColIndex_SupplierAdvanceDetailID = 1;
        const int pconst_grdDocumentInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdDocumentInformation_ColIndex_SupplierAdvanceID = 3;
        const int pconst_grdDocumentInformation_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdDocumentInformation_ColIndex_RefDocID = 5;
        const int pconst_grdDocumentInformation_ColIndex_RefDocReferenceID = 6;
        const int pconst_grdDocumentInformation_ColIndex_RefDocNo = 7;
        const int pconst_grdDocumentInformation_ColIndex_DocumentDate = 8;
        const int pconst_grdDocumentInformation_ColIndex_DocumentAmount = 9;
        const int pconst_grdDocumentInformation_ColIndex_AdvancePaid = 10;
        const int pconst_grdDocumentInformation_ColIndex_PayAmount = 11;
        const int pconst_grdDocumentInformation_ColIndex_RefDocSoftwareSubComponent = 12;
        const int pconst_grdDocumentInformation_ColIndex_Remark = 13;
        const int pconst_grdDocumentInformation_ColIndex_Remark1 = 14;
        const int pconst_grdDocumentInformation_ColIndex_Createdby = 15;
        const int pconst_grdDocumentInformation_ColIndex_CreationDate = 16;
        const int pconst_grdDocumentInformation_ColIndex_ModifyBy = 17;
        const int pconst_grdDocumentInformation_ColIndex_ModificationDate = 18;

        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationunit.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvSupplierVoucherType.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSupplierAdvanceNumber.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvRequestDate.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqvfSupplierCode.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvPaymentAmount.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvPaymentRoute.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCmbPayMode.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString();
                //rqfvInstrumentDate.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString();
                rqfvBankCash.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvInvoiceToSupplier.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvSupplierName.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                //rqfvReversalDate.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                //rqfvProcessReversalDate.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                // get validation.............
                rqfvGetRefDocType.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvGetCurrency.ErrorMessage = (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PM_acc_TSupplierAdvance_DataSet"] == null ? null : (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PM_acc_TSupplierAdvance_DataSet"] == null ? null : (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["SupplierAdvanceID"] = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierAdvanceID"].ToString();
                hdfSupplierAdvanceNumberID.Value = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierAdvanceID"].ToString();
                ViewState["ReferenceID"] = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfrefrenceID.Value = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //cmbStatus.SelectedValue = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                //statusChanged();
                //cmbSupplierVoucherType.SelectedValue = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierAdvanceTypeSoftwareSubComponentID"].ToString();


                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtSupplierAdvanceNumber.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpRequestDate.SelectedDate = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                //>>
                //Set_Calendar_Property(dtpRequestDate, Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                hdfOrganizationunitID.Value = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                cmbInvoiceToSupplier.SelectedValue = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();
                txtSupplierName.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierName"].ToString();
                hdfSupplierID.Value = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplierDescription.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                hdfSupplierBranchID.Value = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierBranchID"].ToString();
                txtSupplierBranch.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierBranchCode"].ToString();
                txtSupplierBranchDescription.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierBranch"].ToString();
                cmbPayCurrency.SelectedValue = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                //txtExchangeRate.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtExchangeRate.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtPayAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PayAmount"].ToString());
                cmbPaymentRoute.SelectedValue = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();
                cmbPayMode.SelectedValue = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();
                string paymod;
                paymod = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();

                lblStatusSet.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                //paymentMode();
                if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                }
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (paymod == "2")
                    {
                        cmbPayMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
                    }
                    else if (paymod == "4")
                    {
                        cmbPayMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit));
                    }
                    else
                    {
                        cmbPayMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft));
                    }
                }
                else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    cmbPayMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
                }
                else
                {
                    cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                setEnableBankCash();

                txtInstrumentNumber.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                if ((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["InstrumentDate"].ToString() == "")
                {
                    dtpInstrumentDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpInstrumentDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                    //Set_Calendar_Property(dtpInstrumentDate, Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }
                txtBankCharges.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankCharges"].ToString());
                txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["NetPayment"].ToString());

                if (Convert.ToInt16(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    hdfBankID.Value = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                    txtBankCashCode.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                    txtBankCashDescription.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();
                }
                else
                {
                    hdfCashID.Value = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                    txtBankCashCode.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                    txtBankCashDescription.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                }

                if ((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentDueDate"].ToString() == "")
                {
                    dtpPaymentDueDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpPaymentDueDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpPaymentDueDate.SelectedDate = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]);
                    //Set_Calendar_Property(dtpPaymentDueDate, Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]));
                }

                if ((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDate"].ToString() == "")
                {
                    txtBankDate.SelectedDate = null;
                }
                else
                {
                    txtBankDate.SelectedDate = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDate"]);
                    //txtBankDate.SelectedDate = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDate"].ToString();
                }

                if (txtBankDate.SelectedDate != null)
                {
                    dtpRequestDate.Enabled = false;
                }
                else
                {
                    dtpRequestDate.Enabled = true;
                }
                txtRemark.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                if ((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() == "")
                {
                    dtpReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                txtProcessedReversalNumber.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionNumber"].ToString();

                if ((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"].ToString() == "")
                {
                    dtpProcessedReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(txtProcessedReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpProcessedReversalDate.SelectedDate = Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"]);
                    //Set_Calendar_Property(txtProcessedReversalDate, Convert.ToDateTime((ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"]));
                }
                txtProcessedReversalRemark.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalRemark"].ToString();

                ActivateRelatedButtons();
                Set_Blank_Values();

                ViewState["SetReadOnlyColumn"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                DataSet Sql_MyDataSet_Detail = (DataSet)ViewState["pm_acc_TSupplierAdvanceDetail"];
                txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType);
                if (Sql_MyDataSet_Detail.Tables[0].Rows.Count > 0)
                {
                    decimal varTotalAmount = 0;
                    for (int i = 0; i < Sql_MyDataSet_Detail.Tables[0].Rows.Count; i++)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[0].Rows[i]["PayAmount"]);

                    }
                    txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                }
                cmbPayCurrency.Enabled = false;
                lblCreatedBy.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString();

                lblReversedBy.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());
                lblProcessedReversedBy.Text = (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversedBy"].ToString();
                lblProcessedReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows.Count.ToString());
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] = null;

                Set_Numbering_System_ViewState(false);
                ChangeInvoiceToSupplier();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNumberingSystem.Enabled = false;
                cmbSupplierVoucherType.Enabled = false;

                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAdvanceNumber);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pm_acc_TSupplierAdvanceDetail"];
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            decimal varPayAmount = 0, varPayAmountTotal = 0;
            bool varAmountSelected = false;
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet).Tables[0], pconst_grdDocumentInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblRequestDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRequestDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblRequestDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                //{
                //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                //}
                //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse_Process)
                //{
                //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Three;
                //}

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] = SQL_MyDataSet_MultiLanguage_Information;

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))) && (txtReversalRemark.Text != ""))
                //{
                //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet);
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SupplierAdvance_ReversalRemark)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] = SQL_MyDataSet_MultiLanguage_Information;
                //}
                //else
                //{
                //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet);
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] = SQL_MyDataSet_MultiLanguage_Information;

                //}

                if (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvanceDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_ColIndex_Select]) == true)
                    {
                        varAmountSelected = true;
                        varPayAmount = Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text);
                    }
                    else
                    {
                        varPayAmount = 0;
                    }
                    varPayAmountTotal = varPayAmountTotal + varPayAmount;
                }

                if (varAmountSelected == true)
                {
                    if (varPayAmountTotal != Convert.ToDecimal(txtPayAmount.Text))
                    {
                        ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (dtpPaymentDueDate.SelectedDate != null && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())).Date))
                {
                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPaymentDueDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (dtpInstrumentDate.SelectedDate != null && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString())).Date != Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())).Date))
                //{
                //ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvanceDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_ColIndex_Select]) == true)
                    {
                        if (Convert.ToInt16((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text) != (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract)
                        {
                            if (Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text) == 0)
                            {
                                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_PayAmount, true);
                                ViewState["DocumentInformation_Edit_Row"] = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                //$$ DebitCredit Validation
                // if session null then it will search the data and then validate               
                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] == null)
                {
                    WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                    SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, false);

                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtNetPayment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetPayment.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] != null)
                {
                    if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtNetPayment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetPayment.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet).Tables[0.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                // saving validation header...............

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndProcess))
                //{
                //Saving Validation Header

                //In Case of Save and Process
                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndProcess))
                //{
                if ((Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)) &&
               (Convert.ToByte(cmbPayMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit)))
                {
                    if (hdfBankID.Value == "" || hdfBankID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (txtInstrumentNumber.Text.Trim() == "")
                    {
                        ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (dtpInstrumentDate.SelectedDate == null)
                    {
                        ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) && (Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash)))
                {
                    if (hdfCashID.Value == "" || hdfCashID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                // }

                //// For Suppiler 30/08/2017
                if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                    objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbPayCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToDateTime(dtpRequestDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                    0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    ajxmngr.Alert("General Ledger Account is not available for : " + txtSupplierCode.Text);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }




                ///Leave After start \\\
                int varReturnValue = 0;
                decimal varPaymentLimit = 0;
                varReturnValue = objWS_Account.PM_ACC_TSupplierAdvance_SavingValidations(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())).Date,
                        Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfCompany.Value == "" ? Convert.ToString(objLogin_Information.LoginCompanyID) : hdfCompany.Value), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value), Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text)), Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)),
                       //Convert.ToByte(cmbStatus.SelectedValue),
                       Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process),
                        Convert.ToByte(cmbInvoiceToSupplier.SelectedValue),
                    (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))), out varPaymentLimit,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
                    );

                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                        {
                            ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                        {
                            ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                        {
                            ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed]["Description"].ToString() + varPaymentLimit);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                }
                ///Leave After end \\\



                if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
                {
                    varReturnValue = 0;
                    varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                    }
                }

                ///Leave After start \\\
                ///



                varReturnValue = 0;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvanceDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDocumentInformation_ColIndex_Select]) == true)
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())).Date < Convert.ToDateTime((ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDocumentInformation_RefDocDate].ToString()).Date && cmbReferencedocumenttype.SelectedValue != "12018")
                        {
                            ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_PayAmount, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        varReturnValue = objWS_Account.PM_ACC_TSupplierAdvance_SavingValidationsDetail(Convert.ToInt32(ViewState["SupplierAdvanceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierAdvanceID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToInt16((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text), Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text), Convert.ToInt32(BL_Common.Common.Enum_SituationID.One),
                     //Convert.ToInt32(cmbStatus.SelectedValue)
                     Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)
                    );

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One:
                                {
                                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString() + " " + (i + 1));
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two:
                                {
                                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                    //  BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_PayAmount, true);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                                {
                                    //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndProcess))
                                    //{
                                    //    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                    //}
                                    //else
                                    //{
                                    //    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                    //}
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }
                ///Leave After end \\\

                //}
                // For Reverse.....
                //int varReturn = 0;
                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                //{
                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblRequestDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))).Date, objLogin_Information.LoginReferenceID) == true)
                //    {
                //        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    varReturn = objWS_Account.PM_ACC_TSupplierAdvance_ProcessAndReverse(Convert.ToInt32(ViewState["SupplierAdvanceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierAdvanceID"].ToString()),
                //    Convert.ToInt32(ViewState["ReferenceID"]),
                //    Convert.ToInt32(BL_Common.Common.Enum_SituationID.Three));

                //    switch (varReturn)
                //    {
                //        case (byte)BL_Common.Common.Enum_SituationID.Three:
                //            {
                //                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //    }

                //}
                // For Process.....
                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)))
                //{
                // decimal varTotalBankCashClosingAmount = 0;
                //  decimal varBankCreditLimit = 0;

                //if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                //{
                //    varTotalBankCashClosingAmount = objWS_Account.Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                //        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                //        //Convert.ToByte(cmbPayCurrency.SelectedValue)
                //        Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                //    varBankCreditLimit = objWS_Account.FI_ACC_MBankDetails_CreditLimit(Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value));
                //    decimal varBankBalance = varTotalBankCashClosingAmount + varBankCreditLimit;
                //    if (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) > (varTotalBankCashClosingAmount + varBankCreditLimit))
                //    {
                //        ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString() + " Total Amount is " + Math.Round(varBankBalance, 2));
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //else
                //{
                //    varTotalBankCashClosingAmount = objWS_Account.Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                //        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value), objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                //        Convert.ToByte(cmbPayCurrency.SelectedValue), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));


                //    if (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) > (varTotalBankCashClosingAmount + varBankCreditLimit))
                //    {
                //        ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString() + " Total Amount is " + Math.Round(varTotalBankCashClosingAmount, 2));
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //varReturn = objWS_Account.PM_ACC_TSupplierAdvance_ProcessAndReverse(Convert.ToInt32(ViewState["SupplierAdvanceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierAdvanceID"].ToString()),
                //Convert.ToInt32(ViewState["ReferenceID"]),
                //Convert.ToInt32(BL_Common.Common.Enum_SituationID.Three));

                //switch (varReturn)
                //{
                //    case (byte)BL_Common.Common.Enum_SituationID.Three:
                //        {
                //            ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //}
                //}

                // For Process reverse.....
                // if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
                //{
                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblProcessedReversalDate, lblRequestDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpProcessedReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpProcessedReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString()))).Date, objLogin_Information.LoginReferenceID) == true)
                //    {
                //        ajxmngr.Alert(lblProcessedReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpProcessedReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    varReturn = objWS_Account.PM_ACC_TSupplierAdvance_ReverseProcessed(Convert.ToInt32(ViewState["SupplierAdvanceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierAdvanceID"].ToString()),
                //    Convert.ToInt32(ViewState["ReferenceID"]));

                //    switch (varReturn)
                //    {
                //        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
                //                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //    }
                //}





            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
                Sql_MyDataSet = (DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierAdvanceTypeSoftwareSubComponentID"] = Convert.ToInt32(cmbSupplierVoucherType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtSupplierAdvanceNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Transactiondate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierID"] = hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplierDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierBranchID"] = hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierBranchCode"] = txtSupplierBranch.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierBranch"] = txtSupplierBranchDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbPayCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PayAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CashDetailID"] = (hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDetailID"] = (hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value);

                //if (Convert.ToInt16(cmbPaymentRoute.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails))
                //Modified *Nikhil*
                if (Convert.ToInt16(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCashCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBankCashDescription.Text;

                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtBankCashCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtBankCashDescription.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = (cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();

                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString());
                }

                //Nikhil
                if (dtpPaymentDueDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentDueDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["PaymentDueDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierName"] = txtSupplierName.Text.Trim();
                //


                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["BankCharges"] = Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["NetPayment"] = Convert.ToDecimal(txtNetPayment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetPayment.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;

                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionNumber"] = txtProcessedReversalNumber.Text;
                if (dtpProcessedReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ProcessedReversalRemark"] = txtProcessedReversalNumber.Text;


                Sql_MyDataSet.AcceptChanges();
                ViewState["PM_acc_TSupplierAdvance_DataSet"] = Sql_MyDataSet;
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
                objLogin_Information = null;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbSupplierVoucherType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfSupplierAdvanceNumberID.Value = "";
                hdfrefrenceID.Value = "";
                txtSupplierAdvanceNumber.Text = "";
                dtpRequestDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                hdfPurchasingOrgID.Value = "";
                txtPurchasingOrgCode.Text = "";
                txtPurchasingOrgDescription.Text = "";
                dtpPaymentDueDate.SelectedDate = null;
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                cmbInvoiceToSupplier.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtSupplierName.Text = "";
                hdfSupplierBranchID.Value = "";
                txtSupplierBranch.Text = "";
                txtSupplierBranchDescription.Text = "";
                cmbPayCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtPayAmount.Text = "";
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPayMode.Items.Clear();
                //cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType; ;
                hdfBankID.Value = "";
                hdfCashID.Value = "";
                txtBankCashCode.Text = "";
                txtBankCashDescription.Text = "";
                lblStatusSet.Text = "";
                dtpPaymentDueDate.SelectedDate = null;
                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtBankCharges.Text = "";
                txtNetPayment.Text = "";
                txtRemark.Text = "";
                cmbReferencedocumenttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpRequestDate.Enabled = true;
                txtRefDocNoForm.Text = "";
                txtRefDocNoTo.Text = "";
                dtpRefdatefrom.SelectedDate = null;
                dtpRefdateto.SelectedDate = null;

                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                hdfProcessedReversalID.Value = "";
                txtProcessedReversalNumber.Text = "";
                dtpProcessedReversalDate.SelectedDate = null;
                txtProcessedReversalRemark.Text = "";
                cmbPayCurrency.Enabled = true;
                //Set_Calendar_Property(txtRequestDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtInstrumentDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtPaymentDueDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtRefdatefrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtRefdateto, objLogin_Information.ServerDate);

                txtBankDate.SelectedDate = null;

                set_enable_Refdoc_No();
                Set_Blank_Values();
                //Grid New Code
                ViewState["ScreenInEditMode"] = false;
                ViewState["SupplierAdvanceID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["StatusID"] = 0;
                //statusChanged();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                //Grid New Code
                txtTotalAmount.Text = "";
                ActivateRelatedButtons();
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";
                lblProcessedReversedBy.Text = "";
                lblProcessedReversedDate.Text = "";


                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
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
                    if (arrArgumentClearPage.GetUpperBound(0) == -1)
                    {
                        cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        txtNumberingTypeDescription.Text = "";
                    }
                }

                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                cmbNumberingSystem.Enabled = true;

                ChangeInvoiceToSupplier();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] = null;


                ViewState["DataSet_RowCounter"] = -1;

                Session["PM_acc_TSupplierAdvance_DataAdapter"] = null;
                ViewState["PM_acc_TSupplierAdvance_DataSet"] = null;

                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSupplierAdvanceID, int varReferenceID, int varPurchasingOrganizationID, byte varSituationID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varSupplierAdvanceID, varReferenceID, varPurchasingOrganizationID, varSituationID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    // BL_Common.Grid_Common_Function.Clear_Grid(grdDocumentInformation);

                    grdDocumentInformation.DataSource = (DataSet)ViewState["pm_acc_TSupplierAdvanceDetail"];
                    grdDocumentInformation.DataBind();
                    ViewState["DocumentInformation_Edit_Row"] = true;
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
            int varSupplierAdvanceID,
            int varReferenceID,
            int varPurchasingOrganizationID,
            byte varSituationID,
            bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varSupplierAdvanceID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDocumentInformation);
                    ViewState["pm_acc_TSupplierAdvanceDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["pm_acc_TSupplierAdvanceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varSupplierAdvanceID == 0 && varFromClearScreen == false && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                {
                    (ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet).Tables[0].AcceptChanges();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.PM_ACC_TSupplierAdvance_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, Convert.ToInt32(hdfrefrenceID.Value == "" ? objLogin_Information.LoginReferenceID : Convert.ToInt32(hdfrefrenceID.Value)), varSupplierAdvanceID, varSituationID, Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                             Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                             txtSupplierName.Text.Trim(),
                             Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue), varPurchasingOrganizationID, txtRefDocNoForm.Text.Trim(), txtRefDocNoTo.Text.Trim(), Convert.ToDateTime(dtpRefdatefrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdatefrom.SelectedDate.ToString()))), Convert.ToDateTime(dtpRefdateto.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdateto.SelectedDate.ToString()))));

                    ViewState["pm_acc_TSupplierAdvanceDetail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["pm_acc_TSupplierAdvanceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found");
                    }

                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet;
            for (int i = 0; i < grdDocumentInformation.MasterTableView.Items.Count; i++)
            {
                (grdDocumentInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_Select]);
            }
            //CheckChanged();
        }

        protected void grdDocumentInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DocumentInformation_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdDocumentInformation.Items.Count; i++)
                {
                    grdDocumentInformation.Items[i].Edit = true;
                }

                grdDocumentInformation.Rebind();
                SetSelectColumnForAttributes();
                ViewState["DocumentInformation_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdDocumentInformation, pconst_grdDocumentInformation_AdvancePaid, pconst_grdDocumentInformation_RefDocAmount, pconst_grdDocumentInformation_PayAmount, pconst_grdDocumentInformation_CreationDate, pconst_grdDocumentInformation_ModificationDate);
        }

        protected void grdDocumentInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDocumentInformation.DataSource = (DataSet)ViewState["pm_acc_TSupplierAdvanceDetail"];
            }
        }

        protected void grdDocumentInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            //if (grdDocumentInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            //{
            //    ViewState["AssetClassID"] = (grdDocumentInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetClassDetail_AssetClassDefinationID].Controls[0] as TextBox).Text;
            //}
            //else
            //{
            //    ViewState["AssetClassID"] = grdDocumentInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetClassDetail_AssetClassDefinationID].Text;
            //}

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["ItemSelected"] = (sender as CheckBox).Checked;
            if ((sender as CheckBox).Checked == true)
            {
                (grdDocumentInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).ReadOnly = false;
                (grdDocumentInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDocumentInformation_Remark].Controls[0] as TextBox).ReadOnly = false;
            }
            else
            {
                (grdDocumentInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).ReadOnly = true;
                (grdDocumentInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDocumentInformation_Remark].Controls[0] as TextBox).ReadOnly = true;
            }
            txtCalculateAmount(sender, e);
        }

        protected void grdDocumentInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdDocumentInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                        (dataItem[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).ReadOnly = false;
                        (dataItem[pconst_grdDocumentInformation_Remark].Controls[0] as TextBox).ReadOnly = false;
                        (dataItem[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text = (dataItem[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text;

                    }
                }
                //ViewState["DocumentInformation_Edit_Row"] = false;
            }
            else
            {
                foreach (GridDataItem dataItem in grdDocumentInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                        (dataItem[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).ReadOnly = true;
                        (dataItem[pconst_grdDocumentInformation_Remark].Controls[0] as TextBox).ReadOnly = true;

                    }
                }
                //ViewState["DocumentInformation_Edit_Row"] = true;
            }
            txtCalculateAmount(sender, e);
        }

        protected void txtCalculateAmount(object sender, EventArgs e)
        {
            Update_Into_grdDocumentInformation_DataSet();
            decimal varTotalAmount = 0;


            foreach (DataRow row in (ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet).Tables[0].Rows)
            {
                if (Convert.ToBoolean(row["Select"]) == true)
                {
                    varTotalAmount = varTotalAmount + Convert.ToDecimal(row["PayAmount"]);
                }
            }

            if (grdDocumentInformation.Columns[pconst_grdDocumentInformation_ColIndex_PayAmount].UniqueName == pconst_grdDocumentInformation_PayAmount)
            {
                txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
            }

        }

        protected void txtPaymentAmount_TextChanged(object sender, EventArgs e)
        {
            txtCalculateAmount(sender, e);
        }

        protected void grdDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).TextChanged += new EventHandler(txtPaymentAmount_TextChanged);
            }
        }

        protected void grdDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDocumentInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdDocumentInformation_PayAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdDocumentInformation_AdvancePaid, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdDocumentInformation_RefDocAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);



                (item[pconst_grdDocumentInformation_AdvancePaid].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDocumentInformation_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdDocumentInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdDocumentInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdDocumentInformation_AdvancePaid].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdDocumentInformation_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //  (item[pconst_grdDocumentInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //  (item[pconst_grdDocumentInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (cmbReferencedocumenttype.SelectedValue == "12018" && Convert.ToDecimal(txtPayAmount.Text == "" ? "0" : txtPayAmount.Text) != 0)
                {
                    (item[pconst_grdDocumentInformation_RefDocAmount].Controls[0] as TextBox).Text = txtPayAmount.Text;
                    //(item[pconst_grdDocumentInformation_AdvancePaid].Controls[0] as TextBox).Text = txtPayAmount.Text;
                    (item[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text = txtPayAmount.Text;
                }

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdDocumentInformation, pconst_grdDocumentInformation_AdvancePaid, pconst_grdDocumentInformation_RefDocAmount, pconst_grdDocumentInformation_PayAmount, pconst_grdDocumentInformation_CreationDate, pconst_grdDocumentInformation_ModificationDate);
                //(item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString());
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.LoginLanguageID, false);//Software Subcomponet ID is required            
                                                                                                                                                                                                                                                                                                                                                                                                                                                                   /// BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), objLogin_Information.LoginLanguageID, true);

            // supplier voucher type can be advance, deposit... deposit is removed from backend . if needee add it in Auto_softwaresubcomponent_usage_mapping 
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSupplierVoucherType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Supplier_Payment, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceToSupplier, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtSupplierAdvanceNumber, txtSupplierAdvanceNumber.ID, imgbtnSupplierAdvanceNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName, txtSupplierName.ID, imgbtnSupplierName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtSupplierBranch, txtSupplierBranch.ID, imgbtnSupplierBranch.ID, "", 0, "");
            //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrgCode, txtPurchasingOrgCode.ID, imgbtnPurchasingOrgCode.ID, "", 0, "");

            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");

            }

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtProcessedReversalNumber, txtProcessedReversalNumber.ID, imgbtnProcessedReversal.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvance_ProcessedReversal);

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance);

        }
        protected void Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise()
        {
            if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");



            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract)
            {

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
        }
        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, bool varForProcess, out int varSupplierAdvanceID, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            string varTransactionnumberout = "";
            int varError_Number = 0;
            varSupplierAdvanceID = 0;
            int varSupplierAdvanceRefrenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.PM_ACC_TSupplierAdvance_Insert(
                             BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance,
                             Convert.ToInt16(cmbSupplierVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierVoucherType.SelectedValue),
                             1,
                             Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                             Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                             txtSupplierAdvanceNumber.Text.Trim(),
                             Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())),
                             txtReferenceEntryNumber.Text.Trim(),
                             Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())),
                             objLogin_Information.NullDate,
                             Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                             txtSupplierName.Text.Trim(),
                             Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                             Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                             Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                             Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                             Convert.ToDecimal(txtPayAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())),
                             Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                             Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                             Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                             Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                             txtInstrumentNumber.Text.Trim(),
                             Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                             Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text)),
                             Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                             txtRemark.Text.Trim(), "", (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, varForProcess, (ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet),
                               ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet).Copy()),
                               ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet).Copy()),
                                 out varTransactionnumberout, out varSupplierAdvanceID, out varSupplierAdvanceRefrenceID);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["SupplierAdvanceIDNo"] = varTransactionnumberout;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));

                }
            }
            catch (Exception ex)
            {

                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized, bool varFromProcess, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.PM_ACC_TSupplierAdvance_Update(
                       BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance,
                       Convert.ToInt32(ViewState["SupplierAdvanceID"]),
                       Convert.ToInt32(ViewState["ReferenceID"]),
                       txtSupplierAdvanceNumber.Text.Trim(),
                       Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString())),
                       txtReferenceEntryNumber.Text.Trim(),
                       Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())),
                       Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                       txtSupplierName.Text.Trim(),
                       Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                      Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                       Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                      Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                       Convert.ToDecimal(txtPayAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())),
                       Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                       Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                       Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                       Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                       txtInstrumentNumber.Text.Trim(),
                       Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                       Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text)),
                       Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                       txtRemark.Text.Trim(),
                       (bool)ViewState["AutomaticNumberingSystem"],
                       varFromAuthorized,
                       varFromProcess,
                       (ViewState["pm_acc_TSupplierAdvanceDetail"] as DataSet),
                       ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet).Copy()),
                       ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet).Copy()));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromProcess)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());

                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        //#region Cancel_Record

        //protected void Cancel_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, Convert.ToInt32(ViewState["SupplierAdvanceID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}

        //#endregion

        //#region Hold_Record

        //protected void Hold_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
        //    {
        //        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold));
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"]).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldFailed)]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}

        //#endregion

        //#region Release_Record

        //protected void Release_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleasedSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
        //        ((DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"]).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleaseFailed)]["Description"].ToString());

        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}

        //#endregion

        //#region Processed_Reverse_Record

        //protected void Processed_Reverse_Record(object sender)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;
        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvance_ProcessedReversal, 0, Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(dtpProcessedReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString()))), txtProcessedReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet)));
        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Process_Reverse_Successfully]["Description"].ToString() + " " + varOutputReversalTransactionNumber;
        //        //txtProcessedReversalNumber.Text = varOutputReversalTransactionNumber;
        //        cmbStatus.SelectedValue = (Convert.ToByte((BL_Common.Common.Enum_Common_Status.Reverse_Process))).ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;

        //        ((DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"]).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        ((DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"]).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[(int)ViewState["DataSet_RowCounter"]]["ProcessedReversalTransactionNumber"] = varOutputReversalTransactionNumber;
        //        ((DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"]).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[(int)ViewState["DataSet_RowCounter"]]["ProcessedReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString()));
        //        ((DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"]).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[(int)ViewState["DataSet_RowCounter"]]["ProcessedReversalRemark"] = txtProcessedReversalRemark.Text.Trim();
        //        txtProcessedReversalNumber.Text = varOutputReversalTransactionNumber;


        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblSupplierAdvanceNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Process_Reverse_Failed]["Description"].ToString());
        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //}

        //#endregion

        //#region Authorize_Record

        //protected void Authorize_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, 0, false, 0, null) == 0)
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

        //#region Reverse_Record

        //protected void Reverse_Record(object sender)
        //{

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;
        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvance_Reversal, 0, Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"]).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblSupplierAdvanceNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }

        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //}

        //#endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpRequestDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpRequestDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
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

        //#region Set_Default_OU_Value

        //protected void Set_Default_OU_Value()
        //{
        //    if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
        //    {
        //        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
        //        txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
        //        hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
        //       // hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

        //        txtOrganizationUnitCode.ReadOnly = true;
        //        imgbtnOrganizationUnit.Enabled = false;

        //      //  BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbPaymentTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentTo.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, true, true);
        //        BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(cmbSupplierVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierVoucherType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, true, true);


        //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            txtNumberingDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //        }
        //        else
        //        {
        //            txtNumberingDescription.Text = "";
        //        }
        //        Set_Numbering_System_ViewState();
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
        //    }
        //    else
        //    {
        //        txtOrganizationUnitCode.Text = "";
        //        txtOrganizationUnit.Text = "";
        //        hdfOrganizationUnitID.Value = "";
        //        txtOrganizationUnitCode.ReadOnly = false;
        //        imgbtnOrganizationUnit.Enabled = true;
        //        cmbNumberingSystem.Items.Clear();
        //        txtNumberingDescription.Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }
        //}
        //#endregion

        //private void CalculateLocalAmount()
        //{
        //    //  txtPaymentAmtLocal.Text = Convert.ToString((Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPayAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);

        //  //  txtPaymentAmtLocal.Text = Convert.ToString((Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPayAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())));
        //    if (Convert.ToBoolean(ViewState["FromPageLoad"]) == false)
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
        //    }
        //    ViewState["FromPageLoad"] = false;


        //}

        protected void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = true;
            }

            else if (Convert.ToByte(cmbPayCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                if (Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpRequestDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString()))), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtExchangeRate.Text = "";
                }
                else
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpRequestDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString()))), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                }
                txtExchangeRate.ReadOnly = false;
            }
            Set_Focus_To_Next_Control(cmbPayCurrency);
            //CalculateLocalAmount();
        }

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {

                //DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrgCode.Text.Trim(), true, true, txtPurchasingOrgCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtPurchasingOrgCode.Text, 0, false, true, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                //hdfPurchasingOrgID.Value = My_DataRow["ID"].ToString();
                //txtPurchasingOrgCode.Text = My_DataRow["Code"].ToString();
                //txtPurchasingOrgDescription.Text = My_DataRow["Description"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                rqfvOrganizationunit.Enabled = false;
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;

                if (cmbSupplierVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState(false);
                    }
                    else
                    {
                        txtNumberingTypeDescription.Text = "";
                    }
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

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbPaymentRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
            cmbPayCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            cmbSupplierVoucherType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage);
            cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            cmbInvoiceToSupplier.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            paymentMode();
            setEnableBankCash();
            //statusChanged();
            ChangeInvoiceToSupplier();
            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
            Set_Value_To_DateTime_Controls();
            set_enable_Refdoc_No();
            currencyChange();
            cmbInvoiceToSupplier.SelectedValue = "1";
            Set_Default_OU_Value();
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationunit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbSupplierVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierVoucherType);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSupplierAdvanceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAdvanceNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRequestDate);
                }
            }
            else if (sender == cmbSupplierVoucherType)
            {
                if (cmbSupplierVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbSupplierVoucherType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierVoucherType);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSupplierAdvanceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAdvanceNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRequestDate);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSupplierAdvanceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAdvanceNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRequestDate);
                }
            }
            else if (sender == txtSupplierAdvanceNumber || sender == imgbtnSupplierAdvanceNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSupplierAdvanceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAdvanceNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRequestDate);
                }
            }
            else if (sender == dtpRequestDate)
            {
                if (dtpRequestDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRequestDate);
                }

                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbInvoiceToSupplier.SelectedValue == "" || cmbInvoiceToSupplier.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToSupplier);
                }
                else if (txtSupplierCode.Text == "" && (txtSupplierCode.Enabled == true && txtSupplierCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierName.Text == "" && (txtSupplierName.Enabled == true && txtSupplierName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                //else if (txtSupplierBranch.Text == "" && (txtSupplierBranch.Enabled == true && txtSupplierBranch.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranch);
                //}
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "" && (txtExchangeRate.Enabled == true && txtExchangeRate.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && (dtpInstrumentDate.Enabled == true))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            //else if (sender == cmbStatus)
            //{
            //    if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Common_Status.Reverse)))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
            //    }
            //    else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpProcessedReversalDate);
            //    }
            //    else if (txtReferenceEntryNumber.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
            //    }
            //    else if (dtpEntryDate.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            //    }
            //    else if (txtRemark.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            //    }
            //    else if (cmbInvoiceToSupplier.SelectedValue == "" || cmbInvoiceToSupplier.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToSupplier);
            //    }
            //    else if (txtSupplierCode.Text == "" && (txtSupplierCode.Enabled == true && txtSupplierCode.ReadOnly == false))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            //    }
            //    else if (txtSupplierName.Text == "" && (txtSupplierName.Enabled == true && txtSupplierName.ReadOnly == false))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
            //    }
            //    //else if (txtSupplierBranch.Text == "" && (txtSupplierBranch.Enabled == true && txtSupplierBranch.ReadOnly == false))
            //    //{
            //    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranch);
            //    //}
            //    else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
            //    }
            //    else if (txtExchangeRate.Text == "" && (txtExchangeRate.Enabled == true && txtExchangeRate.ReadOnly == false))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            //    }
            //    else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
            //    }
            //    else if (txtBankCashCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
            //    }
            //    else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
            //    }
            //    else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
            //    }
            //    else if (dtpInstrumentDate.SelectedDate == null && (dtpInstrumentDate.Enabled == true))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
            //    }
            //    else if (txtPayAmount.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
            //    }
            //    else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
            //    }
            //    else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
            //    }
            //    else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
            //    }
            //    else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            //    }
            //}
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbInvoiceToSupplier.SelectedValue == "" || cmbInvoiceToSupplier.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToSupplier);
                }
                else if (txtSupplierCode.Text == "" && (txtSupplierCode.Enabled == true && txtSupplierCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierName.Text == "" && (txtSupplierName.Enabled == true && txtSupplierName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                //else if (txtSupplierBranch.Text == "" && (txtSupplierBranch.Enabled == true && txtSupplierBranch.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranch);
                //}
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "" && (txtExchangeRate.Enabled == true && txtExchangeRate.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && (dtpInstrumentDate.Enabled == true))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbInvoiceToSupplier)
            {
                if (cmbInvoiceToSupplier.SelectedValue == "" || cmbInvoiceToSupplier.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToSupplier);
                }
                else if (txtSupplierCode.Text == "" && (txtSupplierCode.Enabled == true && txtSupplierCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierName.Text == "" && (txtSupplierName.Enabled == true && txtSupplierName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                //else if (txtSupplierBranch.Text == "" && (txtSupplierBranch.Enabled == true && txtSupplierBranch.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranch);
                //}
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "" && (txtExchangeRate.Enabled == true && txtExchangeRate.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && (dtpInstrumentDate.Enabled == true))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtSupplierCode || sender == imgbtnSupplierCode)
            {
                if (txtSupplierCode.Text == "" && (txtSupplierCode.Enabled == true && txtSupplierCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierName.Text == "" && (txtSupplierName.Enabled == true && txtSupplierName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                //else if (txtSupplierBranch.Text == "" && (txtSupplierBranch.Enabled == true && txtSupplierBranch.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranch);
                //}
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "" && (txtExchangeRate.Enabled == true && txtExchangeRate.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && (dtpInstrumentDate.Enabled == true))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtSupplierName || sender == imgbtnSupplierName)
            {
                if (txtSupplierName.Text == "" && (txtSupplierName.Enabled == true && txtSupplierName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                //else if (txtSupplierBranch.Text == "" && (txtSupplierBranch.Enabled == true && txtSupplierBranch.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranch);
                //}
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "" && (txtExchangeRate.Enabled == true && txtExchangeRate.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                //else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                //}
                //else if (txtInstrumentDate.Text == "" && (txtInstrumentDate.Enabled == true))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentDate);
                //}
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtSupplierBranch || sender == imgbtnSupplierBranch)
            {
                if (txtSupplierBranch.Text == "" && (txtSupplierBranch.Enabled == true && txtSupplierBranch.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranch);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "" && (txtExchangeRate.Enabled == true && txtExchangeRate.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                //else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                //}
                //else if (txtInstrumentDate.Text == "" && (txtInstrumentDate.Enabled == true))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentDate);
                //}
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbPayCurrency)
            {
                if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "" && (txtExchangeRate.Enabled == true && txtExchangeRate.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                //else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                //}
                //else if (txtInstrumentDate.Text == "" && (txtInstrumentDate.Enabled == true))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentDate);
                //}
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbPaymentRoute)
            {
                if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                //else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                //}
                //else if (txtInstrumentDate.Text == "" && (txtInstrumentDate.Enabled == true))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentDate);
                //}
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtBankCashCode || sender == imgbtnBankCashCode)
            {
                if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                //else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                //}
                //else if (txtInstrumentDate.Text == "" && (txtInstrumentDate.Enabled == true))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentDate);
                //}
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbPayMode)
            {
                if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPayMode.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                //else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                //}
                //else if (txtInstrumentDate.Text == "" && (txtInstrumentDate.Enabled == true))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentDate);
                //}
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpPaymentDueDate)
            {
                if (dtpPaymentDueDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPaymentDueDate);
                }
                //else if (txtInstrumentNumber.Text == "" && (txtInstrumentNumber.Enabled && txtInstrumentNumber.ReadOnly == false))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                //}
                //else if (txtInstrumentDate.Text == "" && (txtInstrumentDate.Enabled == true))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentDate);
                //}
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpInstrumentDate)
            {
                if (dtpInstrumentDate.SelectedDate == null && (dtpInstrumentDate.Enabled == true))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbReferencedocumenttype)
            {
                if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocNoForm)
            {
                if (hdfRefDocDateFromID.Value == "" || hdfRefDocDateFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocNoTo)
            {
                if (hdfRefDocDateToID.Value == "" || hdfRefDocDateToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpRefdatefrom)
            {
                if (dtpRefdatefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpRefdateto)
            {
                if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtPurchasingOrgCode)
            {
                if (hdfPurchasingOrgID.Value == "" || hdfPurchasingOrgID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else if (sender == dtpProcessedReversalDate)
            {
                if (dtpProcessedReversalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpProcessedReversalDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) + ",'" + ViewState["SupplierAdvanceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SupplierAdvance_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) + ",'" + ViewState["SupplierAdvanceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SupplierAdvance_ReversalRemark) + "')");
        //    }
        //    else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) + ",'" + ViewState["SupplierAdvanceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReceiptRoute_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) + ",'" + ViewState["SupplierAdvanceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReceiptRoute_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) + ",'" + ViewState["SupplierAdvanceID"].ToString() + "',0,0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) + ",'" + ViewState["SupplierAdvanceID"].ToString() + "',0,0,true,0)");
        //    }
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse_Process)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Three;
            //}

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) + ",'" + ViewState["SupplierAdvanceID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SupplierAdvanceID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance + "," + 0 + ")");

                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtSupplierAdvanceNumber.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "SUPPLIER ADVANCE PAYMENT DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.SupplierAdvancePayment;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["SupplierAdvanceID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmSupplierAdvance);

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, hlnkHelp);

                    Set_Validator_Error_Message();

                    Fill_Combo();

                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["SupplierAdvanceID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["DocumentInformation_Edit_Row"] = true;


                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    ChangeInvoiceToSupplier();
                    set_enable_Refdoc_No();
                    Set_Blank_Values();
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, (byte)BL_Common.Common.Enum_SituationID.None, true);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtSupplierAdvanceNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdDocumentInformation.Columns[pconst_grdDocumentInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdDocumentInformation.Columns[pconst_grdDocumentInformation_ColIndex_Remark1].Visible = false;
                    }
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        #region Update_Into_SpecialDate_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_grdDocumentInformation_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pm_acc_TSupplierAdvanceDetail"];

                for (int i = 0; i < grdDocumentInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvanceDetail].Rows[i][pconst_grdDocumentInformation_Select] = (grdDocumentInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvanceDetail].Rows[i][pconst_grdDocumentInformation_PayAmount.Remove(pconst_grdDocumentInformation_PayAmount.Length - 1)] = Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text));
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvanceDetail].Rows[i][pconst_grdDocumentInformation_Remark] = (grdDocumentInformation.Items[i][pconst_grdDocumentInformation_Remark].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvanceDetail].Rows[i][pconst_grdDocumentInformation_Remark1] = (grdDocumentInformation.Items[i][pconst_grdDocumentInformation_Remark1].Controls[0] as TextBox).Text;
                }
                ViewState["pm_acc_TSupplierAdvanceDetail"] = SQL_MyDataSet_Detail_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Opretion_button

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TSupplier_advancepayment.rpt"));
            if (objWS_Report.Supplier_Advance_Payment(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(ViewState["SupplierAdvanceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierAdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Update_Into_grdDocumentInformation_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varSupplierAdvanceID = 0;
                    int varError_Number = 0;
                    //switch (Convert.ToByte(cmbStatus.SelectedValue))
                    //{
                    //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                    //{
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        varError_Number = Update_Record(true, true, sender);
                        if (varError_Number == 0)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                    else
                    {
                        varError_Number = Insert_Record(true, true, out varSupplierAdvanceID, sender);
                    }
                    //}
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                    //    {
                    //        // Authorize_Record();
                    //        Update_Record(true, false, sender);
                    //        if (varError_Number == 0)
                    //        {
                    //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    //        }
                    //        else
                    //        {
                    //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    //        }
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                    //    {
                    //        Cancel_Record(sender);
                    //    }
                    //    break;

                    //case (byte)BL_Common.Common.Enum_Common_Status.Hold:
                    //    {
                    //        Hold_Record(sender);
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Common_Status.Release:
                    //    {
                    //        Release_Record(sender);
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                    //    {
                    //        Reverse_Record(sender);
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Common_Status.Process:
                    //    {
                    //        Update_Record(false, true, sender);
                    //        if (varError_Number == 0)
                    //        {
                    //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Successfully]["Description"].ToString();
                    //        }
                    //        else
                    //        {
                    //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Failed]["Description"].ToString());
                    //        }
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Common_Status.Reverse_Process:
                    //    {
                    //        Processed_Reverse_Record(sender);
                    //    }
                    //    break;
                    //}
                }
            }
        }
        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        if (Update_Into_grdDocumentInformation_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {

        //            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {
        //                int varError_Number = 0;
        //                int varSupplierAdvanceID = 0;
        //                switch (Convert.ToByte(cmbStatus.SelectedValue))
        //                {
        //                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                        if ((bool)ViewState["ScreenInEditMode"] == true)
        //                        {
        //                            varError_Number = Update_Record(true, false, sender);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                            }
        //                        }
        //                        else
        //                        {
        //                            varError_Number = Insert_Record(true, false, out varSupplierAdvanceID, sender);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                            }
        //                        }
        //                        break;
        //                }
        //            }
        //        }
        //    }
        //}

        //protected void btnSaveAndProcess_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        if (Update_Into_grdDocumentInformation_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndProcess, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {
        //                int varError_Number = 0;
        //                int varSupplierAdvanceID = 0;
        //                switch (Convert.ToByte(cmbStatus.SelectedValue))
        //                {
        //                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                        if ((bool)ViewState["ScreenInEditMode"] == true)
        //                        {
        //                            varError_Number = Update_Record(false, true, sender);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Successfully]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Failed]["Description"].ToString());
        //                            }
        //                        }
        //                        else
        //                        {
        //                            varError_Number = Insert_Record(false, true, out varSupplierAdvanceID, sender);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Successfully]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Failed]["Description"].ToString());
        //                            }
        //                        }
        //                        break;
        //                }
        //            }
        //        }
        //    }
        //}


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    Sql_MyDataSet = objWS_Account.PM_ACC_TSupplierAdvance_Search(
                        BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0,
                        Convert.ToInt32(hdfSupplierAdvanceNumberID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierAdvanceNumberID.Value), 0, 0, Convert.ToInt16(cmbSupplierVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierVoucherType.SelectedValue), 0, txtSupplierAdvanceNumber.Text.Trim(), Convert.ToDateTime(objLogin_Information.NullDate),
                        "", Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToDateTime(objLogin_Information.NullDate), "", Convert.ToDateTime(objLogin_Information.NullDate), 0, "", 0, 0, 0, 0, 0, 0, Convert.ToDateTime(objLogin_Information.NullDate),
                        "", "", "", out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    Sql_MyDataSet = objWS_Account.PM_ACC_TSupplierAdvance_Search(
                        BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance,
                         Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                        Convert.ToInt32(hdfSupplierAdvanceNumberID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierAdvanceNumberID.Value),
                        0,
                        Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value),
                        Convert.ToInt16(cmbSupplierVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierVoucherType.SelectedValue),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtSupplierAdvanceNumber.Text.Trim(),
                        Convert.ToDateTime(dtpRequestDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRequestDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                        txtProcessedReversalNumber.Text.Trim(),
                        Convert.ToDateTime(dtpProcessedReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString()))),
                         Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                         txtSupplierName.Text.Trim(),
                         Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                        Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                         Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                        txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), txtProcessedReversalRemark.Text.Trim(),
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    ViewState["PM_acc_TSupplierAdvance_DataSet"] = Sql_MyDataSet;
                    Session["PM_acc_TSupplierAdvance_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();


                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            string varReturn = "";
            varReturn = objWS_Account.PM_ACC_TSupplierAdvance_ProcessAndReverse_Delete(Convert.ToInt32(ViewState["SupplierAdvanceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierAdvanceID"].ToString()),
                    Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToInt32(BL_Common.Common.Enum_SituationID.Four));

            //switch (varReturn)
            //{
            //    case (byte)BL_Common.Common.Enum_SituationID.Four:
            //        {
            //            ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
            //            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //            return;
            //        }
            //}
            if (varReturn != "")
            {
                ajxmngr.Alert(varReturn);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                return;

            }
            varReturn = objWS_Account.PM_ACC_TSupplierAdvance_ReverseProcessed(Convert.ToInt32(ViewState["SupplierAdvanceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierAdvanceID"].ToString()),
                    Convert.ToInt32(ViewState["ReferenceID"]));

            if (varReturn != "")
            {
                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                //    {
                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
                //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //        return;
                //    }
                ajxmngr.Alert(varReturn);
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

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PM_acc_TSupplierAdvance_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows.Count;

                    int varDeletedSupplierAdvanceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["SupplierAdvanceID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.PM_ACC_TSupplierAdvance_Delete(varDeletedSupplierAdvanceID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PM_acc_TSupplierAdvance_DataSet"] = Sql_MyDataSet;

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

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PM_acc_TSupplierAdvance_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PM_acc_TSupplierAdvance_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (hdfOrganizationunitID.Value != "" || hdfOrganizationunitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (cmbInvoiceToSupplier.SelectedValue != "0")
                {
                    if (((Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && (txtSupplierName.Text.Trim() != ""))
                        || ((Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfSupplierID.Value != ""))
                        )
                    {
                        if (cmbPayCurrency.SelectedValue != "")
                        {
                            if (cmbReferencedocumenttype.SelectedValue == "12018" && Convert.ToDecimal(txtPayAmount.Text == "" ? "0" : txtPayAmount.Text) == 0)
                            {
                                ajxmngr.Alert("Please Provide Payment Amount.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                                return;
                            }
                            try
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(Convert.ToString(ViewState["SupplierAdvanceID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierAdvanceID"]), Convert.ToInt32(Convert.ToString(ViewState["ReferenceID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), (byte)BL_Common.Common.Enum_SituationID.One, false);
                            }
                            catch (Exception ex)
                            {
                                ajxmngr.Alert(ex.Message);
                                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                            }


                        }
                        else
                        {
                            ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        Set_Focus_To_Next_Control(txtSupplierCode);
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    Set_Focus_To_Next_Control(cmbInvoiceToSupplier);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region Nevigation_Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PM_acc_TSupplierAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_acc_TSupplierAdvance].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region cmb_SelectedIndexChanged

        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
            hdfBankID.Value = "";
            hdfCashID.Value = "";
            cmbPayMode.Items.Clear();
            txtInstrumentNumber.Text = "";
            dtpInstrumentDate.SelectedDate = null;
            paymentMode();
            setEnableBankCash();
            Set_Focus_To_Next_Control(sender as Control);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_UpdateControl(ajxmngr, dtpInstrumentDate.ID, dtpInstrumentDate.ID, true);
        }

        protected void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtInstrumentNumber.Text = "";
            dtpInstrumentDate.SelectedDate = null;

            setEnableBankCash();
            Set_Focus_To_Next_Control(sender as Control);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_UpdateControl(ajxmngr, dtpInstrumentDate.ID, dtpInstrumentDate.ID, true);
        }

        private void setEnableBankCash()
        {
            if ((Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)))
            {
                txtInstrumentNumber.Enabled = true;
                dtpInstrumentDate.Enabled = true;
                txtBankCharges.Enabled = true;
                if (Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                {
                    lblBankCash.Font.Bold = false;
                    rqfvBankCash.Enabled = false;
                    lblInstrumentDate.Font.Bold = false;
                    lblInstrumentNumber.Font.Bold = false;
                    rqfvInstrumentNumber.Enabled = false;
                    //rqfvInstrumentDate.Enabled = false;
                    txtInstrumentNumber.Enabled = false;
                    dtpInstrumentDate.Enabled = false;
                    txtBankCharges.Text = "";
                    txtBankCharges.Enabled = false;
                }
                else
                {
                    //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)))
                    //{
                    lblBankCash.Font.Bold = true;
                    rqfvBankCash.Enabled = true;
                    //lblInstrumentDate.Font.Bold = true;
                    lblInstrumentNumber.Font.Bold = true;
                    rqfvInstrumentNumber.Enabled = true;
                    //rqfvInstrumentDate.Enabled = true;
                    //}
                    //else
                    //{
                    //    lblBankCash.Font.Bold = false;
                    //    rqfvBankCash.Enabled = false;
                    //    lblInstrumentDate.Font.Bold = false;
                    //    lblInstrumentNumber.Font.Bold = false;
                    //    rqfvInstrumentNumber.Enabled = false;
                    //    //rqfvInstrumentDate.Enabled = false;
                    //}
                }

            }
            else
            {
                //txtBankCharges.Enabled = false;
                //txtBankCharges.Text = "";
                ////if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) && cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)))
                ////{
                //lblBankCash.Font.Bold = true;
                //rqfvBankCash.Enabled = true;
                ////}
                ////else
                ////{
                ////    lblBankCash.Font.Bold = false;
                ////    rqfvBankCash.Enabled = false;
                ////}
                //lblInstrumentDate.Font.Bold = false;
                lblInstrumentNumber.Font.Bold = false;
                rqfvInstrumentNumber.Enabled = false;
                ////rqfvInstrumentDate.Enabled = false;
                //txtInstrumentNumber.Enabled = false;
                //dtpInstrumentDate.Enabled = false;

            }
            txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))).ToString());

        }


        private void paymentMode()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Atribute_For_Search_Component_And_Link_Window();

            if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                cmbPayMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                cmbPayMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else
            {
                cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }

        }


        protected void cmbPayCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            currencyChange();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);

            hdfBankID.Value = "";
            hdfCashID.Value = "";
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
        }

        protected void cmbSupplierVoucherType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbNumberingSystem.Items.Count != 0)
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierVoucherType);
            }
            if ((txtOrganizationUnitCode.Text != "") && (cmbSupplierVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (BL_Common.Common.Enum_SoftwareSubComponent)(Convert.ToInt16(cmbSupplierVoucherType.SelectedValue)), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState(false);
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
            }
            else
            {
                if (cmbNumberingSystem.Items.Count != 0)
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierVoucherType);
                }
            }
        }
        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingSystem.Items.Count > 0)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState(true);
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //statusChanged();

            //if ((bool)ViewState["ScreenInEditMode"] == true)
            //{
            //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            //    {
            //        dtpReversalDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //    }

            //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
            //    {
            //        dtpProcessedReversalDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //    }
            //}



        }

        //private void statusChanged()
        //{
        //    if ((bool)ViewState["ScreenInEditMode"] == true)
        //    {
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //        {
        //            pnlReversalInfo.Enabled = true;
        //            lblReversalDate.Font.Bold = true;
        //            rqfvReversalDate.Enabled = true;

        //        }
        //        else
        //        {
        //            pnlReversalInfo.Enabled = false;
        //            lblReversalDate.Font.Bold = false;
        //            rqfvReversalDate.Enabled = false;
        //        }
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
        //        {
        //            pnlProcessedReverse.Enabled = true;
        //            lblProcessedReversalDate.Font.Bold = true;
        //            rqfvProcessReversalDate.Enabled = true;
        //        }
        //        else
        //        {
        //            pnlProcessedReverse.Enabled = false;
        //            lblProcessedReversalDate.Font.Bold = false;
        //            rqfvProcessReversalDate.Enabled = false;
        //        }
        //    }
        //    else
        //    {
        //        pnlReversalInfo.Enabled = true;
        //        lblReversalDate.Font.Bold = false;
        //        rqfvReversalDate.Enabled = false;
        //        pnlProcessedReverse.Enabled = true;
        //        lblProcessedReversalDate.Font.Bold = false;
        //        rqfvProcessReversalDate.Enabled = false;
        //    }
        //    setEnableBankCash();
        //}

        protected void cmbReferencedocumenttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
            set_enable_Refdoc_No();
            if (cmbReferencedocumenttype.SelectedValue == "12018")
            {
                txtRefDocNoForm.Enabled = false;
                imgbtnRefDocNoForm.Enabled = false;
                txtRefDocNoTo.Enabled = false;
                imgbtnRefDocNoTo.Enabled = false;
                dtpRefdatefrom.Enabled = false;
                dtpRefdateto.Enabled = false;
            }
            else
            {
                txtRefDocNoForm.Enabled = true;
                imgbtnRefDocNoForm.Enabled = true;
                txtRefDocNoTo.Enabled = true;
                imgbtnRefDocNoTo.Enabled = true;
                dtpRefdatefrom.Enabled = true;
                dtpRefdateto.Enabled = true;
            }
        }

        protected void cmbInvoiceToSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdDocumentInformation.Items.Count > 0 || grdDocumentInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SupplierType"] = true;
                return;
            }
            else
            {
                ChangeInvoiceToSupplier();
                btnLanguage.Attributes.Remove("onclick");
                btnLanguage_Top.Attributes.Remove("onclick");


                ViewState["SupplierType"] = cmbInvoiceToSupplier.SelectedValue;
            }
        }


        #endregion

        private void ChangeInvoiceToSupplier()
        {
            if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {


                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";

                hdfSupplierID.Value = "";

                txtSupplierBranch.Text = "";
                txtSupplierBranchDescription.Text = "";
                hdfSupplierBranchID.Value = "";

                txtSupplierName.ReadOnly = false;
                rqfvSupplierName.Enabled = true;
                imgbtnSupplierName.Enabled = true;

                imgbtnSupplierCode.Enabled = false;
                txtSupplierCode.ReadOnly = true;
                rqvfSupplierCode.Enabled = false;

                imgbtnSupplierBranch.Enabled = false;
                txtSupplierBranch.ReadOnly = true;


                lblSupplierCode.Font.Bold = false;
                lblSupplierName.Font.Bold = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
            }
            else if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                txtSupplierName.Text = "";
                imgbtnSupplierName.Enabled = false;
                txtSupplierName.ReadOnly = true;
                rqfvSupplierName.Enabled = false;


                txtSupplierCode.ReadOnly = false;
                imgbtnSupplierCode.Enabled = true;
                rqvfSupplierCode.Enabled = true;

                imgbtnSupplierBranch.Enabled = true;
                txtSupplierBranch.ReadOnly = false;


                lblSupplierCode.Font.Bold = true;
                lblSupplierName.Font.Bold = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else
            {
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                hdfSupplierID.Value = "";
                txtSupplierName.Text = "";

                txtSupplierName.ReadOnly = true;
                rqfvSupplierName.Enabled = false;
                imgbtnSupplierName.Enabled = false;

                txtSupplierCode.ReadOnly = false;
                imgbtnSupplierCode.Enabled = true;
                rqvfSupplierCode.Enabled = true;

                lblSupplierCode.Font.Bold = true;
                lblSupplierName.Font.Bold = false;

            }


        }




        private void set_enable_Refdoc_No()
        {
            if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocNoForm.Text = "";
                hdfRefDocDateFromID.Value = "";
                dtpRefdatefrom.SelectedDate = null;

                txtRefDocNoTo.Text = "";
                hdfRefDocDateToID.Value = "";
                dtpRefdateto.SelectedDate = null;

                txtRefDocNoForm.Enabled = false;
                txtRefDocNoTo.Enabled = false;
                imgbtnRefDocNoForm.Enabled = false;
                imgbtnRefDocNoTo.Enabled = false;
                dtpRefdatefrom.Enabled = false;
                dtpRefdateto.Enabled = false;
                Set_Focus_To_Next_Control(cmbReferencedocumenttype);
            }
            else
            {
                txtRefDocNoForm.Text = "";
                hdfRefDocDateFromID.Value = "";
                dtpRefdatefrom.SelectedDate = null;

                txtRefDocNoTo.Text = "";
                hdfRefDocDateToID.Value = "";
                dtpRefdateto.SelectedDate = null;

                txtRefDocNoForm.Enabled = true;
                txtRefDocNoTo.Enabled = true;
                imgbtnRefDocNoForm.Enabled = true;
                imgbtnRefDocNoTo.Enabled = true;
                dtpRefdatefrom.Enabled = true;
                dtpRefdateto.Enabled = true;
                Set_Focus_To_Next_Control(cmbReferencedocumenttype);
            }
        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState(bool varSetFocus)
        {
            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystem.SelectedValue == ""))
            {
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblSupplierAdvanceNumber.Font.Bold = true;
                lblSupplierAdvanceNumber.Font.Italic = true;
                rqfvSupplierAdvanceNumber.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblSupplierAdvanceNumber.Font.Bold = false;
                lblSupplierAdvanceNumber.Font.Italic = false;
                rqfvSupplierAdvanceNumber.Enabled = false;
            }

            if (varSetFocus == true)
            {
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
        }

        #endregion

        //private void Set_Numbering_System_ViewState()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

        //    if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingType.Manual))
        //    {
        //        ViewState["AutomaticNumberingSystem"] = false;
        //        rqfvSupplierAdvanceNumber.Enabled = true;
        //        lblSupplierAdvanceNumber.Font.Bold = true;
        //    }
        //    else
        //    {
        //        hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
        //        hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;

        //        ViewState["AutomaticNumberingSystem"] = true;
        //        rqfvSupplierAdvanceNumber.Enabled = false;
        //        lblSupplierAdvanceNumber.Font.Bold = false;
        //    }

        //    Set_Focus_To_Next_Control(cmbNumberingSystem);
        //}

        #region Text change

        protected void imgbtnSupplierAdvanceNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtSupplierAdvanceNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierAdvanceNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, 0, 0, Convert.ToInt16(cmbSupplierVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierVoucherType.SelectedValue), txtSupplierAdvanceNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.One);

            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                hdfSupplierAdvanceNumberID.Value = My_DataRow["ID"].ToString();
                txtSupplierAdvanceNumber.Text = My_DataRow["Transactionnumber"].ToString();
                dtpRequestDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAdvanceNumber);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtSupplierName_TextChanged(object sender, EventArgs e)
        {
            if (grdDocumentInformation.Items.Count > 0 || grdDocumentInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SupplierCode"] = true;
                return;
            }
            else
            {
                ViewState["ImageButtonClicked"] = true;
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (grdDocumentInformation.Items.Count > 0)
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_SupplierName"] = true;
                    return;
                }

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), txtSupplierName.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
                txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
                Set_Focus_To_Next_Control(txtSupplierName);
                ViewState["SupplierName"] = txtSupplierName.Text.ToString();
                ViewState["ImageButtonClicked"] = false;
            }
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            if (grdDocumentInformation.Items.Count > 0 || grdDocumentInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SupplierCode"] = true;
                return;
            }
            else
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), txtSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
                    hdfSupplierID.Value = My_DataRow["ID"].ToString();
                    txtSupplierCode.Text = My_DataRow["Code"].ToString();
                    txtSupplierDescription.Text = My_DataRow["Description"].ToString();
                    cmbPayCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    //cmbPayCurrency.SelectedValue == "" ? objLogin_Information.LocalCurrencyID : cmbPayCurrency.SelectedValue ;
                    //if (cmbPayCurrency.SelectedValue == "")
                    //{
                    //    cmbPayCurrency.SelectedValue = objLogin_Information.LocalCurrencyID;
                    //}
                    //else
                    //{
                    //}
                    hdfSupplierBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtSupplierBranch.Text = My_DataRow["BranchCode"].ToString();
                    txtSupplierBranchDescription.Text = My_DataRow["Branch"].ToString();
                    hdfCompany.Value = My_DataRow["CompanyID"].ToString();
                    if (hdfSupplierID.Value != "")
                    {

                        if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivate(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)) == true)
                        {
                            hdfSupplierID.Value = "";
                            txtSupplierCode.Text = "";
                            txtSupplierDescription.Text = "";
                            cmbPayCurrency.SelectedValue = "0";
                            hdfSupplierBranchID.Value = "0";
                            txtSupplierBranch.Text = "";
                            txtSupplierBranchDescription.Text = "";
                            ajxmngr.Alert("Supplier is Deactivate");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            return;
                        }
                    }
                    currencyChange();
                    Set_Focus_To_Next_Control(txtSupplierCode);
                    ViewState["ImageButtonClicked"] = false;
                    ViewState["SupplierCode"] = txtSupplierCode.Text;
                    cmbPayCurrency.Enabled = false;
                    if (hdfSupplierID.Value == "") { cmbPayCurrency.Enabled = true; }
                }
                else
                {
                    txtSupplierCode.Text = "";
                    cmbPayCurrency.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

                }
            }

        }

        protected void txtProcessedReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtProcessedReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProcessedReversalNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, 0, 0, Convert.ToInt16(cmbSupplierVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierVoucherType.SelectedValue), txtProcessedReversalNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Seventeen);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtSupplierAdvanceNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierAdvanceNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, 0, 0, Convert.ToInt16(cmbSupplierVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierVoucherType.SelectedValue), txtSupplierAdvanceNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.One);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfSupplierAdvanceNumberID.Value = My_DataRow["ID"].ToString();
                txtProcessedReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();

                ViewState["Search_From_TextChange"] = true;

                //txtSundryReceiptNumber.Text = "";
                txtSupplierAdvanceNumber.Text = "";
                //txtReversalNumber.Text = "";

                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessedReversalNumber);
        }

        protected void txtSupplierBranch_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtSupplierBranch.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierBranch.ID, out My_DataRow, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), 0, txtSupplierBranch.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                hdfSupplierBranchID.Value = My_DataRow["ID"].ToString();
                txtSupplierBranch.Text = My_DataRow["Code"].ToString();
                txtSupplierBranchDescription.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                Set_Focus_To_Next_Control(txtSupplierBranch);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
            }
        }


        protected void imgbtnSupplierName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierName_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnProcessedReversal_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProcessedReversalNumber_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (grdDocumentInformation.Items.Count > 0 || grdDocumentInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

                hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
                ViewState["ImageButtonClicked"] = false;

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    else
                    {
                        txtNumberingTypeDescription.Text = "";
                    }
                    Set_Numbering_System_ViewState(true);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    cmbNumberingSystem.Items.Clear();
                    cmbNumberingSystem.SelectedValue = "";
                    txtNumberingTypeDescription.Text = "";
                }


                if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
                {
                    hdfSupplierID.Value = "";
                    txtSupplierCode.Text = "";
                    txtSupplierDescription.Text = "";

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierCode.ID, (sender as Control).ID, true);

                }

                if (Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value) != 0)
                {
                    hdfSupplierBranchID.Value = "";
                    txtSupplierBranch.Text = "";
                    txtSupplierBranchDescription.Text = "";

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierBranch.ID, (sender as Control).ID, true);

                }

                ViewState["ConfirmationPostBack_OU"] = false;
            }

        }

        protected void txtPurchasingOrgCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrgCode.Text.Trim(), false, true, txtPurchasingOrgCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtPurchasingOrgCode.Text.Trim(), false, true, 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfPurchasingOrgID.Value = My_DataRow["ID"].ToString();
                txtPurchasingOrgCode.Text = My_DataRow["Code"].ToString();
                txtPurchasingOrgDescription.Text = My_DataRow["Description"].ToString();
                hdfCompany.Value = My_DataRow["CompanyID"].ToString();
                hdfOU.Value = My_DataRow["OrganizationUnitID"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                // txtRefdateto.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
            }


        }

        //protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
        //        {
        //            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtBankCashCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtBankCashCode.Text.Trim(), 0, 0, 0, false, false, true);
        //        }
        //        else
        //        {
        //            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtBankCashCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtBankCashCode.Text.Trim(), 0, 0, 0, true, false, true);
        //        }

        //        hdfBankCashID.Value = My_DataRow["ID"].ToString();
        //        txtBankCashCode.Text = My_DataRow["Code"].ToString();
        //        txtBankCashDescription.Text = My_DataRow["Description"].ToString();

        //        if (hdfBankCashID.Value != "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
        //        }

        //    }
        //    else
        //    {
        //        //      ajxmngr.Alert((Session["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
        //    }
        //    ViewState["ImageButtonClicked"] = false;
        //}

        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {

            if (Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                txtBankCashCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                return;
            }

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text, false, false,
                        objLogin_Information.LocalCurrencyID
                        //Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue)
                        , BL_Common.Common.Enum_SituationID.None);

                    hdfBankID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                }
                else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(),
                        //Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), 
                        objLogin_Information.LocalCurrencyID,
                        BL_Common.Common.Enum_SituationID.None);

                    hdfCashID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                }
                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPayAmount_TextChanged(object sender, EventArgs e)
        {
            txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
        }

        protected void txtBankCharges_TextChanged(object sender, EventArgs e)
        {
            txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
        }

        protected void txtRefDocNoTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (((Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && (txtSupplierName.Text.Trim() != ""))
                || ((Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfSupplierID.Value != ""))
                )
            {
                if (cmbPayCurrency.SelectedValue != "")
                {


                    if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)
                    {
                        DataRow My_DataRow;
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOU.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text.Trim(), Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.Seven);
                        ViewState["ImageButtonClicked"] = false;
                        if (My_DataRow["ID"].ToString() != "")
                        {
                            hdfRefDocDateToID.Value = My_DataRow["ID"].ToString();
                            txtRefDocNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                            //txtRefdateto.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (My_DataRow["Transactiondate"].ToString()));
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                        }
                        else
                        {
                            //txtRefdateto.Text = "";
                            txtRefDocNoTo.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                        }

                    }
                    else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)
                    {
                        DataRow My_DataRow;
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOU.Value), Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text.Trim(), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), BL_Common.Common.Enum_SituationID.None);
                        ViewState["ImageButtonClicked"] = false;
                        if (My_DataRow["ID"].ToString() != "")
                        {
                            hdfRefDocDateToID.Value = My_DataRow["ID"].ToString();
                            txtRefDocNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                            //txtRefdateto.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (My_DataRow["Transactiondate"].ToString()));
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                        }
                        else
                        {
                            //txtRefdateto.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                        }
                    }
                    else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract)
                    {
                        DataRow My_DataRow;
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), 0, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                        ViewState["ImageButtonClicked"] = false;
                        if (My_DataRow["ID"].ToString() != "")
                        {
                            hdfRefDocDateToID.Value = My_DataRow["ID"].ToString();
                            txtRefDocNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                            //txtRefdateto.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (My_DataRow["Transactiondate"].ToString()));
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                        }
                        else
                        {
                            //txtRefdateto.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                        }

                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                Set_Focus_To_Next_Control(cmbInvoiceToSupplier);

            }
            //BL_Common.Form_Common_Method.AjaxRequest_Setting_UpdateControl(ajxmngr, txtRefdateto.ID, txtRefdateto.ID, true);

        }

        protected void txtRefDocNoForm_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (((Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && (txtSupplierName.Text.Trim() != ""))
                || ((Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfSupplierID.Value != ""))
                )
            {
                if (cmbPayCurrency.SelectedValue != "")
                {

                    if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)
                    {
                        DataRow My_DataRow;
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOU.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.Seven);
                        ViewState["ImageButtonClicked"] = false;

                        if (My_DataRow["ID"].ToString() != "")
                        {
                            hdfRefDocDateFromID.Value = My_DataRow["ID"].ToString();
                            txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();
                            //txtRefdatefrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (My_DataRow["Transactiondate"]).ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                        }
                        else
                        {
                            //txtRefdatefrom.Text = "";
                            txtRefDocNoForm.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                        }

                    }
                    else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)
                    {
                        DataRow My_DataRow;
                        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginPurchaseOrganizationID, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOU.Value), Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), BL_Common.Common.Enum_SituationID.None);
                        ViewState["ImageButtonClicked"] = false;

                        if (My_DataRow["ID"].ToString() != "")
                        {
                            hdfRefDocDateFromID.Value = My_DataRow["ID"].ToString();
                            txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();
                            //txtRefdatefrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (My_DataRow["Transactiondate"]).ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                        }
                        else
                        {
                            //txtRefdatefrom.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                        }

                    }
                    else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract)
                    {
                        DataRow My_DataRow;
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOU.Value), Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), 0, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                        ViewState["ImageButtonClicked"] = false;

                        if (My_DataRow["ID"].ToString() != "")
                        {
                            hdfRefDocDateFromID.Value = My_DataRow["ID"].ToString();
                            txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();
                            //txtRefdatefrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (My_DataRow["Transactiondate"]).ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                        }
                        else
                        {
                            //txtRefdatefrom.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                        }

                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                Set_Focus_To_Next_Control(cmbInvoiceToSupplier);

            }
            //BL_Common.Form_Common_Method.AjaxRequest_Setting_UpdateControl(ajxmngr, txtRefdatefrom.ID, txtRefdatefrom.ID, true);
        }

        #endregion

        #region imgbtnClick

        protected void imgbtnPurchasingOrgCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchasingOrgCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierBranch_TextChanged(sender, e);
        }

        protected void imgbtnBankCashCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCashCode_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNoForm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoForm_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNoTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoTo_TextChanged(sender, e);
        }




        # endregion

        protected void Set_Blank_Values()
        {
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["SupplierCode"] = txtSupplierCode.Text;
            ViewState["SupplierName"] = txtSupplierName.Text;
            ViewState["SupplierType"] = cmbInvoiceToSupplier.SelectedValue;
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState(true);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), (ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                txtSupplierAdvanceNumber.Text = ViewState["SupplierAdvanceIDNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SupplierAdvanceIDNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SupplierAdvanceIDNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SupplierAdvanceIDNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SupplierAdvanceIDNo"];
                                }
                            }
                            ViewState["SupplierAdvanceIDNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SupplierType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbInvoiceToSupplier.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                                cmbInvoiceToSupplier_SelectedIndexChanged(sender, e);
                            }
                            else
                            {
                                cmbInvoiceToSupplier.SelectedValue = ViewState["SupplierType"].ToString();
                            }
                            Set_Focus_To_Next_Control(cmbInvoiceToSupplier);
                            ViewState["ConfirmationPostBack_SupplierType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SupplierCode"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                                txtSupplierCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtSupplierCode.Text = ViewState["SupplierCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtSupplierCode);
                            ViewState["ConfirmationPostBack_SupplierCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SupplierName"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                                imgbtnSupplierName_Click(imgbtnSupplierName, e);
                            }
                            else
                            {
                                txtSupplierName.Text = ViewState["SupplierName"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtSupplierName);
                            ViewState["ConfirmationPostBack_SupplierName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent[2].ToString(), "", false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSupplierAdvanceNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierAdvanceNumberID);
                                                varControlArrayList.Add(txtSupplierAdvanceNumber);
                                                varControlArrayList.Add(dtpRequestDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                txtProcessedReversalNumber.Text = "";
                                                if (txtSupplierAdvanceNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAdvanceNumber);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtProcessedReversalNumber.ID.ToString())
                                            {
                                                Clear_Page_Control();
                                                varControlArrayList.Add(hdfSupplierAdvanceNumberID);
                                                varControlArrayList.Add(txtProcessedReversalNumber);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Seventeen);

                                                ViewState["Search_From_TextChange"] = true;

                                                txtSupplierAdvanceNumber.Text = "";
                                                //txtReversalNumber.Text = "";
                                                if (txtProcessedReversalNumber.Text != "")
                                                {
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessedReversalNumber);
                                                }
                                            }
                                        }
                                        break;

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
                                                    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    }
                                                    else
                                                    {
                                                        txtNumberingTypeDescription.Text = "";
                                                    }
                                                    Set_Numbering_System_ViewState(true);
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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                                            if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierID);
                                                varControlArrayList.Add(txtSupplierCode);
                                                varControlArrayList.Add(txtSupplierDescription);
                                                varControlArrayList.Add(cmbPayCurrency);
                                                varControlArrayList.Add(hdfSupplierBranchID);
                                                varControlArrayList.Add(txtSupplierBranch);
                                                varControlArrayList.Add(txtSupplierBranchDescription);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfCompany);
                                                ViewState["SupplierCode"] = txtSupplierCode.Text;
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_10, varSearchComponent.Length);
                                                if (hdfSupplierID.Value != "")
                                                {
                                                    if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivate(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)) == true)
                                                    {
                                                        hdfSupplierID.Value = "";
                                                        txtSupplierCode.Text = "";
                                                        txtSupplierDescription.Text = "";
                                                        cmbPayCurrency.SelectedValue = "0";
                                                        hdfSupplierBranchID.Value = "0";
                                                        txtSupplierBranch.Text = "";
                                                        txtSupplierBranchDescription.Text = "";

                                                        ajxmngr.Alert("Supplier is Deactivate");
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                                        return;
                                                    }

                                                    ViewState["Search_From_TextChange"] = true;
                                                    currencyChange();
                                                    cmbPayCurrency.Enabled = false;
                                                }
                                                //else
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierDescription);
                                                //}
                                                Set_Focus_To_Next_Control(txtSupplierCode);
                                            }
                                            if (varSearchComponent[2].ToString() == txtSupplierName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtSupplierName);

                                                ViewState["SupplierName"] = txtSupplierName.Text;

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                if (txtSupplierName.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtSupplierName);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSupplierBranch.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierBranchID);
                                                varControlArrayList.Add(txtSupplierBranch);
                                                varControlArrayList.Add(txtSupplierBranchDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSupplierBranch);
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateFromID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtRefDocNoForm.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    //txtRefdatefrom.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateToID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(null);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtRefDocNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                                                }
                                                else
                                                {
                                                    //txtRefdateto.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }

                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateFromID);
                                                // varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtRefDocNoForm.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    //txtRefdatefrom.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateToID);
                                                //  varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(null);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtRefDocNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                                                }
                                                else
                                                {
                                                    //txtRefdateto.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }

                                            }

                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateFromID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtRefDocNoForm.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    //txtRefdatefrom.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateToID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(null);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtRefDocNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                                                }
                                                else
                                                {
                                                    //txtRefdateto.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }

                                            }

                                        }
                                        break;


                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfBankCashID);
                                    //            varControlArrayList.Add(txtBankCashCode);
                                    //            varControlArrayList.Add(txtBankCashDescription);

                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfBankCashID.Value != "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                    //            }

                                    //        }
                                    //    }
                                    //    break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankID);
                                                varControlArrayList.Add(txtBankCashCode);
                                                varControlArrayList.Add(txtBankCashDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtBankCashCode);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCashID);
                                                varControlArrayList.Add(txtBankCashCode);
                                                varControlArrayList.Add(txtBankCashDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtBankCashCode);
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPurchasingOrgCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPurchasingOrgID);
                                                varControlArrayList.Add(txtPurchasingOrgCode);
                                                varControlArrayList.Add(txtPurchasingOrgDescription);
                                                varControlArrayList.Add(hdfCompany);
                                                varControlArrayList.Add(hdfOU);
                                                varControlArrayList.Add(null);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (hdfPurchasingOrgID.Value != "" && cmbSupplierVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbSupplierVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierVoucherType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value), true, true);
                                                    //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    //{
                                                    //    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    //    Set_Numbering_System_ViewState();
                                                    //}
                                                    //else
                                                    //{
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                                                    //}
                                                }
                                                else
                                                {
                                                    //cmbNumberingSystem.Items.Clear();
                                                    //txtNumberingTypeDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }

        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToSupplier);
                return;
            }
            if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfSupplierID.Value == "")
            {
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }
            if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                return;
            }
            if (txtNetPayment.Text == "")
            {
                ajxmngr.Alert((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNetPayment);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(0," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) + "," + Convert.ToInt32(ViewState["SupplierAdvanceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtSupplierCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtSupplierDescription.Text.Trim() == "" ? txtSupplierName.Text.Trim() : txtSupplierDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtNetPayment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetPayment.Text.Trim())) + "',0,false)", true);
        }

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    //if ((sender as TextBox).ID == txtRequestDate.ID)
        //    //{
        //    //    calRequestDate.VisibleDate = varDate;
        //    //    calRequestDate.SelectedDate = varDate;
        //    //}
        //    //else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    //{
        //    //    calEntryDate.VisibleDate = varDate;
        //    //    calEntryDate.SelectedDate = varDate;
        //    //}
        //    if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtProcessedReversalDate.ID)
        //    {
        //        calProcessedReversalDate.VisibleDate = varDate;
        //        calProcessedReversalDate.SelectedDate = varDate;
        //    }
        //    //else if ((sender as TextBox).ID == txtPaymentDueDate.ID)
        //    //{
        //    //    calPaymentDueDate.VisibleDate = varDate;
        //    //    calPaymentDueDate.SelectedDate = varDate;
        //    //}
        //    else if ((sender as TextBox).ID == txtInstrumentDate.ID)
        //    {
        //        calInstrumentDate.VisibleDate = varDate;
        //        calInstrumentDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtRefdatefrom.ID)
        //    {
        //        calRefdatefrom.VisibleDate = varDate;
        //        calRefdatefrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtRefdateto.ID)
        //    {
        //        calRefdateto.VisibleDate = varDate;
        //        calRefdateto.SelectedDate = varDate;
        //    }
        //}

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
                    //Set_Calendar_Property((sender as TextBox), varSelectedDate);
                    Set_Focus_To_Next_Control(sender as TextBox);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //protected void calRequestDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRequestDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRequestDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRequestDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calPaymentDueDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pcePaymentDueDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calPaymentDueDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtPaymentDueDate);
        //}

        //protected void calInstrumentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInstrumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInstrumentDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtInstrumentDate);
        //}

        //protected void calRefdatefrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdatefrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefdatefrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRefdatefrom);
        //}

        //protected void calRefdateto_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdateto.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefdateto.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRefdateto);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}

        //protected void calProcessedReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceProcessedReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calProcessedReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtProcessedReversalDate);
        //}

        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtSupplierAdvanceNumber.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvance_Reversal);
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
        protected void dtpRequestDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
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
            if (dtpRequestDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), Convert.ToInt32(objLogin_Information.LoginUserID), dtpRequestDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpRequestDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRequestDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_acc_TSupplierAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }


    }
}



