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
using CrystalDecisions.CrystalReports.Engine;
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.Account
{
    public partial class pg_rm_acc_TCustomerAdvanceReceipt : System.Web.UI.Page
    {
        //WS_MetaCube.WS_Account objWS_Account;
        //int pvarDataSet_RowCounter;
        //const byte pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt = 0;

        #region Varibles_Declaration

        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Common objWS_Common;

        const byte pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt = 0;
        const byte pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail = 0;
        //*** Changes required if module is different

        int pvarDataSet_RowCounter;
        const string pconst_grdDocumentInformation_Select = "Select";
        const string pconst_grdDocumentInformation_CustomerAdvanceReceiptDetailID = "CustomerAdvanceReceiptDetailID";
        const string pconst_grdDocumentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdDocumentInformation_CustomerAdvanceReceiptID = "CustomerAdvanceReceiptID";
        const string pconst_grdDocumentInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID#";
        const string pconst_grdDocumentInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent$";
        const string pconst_grdDocumentInformation_RefDocID = "RefDocID#";
        const string pconst_grdDocumentInformation_RefDocReferenceID = "RefDocReferenceID#";
        const string pconst_grdDocumentInformation_RefDocNo = "RefDocNo";
        const string pconst_grdDocumentInformation_RefDocDate = "RefDocDate";
        const string pconst_grdDocumentInformation_RefDocAmount = "RefDocAmount";
        const string pconst_grdDocumentInformation_RefDocBalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdDocumentInformation_AdvancePaid = "AdvancePaid";
        const string pconst_grdDocumentInformation_PayAmount = "PayAmount";
        const string pconst_grdDocumentInformation_BalancePayAmount = "BalancePayAmount";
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
        const int pconst_grdDocumentInformation_ColIndex_CustomerAdvanceReceiptDetailID = 1;
        const int pconst_grdDocumentInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdDocumentInformation_ColIndex_CustomerAdvanceReceiptID = 3;
        const int pconst_grdDocumentInformation_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdDocumentInformation_ColIndex_RefDocSoftwareSubComponent = 5;
        const int pconst_grdDocumentInformation_ColIndex_RefDocID = 6;
        const int pconst_grdDocumentInformation_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdDocumentInformation_ColIndex_RefDocNo = 8;
        const int pconst_grdDocumentInformation_ColIndex_RefDocDate = 9;
        const int pconst_grdDocumentInformation_ColIndex_RefDocAmount = 10;
        const int pconst_grdDocumentInformation_ColIndex_RefDocBalanceAmount = 11;
        const int pconst_grdDocumentInformation_ColIndex_AdvancePaid = 12;
        const int pconst_grdDocumentInformation_ColIndex_PayAmount = 13;
        const int pconst_grdDocumentInformation_ColIndex_BalancePayAmount = 14;
        const int pconst_grdDocumentInformation_ColIndex_Remark = 15;
        const int pconst_grdDocumentInformation_ColIndex_Remark1 = 16;
        const int pconst_grdDocumentInformation_ColIndex_Createdby = 17;
        const int pconst_grdDocumentInformation_ColIndex_CreationDate = 18;
        const int pconst_grdDocumentInformation_ColIndex_ModifyBy = 19;
        const int pconst_grdDocumentInformation_ColIndex_ModificationDate = 20;


        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationunit.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCustomerVoucherType.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCustomerAdvanceNumber.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvReceiptDate.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvInvoiceToCustomer.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqvfCustomerCode.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                //rqfvCustomerBranch.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();                
                rqfvCurrency.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvReceiptAmount.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvReceiptRoute.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvReceiptMode.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvInstrumentDate.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                //rqfvInstrumentAmount.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                rqfvBankCash.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString();

                // get validation..............
                rqfvGetCurrency.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvGetRefDocType.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                //rqfvReversalDate.ErrorMessage = (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString();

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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] == null ? null : (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] == null ? null : (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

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
                ViewState["CustomerAdvanceReceiptID"] = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceReceiptID"].ToString();
                hdfCustomerAdvanceNumberID.Value = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceReceiptID"].ToString();
                ViewState["ReferenceID"] = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationunitID.Value = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                //cmbStatus.SelectedValue = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                cmbCustomerVoucherType.SelectedValue = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceTypeSoftwareSubComponentID"].ToString();
                cmbNumberingSystem.SelectedValue = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                txtCustomerAdvanceNumber.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                if ((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"] == DBNull.Value)
                {
                    dtpReceiptdate.SelectedDate = null;
                }
                else
                {
                    dtpReceiptdate.SelectedDate = Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                    //Set_Calendar_Property(dtpReceiptdate, Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]));
                    //<<rupesh
                    dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                    dtpOperationalDate.Value = Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                    //>>

                }
                txtReferenceEntryNumber.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                if ((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"] == DBNull.Value)
                {
                    dtpEntryDate.SelectedDate = null;
                }
                else
                {
                    dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                    //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]));
                }
                if ((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDate"] == DBNull.Value)
                {
                    txtBankDate.SelectedDate = null;
                }
                else
                {
                    txtBankDate.SelectedDate = Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDate"]);
                    //txtBankDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDate"]).ToString("dd-MM-yyyy"));
                }

                if (txtBankDate.SelectedDate != null)
                {
                    dtpReceiptdate.Enabled = false;
                }
                else
                {
                    dtpReceiptdate.Enabled = true;
                }
                if ((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(dtpReversalDate, Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                cmbInvoiceToCustomer.SelectedValue = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();



                hdfCustomerID.Value = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomerDescription.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                txtCustomerName.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerName"].ToString();
                hdfCustomerBranchID.Value = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustomerBranch.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustomerBranchDescription.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();
                cmbPayCurrency.SelectedValue = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();

                txtReceiptAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PayAmount"].ToString());

                CalculateLocalReceiptAmt();
                hdfSalesPersonID.Value = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesPersonCode.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesPerson.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();

                //txtReceiptAmountLocal.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BalanceAmount"].ToString();
                cmbReceiptRoute.SelectedValue = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();

                setBankCashSearch();
                paymentMode();
                setEnableReceiptRoute();
                if (Convert.ToInt16(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    hdfBankID.Value = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                    txtBankCashCode.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                    txtBankCashDescription.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();
                }
                else
                {
                    hdfCashID.Value = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                    txtBankCashCode.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                    txtBankCashDescription.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                }
                cmbReceiptMode.SelectedValue = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptModeID"].ToString();
                InstrumentInformation();
                ActivateRelatedButtons();
                txtInstrumentNumber.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                chkIsPDC.Checked = Convert.ToBoolean((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["IsPDC"].ToString());
                if ((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"] == DBNull.Value)
                {
                    dtpInstrumentDate.SelectedDate = null;
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                    //Set_Calendar_Property(dtpInstrumentDate, Convert.ToDateTime((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }
                txtInstrumentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentAmount"].ToString());

                txtMICRNo.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["MICRNumber"].ToString();
                txtBankName.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankName"].ToString();
                txtCharges.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Charge"].ToString();
                txtRemark.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtReversalNumber.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                txtReversalRemark.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();


                ViewState["SetReadOnlyColumn"] = true;
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);


                Set_Blank_Values();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_SituationID.None, false);
                //if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Closed || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse_Process || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Process)
                //{
                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;
                //}
                //else
                //{
                //  btnAccountEffect.Visible = false;
                //   btnAccountEffect_Top.Visible = false;
                lblStatusSet.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                lblCreatedBy.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                //statusChanged();
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count.ToString());
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] = null;
                Set_Numbering_System_ViewState();
                ChangeInvoiceToCustomer();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbCustomerVoucherType.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAdvanceNumber);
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
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"];
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            decimal varPayAmountTotal = 0;
            try
            {
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail], pconst_grdDocumentInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                //{
                if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && (Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft)))
                    {
                        varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                    }
                    else
                    {
                        varSituationID = (byte)BL_Common.Common.Enum_SituationID.Four;
                    }
                }
                if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)
                {
                    if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && (Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft)))
                    {
                        varSituationID = (byte)BL_Common.Common.Enum_SituationID.Three;
                    }
                }
                //}
                //else if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                //{
                //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                //}

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] = SQL_MyDataSet_MultiLanguage_Information;


                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))) && (txtReversalRemark.Text != ""))
                //{
                //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet);
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), 0, Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SupplierAdvance_ReversalRemark)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] = SQL_MyDataSet_MultiLanguage_Information;
                //}
                //else
                //{
                //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet);
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] = SQL_MyDataSet_MultiLanguage_Information;
                //}

                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdDocumentInformation_Select) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (dtpInstrumentDate.SelectedDate != null)
                    {
                        //if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblInstrumentDate, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        //{
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }
                    if (Convert.ToByte(cmbReceiptMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {

                        //if (Convert.ToDecimal(txtInstrumentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInstrumentAmount.Text)) == 0)
                        //{
                        //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        //if (Convert.ToDecimal(txtInstrumentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInstrumentAmount.Text)) != Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)))
                        //{
                        //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_ColIndex_Select]) == true)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_PayAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_PayAmount]) == 0)
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_PayAmount, true);
                            ViewState["DocumentInformation_Edit_Row"] = true;
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_PayAmount]) + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_AdvancePaid]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_RefDocAmount])))
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_PayAmount, true);
                            ViewState["DocumentInformation_Edit_Row"] = true;
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_ColIndex_Select]) == true)
                    {
                        varPayAmountTotal = varPayAmountTotal + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_PayAmount]);
                    }
                }

                if (Convert.ToDecimal(txtReceiptAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (varPayAmountTotal > Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)))
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] == null)
                {
                    WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                    SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, false);

                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtReceiptAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] != null)
                {
                    if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtReceiptAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet).Tables[0.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                //{
                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    int varReturnValue = 0;
                    varReturnValue = objWS_Account.Rm_ACC_TCustomerAdvanceReceipt_SavingValidations(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value), Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue), Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue), Convert.ToDateTime(dtpReceiptdate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    varReturnValue = 0;
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows.Count; i++)
                    {
                        //ViewState["CustomerAdvanceReceiptID"] = 0;
                        //ViewState["ReferenceID"] = 0;
                        string varerr = "";
                        varReturnValue = objWS_Account.Rm_ACC_TCustomerAdvanceReceipt_SavingValidations_Detail(Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerAdvanceReceiptID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"]),
                            Convert.ToInt16((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text), Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text), Convert.ToInt32(BL_Common.Common.Enum_SituationID.One), out varerr);

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One:
                                {
                                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two:
                                {
                                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_PayAmount, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                                {
                                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                        if (varerr != "")
                        {
                            ajxmngr.Alert(varerr);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }


                }

                // new checking related to employee------;
                objWS_Common = new WS_DentaSoft.WS_Common();
                int varReturn = 0;
                if (Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value) != 0)
                {
                    varReturn = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, Convert.ToInt32(hdfSaleOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrgID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    switch (varReturn)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                }
                //}

                /* Reversal Validation */
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //    DataSet Sql_MyDataSet = new DataSet();
                //    Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"];

                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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

                //    //decimal varTotalBankCashClosingAmount = 0;
                //    //decimal varBankCreditLimit = 0;

                //    //if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                //    //{
                //    //    varTotalBankCashClosingAmount = objWS_Account.Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                //    //        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                //    //        Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString())), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                //    //    varBankCreditLimit = objWS_Account.FI_ACC_MBankDetails_CreditLimit(Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value));
                //    //}
                //    //else
                //    //{
                //    //    varTotalBankCashClosingAmount = objWS_Account.Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                //    //        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value), objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                //    //        Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString())), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                //    //}

                //    //if (Convert.ToDecimal(txtReceiptAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)) > (varTotalBankCashClosingAmount + varBankCreditLimit))
                //    //{
                //    //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                //    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                //    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    //}

                //    byte varReturnValue = 0;
                //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows.Count; i++)
                //    {
                //        //ViewState["CustomerAdvanceReceiptID"] = 0;
                //        //ViewState["ReferenceID"] = 0;

                //        varReturnValue = objWS_Account.Rm_ACC_TCustomerAdvanceReceipt_SavingValidations_Detail(Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerAdvanceReceiptID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"]),
                //            Convert.ToInt16((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text), Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text), Convert.ToInt32(BL_Common.Common.Enum_SituationID.Two));

                //        switch (varReturnValue)
                //        {
                //            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One:
                //                {
                //                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two:
                //                {
                //                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_PayAmount, true);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                //                {
                //                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                //                {
                //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        private bool Check_For_Amount_Confirmation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            ViewState["ConfirmationPostBack_ReceiptAmt_GrtrThan_PayAmt_Save"] = false;
            ViewState["ConfirmationPostBack_ReceiptAmt_GrtrThan_PayAmt_SaveAndAuthorize"] = false;

            decimal varPayAmount = 0, varPayAmountTotal = 0;
            bool varAmountSelected = false;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"];

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_ColIndex_Select]) == true)
                {
                    varAmountSelected = true;
                    varPayAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_PayAmount]);
                }
                else
                {
                    varPayAmount = 0;
                }
                varPayAmountTotal = varPayAmountTotal + varPayAmount;
            }

            if (varAmountSelected == true)
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    if (varPayAmountTotal < Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)))
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_ReceiptAmountGreaterThanTotalPayAmount]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_ReceiptAmt_GrtrThan_PayAmt_Save"] = true;
                        return true;
                    }
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    if (varPayAmountTotal < Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)))
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_ReceiptAmountGreaterThanTotalPayAmount]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_ReceiptAmt_GrtrThan_PayAmt_SaveAndAuthorize"] = true;
                        return true;
                    }
                }
            }
            return false;
        }

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceTypeSoftwareSubComponentID"] = Convert.ToInt32(cmbCustomerVoucherType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtCustomerAdvanceNumber.Text;
                if (dtpReceiptdate.SelectedDate.ToString() == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                if (dtpEntryDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate.ToString() == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = cmbInvoiceToCustomer.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerName"] = txtCustomerName.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustomerBranch.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustomerBranchDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbPayCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PayAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BalanceAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmountLocal.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbReceiptRoute.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReceiptModeID"] = cmbReceiptMode.SelectedValue;

                if (Convert.ToInt16(cmbReceiptRoute.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailID"] = Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCashCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBankCashDescription.Text;

                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailID"] = Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtBankCashCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtBankCashDescription.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["IsPDC"] = chkIsPDC.Checked;

                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["InstrumentAmount"] = txtInstrumentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInstrumentAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["MICRNumber"] = txtMICRNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["BankName"] = txtBankName.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Charge"] = Convert.ToDecimal(txtCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCharges.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesPerson.Text.Trim();
                Sql_MyDataSet.AcceptChanges();
                ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter].Delete();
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
                cmbCustomerVoucherType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfCustomerAdvanceNumberID.Value = "";
                //hdfrefrenceID.Value = "";
                txtCustomerAdvanceNumber.Text = "";
                dtpReceiptdate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                hdfSaleOrgID.Value = "";
                txtSaleOrganizationCode.Text = "";
                txtSaleOrgDescription.Text = "";
                //dtpPaymentDueDate.Text="";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                cmbInvoiceToCustomer.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                txtCustomerName.Text = "";
                txtExchangeRate.Text = "";
                txtReceiptAmount.Text = "";
                //CalculateLocalReceiptAmt();
                txtReceiptAmountLocal.Text = "";
                cmbReceiptRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lnkbtnIRTransactionNo.Text = "";
                paymentMode();
                dtpReceiptdate.Enabled = true;
                setEnableReceiptRoute();
                setBankCashSearch();
                hdfBankID.Value = "";
                hdfCashID.Value = "";
                txtBankCashCode.Text = "";
                txtReversalNumber.Text = "";
                txtBankCashDescription.Text = "";
                txtRemark.Text = "";

                txtCustomerBranch.Text = "";
                txtCustomerBranchDescription.Text = "";
                hdfCustomerBranchID.Value = "";

                cmbReceiptMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                InstrumentInformation();
                txtInstrumentNumber.Text = "";
                chkIsPDC.Checked = false;
                txtInstrumentAmount.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtMICRNo.Text = "";
                txtBankName.Text = "";
                txtCharges.Text = "";
                txtBankDate.SelectedDate = null;
                hdfSalesPersonID.Value = "";
                txtSalesPersonCode.Text = "";
                txtSalesPerson.Text = "";
                cmbReferencedocumenttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtRefDocNoForm.Text = "";
                txtRefDocNoTo.Text = "";
                dtpRefdatefrom.SelectedDate = null;
                dtpRefdateto.SelectedDate = null;
                chkGenByInvRec.Checked = false;

                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                lblStatusSet.Text = "";
                set_enable_Refdoc_No();
                //Grid New Code
                ViewState["CustomerAdvanceReceiptID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["StatusID"] = 0;
                Set_Blank_Values();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_SituationID.None, false);
                //Grid New Code

                //Set_Calendar_Property(dtpReceiptdate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpInstrumentDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpRefdatefrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpRefdateto, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);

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
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ChangeInvoiceToCustomer();
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";

                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                hdfGeneralLedgerAccountID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                chkGenByInvRec_CheckedChanged(null, null);
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls(true);
                    ChangeInvoiceToCustomer();
                    set_enable_Refdoc_No();
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_OU_Value(false);
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                cmbNumberingSystem.Enabled = true;
                cmbCustomerVoucherType.Enabled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] = null;

                ViewState["ScreenInEditMode"] = false;
                //statusChanged();
                ActivateRelatedButtons();
                ViewState["DataSet_RowCounter"] = -1;
                cmbPayCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Session["RM_ACC_TCustomerAdvanceReceipt_DataAdapter"] = null;
                ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = null;

                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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

        private void Set_Grid_Value_From_DataSet(int varCustomerAdvanceReceiptID, int varReferenceID, byte varSituationID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varCustomerAdvanceReceiptID, varReferenceID, varSituationID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdDocumentInformation.DataSource = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"];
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
            int varCustomerAdvanceReceiptID,
            int varReferenceID,
            byte varSituationID,
            bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varCustomerAdvanceReceiptID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDocumentInformation);
                    ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["RM_ACC_TCustomerAdvanceReceiptDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varCustomerAdvanceReceiptID == 0 && varFromClearScreen == false && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                {
                    (ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] as DataSet).Tables[0].AcceptChanges();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    //*** Screen wise changes for parameter
                    returnVal = objWS_Account.RM_ACC_TCustomerAdavanceReceipt_Search_Detail_Information(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, varReferenceID, varCustomerAdvanceReceiptID, varSituationID,
                        Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(),
                        Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue),
                        Convert.ToInt32(hdfSaleOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrgID.Value), txtRefDocNoForm.Text.Trim(), txtRefDocNoTo.Text.Trim(),
                        Convert.ToDateTime(dtpRefdatefrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdatefrom.SelectedDate.ToString()))),
                        Convert.ToDateTime(dtpRefdateto.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdateto.SelectedDate.ToString()))),
                        out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice && txtReceiptAmount.Text != "")
                    {  //(Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0 && varCustomerAdvanceReceiptID == 0)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdDocumentInformation_RefDocAmount] = txtReceiptAmount.Text;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdDocumentInformation_PayAmount] = txtReceiptAmount.Text;
                        }
                    }
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["InvoiceReceiptID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["InvoiceReceiptID"].ToString()) != 0)
                        {
                            chkGenByInvRec.Checked = true;
                            lnkbtnIRTransactionNo.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["InvoiceReceiptNo"].ToString();
                            ViewState["ReceiptSSCID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ReceiptSSCID"].ToString();
                        }
                        else
                        {
                            chkGenByInvRec.Checked = false;
                            ViewState["ReceiptSSCID"] = "";
                            lnkbtnIRTransactionNo.Text = "";
                        }
                    }

                    ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] = SQL_MyDataSet_Detail_Information;

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No record Found");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                    //    {
                    //        CheckForExistingDataAndAddNew(SQL_MyDataSet_Detail_Information);
                    //    }
                    //    else
                    //    {
                    //        ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] = SQL_MyDataSet_Detail_Information;
                    //    }
                    //}

                    //ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] = SQL_MyDataSet_Detail_Information;
                    //Session["RM_ACC_TCustomerAdvanceReceiptDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
            DataSet SQL_MyDataSet_Detail_Information_Old = (ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)//&& SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varRefDocSoftwareSubComponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_RefDocSoftwareSubComponentID.Remove(pconst_grdDocumentInformation_RefDocSoftwareSubComponentID.Length - 1)]);
                    varRefDocId = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_RefDocID.Remove(pconst_grdDocumentInformation_RefDocID.Length - 1)]);
                    varRefDocRefID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_RefDocReferenceID.Remove(pconst_grdDocumentInformation_RefDocReferenceID.Length - 1)]);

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
                ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] = SQL_MyDataSet_Detail_Information_Old;
            }
            else
            {
                ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] = SQL_MyDataSet_Detail_Information;
            }


        }

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] as DataSet;
            for (int i = 0; i < grdDocumentInformation.Items.Count; i++)
            {
                (grdDocumentInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_Select]);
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
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdDocumentInformation, pconst_grdDocumentInformation_RefDocDate, pconst_grdDocumentInformation_RefDocAmount, pconst_grdDocumentInformation_AdvancePaid, pconst_grdDocumentInformation_PayAmount, pconst_grdDocumentInformation_CreationDate, pconst_grdDocumentInformation_ModificationDate);
        }

        protected void grdDocumentInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDocumentInformation.DataSource = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"];
            }
        }

        protected void grdDocumentInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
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
                        (dataItem[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (dataItem[pconst_grdDocumentInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text);
                    }
                }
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

                if ((item["Select"].FindControl("chkSelectAll") as CheckBox).Checked == true)
                {
                    (item[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdDocumentInformation_Remark].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdDocumentInformation_Remark].Controls[0] as TextBox).ReadOnly = true;
                }

                //(item[pconst_grdDocumentInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdDocumentInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdDocumentInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdDocumentInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdDocumentInformation_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDocumentInformation_AdvancePaid].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdDocumentInformation_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdDocumentInformation_AdvancePaid].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdDocumentInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}
                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdDocumentInformation, pconst_grdDocumentInformation_RefDocDate, pconst_grdDocumentInformation_RefDocAmount, pconst_grdDocumentInformation_AdvancePaid, pconst_grdDocumentInformation_PayAmount, pconst_grdDocumentInformation_CreationDate, pconst_grdDocumentInformation_ModificationDate);
            }

        }

        protected void grdDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdDocumentInformation, pconst_grdDocumentInformation_PayAmount);

            }
        }
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.LoginLanguageID, true);//Software Subcomponet ID is required            
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerVoucherType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Supplier_Payment, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceToCustomer, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtCustomerAdvanceNumber, txtCustomerAdvanceNumber.ID, imgbtnCustomerAdvanceNumber.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranch, txtCustomerBranch.ID, imgbtnCustomerBranch.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt_reversal);
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode, txtSaleOrganizationCode.ID, imgbtnSaleOrgCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPersonCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPersonCode.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
        }

        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, out int varCustomerAdvanceReceiptID, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            string varTransactionnumberout = "";
            int varError_Number = 0;
            varCustomerAdvanceReceiptID = 0;
            // int varSupplierAdvanceRefrenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DateTime varInstrumentdate = Convert.ToDateTime(Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) || (Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit)) ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))));

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Insert(
                             Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                             Convert.ToInt16(cmbCustomerVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerVoucherType.SelectedValue),
                             //Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                             1,
                             Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                             txtCustomerAdvanceNumber.Text.Trim(),
                             Convert.ToDateTime(dtpReceiptdate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))),
                             txtReferenceEntryNumber.Text.Trim(),
                             Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                             Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue),
                             Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                             txtCustomerName.Text.Trim(),
                             Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                             Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                             Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                             Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text),
                             Convert.ToDecimal(txtReceiptAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text)),
                             Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue),
                             Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue),
                             Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                             Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                             txtInstrumentNumber.Text.Trim(), varInstrumentdate,
                             Convert.ToDecimal(txtInstrumentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInstrumentAmount.Text)),
                             txtMICRNo.Text.Trim(), txtBankName.Text.Trim(),
                             Convert.ToDecimal(txtCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCharges.Text),
                             txtRemark.Text.Trim(), txtReversalNumber.Text.Trim(),
                             Convert.ToDateTime(dtpReversalDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                             txtReversalRemark.Text.Trim(),
                             (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] as DataSet),
                             ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet).Copy()),
                             ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet).Copy()),
                               //((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet).Copy()),
                               out varTransactionnumberout, chkIsPDC.Checked);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["CustomerAdvanceReceiptNo"] = varTransactionnumberout;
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

        private int Update_Record(bool varFromAuthorized, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            DateTime varInstrumentdate = Convert.ToDateTime(Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) || (Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit)) ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))));

            try
            {
                varError_Number = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Update(
                       Convert.ToInt32((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceReceiptID"].ToString()),
                       Convert.ToInt32((ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                       txtCustomerAdvanceNumber.Text.Trim(),
                       Convert.ToDateTime(dtpReceiptdate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))),
                       txtReferenceEntryNumber.Text.Trim(),
                       Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                       Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue),
                       Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                       txtCustomerName.Text.Trim(),
                       Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                       Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                       Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                       Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text),
                       Convert.ToDecimal(txtReceiptAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text.Trim())),
                       Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue),
                       Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue),
                       Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                       Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                       txtInstrumentNumber.Text.Trim(), varInstrumentdate,
                       Convert.ToDecimal(txtInstrumentAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInstrumentAmount.Text.Trim())),
                       txtMICRNo.Text.Trim(), txtBankName.Text.Trim(), Convert.ToDecimal(txtCharges.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCharges.Text.Trim()),
                       txtRemark.Text.Trim(),
                       (bool)ViewState["AutomaticNumberingSystem"],
                       varFromAuthorized,
                       (ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] as DataSet),
                       ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet).Copy()),
                       ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet).Copy()),
                       chkIsPDC.Checked);
                //((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet).Copy()));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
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

                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
        //    {
        //        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold));
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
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
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleasedSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
        //        ((DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleaseFailed)]["Description"].ToString());

        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}

        //#endregion

        //#region Reverse_Record

        //protected void Reverse_Record(object sender)
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    int varError_Number = 0;
        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt_reversal, 0, Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        ((DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
        //        ((DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate.ToString();
        //        ((DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
        //        txtReversalNumber.Text = varOutputReversalTransactionNumber;
        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblCustomerAdvanceNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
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

            dtpReceiptdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpReceiptdate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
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

        protected void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbPayCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                txtExchangeRate.Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                txtExchangeRate.ReadOnly = true;
            }

            else if (Convert.ToByte(cmbPayCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpReceiptdate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.ReadOnly = false;
            }
            CalculateLocalReceiptAmt();
            //CalculateLocalAmount();
        }
        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //cmbStatusChanged();
            //statusChanged();
            //Set_Focus_To_Next_Control(cmbStatus);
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
        //    }
        //    else
        //    {
        //        pnlReversalInfo.Enabled = true;
        //        lblReversalDate.Font.Bold = false;
        //        rqfvReversalDate.Enabled = false;
        //    }
        //}


        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value(bool varSearchNumberingSystem)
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

                //if (cmbCustomerVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                // }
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

        protected void Set_Default_Value_In_Controls(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            paymentMode();
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbReceiptRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
            cmbPayCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            cmbCustomerVoucherType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance);
            cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            cmbReferencedocumenttype.SelectedIndex = 2;
            cmbInvoiceToCustomer.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            //statusChanged();
            cmbCustomerVoucherType.SelectedIndex = 1;
            Set_Value_To_DateTime_Controls();
            setBankCashSearch();
            currencyChange();
            setEnableReceiptRoute();

            InstrumentInformation();
            cmbInvoiceToCustomer.SelectedValue = "1";
            Set_Default_OU_Value(varSearchNumberingSystem);
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationunit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtCustomerAdvanceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAdvanceNumber);
                }
                else if (dtpReceiptdate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptdate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (cmbCustomerVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerVoucherType);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbInvoiceToCustomer.SelectedValue == "" || cmbInvoiceToCustomer.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                }
                else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }

            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtCustomerAdvanceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAdvanceNumber);
                }

                else if (dtpReceiptdate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptdate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (cmbCustomerVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerVoucherType);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbInvoiceToCustomer.SelectedValue == "" || cmbInvoiceToCustomer.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                }
                else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtCustomerAdvanceNumber || sender == imgbtnCustomerAdvanceNumber)
            {
                if (txtCustomerAdvanceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAdvanceNumber);
                }
                if (dtpReceiptdate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptdate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (cmbCustomerVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerVoucherType);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbInvoiceToCustomer.SelectedValue == "" || cmbInvoiceToCustomer.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                }
                else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpReceiptdate)
            {
                if (dtpReceiptdate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptdate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (cmbCustomerVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerVoucherType);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbInvoiceToCustomer.SelectedValue == "" || cmbInvoiceToCustomer.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                }
                else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            ////else if (sender == cmbStatus)
            ////{
            //    if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    else if (cmbCustomerVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerVoucherType);
            //    }
            //    else if (txtReferenceEntryNumber.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
            //    }
            //    else if (dtpEntryDate.SelectedDate.ToString() == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            //    }
            //    else if (txtRemark.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            //    }
            //    else if (cmbInvoiceToCustomer.SelectedValue == "" || cmbInvoiceToCustomer.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
            //    }
            //    else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            //    }
            //    else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            //    }
            //    else if (txtSalesPersonCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
            //    }
            //    else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
            //    }
            //    else if (txtExchangeRate.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            //    }
            //    else if (txtReceiptAmount.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
            //    }
            //    else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
            //    }
            //    else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
            //    }
            //    else if (txtBankCashCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
            //    }
            //    else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
            //    }
            //    else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
            //    }
            //    else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            //    }
            ////}
            else if (sender == cmbCustomerVoucherType)
            {
                if (cmbCustomerVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCustomerVoucherType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerVoucherType);
                }
                else if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbInvoiceToCustomer.SelectedValue == "" || cmbInvoiceToCustomer.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                }
                else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbInvoiceToCustomer.SelectedValue == "" || cmbInvoiceToCustomer.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                }
                else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbInvoiceToCustomer)
            {
                if (cmbInvoiceToCustomer.SelectedValue == "" || cmbInvoiceToCustomer.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                }
                else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomerCode)
            {
                if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtCustomerName || sender == imgbtnCustomerName)
            {
                if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtSalesPersonCode || sender == imgbtnSalesPersonCode)
            {
                if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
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
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtReceiptAmount)
            {
                if (txtReceiptAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                }
                else if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbReceiptRoute)
            {
                if (cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbReceiptMode)
            {
                if (cmbReceiptMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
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
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpInstrumentDate)
            {
                if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && txtInstrumentAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentAmount);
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
                else if (txtRefDocNoForm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocNoForm || sender == imgbtnRefDocNoForm)
            {
                if (txtRefDocNoForm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else if (dtpRefdatefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocNoTo || sender == imgbtnRefDocNoTo)
            {
                if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt) + ",'" + ViewState["CustomerAdvanceReceiptID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SupplierAdvance_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt) + ",'" + ViewState["CustomerAdvanceReceiptID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SupplierAdvance_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt) + ",'" + ViewState["CustomerAdvanceReceiptID"].ToString() + "',0,0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt) + ",'" + ViewState["CustomerAdvanceReceiptID"].ToString() + "',0,0,true,0)");
        //    }
        //}


        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && (Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft)))
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                else
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Four;
                }
            }
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)
            {
                if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && (Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft)))
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Three;
                }
            }
            // }
            //else if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt) + ",'" + ViewState["CustomerAdvanceReceiptID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt + "," + 0 + ")");

                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtCustomerAdvanceNumber.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "CUSTOMER ADVANCE RECEIPT DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.CustomerAdvanceReceipt;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerAdvanceReceipt);              
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, hlnkHelp);

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();

                    // ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["CustomerAdvanceReceiptID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["DocumentInformation_Edit_Row"] = true;


                    Set_Default_Value_In_Controls(true);
                    cmbReceiptRoute.SelectedValue = "1";
                    cmbReceiptRoute_SelectedIndexChanged(null, null);
                    Set_Operation_Button();
                    ChangeInvoiceToCustomer();
                    set_enable_Refdoc_No();
                    Set_Blank_Values();
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_SituationID.None, true);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    //Set_Focus_To_Next_Control(txtCustomerCode);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtCustomerAdvanceNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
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
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"];

                for (int i = 0; i < grdDocumentInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_Select] = (grdDocumentInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_PayAmount] = Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text));
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_Remark] = (grdDocumentInformation.Items[i][pconst_grdDocumentInformation_Remark].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows[i][pconst_grdDocumentInformation_Remark1] = (grdDocumentInformation.Items[i][pconst_grdDocumentInformation_Remark1].Controls[0] as TextBox).Text;
                }
                ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"] = SQL_MyDataSet_Detail_Information;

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
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TCustomer_advance_receipt.rpt"));
            if (objWS_Report.Customer_Advance_Receipt(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Update_Into_grdDocumentInformation_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varCustomerAdvanceReceiptID = 0;
                        int varError_Number = 0;
                        //switch (Convert.ToByte(cmbStatus.SelectedValue))
                        //{
                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        // {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varError_Number = Update_Record(true, sender);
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
                            varError_Number = Insert_Record(true, out varCustomerAdvanceReceiptID, sender);
                        }
                        // }
                        //break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        // {
                        // Authorize_Record();
                        if (Check_For_Amount_Confirmation(BL_Common.Common.Enum_Operation_Button.Save) == false)
                        {

                            //Update_Record(true, sender);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                            }
                        }
                        else
                        {
                            return;
                        }
                        // }
                        // break;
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
                        //}
                    }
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
        //                int varCustomerAdvanceReceiptID = 0;
        //                switch (Convert.ToByte(cmbStatus.SelectedValue))
        //                {
        //                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:

        //                        if (Check_For_Amount_Confirmation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == false)
        //                        {

        //                            if ((bool)ViewState["ScreenInEditMode"] == true)
        //                            {
        //                                varError_Number = Update_Record(true, sender);
        //                                if (varError_Number == 0)
        //                                {
        //                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                                }
        //                                else
        //                                {
        //                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                                }
        //                            }
        //                            else
        //                            {
        //                                varError_Number = Insert_Record(true, out varCustomerAdvanceReceiptID, sender);
        //                                if (varError_Number == 0)
        //                                {
        //                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
        //                                }
        //                                else
        //                                {
        //                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            return;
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
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Search(0,
                        0, 0, 0, 0, txtCustomerAdvanceNumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate,
                         txtReversalNumber.Text.Trim(), objLogin_Information.NullDate,
                        0, 0, "", 0, 0, 0, 0, 0, 0, 0, "", objLogin_Information.NullDate, "", "", "", "", out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Search(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0,
                        0,
                        Convert.ToInt16(cmbCustomerVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerVoucherType.SelectedValue),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtCustomerAdvanceNumber.Text.Trim(),
                        Convert.ToDateTime(dtpReceiptdate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        txtReversalNumber.Text.Trim(),
                        Convert.ToDateTime(dtpReversalDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                        Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        txtCustomerName.Text.Trim(), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue),
                        Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        txtInstrumentNumber.Text.Trim(),
                        Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                        txtMICRNo.Text.Trim(), txtBankName.Text.Trim(), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = Sql_MyDataSet;
                    Session["RM_ACC_TCustomerAdvanceReceipt_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    cmbCustomerVoucherType.Enabled = true;
                    chkGenByInvRec_CheckedChanged(null, null);
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceiptDetail"];
            string varReturnValue = "";
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceiptDetail].Rows.Count; i++)
            {

                objWS_Account = new WS_DentaSoft.WS_Account();
                varReturnValue = objWS_Account.Rm_ACC_TCustomerAdvanceReceipt_SavingValidations_Detail_Delete(Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerAdvanceReceiptID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToInt16((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text), Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_PayAmount].Controls[0] as TextBox).Text), Convert.ToInt32(BL_Common.Common.Enum_SituationID.Five));

                if (varReturnValue != "")
                {
                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One:
                    //    {
                    //        ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                    //        return;
                    //    }
                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two:
                    //    {
                    //        ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_PayAmount, true);
                    //        return;
                    //    }
                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                    //{
                    ajxmngr.Alert(varReturnValue);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                    return;
                    //    }
                    //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                    //    {
                    //        ajxmngr.Alert(varReturnValue);
                    //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    //        return;
                    // }
                }
            }

            objWS_Account = new WS_DentaSoft.WS_Account();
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
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"];
                try
                {


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count;

                    int varDeletedSupplierAdvanceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["CustomerAdvanceReceiptID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.RM_ACC_TCustomerAdvanceReceipt_Delete(varDeletedSupplierAdvanceID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = Sql_MyDataSet;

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

                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());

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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TCustomerAdvanceReceipt_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count)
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    Set_Operation_Button();

                    Set_Default_Value_In_Controls(true);

                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                    cmbReceiptRoute.SelectedValue = "1";
                    cmbReceiptRoute_SelectedIndexChanged(null, null);
                    // ChangeInvoiceToCustomer();
                    // set_enable_Refdoc_No();

                    //Set_Default_OU_Value(true);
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
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                return;
            }
            if (Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                return;
            }
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerID.Value == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "" && Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice && txtReceiptAmount.Text == "")
            {
                ajxmngr.Alert("Please Provide Receipt Amount.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                return;
            }
            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(Convert.ToString(ViewState["CustomerAdvanceReceiptID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerAdvanceReceiptID"]), Convert.ToInt32(Convert.ToString(ViewState["ReferenceID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_SituationID.One, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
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
                chkGenByInvRec_CheckedChanged(null, null);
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
                chkGenByInvRec_CheckedChanged(null, null);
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
                if (((varMoveToRecordCounter + 1) <= (ViewState["RM_ACC_TCustomerAdvanceReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerAdvanceReceipt].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    chkGenByInvRec_CheckedChanged(null, null);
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

        protected void cmbReceiptRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            paymentMode();
            InstrumentInformation();
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
            hdfCashID.Value = "";
            hdfBankID.Value = "";
            setEnableReceiptRoute();
            setBankCashSearch();
            Set_Focus_To_Next_Control(cmbReceiptRoute);
        }

        protected void cmbReceiptMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            InstrumentInformation();
            Set_Focus_To_Next_Control(cmbReceiptMode);
        }

        private void setEnableReceiptRoute()
        {
            if (cmbReceiptRoute.SelectedValue == "" || cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtBankCashCode.ReadOnly = true;
                rqfvBankCash.Enabled = false;
                imgbtnBankCashCode.Enabled = false;
                lblBankCash.Font.Bold = false;
            }
            else
            {
                txtBankCashCode.ReadOnly = false;
                imgbtnBankCashCode.Enabled = true;
                rqfvBankCash.Enabled = true;
                lblBankCash.Font.Bold = true;
            }


        }

        private void setBankCashSearch()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");

            }
            else
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
        }

        protected void cmbPayCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfBankID.Value = "";
            hdfCashID.Value = "";
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";

            if (grdDocumentInformation.Items.Count > 0 || grdDocumentInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_PayCurrency"] = true;
                return;
            }
            else
            {
                ViewState["PayCurrency"] = cmbPayCurrency.SelectedValue;
                currencyChange();
                Set_Focus_To_Next_Control(cmbPayCurrency);
            }

        }

        protected void cmbCustomerVoucherType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (cmbNumberingSystem.Items.Count != 0)
            //{
            //    cmbNumberingSystem.Items.Clear();
            //    txtNumberingTypeDescription.Text = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerVoucherType);
            //}
            //if ((txtOrganizationUnitCode.Text != "") && (cmbCustomerVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //        Set_Numbering_System_ViewState();
            //    }
            //    else
            //    {
            //        txtNumberingTypeDescription.Text = "";
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            //    }
            //}
            //else
            //{
            //    if (cmbNumberingSystem.Items.Count != 0)
            //    {
            //        cmbNumberingSystem.Items.Clear();
            //        txtNumberingTypeDescription.Text = "";
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerVoucherType);
            //    }
            //}
        }
        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        protected void cmbReferencedocumenttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder)
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDocumentInformation);
                grdDocumentInformation.DataSource = SQL_MyDataSet_Detail_Information;
                grdDocumentInformation.Rebind();
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder)
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDocumentInformation);
                grdDocumentInformation.DataSource = SQL_MyDataSet_Detail_Information;
                grdDocumentInformation.Rebind();
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDocumentInformation);
                grdDocumentInformation.DataSource = SQL_MyDataSet_Detail_Information;
                grdDocumentInformation.Rebind();
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }

            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");


                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDocumentInformation);
                grdDocumentInformation.DataSource = SQL_MyDataSet_Detail_Information;
                grdDocumentInformation.Rebind();
            }

            set_enable_Refdoc_No();
            if (Convert.ToInt32(hdfRefDocDateFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocDateFromID.Value) != 0)
            {
                hdfRefDocDateFromID.Value = "";
                txtRefDocNoForm.Text = "";
                dtpRefdatefrom.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNoForm.ID, (sender as Control).ID, true);

            }
            if (Convert.ToInt32(hdfRefDocDateToID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocDateToID.Value) != 0)
            {
                hdfRefDocDateToID.Value = "";
                txtRefDocNoTo.Text = "";
                dtpRefdateto.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNoTo.ID, (sender as Control).ID, true);
            }
            Set_Focus_To_Next_Control(cmbReferencedocumenttype);

        }

        protected void cmbInvoiceToCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdDocumentInformation.Items.Count > 0 || grdDocumentInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerType"] = true;
                return;
            }
            else
            {
                ChangeInvoiceToCustomer();

                btnLanguage.Attributes.Remove("onclick");
                btnLanguage_Top.Attributes.Remove("onclick");

                ViewState["CustomerType"] = cmbInvoiceToCustomer.SelectedValue;
                Set_Focus_To_Next_Control(cmbInvoiceToCustomer);
            }
        }


        #endregion

        private void ChangeInvoiceToCustomer()
        {
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerID.Value = "";

                txtCustomerBranch.Text = "";
                txtCustomerBranchDescription.Text = "";
                hdfCustomerBranchID.Value = "";

                txtCustomerName.ReadOnly = false;
                rqfvCustomerName.Enabled = true;
                imgbtnCustomerName.Enabled = true;

                imgbtnCustomerCode.Enabled = false;
                txtCustomerCode.ReadOnly = true;
                rqvfCustomerCode.Enabled = false;

                imgbtnCustomerBranch.Enabled = false;
                txtCustomerBranch.ReadOnly = true;

                lblCustomerCode.Font.Bold = false;
                lblCustomerName.Font.Bold = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);

            }
            else if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                rqfvCustomerName.Enabled = false;


                txtCustomerCode.ReadOnly = false;
                imgbtnCustomerCode.Enabled = true;
                rqvfCustomerCode.Enabled = true;
                //rqfvCustomerBranch.Enabled = true;
                imgbtnCustomerName.Enabled = false;

                imgbtnCustomerBranch.Enabled = true;
                txtCustomerBranch.ReadOnly = false;

                lblCustomerCode.Font.Bold = true;
                lblCustomerName.Font.Bold = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            else
            {
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerName.Text = "";

                txtCustomerName.ReadOnly = true;
                rqfvCustomerName.Enabled = false;

                txtCustomerCode.ReadOnly = true;
                imgbtnCustomerCode.Enabled = true;
                imgbtnCustomerBranch.Enabled = true;
                rqvfCustomerCode.Enabled = true;
                imgbtnCustomerName.Enabled = false;
                //rqfvCustomerBranch.Enabled = true;

                lblCustomerCode.Font.Bold = false;
                lblCustomerName.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);

            }
        }

        private void set_enable_Refdoc_No()
        {
            if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocNoForm.Enabled = false;
                txtRefDocNoTo.Enabled = false;
                imgbtnRefDocNoForm.Enabled = false;
                imgbtnRefDocNoTo.Enabled = false;
                dtpRefdatefrom.Enabled = false;
                dtpRefdateto.Enabled = false;
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
            {
                txtRefDocNoForm.ReadOnly = true;
                imgbtnRefDocNoForm.Enabled = false;
                dtpRefdatefrom.Enabled = false;
                txtRefDocNoTo.ReadOnly = true;
                imgbtnRefDocNoTo.Enabled = false;
                dtpRefdateto.Enabled = false;
            }
            else
            {
                txtRefDocNoForm.Enabled = true;
                txtRefDocNoTo.Enabled = true;
                imgbtnRefDocNoForm.Enabled = true;
                imgbtnRefDocNoTo.Enabled = true;
                dtpRefdatefrom.Enabled = true;
                dtpRefdateto.Enabled = true;
                txtRefDocNoForm.ReadOnly = false;
                txtRefDocNoTo.ReadOnly = false;
                txtRefDocNoForm.Text = "";
                txtRefDocNoTo.Text = "";
                dtpRefdatefrom.SelectedDate = null;
                dtpRefdateto.SelectedDate = null;
                Set_Focus_To_Next_Control(cmbReferencedocumenttype);
            }

        }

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
                lblCustomerAdvanceNumber.Font.Bold = true;
                lblCustomerAdvanceNumber.Font.Italic = true;
                rqfvCustomerAdvanceNumber.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblCustomerAdvanceNumber.Font.Bold = false;
                lblCustomerAdvanceNumber.Font.Italic = false;
                rqfvCustomerAdvanceNumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        #endregion

        #region Text change

        protected void imgbtnCustomerAdvanceNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtCustomerAdvanceNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerAdvanceNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, objLogin_Information.LoginReferenceID, 0, 0, 0, txtCustomerAdvanceNumber.Text.Trim(), 0, 0, "", Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                hdfCustomerAdvanceNumberID.Value = My_DataRow["ID"].ToString();
                txtCustomerAdvanceNumber.Text = My_DataRow["Transactionnumber"].ToString();
                dtpReceiptdate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                ViewState["Search_From_TextChange"] = true;
                txtReversalNumber.Text = "";
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAdvanceNumber);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        //private void paymentMode()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Set_Atribute_For_Search_Component_And_Link_Window();
        //    if (cmbReceiptRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
        //    }
        //    if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
        //    {
        //        cmbReceiptMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
        //    }
        //    else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
        //    {
        //        cmbReceiptMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
        //    }
        //    else
        //    {
        //        cmbReceiptMode.Items.Clear();
        //        cmbReceiptMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //    }
        //}
        private void paymentMode()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbReceiptRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                cmbReceiptMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                cmbReceiptMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else
            {
                //cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }
        private void setEnableReceiptMode()
        {
            if (Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft))
            {
                pnlInstrumentInformation.Enabled = true;

                rqfvInstrumentNumber.Enabled = true;
                rqfvInstrumentDate.Enabled = true;
                //rqfvInstrumentAmount.Enabled = true;

                lblInstrumentNumber.Font.Bold = true;
                lblInstrumentDate.Font.Bold = true;
                lblInstrumentAmount.Font.Bold = true;
            }
            else
            {
                pnlInstrumentInformation.Enabled = false;
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;
                //rqfvInstrumentAmount.Enabled = false;

                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;
                lblInstrumentAmount.Font.Bold = false;
            }
        }

        #region InstrumentInformation

        protected void InstrumentInformation()
        {
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {


                setEnableReceiptMode();
                txtInstrumentNumber.Text = "";
                txtInstrumentAmount.Text = "";
                txtInstrumentAmount.Enabled = true;
                chkIsPDC.Checked = false;
                chkIsPDC.Enabled = true;
                txtCharges.Enabled = true;
                txtMICRNo.Text = "";
                txtBankName.Text = "";
                txtCharges.Text = "";
                dtpInstrumentDate.SelectedDate = null;

            }
            else
            {


                pnlInstrumentInformation.Enabled = false;
                txtInstrumentNumber.Text = "";
                txtInstrumentAmount.Text = "";
                txtMICRNo.Text = "";
                txtBankName.Text = "";
                txtCharges.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;
                //rqfvInstrumentAmount.Enabled = false;
                chkIsPDC.Checked = false;
                chkIsPDC.Enabled = false;
                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;
                lblInstrumentAmount.Font.Bold = false;
            }
        }

        #endregion
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            if (grdDocumentInformation.Items.Count > 0 || grdDocumentInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerCode"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                    hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                    cmbPayCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtCustomerBranch.Text = My_DataRow["BranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["Branch"].ToString();

                    ViewState["CustomerCode"] = txtCustomerCode.Text;
                    hdfGeneralLedgerAccountID.Value = My_DataRow["GeneralLedgerAccountID"].ToString();
                    currencyChange();
                    if (hdfCustomerID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranch);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                else
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }

        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            if (grdDocumentInformation.Items.Count > 0 || grdDocumentInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerName"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue), txtCustomerName.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.Two);
                    txtCustomerName.Text = My_DataRow["CustomerName"].ToString();
                    Set_Focus_To_Next_Control(txtCustomerName);
                    ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                    ViewState["ImageButtonClicked"] = false;
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else
                    {
                        Set_Focus_To_Next_Control(txtCustomerName);
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }
        protected void txtCustomerBranch_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranch.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranch.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtCustomerBranch.Text.Trim(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerBranch.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranch.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerBranch.Text.Trim(), 0, false, 0, true);
                hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
                txtCustomerBranch.Text = My_DataRow["Code"].ToString();
                txtCustomerBranchDescription.Text = My_DataRow["Description"].ToString();
                cmbPayCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();

                ViewState["ImageButtonClicked"] = false;
                if (hdfCustomerBranchID.Value != "")
                {
                    Set_Focus_To_Next_Control(txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranch);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (hdfOrganizationunitID.Value == "")
            {
                txtSalesPersonCode.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationunitID.Value), objLogin_Information.LoginWarehouseID, 0, txtSalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(dtpReceiptdate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReceiptdate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            ViewState["ImageButtonClicked"] = false;
            hdfSalesPersonID.Value = My_DataRow["ID"].ToString();
            txtSalesPersonCode.Text = My_DataRow["Code"].ToString();
            txtSalesPerson.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(txtSalesPersonCode);
        }


        protected void txtExchangeRate_TextChanged(object sender, EventArgs e)
        {
            CalculateLocalReceiptAmt();
            Set_Focus_To_Next_Control(txtExchangeRate);
        }

        protected void txtReceiptAmount_TextChanged(object sender, EventArgs e)
        {
            CalculateLocalReceiptAmt();
            Set_Focus_To_Next_Control(txtReceiptAmount);
        }

        private void CalculateLocalReceiptAmt()
        {
            txtReceiptAmountLocal.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtReceiptAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim())));

        }

        protected void imgbtnSupplierName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdDocumentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SupplierName"] = true;
                return;
            }

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), txtCustomerName.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
            txtCustomerName.Text = My_DataRow["SupplierName"].ToString();
            Set_Focus_To_Next_Control(txtCustomerName);
            ViewState["SupplierName"] = txtCustomerName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {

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
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

                hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    cmbNumberingSystem.Items.Clear();
                    cmbNumberingSystem.SelectedValue = "";
                    txtNumberingTypeDescription.Text = "";
                }

                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomerDescription.Text = "";

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);

                }

                if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                {
                    hdfCustomerBranchID.Value = "";
                    txtCustomerBranch.Text = "";
                    txtCustomerBranchDescription.Text = "";

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerBranch.ID, (sender as Control).ID, true);

                }
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

            }
        }

        protected void txtSaleOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfSaleOrgID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrgDescription.Text = My_DataRow["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                dtpRefdateto.SelectedDate = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }


        }

        //protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    if (cmbReceiptRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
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
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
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
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                txtBankCashCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                return;
            }


            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbReceiptRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text, false, false, Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text, false, false, Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
                    hdfBankID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                    if (hdfBankID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                    }
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(), Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
                    hdfCashID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                    if (hdfCashID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                    }
                }

            }
            else
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtRefDocNoTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerID.Value == "")
            {
                txtRefDocNoTo.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "" && Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder)
            {
                txtRefDocNoTo.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                return;
            }


            if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtRefDocNoTo.Text.Trim(), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, BL_Common.Common.Enum_SituationID.Four);
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfRefDocDateToID.Value = My_DataRow["ID"].ToString();
                    txtRefDocNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"]);
                    Set_Focus_To_Next_Control(txtRefDocNoTo);
                }
                else
                {
                    dtpRefdateto.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }

            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtRefDocNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.Four);
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfRefDocDateToID.Value = My_DataRow["ID"].ToString();
                    txtRefDocNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"]);
                    Set_Focus_To_Next_Control(txtRefDocNoTo);
                }
                else
                {
                    dtpRefdateto.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }

            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtRefDocNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.Five);
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfRefDocDateToID.Value = My_DataRow["ID"].ToString();
                    txtRefDocNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"]);
                    Set_Focus_To_Next_Control(txtRefDocNoTo);
                }
                else
                {
                    dtpRefdateto.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }

            }
            if (hdfRefDocDateToID.Value != "")
            {
                Set_Focus_To_Next_Control(txtRefDocNoTo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
            }

        }

        protected void txtRefDocNoForm_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerID.Value == "")
            {
                txtRefDocNoForm.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "" && Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder)
            {
                txtRefDocNoForm.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                return;
            }

            if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtRefDocNoForm.Text.Trim(), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, BL_Common.Common.Enum_SituationID.Four);
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfRefDocDateFromID.Value = My_DataRow["ID"].ToString();
                    txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"]);
                    Set_Focus_To_Next_Control(txtRefDocNoForm);
                }
                else
                {
                    dtpRefdatefrom.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtRefDocNoForm.Text.Trim(), BL_Common.Common.Enum_SituationID.Four);
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfRefDocDateFromID.Value = My_DataRow["ID"].ToString();
                    txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"]);
                    Set_Focus_To_Next_Control(txtRefDocNoForm);
                }
                else
                {
                    dtpRefdatefrom.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }

            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtRefDocNoForm.Text.Trim(), BL_Common.Common.Enum_SituationID.Five);
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfRefDocDateFromID.Value = My_DataRow["ID"].ToString();
                    txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"]);
                    Set_Focus_To_Next_Control(txtRefDocNoForm);
                }
                else
                {
                    dtpRefdatefrom.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }

            }
            if (hdfRefDocDateFromID.Value != "")
            {
                Set_Focus_To_Next_Control(txtRefDocNoForm);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
            }


        }

        #endregion

        protected void Set_Blank_Values()
        {
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["CustomerCode"] = txtCustomerCode.Text;
            ViewState["CustomerName"] = txtCustomerName.Text;
            ViewState["CustomerType"] = cmbInvoiceToCustomer.SelectedValue;
            ViewState["PayCurrency"] = cmbPayCurrency.SelectedValue;
        }

        #region imgbtnClick

        protected void imgbtnSaleOrgCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerName_TextChanged(sender, e);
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

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, objLogin_Information.LoginReferenceID, 0, 0, 0, txtReversalNumber.Text.Trim(), 0, 0, "", Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten));
            txtCustomerAdvanceNumber.Text = "";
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

        protected void imgbtnCustomerBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerBranch_TextChanged(sender, e);
        }

        protected void imgbtnSalesPersonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesPersonCode_TextChanged(sender, e);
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

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), (ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ReceiptAmt_GrtrThan_PayAmt_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                int varError_Number = 0;

                                Update_Record(true, btnSave);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                }
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_ReceiptAmt_GrtrThan_PayAmt_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ReceiptAmt_GrtrThan_PayAmt_SaveAndAuthorize"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSaveAndAuthorize.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                int varError_Number = 0;
                                int varCustomerAdvanceReceiptID = 0;
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(true, btnSaveAndAuthorize);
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
                                    varError_Number = Insert_Record(true, out varCustomerAdvanceReceiptID, btnSaveAndAuthorize);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_ReceiptAmt_GrtrThan_PayAmt_SaveAndAuthorize"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCustomerAdvanceNumber.Text = ViewState["CustomerAdvanceReceiptNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerAdvanceReceiptNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerAdvanceReceiptNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerAdvanceReceiptNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerAdvanceReceiptNo"];
                                }
                            }
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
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
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbInvoiceToCustomer.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                                cmbInvoiceToCustomer_SelectedIndexChanged(sender, e);
                            }
                            else
                            {
                                cmbInvoiceToCustomer.SelectedValue = ViewState["CustomerType"].ToString();
                            }
                            Set_Focus_To_Next_Control(cmbInvoiceToCustomer);
                            ViewState["ConfirmationPostBack_CustomerType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerCode"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                                txtCustomerCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtCustomerCode);
                            ViewState["ConfirmationPostBack_CustomerCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerName"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                                imgbtnCustomerName_Click(imgbtnCustomerName, e);
                            }
                            else
                            {
                                txtCustomerName.Text = ViewState["CustomerName"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtCustomerName);
                            ViewState["ConfirmationPostBack_CustomerName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PayCurrency"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbPayCurrency.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdDocumentInformation.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, (byte)BL_Common.Common.Enum_SituationID.None, false);
                                currencyChange();
                            }
                            else
                            {
                                cmbPayCurrency.SelectedValue = ViewState["PayCurrency"].ToString();
                            }
                            Set_Focus_To_Next_Control(cmbPayCurrency);
                            ViewState["ConfirmationPostBack_PayCurrency"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerAdvanceNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerAdvanceNumberID);
                                                varControlArrayList.Add(txtCustomerAdvanceNumber);
                                                varControlArrayList.Add(dtpReceiptdate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                if (hdfCustomerAdvanceNumberID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    txtReversalNumber.Text = "";
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAdvanceNumber);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtReversalNumber);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtReversalNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    txtCustomerAdvanceNumber.Text = "";
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesPersonCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesPersonID);
                                                varControlArrayList.Add(txtSalesPersonCode);
                                                varControlArrayList.Add(txtSalesPerson);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesPersonCode);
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
                                                    ViewState["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                                                    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                    ViewState["OrganizationUnit"] = txtOrganizationunitdescription.Text;
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    }
                                                    else
                                                    {
                                                        txtNumberingTypeDescription.Text = "";
                                                    }
                                                    Set_Numbering_System_ViewState();
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                    cmbNumberingSystem.Items.Clear();
                                                    cmbNumberingSystem.SelectedValue = "";
                                                    txtNumberingTypeDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {

                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranch);
                                                varControlArrayList.Add(txtCustomerBranchDescription);
                                                varControlArrayList.Add(cmbPayCurrency);
                                                varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session,varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_35, varSearchComponent.Length);
                                                if (hdfCustomerID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    currencyChange();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranch);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtCustomerName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtCustomerName);
                                                //ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                                Set_Focus_To_Next_Control(txtCustomerName);
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerBranch.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranch);
                                                varControlArrayList.Add(txtCustomerBranchDescription);
                                                varControlArrayList.Add(cmbPayCurrency);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfCustomerBranchID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtSalesPersonCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranch);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateFromID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_10, varSearchComponent.Length);
                                                if (txtRefDocNoForm.Text != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtRefDocNoForm);
                                                }
                                                else
                                                {
                                                    dtpRefdatefrom.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateToID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtRefDocNoTo.Text != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    dtpRefdateto.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }

                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateFromID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtRefDocNoForm.Text != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtRefDocNoForm);
                                                }
                                                else
                                                {
                                                    dtpRefdatefrom.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateToID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtRefDocNoTo.Text != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    dtpRefdateto.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }

                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateFromID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtRefDocNoForm.Text != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtRefDocNoForm);
                                                }
                                                else
                                                {
                                                    dtpRefdatefrom.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateToID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtRefDocNoTo.Text != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    dtpRefdateto.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }

                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSaleOrganizationCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSaleOrgID);
                                                varControlArrayList.Add(txtSaleOrganizationCode);
                                                varControlArrayList.Add(txtSaleOrgDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfSaleOrgID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    dtpRefdatefrom.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateToID);
                                                //  varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtRefDocNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                                }
                                                else
                                                {
                                                    dtpRefdateto.SelectedDate = null;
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
                                                varControlArrayList.Add(dtpRefdatefrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtRefDocNoForm.Text != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtRefDocNoForm);
                                                }
                                                else
                                                {
                                                    dtpRefdatefrom.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocDateToID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtRefDocNoTo.Text != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    dtpRefdateto.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }

                                            }

                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankID);
                                                varControlArrayList.Add(txtBankCashCode);
                                                varControlArrayList.Add(txtBankCashDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfBankID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                                }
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
                                                if (hdfCashID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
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
            //}
            // }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToCustomer.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToCustomer);
                return;
            }

            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerID.Value == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (Convert.ToByte(cmbInvoiceToCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                return;
            }
            if (txtReceiptAmount.Text == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptAmount);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(0," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt) + "," + Convert.ToInt32(ViewState["CustomerAdvanceReceiptID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtCustomerDescription.Text.Trim() == "" ? txtCustomerName.Text.Trim() : txtCustomerDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtReceiptAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReceiptAmount.Text.Trim())) + "',0,false)", true);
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
                    Set_Focus_To_Next_Control((sender as TextBox));
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void chkGenByInvRec_CheckedChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = !chkGenByInvRec.Checked;
            btnSaveAndAuthorize.Enabled = !chkGenByInvRec.Checked;
            btnSave_Top.Enabled = !chkGenByInvRec.Checked;
            btnSaveAndAuthorize_Top.Enabled = !chkGenByInvRec.Checked;
            //cmbStatus.Enabled = !chkGenByInvRec.Checked;
            btnDelete.Enabled = !chkGenByInvRec.Checked;
            btnDelete_Top.Enabled = !chkGenByInvRec.Checked;
        }

        //protected void calReceiptDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReceiptdate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReceiptdate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReceiptdate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}
        //protected void calInstrumentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInstrumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInstrumentDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpInstrumentDate);
        //}
        //protected void calRefdatefrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdatefrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefdatefrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpRefdatefrom);
        //}
        //protected void calRefdateto_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdateto.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefdateto.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpRefdateto);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpReceiptdate.ID)
        //    {
        //        calReceiptdate.VisibleDate = varDate;
        //        calReceiptdate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpInstrumentDate.ID)
        //    {
        //        calInstrumentDate.VisibleDate = varDate;
        //        calInstrumentDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpRefdatefrom.ID)
        //    {
        //        calRefdatefrom.VisibleDate = varDate;
        //        calRefdatefrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpRefdateto.ID)
        //    {
        //        calRefdateto.VisibleDate = varDate;
        //        calRefdateto.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }

        //}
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
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert("Please Provide Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert("Ledger Account not mapped with provided Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Button));
                return;
            }
            varGLAccountID = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value);
            varFromDate = DateTime.Now.AddDays(-365);
            varToDate = DateTime.Now;
            varCurrencyID = Convert.ToByte(cmbPayCurrency.SelectedValue);
            varChartofaccountID = Convert.ToInt32(objLogin_Information.LoginCompanyChartOfAccountID.ToString());
            varCompanyID = Convert.ToInt32(objLogin_Information.LoginCompanyID.ToString());
            varOrganizationunitID = Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value);
            WS_DentaSoft.WS_Reports objWS_Report;
            objWS_Report = new WS_DentaSoft.WS_Reports();


            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement.rpt"));
            if (objWS_Report.Ledger_Statement_Detail_Account_Activity_New(Session, this, myReportDocument,
            varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness,
            varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID,
            varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate,
            varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName,
            varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText, varOrderBy, varShowRemarksParticular, varOrganizationunitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnOpenGL);
                return;
            }

        }

        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtCustomerAdvanceNumber.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt_reversal);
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
        protected void lnkbtnIRTransactionNo_Click(object sender, EventArgs e)
        {
            string varSOITranstionNo;
            varSOITranstionNo = lnkbtnIRTransactionNo.Text;
            int varReceiptSSCID = Convert.ToInt32(ViewState["ReceiptSSCID"].ToString() == "" ? "0" : ViewState["ReceiptSSCID"].ToString());
            if (varSOITranstionNo != "")
            {
                DateTime vardtpSupplier = Convert.ToDateTime(dtpReceiptdate.SelectedDate == null ? System.DateTime.Now : dtpReceiptdate.SelectedDate);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_SupplierOrderInvoice('" + varSOITranstionNo + "','" + varReceiptSSCID + "');", true);
            }
        }

        protected void dtpReceiptdate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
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
            if (dtpReceiptdate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), Convert.ToInt32(objLogin_Information.LoginUserID), dtpReceiptdate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpReceiptdate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptdate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["RM_ACC_TCustomerAdvanceReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

    }
}