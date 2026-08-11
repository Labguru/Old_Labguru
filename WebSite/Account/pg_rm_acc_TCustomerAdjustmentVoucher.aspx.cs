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

namespace DentaSoft.Account
{
    public partial class pg_rm_acc_TCustomerAdjustmentVoucher : System.Web.UI.Page
    {
        #region Variable Declaration

        const byte pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher = 0;

        const byte pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit = 0;
        const byte pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit = 1;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Admin objWS_Admin;
        // WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdDebitDocumentInformation_Select = "Select";
        const string pconst_grdDebitDocumentInformation_CustomerAdjustmentVoucherDetailID = "CustomerAdjustmentVoucherDetailID";
        const string pconst_grdDebitDocumentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdDebitDocumentInformation_CustomerAdjustmentVoucherID = "CustomerAdjustmentVoucherID";
        const string pconst_grdDebitDocumentInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdDebitDocumentInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdDebitDocumentInformation_RefDocID = "RefDocID";
        const string pconst_grdDebitDocumentInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdDebitDocumentInformation_RefDocNo = "RefDocNo";
        const string pconst_grdDebitDocumentInformation_RefDocDate = "RefDocDate";
        const string pconst_grdDebitDocumentInformation_CurrencyID = "CurrencyID";
        const string pconst_grdDebitDocumentInformation_Currency = "Currency";
        const string pconst_grdDebitDocumentInformation_ExchangeRate = "ExchangeRate";
        const string pconst_grdDebitDocumentInformation_PayTermID = "PayTermID";
        const string pconst_grdDebitDocumentInformation_PayTermCode = "PayTermCode";
        const string pconst_grdDebitDocumentInformation_PayTerm = "PayTerm";
        const string pconst_grdDebitDocumentInformation_DocumentAmount = "DocumentAmount";
        const string pconst_grdDebitDocumentInformation_Amount = "Amount#";
        const string pconst_grdDebitDocumentInformation_BalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdDebitDocumentInformation_BaseAmount = "BaseAmount";
        const string pconst_grdDebitDocumentInformation_TotalBaseAmount = "BaseAmount";
        const string pconst_grdDebitDocumentInformation_Createdby = "Createdby";
        const string pconst_grdDebitDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdDebitDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdDebitDocumentInformation_ModificationDate = "ModificationDate";
        const string pconst_grdDebitDocumentInformation_RefDocDetailID = "RefDocDetailID";

        const int pconst_grdDebitDocumentInformation_ColIndex_Select = 0;
        const int pconst_grdDebitDocumentInformation_ColIndex_CustomerAdjustmentVoucherDetailID = 1;
        const int pconst_grdDebitDocumentInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdDebitDocumentInformation_ColIndex_CustomerAdjustmentVoucherID = 3;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocSoftwareSubComponent = 5;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocID = 6;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocNo = 8;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocDate = 9;
        const int pconst_grdDebitDocumentInformation_ColIndex_CurrencyID = 10;
        const int pconst_grdDebitDocumentInformation_ColIndex_Currency = 11;
        const int pconst_grdDebitDocumentInformation_ColIndex_ExchangeRate = 12;
        const int pconst_grdDebitDocumentInformation_ColIndex_PayTermID = 13;
        const int pconst_grdDebitDocumentInformation_ColIndex_PayTermCode = 14;
        const int pconst_grdDebitDocumentInformation_ColIndex_PayTerm = 15;
        const int pconst_grdDebitDocumentInformation_ColIndex_DocumentAmount = 16;
        const int pconst_grdDebitDocumentInformation_ColIndex_Amount = 17;
        const int pconst_grdDebitDocumentInformation_ColIndex_BalanceAmount = 18;
        const int pconst_grdDebitDocumentInformation_ColIndex_BaseAmount = 19;
        const int pconst_grdDebitDocumentInformation_ColIndex_Createdby = 20;
        const int pconst_grdDebitDocumentInformation_ColIndex_CreationDate = 21;
        const int pconst_grdDebitDocumentInformation_ColIndex_ModifyBy = 22;
        const int pconst_grdDebitDocumentInformation_ColIndex_ModificationDate = 23;
        const int pconst_grdDebitDocumentInformation_ColIndex_RefDocDetailID = 24;


        const string pconst_grdCreditDocumentInformation_Select = "Select";
        const string pconst_grdCreditDocumentInformation_CustomerAdjustmentVoucherDetailID = "CustomerAdjustmentVoucherDetailID";
        const string pconst_grdCreditDocumentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdCreditDocumentInformation_CustomerAdjustmentVoucherID = "CustomerAdjustmentVoucherID";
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
        const string pconst_grdCreditDocumentInformation_BalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdCreditDocumentInformation_BaseAmount = "BaseAmount";
        const string pconst_grdCreditDocumentInformation_TotalBaseAmount = "BaseAmount";
        const string pconst_grdCreditDocumentInformation_Createdby = "Createdby";
        const string pconst_grdCreditDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdCreditDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdCreditDocumentInformation_ModificationDate = "ModificationDate";
        const string pconst_grdCreditDocumentInformation_RefDocDetailID = "RefDocDetailID";

        const int pconst_grdCreditDocumentInformation_ColIndex_Select = 0;
        const int pconst_grdCreditDocumentInformation_ColIndex_CustomerAdjustmentVoucherDetailID = 1;
        const int pconst_grdCreditDocumentInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdCreditDocumentInformation_ColIndex_CustomerAdjustmentVoucherID = 3;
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
        const int pconst_grdCreditDocumentInformation_ColIndex_RefDocDetailID = 24;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes              
                rqfvOrganizationUnit.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAdjustmentVoucherNumber.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvAdjustmentVoucherDate.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqvfCustomerCode.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvDocCurrency.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvExchangerate.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqvfCustomerType.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                // rqfvSalesPerson.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();

                //rqfvReversalDate.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvCreditDocumentType.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvCreditDocumentType_GetDetail.ErrorMessage = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] == null ? null : (ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] == null ? null : (ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                //// BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                // BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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
            DataSet Sql_MyDataSet_Detail_Debit = new DataSet();
            DataSet Sql_MyDataSet_Detail_Credit = new DataSet();
            try
            {
                //pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                pvarDataSet_RowCounter = varRowCounter;
                //*** Screen wise changes
                ViewState["CustomerAdjustmentVoucherID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CustomerAdjustmentVoucherID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //ViewState["StatusID"] = cmbStatus.SelectedValue;

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtAdjustmentVoucherNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                cmbCreditDocumentType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CreditDocumentSoftwareSubComponentID"].ToString();
                if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"]) == objLogin_Information.NullDate)
                {
                    dtpAdjustmentVoucherDate.SelectedDate = null;
                }
                else
                {
                    dtpAdjustmentVoucherDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                    //<<rupesh
                    dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                    dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                    //>>
                    //Set_Calendar_Property(dtpAdjustmentVoucherDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"]));
                }

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["EntryDate"]) == objLogin_Information.NullDate)
                {
                    dtpEntryDate.SelectedDate = null;
                }
                else
                {
                    dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                    //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["EntryDate"]));
                }

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;
                txtCustomerCode.ReadOnly = true;

                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();
                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                txtCustomerName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CustomerName"].ToString();
                ChangeInvoiceToCustomer();
                hdfSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();

                cmbDocumentCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtRemarks.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                cmbCreditDocumentType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CreditDocumentSoftwareSubComponentID"].ToString();
                ViewState["Remember_CreditDocumenttype"] = cmbCreditDocumentType.SelectedValue;

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null; ;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(dtpReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));

                }
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Status"].ToString();

                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                Set_Control_Status_Wise();
                //statusChanged();
                ActivateRelatedButtons();
                Sql_MyDataSet_Detail_Debit = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"];
                if (Sql_MyDataSet_Detail_Debit.Tables[0].Rows.Count > 0)
                {
                    decimal vardebitamtadjusted = 0;
                    for (int i = 0; i < Sql_MyDataSet_Detail_Debit.Tables[0].Rows.Count; i++)
                    {
                        //vardebitamtadjusted = vardebitamtadjusted + Convert.ToDecimal(Sql_MyDataSet_Detail_Debit.Tables[0].Rows[i][pconst_grdDebitDocumentInformation_BaseAmount]);
                        vardebitamtadjusted = vardebitamtadjusted + Convert.ToDecimal(Sql_MyDataSet_Detail_Debit.Tables[0].Rows[i]["Amount"]);
                    }
                    txtDebitAmountAdjusted.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, vardebitamtadjusted.ToString());
                }

                Sql_MyDataSet_Detail_Credit = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"];
                if (Sql_MyDataSet_Detail_Credit.Tables[0].Rows.Count > 0)
                {
                    decimal varCreditamtadjusted = 0;
                    for (int i = 0; i < Sql_MyDataSet_Detail_Credit.Tables[0].Rows.Count; i++)
                    {
                        //varCreditamtadjusted = varCreditamtadjusted + Convert.ToDecimal(Sql_MyDataSet_Detail_Credit.Tables[0].Rows[i][pconst_grdCreditDocumentInformation_BaseAmount]);
                        varCreditamtadjusted = varCreditamtadjusted + Convert.ToDecimal(Sql_MyDataSet_Detail_Credit.Tables[0].Rows[i]["Amount"]);
                    }
                    txtCreditAmountAdjusted.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varCreditamtadjusted.ToString());
                }
                ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
                ViewState["Remember_CustomerType"] = cmbCustomerType.SelectedValue;
                ViewState["Remember_CustomerCode"] = txtCustomerCode.Text;
                ViewState["Remember_SalesPersonCode"] = txtSalesPersonCode.Text;
                ViewState["Remember_CustomerName"] = txtCustomerName.Text;
                ViewState["Remember_SalesPersonCode"] = txtSalesPersonCode.Text.ToString();
                ViewState["ProperRefAccordingToCurrency"] = true;
                ViewState["ProperRefAccordingToCredit"] = true;
                Set_Grid_Value_From_DataSet_Debit(Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue));
                Set_Grid_Value_From_DataSet_Credit(Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue));


                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count.ToString());

                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count.ToString());
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // jxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtAdjustmentVoucherNumber.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString()));

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));


                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = Convert.ToInt32(cmbCustomerType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CustomerName"] = txtCustomerName.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesPersonCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesPerson.Text;


                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbDocumentCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;

                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                Sql_MyDataSet.AcceptChanges();
                ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;


                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;

                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                cmbNumberingSystem.Enabled = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtAdjustmentVoucherNumber.Text = "";
                dtpAdjustmentVoucherDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                txtNumberingSystem.Text = "";

                cmbCustomerType.Enabled = true;
                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                rqfvCustomerName.Enabled = false;

                txtCustomerCode.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;
                rqvfCustomerCode.Enabled = false;
                lblCustomerCode.Font.Bold = false;
                cmbCustomerType.SelectedValue = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerName.Text = "";
                hdfSalesPersonID.Value = "";
                txtSalesPersonCode.Text = "";
                txtSalesPerson.Text = "";
                txtRemarks.Text = "";
                txtDebitDocumentNumberFrom.ReadOnly = false;
                txtDebitDocumentNumberTo.ReadOnly = false;
                txtDocumentNumberFrom.ReadOnly = false;
                txtDocumentNumberTo.ReadOnly = false;
                imgbtnDocumentNumberTo.Enabled = true;
                imgbtnDocumentNumberFrom.Enabled = true;
                imgbtnDebitDocumentNumberFrom.Enabled = true;
                imgDebitDocumentNumberTo.Enabled = true;
                dtpDocumentDateFrom.Enabled = true;
                dtpDocumentDateTo.Enabled = true;
                dtpDebitDocumentDateFrom.Enabled = true;
                dtpDebitDocumentDateTo.Enabled = true;
                btnGetAllDebitDocumentDetails.Enabled = true;
                btnGetCreditDetails.Enabled = true;

                lblStatusSet.Text = "";
                txtDebitDocumentNumberFrom.Text = "";
                hdfDebitDocumentNumberFromID.Value = "";
                hdfDebitDocumentNumberFromReferenceID.Value = "";
                txtDebitDocumentNumberTo.Text = "";
                hdfDebitDocumentNumberToID.Value = "";
                hdfDebitDocumentNumberToReference.Value = "";
                cmbDocumentCurrency.SelectedValue = "";
                dtpDebitDocumentDateFrom.SelectedDate = null;
                dtpDebitDocumentDateTo.SelectedDate = null;

                cmbDebitDocumentType.Enabled = true;
                cmbDocumentCurrency.Enabled = true;
                cmbDebitDocumentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCreditDocumentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCreditDocumentType.Enabled = true;
                cmbDocumentCurrency.SelectedValue = "";

                txtDocumentNumberFrom.Text = "";
                hdfDocumentNumberFromID.Value = "";
                hdfDocumentNumberFromReference.Value = "";
                txtDocumentNumberTo.Text = "";
                hdfDocumentNumberTo.Value = "";
                hdfDocumentNumberToReference.Value = "";
                cmbDocumentCurrency.SelectedValue = "";
                dtpDocumentDateFrom.SelectedDate = null;
                dtpDocumentDateTo.SelectedDate = null;

                lblReversalDate.Font.Bold = false;
                //rqfvReversalDate.Enabled = false;
                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                txtExchangeRate.ReadOnly = false;
                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                currencyChange();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["CustomerAdjustmentVoucherID"] = 0;
                ViewState["ConfirmationPostBack_OU"] = false;
                ViewState["ConfirmationPostBack_CustomerType"] = false;
                ViewState["ConfirmationPostBack_CustomerCode"] = false;
                ViewState["ConfirmationPostBack_SalesPersonCode"] = false;
                ViewState["ConfirmationPostBack_CustomerName"] = false;
                ViewState["Remember_CreditDocumenttype"] = "";
                ViewState["Remember_OU"] = "";
                ViewState["Remember_CustomerType"] = "";
                ViewState["Remember_CustomerCode"] = "";
                ViewState["Remember_SalesPersonCode"] = "";
                ViewState["Remember_CustomerName"] = "";
                ViewState["DocumentCurrencyID"] = "";
                ViewState["ProperRefAccordingToCurrency"] = true;
                ViewState["ProperRefAccordingToCredit"] = true;

                //Set_Calendar_Property(dtpAdjustmentVoucherDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpDocumentDateFrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpDocumentDateTo, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpDebitDocumentDateFrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpDebitDocumentDateTo, objLogin_Information.ServerDate);


                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord.Text = "";
                txtRecord_Top.Text = "";
                ActivateRelatedButtons();
                Set_Control_Value_AsPerLoginRoleType();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = "";
                    txtNumberingSystem.Text = "";
                }

                // Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false, 0, 0);
                Set_Grid_Value_From_DataSet_Debit(Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), 0);
                Set_Grid_Value_From_DataSet_Credit(Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), 0);

                //statusChanged();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;


                Session["RM_Acc_TCutomerAdjustmentVoucher_DataAdapter"] = null;
                ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = null;
                ViewState["RM_Acc_TCutomerAdjustmentVoucher"] = null;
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, txtAdjustmentVoucherNumber, txtAdjustmentVoucherNumber.ID, imgbtnAdjustmentVoucherNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCustomerAdjustmentVoucher_Reversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPersonCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPersonCode.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher);
        }

        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["CustomerAdjustmentVoucherID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["CustomerAdjustmentVoucherID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["CustomerAdjustmentVoucherID"].ToString() + "',0,0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["CustomerAdjustmentVoucherID"].ToString() + "',0,0,true,0)");
        //    }

        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher) + ",'" + ViewState["CustomerAdjustmentVoucherID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Debit
        //Grid New Code

        private void Set_Grid_Value_From_DataSet_Debit(int varCustomerAdjustmentVoucherID, int varReferenceID, bool varForClearScreen, byte varSituationID, byte varCreditDebitID, byte varCurrencyID)
        {
            try
            {
                if (Search_Detail_Information_Debit(varCustomerAdjustmentVoucherID, varReferenceID, varForClearScreen, varSituationID, varCreditDebitID, varCurrencyID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdDebitDocumentInformation.DataSource = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"];
                    grdDebitDocumentInformation.DataBind();
                    ViewState["Set_Edit_Row_Debit"] = true;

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

        #region Set_Grid_Value_From_DataSet_Credit
        //Grid New Code

        private void Set_Grid_Value_From_DataSet_Credit(int varCustomerAdjustmentVoucherID, int varReferenceID, bool varForClearScreen, byte varSituationID, byte varCreditDebitID, byte varCurrencyID)
        {
            try
            {
                if (Search_Detail_Information_Credit(varCustomerAdjustmentVoucherID, varReferenceID, varForClearScreen, varSituationID, varCreditDebitID, varCurrencyID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdCreditDocumentInformation.DataSource = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"];
                    grdCreditDocumentInformation.DataBind();
                    ViewState["Set_Edit_Row_Credit"] = true;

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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Debit(int varCustomerAdjustmentVoucherID, int varReferenceID, bool varForClearScreen, byte varSituationID, byte varCreditDebit, byte varCurrencyID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();

            try
            {
                if (varForClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDebitDocumentInformation);
                    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] = SQL_MyDataSet_Detail_Information;
                    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit_Original"] = (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Copy();

                }
                else if (varCustomerAdjustmentVoucherID == 0 && varSituationID == 0)
                {
                    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit_Original"] = (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Copy();
                }
                else
                {

                    //*** Screen wise changes for parameter
                    //if (varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                    //{

                    //    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows.Clear();
                    //    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] = null;
                    //}
                    //chang by rupesh for customer Cai
                    // add hiddenfieldOU ID in below method

                    returnVal = objWS_Account.RM_ACC_TCustomerAdjustmentVoucher_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, varReferenceID, varCustomerAdjustmentVoucherID, varSituationID, varCreditDebit, Convert.ToInt16(cmbDebitDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentType.SelectedValue), 0, 0, txtDebitDocumentNumberFrom.Text, txtDebitDocumentNumberTo.Text, Convert.ToDateTime(dtpDebitDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDebitDocumentDateFrom.SelectedDate.ToString()))), Convert.ToDateTime(dtpDebitDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDebitDocumentDateTo.SelectedDate.ToString()))), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text, Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value), varCurrencyID,
                     ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] == null ? null : (varSituationID != (byte)BL_Common.Common.Enum_SituationID.One) == true ? null : (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] = SQL_MyDataSet_Detail_Information;

                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                    //    {
                    //        (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    //    }
                    //    else
                    //    {
                    //        ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] = SQL_MyDataSet_Detail_Information;
                    //    }
                    //    Session["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit_Original"] = (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Copy();
                    //}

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
            }
            return returnVal;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Credit(int varCustomerAdjustmentVoucherID, int varReferenceID, bool varForClearScreen, byte varSituationID, byte varCreditCredit, byte varCurrencyID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();

            try
            {
                // BL_Common.Grid_Common_Function.Clear_Grid(grdCreditDocumentInformation);
                if (varForClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCreditDocumentInformation);
                    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] = SQL_MyDataSet_Detail_Information;
                    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit_Original"] = (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Copy();
                }
                else if (varCustomerAdjustmentVoucherID == 0 && varSituationID == 0)
                {
                    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit_Original"] = (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Copy();
                }
                else
                {

                    //*** Screen wise changes for parameter
                    //if (varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                    //{

                    //    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows.Clear();
                    //    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] = null;
                    //}

                    returnVal = objWS_Account.RM_ACC_TCustomerAdjustmentVoucher_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, varReferenceID, varCustomerAdjustmentVoucherID, varSituationID, varCreditCredit, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, txtDocumentNumberTo.Text, Convert.ToDateTime(dtpDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDocumentDateFrom.SelectedDate.ToString()))), Convert.ToDateTime(dtpDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDocumentDateTo.SelectedDate.ToString()))), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text, Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value), varCurrencyID,
                        ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] == null ? null : (varSituationID != (byte)BL_Common.Common.Enum_SituationID.One) == true ? null : (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] = SQL_MyDataSet_Detail_Information;

                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                    //    {
                    //        (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    //    }
                    //    else
                    //    {
                    //        ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] = SQL_MyDataSet_Detail_Information;
                    //    }
                    //    Session["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit_Original"] = (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Copy();
                    //}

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
            }
            return returnVal;
        }

        #endregion
        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            DataSet SQL_MyDataSet_Detail_Information_Debit = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Credit = new DataSet();

            SQL_MyDataSet_Detail_Information_Debit = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"];
            SQL_MyDataSet_Detail_Information_Credit = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                //{
                //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                //}

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher), Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] = SQL_MyDataSet_MultiLanguage_Information;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblAdjustmentVoucherDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAdjustmentVoucherDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblAdjustmentVoucherDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0], pconst_grdDebitDocumentInformation_Select) == false))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDebitDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0], pconst_grdCreditDocumentInformation_Select) == false))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCreditDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToBoolean(ViewState["ProperRefAccordingToCurrency"]) == false)
                {
                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToBoolean(ViewState["ProperRefAccordingToCredit"]) == false)
                {
                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet);
                    if (
                        (Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[(int)ViewState["DataSet_RowCounter"]]["CreditDocumentSoftwareSubComponentID"]))
                        )
                    {
                        ViewState["RecordToBeDeleted"] = true;
                    }
                    else
                    {
                        ViewState["RecordToBeDeleted"] = false;
                    }
                }

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                //{


                int varReturnValue = 0;
                varReturnValue = objWS_Account.RM_ACC_TCustomerAdjustmentVoucher_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString())));

                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen:
                        {
                            ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                        {
                            ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }


                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    varReturnValue = objWS_Common.Saving_Validation_For_Customer
                      (BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation,
                      Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                      objLogin_Information.LoginCompanyID,
                      Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //break;
                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Select]) == true)
                    {

                        //int varOutputRowCounter = 0;
                        //decimal varMinimumRate = 0;
                        //decimal varMaximumRate = 0;
                        //varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.Select, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
                        //    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0], true,
                        //    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpAdjustmentVoucherDate.SelectedDate)), objLogin_Information.LocalCurrencyID,
                        //    Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID),
                        //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0,
                        //    0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                        int varReturnValue_Debit = 0;
                        varReturnValue_Debit = objWS_Account.RM_ACC_TcustomerAdjustmentVoucher_SavingValidations_Detail(Convert.ToInt32(ViewState["CustomerAdjustmentID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]), Convert.ToInt32((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i]["RefDocID"]), Convert.ToInt32((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i]["RefDocReferenceID"]), Convert.ToInt32((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i]["RefDocDetailID"]), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text, Convert.ToDecimal((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i]["Amount"]));

                        switch (varReturnValue_Debit)
                        {

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                                {
                                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDebitDocumentInformation, i, pconst_grdDebitDocumentInformation_RefDocNo, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                                {
                                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDebitDocumentInformation, i, pconst_grdDebitDocumentInformation_Amount, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                //    {
                                //        ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDebitDocumentInformation, varOutputRowCounter, pconst_grdDebitDocumentInformation_Amount, true);
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                        }

                    }
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Select]) == true)
                    {
                        int varRetVal = 0;
                        varRetVal = objWS_Account.check_SD_tblancebilltransfer(Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToDateTime(objLogin_Information.NullDate),
                        Convert.ToInt16(SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i]["RefDocID"].ToString()),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i]["RefDocReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i]["RefDocReferenceID"]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i]["RefDocDetailID"]),
                        Convert.ToInt32(BL_Common.Common.Enum_SituationID.Two)
                        );
                        switch (varRetVal)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                                {
                                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDebitDocumentInformation, i, pconst_grdDebitDocumentInformation_Amount, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Select]) == true)
                    {

                        //int varOutputRowCounter = 0;
                        //decimal varMinimumRate = 0;
                        //decimal varMaximumRate = 0;
                        //varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.Select, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
                        //    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit], true,
                        //    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpAdjustmentVoucherDate.SelectedDate)), objLogin_Information.LocalCurrencyID,
                        //    Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID),
                        //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0,
                        //    0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                        int varReturnValue_Credit = 0;
                        varReturnValue_Credit = objWS_Account.RM_ACC_TcustomerAdjustmentVoucher_SavingValidations_Detail(Convert.ToInt32(ViewState["CustomerAdjustmentID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]), Convert.ToInt32((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i]["RefDocID"]), Convert.ToInt32((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i]["RefDocReferenceID"]), Convert.ToInt32((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i]["RefDocDetailID"]), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text, Convert.ToDecimal((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i]["Amount"]));

                        switch (varReturnValue_Credit)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                                {
                                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCreditDocumentInformation, i, pconst_grdCreditDocumentInformation_Amount, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                                {
                                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                //    {
                                //        ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdCreditDocumentInformation, varOutputRowCounter, pconst_grdDebitDocumentInformation_Amount, true);
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                        }
                    }
                    //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Select]) == true)
                    //{
                    //    int varRetVal = 0;
                    //    varRetVal = objWS_Account.check_SD_tblancebilltransfer(Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                    //    Convert.ToDateTime(objLogin_Information.NullDate),
                    //    Convert.ToInt16(SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]),
                    //    Convert.ToInt32(SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i]["RefDocID"].ToString()),
                    //    Convert.ToInt32(SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i]["RefDocReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i]["RefDocReferenceID"]),
                    //    Convert.ToInt32(SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i]["RefDocDetailID"]),
                    //    Convert.ToInt32(BL_Common.Common.Enum_SituationID.Two)
                    //    );
                    //    switch (varRetVal)
                    //    {
                    //        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                    //            {
                    //                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    //                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCreditDocumentInformation, i, pconst_grdCreditDocumentInformation_Amount, true);
                    //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //            }


                    //    }
                    //}
                }

                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCreditAmountAdjusted.Text)) != Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDebitAmountAdjusted.Text)))
                {
                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //}
                for (int i = 0; i < SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Select]) == true)
                    {
                        if ((SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Amount.Remove(pconst_grdCreditDocumentInformation_Amount.Length - 1)].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (SQL_MyDataSet_Detail_Information_Credit.Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Amount.Remove(pconst_grdCreditDocumentInformation_Amount.Length - 1)].ToString() == ""))
                        {
                            ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCreditDocumentInformation, i, pconst_grdCreditDocumentInformation_Amount, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Select]) == true)
                    {
                        if ((SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Amount.Remove(pconst_grdDebitDocumentInformation_Amount.Length - 1)].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (SQL_MyDataSet_Detail_Information_Debit.Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Amount.Remove(pconst_grdDebitDocumentInformation_Amount.Length - 1)].ToString() == ""))
                        {
                            ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDebitDocumentInformation, i, pconst_grdDebitDocumentInformation_Amount, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher), objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDebitDocumentCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditDocumentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.customer_Adjusment_Voucher_Credit, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDebitDocumentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.customer_Adjusment_Voucher_Debit, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbDocumentCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            //cmbDebitDocumentCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            cmbCustomerType.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular));
            cmbCreditDocumentType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
            cmbDebitDocumentType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice);
            ViewState["Remember_CustomerType"] = cmbCustomerType.SelectedValue;
            ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbDocumentCurrency.SelectedValue);
            currencyChange();
            ChangeInvoiceToCustomer();
            DebitDocumentType_Changed();
            CreditDocumentType_Changed();
            Set_Value_To_DateTime_Controls();
        }
        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpAdjustmentVoucherDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpAdjustmentVoucherDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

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
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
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
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                        }
                        else
                        {
                            txtNumberingSystem.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                        }
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganizationUnit.Enabled = false;
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                catch (Exception ex)
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        #endregion

        private void ChangeInvoiceToCustomer()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerID.Value = "";

                txtCustomerName.ReadOnly = false;
                imgbtnCustomerName.Enabled = true;
                rqfvCustomerName.Enabled = true;

                txtCustomerCode.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;
                rqvfCustomerCode.Enabled = false;

                lblCustomerName.Font.Bold = true;
                lblCustomerCode.Font.Bold = false;

            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                txtCustomerName.Text = "";

                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                rqfvCustomerName.Enabled = false;

                txtCustomerCode.ReadOnly = false;
                imgbtnCustomerCode.Enabled = true;
                rqvfCustomerCode.Enabled = true;

                lblCustomerName.Font.Bold = false;
                lblCustomerCode.Font.Bold = true;
            }
            else
            {
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerName.Text = "";

                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                rqfvCustomerName.Enabled = false;

                txtCustomerCode.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;
                rqvfCustomerCode.Enabled = false;

                lblCustomerName.Font.Bold = false;
                lblCustomerCode.Font.Bold = false;
            }
        }

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((grdCreditDocumentInformation.Items.Count != 0) || (grdDebitDocumentInformation.Items.Count != 0))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerType"] = true;
                return;
            }

            ChangeInvoiceToCustomer();
            if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            }
            ViewState["Remember_CustomerType"] = cmbCustomerType.SelectedValue;

        }

        protected void Set_Control_Value_AsPerLoginRoleType()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                lblOrganizationUnitCode.Font.Bold = true;
                ViewState["Remember_OU"] = txtOrganizationUnitCode.Text.ToString();
                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }

                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                }
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtOrganizationUnitCode.Attributes.Remove("onkeydown");
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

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

        //private void Set_Numbering_System_ViewState()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //    if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
        //    }
        //    else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
        //    {
        //        ViewState["AutomaticNumberingSystem"] = false;
        //        lblAdjustmentVoucherNumber.Font.Bold = true;
        //        rqfvAdjustmentVoucherNumber.Enabled = true;
        //        if (txtAdjustmentVoucherNumber.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
        //        }
        //        else
        //        {
        //            Setting_Focus_To_First_Possible_Control();
        //        }
        //    }
        //    else
        //    {
        //        hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
        //        hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
        //        ViewState["AutomaticNumberingSystem"] = true;
        //        lblAdjustmentVoucherDate.Font.Bold = false;
        //        rqfvAdjustmentVoucherDate.Enabled = false;
        //        Setting_Focus_To_First_Possible_Control();
        //    }
        //}

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.Items.Count != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblAdjustmentVoucherNumber.Font.Bold = true;
                    lblAdjustmentVoucherNumber.Font.Italic = true;
                    rqfvAdjustmentVoucherNumber.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                }
                else
                {
                    hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                    hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                    ViewState["AutomaticNumberingSystem"] = true;
                    lblAdjustmentVoucherNumber.Font.Bold = false;
                    lblAdjustmentVoucherNumber.Font.Italic = false;
                    rqfvAdjustmentVoucherNumber.Enabled = false;
                }
            }
            Set_Focus_To_Next_Possible_Control(txtOrganizationUnitCode);
        }

        #endregion


        protected void Set_Focus_To_Next_Possible_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtAdjustmentVoucherNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                }
                else if (dtpAdjustmentVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAdjustmentVoucherDate);
                }

                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtAdjustmentVoucherNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                }
                else if (dtpAdjustmentVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAdjustmentVoucherDate);
                }

                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }

                else if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == txtAdjustmentVoucherNumber)
            {
                if (txtAdjustmentVoucherNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                }
                else if (dtpAdjustmentVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAdjustmentVoucherDate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }

                else if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == dtpAdjustmentVoucherDate)
            {
                if (dtpAdjustmentVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAdjustmentVoucherDate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            //else if (sender == cmbStatus)
            //{
            //    if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    else if (txtReferenceEntryNumber.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
            //    }
            //    else if (dtpEntryDate.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            //    }
            //    else if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
            //    }
            //    else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            //    }
            //    else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
            //    }
            //    else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            //    }
            //    else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            //    }
            //    else if (txtSalesPersonCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
            //    }
            //    else if (txtRemarks.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
            //    }
            //    else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
            //    }
            //    else if (txtDocumentNumberFrom.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
            //    }
            //    else if (txtDocumentNumberTo.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
            //    }
            //    else if (dtpDocumentDateFrom.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
            //    }
            //    else if (dtpDocumentDateTo.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
            //    }
            //    else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
            //    }
            //    else if (txtDebitDocumentNumberFrom.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
            //    }
            //    else if (txtDebitDocumentNumberTo.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
            //    }
            //    else if (dtpDebitDocumentDateFrom.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
            //    }
            //    else if (dtpDebitDocumentDateTo.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
            //    }
            //}
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == cmbDocumentCurrency)
            {
                if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == cmbCustomerType)
            {
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == txtCustomerCode)
            {
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == txtSalesPersonCode)
            {
                if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (txtRemarks.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbCreditDocumentType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == cmbCreditDocumentType)
            {
                if (cmbCreditDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                }
                else if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == txtDocumentNumberFrom)
            {
                if (txtDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                }
                else if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == txtDocumentNumberTo)
            {
                if (txtDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == dtpDocumentDateFrom)
            {
                if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }

                else if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == dtpDocumentDateTo)
            {
                if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == cmbDebitDocumentType)
            {
                if (cmbDebitDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentType);
                }
                else if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == txtDebitDocumentNumberFrom)
            {
                if (txtDebitDocumentNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                }
                else if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == txtDebitDocumentNumberTo)
            {
                if (txtDebitDocumentNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                }
                else if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == dtpDebitDocumentDateFrom)
            {
                if (dtpDebitDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateFrom);
                }
                else if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                }
            }
            else if (sender == dtpDebitDocumentDateTo)
            {
                if (dtpDebitDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDebitDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #region Setting_Focus_To_First_Possible_Control
        protected void Setting_Focus_To_First_Possible_Control()
        {

            //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && cmbNumberingSystem.SelectedValue != Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            //{
            if (dtpAdjustmentVoucherDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAdjustmentVoucherDate);
            }
            else if (dtpEntryDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            }
            else if (txtCustomerCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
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

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, txtAdjustmentVoucherNumber.Text.Trim(), true, true, txtAdjustmentVoucherNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, 0, 0, txtAdjustmentVoucherNumber.Text, 0, BL_Common.Common.Enum_SituationID.One);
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

        protected void imgbtnSalesPersonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesPersonCode_TextChanged(sender, e);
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

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        #endregion


        protected void btnGetAllDebitDocumentDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbDocumentCurrency.SelectedValue);
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (hdfCustomerID.Value != "" && hdfCustomerID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["ProperRefAccordingToCurrency"] = true;
                    Set_Grid_Value_From_DataSet_Debit(0, objLogin_Information.LoginReferenceID, false, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue));
                }
                else
                {
                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                if ((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record(s) Found.");
                }
            }
            else
            {

                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void btnGetCreditDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbDocumentCurrency.SelectedValue);
                if (hdfCustomerID.Value != "" && hdfCustomerID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    //if (hdfSalesPersonID.Value != "" && hdfSalesPersonID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    ViewState["ProperRefAccordingToCurrency"] = true;
                    ViewState["ProperRefAccordingToCredit"] = true;
                    if ((cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        Set_Grid_Value_From_DataSet_Credit(0, objLogin_Information.LoginReferenceID, false, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue));
                    }
                    else
                    {
                        ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
                    }

                    if ((ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record(s) Found.");
                    }

                    //}
                    //else
                    //{
                    //    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                    //}
                }
                else
                {
                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }
            else
            {

                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        public void DebitDocumentType_Changed()
        {

            if ((cmbDebitDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitDocumentType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtDebitDocumentNumberFrom.ReadOnly = false;
                imgbtnDebitDocumentNumberFrom.Enabled = true;
                txtDebitDocumentNumberTo.ReadOnly = false;
                imgDebitDocumentNumberTo.Enabled = true;
                dtpDebitDocumentDateFrom.Enabled = true;
                dtpDebitDocumentDateTo.Enabled = true;
                txtDebitDocumentNumberFrom.Text = "";
                txtDebitDocumentNumberTo.Text = "";
                dtpDebitDocumentDateFrom.SelectedDate = null;
                dtpDebitDocumentDateTo.SelectedDate = null;
                //Set_Grid_Column_RefDocTypeWise();

            }
            else
            {
                txtDebitDocumentNumberFrom.ReadOnly = true;
                imgbtnDebitDocumentNumberFrom.Enabled = false;
                txtDebitDocumentNumberTo.ReadOnly = true;
                imgDebitDocumentNumberTo.Enabled = false;
                dtpDebitDocumentDateFrom.Enabled = false;
                dtpDebitDocumentDateTo.Enabled = false;
                txtDebitDocumentNumberFrom.Text = "";
                txtDebitDocumentNumberTo.Text = "";
                dtpDebitDocumentDateFrom.SelectedDate = null;
                dtpDebitDocumentDateTo.SelectedDate = null;
                //Set_Grid_Column_RefDocTypeWise();

            }


            if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitNote_WOI)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }

            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }

            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
            //else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased)))
            //{
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            //}
            //else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased))))
            //{
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            //}
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtDebitDocumentNumberTo, txtDebitDocumentNumberTo.ID, imgDebitDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtDebitDocumentNumberFrom, txtDebitDocumentNumberFrom.ID, imgbtnDebitDocumentNumberFrom.ID, "", 0, "");
            }
        }

        protected void cmbCreditDocumentType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewState["ProperRefAccordingToCredit"] = false;
            if (grdCreditDocumentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CreditDocumentType_Credit"] = true;
                return;
            }
            ViewState["Remember_CreditDocumenttype"] = cmbCreditDocumentType.SelectedValue;
            CreditDocumentType_Changed();
            Set_Focus_To_Next_Possible_Control(cmbCreditDocumentType);
        }

        protected void cmbDocumentCurrency_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //if (ViewState["DocumentCurrencyID"].ToString() == cmbDocumentCurrency.SelectedValue)
            //{
            //    Set_Grid_Value_From_DataSet_Debit(0, objLogin_Information.LoginReferenceID, false, true, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(ViewState["DocumentCurrencyID"]));
            //    Set_Grid_Value_From_DataSet_Credit(0, objLogin_Information.LoginReferenceID, false, true, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(ViewState["DocumentCurrencyID"]));
            //}
            //else
            //{
            currencyChange();
            Set_Focus_To_Next_Possible_Control(cmbDocumentCurrency);
            ViewState["ProperRefAccordingToCurrency"] = false;
            if (grdCreditDocumentInformation.Items.Count > 0 && grdDebitDocumentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CurrencyChanged"] = true;
                return;
            }
            else if (grdCreditDocumentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CurrencyChanged_Credit"] = true;
                return;
            }
            else if (grdDebitDocumentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CurrencyChanged_Debit"] = true;
                return;
            }

            //Set_Grid_Value_From_DataSet_Debit(0, objLogin_Information.LoginReferenceID, true, true, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(cmbDocumentCurrency.SelectedValue));
            //txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //Set_Grid_Value_From_DataSet_Credit(0, objLogin_Information.LoginReferenceID, true, true, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(cmbDocumentCurrency.SelectedValue));
            //txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;



        }

        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbDocumentCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtExchangeRate.Text = "";
            }
            else if (Convert.ToByte(cmbDocumentCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString()))), Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
            }
        }

        public void CreditDocumentType_Changed()
        {

            if ((cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtDocumentNumberFrom.ReadOnly = false;
                imgbtnDocumentNumberFrom.Enabled = true;
                txtDocumentNumberTo.ReadOnly = false;
                imgbtnDocumentNumberTo.Enabled = true;
                dtpDocumentDateFrom.Enabled = true;
                dtpDocumentDateTo.Enabled = true;
                txtDocumentNumberFrom.Text = "";
                txtDocumentNumberTo.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;
                dtpDocumentDateTo.SelectedDate = null;
            }
            else
            {
                txtDocumentNumberFrom.ReadOnly = true;
                imgbtnDocumentNumberFrom.Enabled = false;
                txtDocumentNumberTo.ReadOnly = true;
                imgbtnDocumentNumberTo.Enabled = false;
                dtpDocumentDateFrom.Enabled = false;
                dtpDocumentDateTo.Enabled = false;
                txtDocumentNumberFrom.Text = "";
                txtDocumentNumberTo.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;
                dtpDocumentDateTo.SelectedDate = null;
            }

            if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtDocumentNumberTo, txtDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtDocumentNumberFrom, txtDocumentNumberFrom.ID, imgbtnDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDocumentNumberTo, txtDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDocumentNumberFrom, txtDocumentNumberFrom.ID, imgbtnDocumentNumberFrom.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16(((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtDocumentNumberTo, txtDocumentNumberTo.ID, imgbtnDocumentNumberTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtDocumentNumberFrom, txtDocumentNumberFrom.ID, imgbtnDocumentNumberFrom.ID, "", 0, "");
            }
        }

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            //if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
            //{
            cmbDebitDocumentType.Enabled = false;
            txtDebitDocumentNumberFrom.ReadOnly = true;
            imgbtnDebitDocumentNumberFrom.Enabled = false;
            txtDebitDocumentNumberTo.ReadOnly = true;
            imgDebitDocumentNumberTo.Enabled = false;
            dtpDebitDocumentDateFrom.Enabled = false;
            dtpDebitDocumentDateTo.Enabled = false;
            txtDebitDocumentNumberFrom.Text = "";
            txtDebitDocumentNumberTo.Text = "";
            cmbDocumentCurrency.Enabled = false;
            txtExchangeRate.ReadOnly = true;
            cmbCreditDocumentType.Enabled = false;
            txtDocumentNumberFrom.ReadOnly = true;
            imgbtnDocumentNumberFrom.Enabled = false;
            txtDocumentNumberTo.ReadOnly = true;
            imgbtnDocumentNumberTo.Enabled = false;
            dtpDocumentDateFrom.Enabled = false;
            dtpDocumentDateTo.Enabled = false;
            txtDocumentNumberFrom.Text = "";
            txtDocumentNumberTo.Text = "";

            btnGetAllDebitDocumentDetails.Enabled = false;
            btnGetCreditDetails.Enabled = false;
            cmbCustomerType.Enabled = false;
            txtCustomerCode.ReadOnly = true;
            txtCustomerName.ReadOnly = true;

            //}
            //else
            //{


            //    cmbDebitDocumentType.Enabled = true;
            //    txtDebitDocumentNumberFrom.ReadOnly = false;
            //    imgbtnDebitDocumentNumberFrom.Enabled = true;
            //    txtDebitDocumentNumberTo.ReadOnly = false;
            //    imgDebitDocumentNumberTo.Enabled = true;
            //    dtpDebitDocumentDateFrom.Enabled = true;
            //    dtpDebitDocumentDateTo.Enabled = true;
            //    txtDebitDocumentNumberFrom.Text = "";
            //    txtDebitDocumentNumberTo.Text = "";
            //    cmbDocumentCurrency.Enabled = true;
            //    txtExchangeRate.ReadOnly = false;
            //    cmbCreditDocumentType.Enabled = true;
            //    txtDocumentNumberFrom.ReadOnly = false;
            //    imgbtnDocumentNumberFrom.Enabled = true;
            //    txtDocumentNumberTo.ReadOnly = false;
            //    imgbtnDocumentNumberTo.Enabled = true;
            //    dtpDocumentDateFrom.Enabled = true;
            //    dtpDocumentDateTo.Enabled = true;
            //    txtDocumentNumberFrom.Text = "";
            //    txtDocumentNumberTo.Text = "";
            //    btnGetAllDebitDocumentDetails.Enabled = true;
            //    btnGetCreditDetails.Enabled = true;
            //    cmbCustomerType.Enabled = true;


            //}
        }

        #endregion

        protected void dsCurrencyID_Init_Credit(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyIDCR, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }
        protected void dsCurrencyID_Init_Debit(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyIDDR, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }
        protected void cmbDebitDocumentType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DebitDocumentType_Changed();
            Set_Focus_To_Next_Possible_Control(cmbDebitDocumentType);
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //statusChanged();
            //btnLanguage.Attributes.Remove("onclick");
            //btnLanguage_Top.Attributes.Remove("onclick");

        }

        //private void statusChanged()
        //{
        //    if ((bool)ViewState["ScreenInEditMode"] == true)
        //    {
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //        {
        //            pnlReversalInfo.Enabled = true;
        //            lblReversalDate.Font.Bold = true;
        //            //rqfvReversalDate.Enabled = true;
        //        }
        //        else
        //        {
        //            pnlReversalInfo.Enabled = false;
        //            lblReversalDate.Font.Bold = false;
        //            // rqfvReversalDate.Enabled = false;
        //        }
        //    }
        //    else
        //    {
        //        pnlReversalInfo.Enabled = true;
        //        lblReversalDate.Font.Bold = false;
        //        //rqfvReversalDate.Enabled = false;
        //    }
        //}
        #region Text Change

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((grdCreditDocumentInformation.Items.Count != 0) || (grdDebitDocumentInformation.Items.Count != 0))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

            }
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerName.Text = "";
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);

            }
            if (Convert.ToInt32(hdfDebitDocumentNumberFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDebitDocumentNumberFromID.Value) != 0)
            {
                hdfDebitDocumentNumberFromID.Value = "";
                hdfDebitDocumentNumberToReference.Value = "";
                txtDebitDocumentNumberFrom.Text = "";
                dtpDebitDocumentDateFrom.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDebitDocumentNumberFrom.ID, (sender as Control).ID, true);

                hdfDebitDocumentNumberToID.Value = "";
                hdfDebitDocumentNumberToReference.Value = "";
                txtDebitDocumentNumberTo.Text = "";
                dtpDebitDocumentDateTo.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDebitDocumentNumberTo.ID, (sender as Control).ID, true);

            }
            if (Convert.ToInt32(hdfDocumentNumberFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentNumberFromID.Value) != 0)
            {
                hdfDocumentNumberFromID.Value = "";
                hdfDocumentNumberToReference.Value = "";
                txtDocumentNumberFrom.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDocumentNumberFrom.ID, (sender as Control).ID, true);

                hdfDocumentNumberTo.Value = "";
                hdfDocumentNumberToReference.Value = "";
                txtDocumentNumberTo.Text = "";
                dtpDocumentDateTo.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDocumentNumberTo.ID, (sender as Control).ID, true);

            }
            ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((grdCreditDocumentInformation.Items.Count > 0) || (grdDebitDocumentInformation.Items.Count > 0))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerCode"] = true;
                return;
            }
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                cmbDocumentCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                hdfGeneralLedgerAccountID.Value = My_DataRow["GeneralLedgerAccountID"].ToString();
                if (My_DataRow["CurrencyID"].ToString() == "" || My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDocumentCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                else
                {
                    cmbDocumentCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                }

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    Set_Focus_To_Next_Possible_Control(txtCustomerCode);
                }
                ViewState["Remember_CustomerCode"] = txtCustomerCode.Text.ToString();
                currencyChange();
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {

                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomerName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
            txtCustomerName.Text = My_DataRow["CustomerName"].ToString();
            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
            if (txtCustomerName.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditDocumentType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);

            }
        }
        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            if ((grdCreditDocumentInformation.Items.Count > 0) || (grdDebitDocumentInformation.Items.Count > 0))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SalesPersonCode"] = true;
                return;
            }
            else if (hdfOrganizationUnitID.Value != "")
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, txtSalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );
                ViewState["ImageButtonClicked"] = false;
                hdfSalesPersonID.Value = My_DataRow["ID"].ToString();
                txtSalesPersonCode.Text = My_DataRow["Code"].ToString();
                txtSalesPerson.Text = My_DataRow["Description"].ToString();
                ViewState["Remember_SalesPersonCode"] = txtSalesPersonCode.Text.ToString();
                if (hdfSalesPersonID.Value != "")
                {
                    Set_Focus_To_Next_Possible_Control(txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
            }
            else
            {

                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }


        protected void txtDebitDocumentNumberFrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfCustomerID.Value == ""))
                {

                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }
                else if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text == "")
                {

                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }

                else
                {
                    if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, txtDebitDocumentNumberFrom.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitNote_WOI)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, txtDebitDocumentNumberFrom.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDebitDocumentNumberFrom.Text, Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 0, 0, BL_Common.Common.Enum_SituationID.Twelve);
                    }
                    //else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased)))
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDebitDocumentNumberFrom.Text, Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    //}
                    //else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased)))
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDebitDocumentNumberFrom.Text, Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    //}
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDebitDocumentNumberFrom.Text, 0, 0, "", 0, BL_Common.Common.Enum_SituationID.None);

                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, 0, txtDebitDocumentNumberFrom.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, 0);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)))
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtDebitDocumentNumberFrom.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtDebitDocumentNumberFrom.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 12);
                    }

                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument)))
                    {
                        //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtDebitDocumentNumberFrom.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtDebitDocumentNumberFrom.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 0);
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, txtDebitDocumentNumberFrom.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtDebitDocumentNumberFrom.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 0);

                    }

                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtDebitDocumentNumberFrom.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtDebitDocumentNumberFrom.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Twelve, Convert.ToInt32(hdfCustomerID.Value));
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDebitDocumentNumberFrom.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 2, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDebitDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDebitDocumentNumberFrom.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 4, BL_Common.Common.Enum_SituationID.None);
                    }
                    hdfDebitDocumentNumberFromID.Value = My_DataRow["ID"].ToString();

                    if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)))
                    {
                        txtDebitDocumentNumberFrom.Text = My_DataRow["Code"].ToString();
                    }
                    else
                    {
                        txtDebitDocumentNumberFrom.Text = My_DataRow["TransactionNumber"].ToString();
                    }

                    if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                    {
                        dtpDebitDocumentDateFrom.SelectedDate = null;
                    }
                    else
                    {
                        dtpDebitDocumentDateFrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                    }
                    if (My_DataRow["ID"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }

            }
            else
            {

                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtDebitDocumentNumberTo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfCustomerID.Value == ""))
                {

                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }
                else if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text == "")
                {

                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }

                else
                {
                    if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, txtDebitDocumentNumberTo.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitNote_WOI)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, txtDebitDocumentNumberTo.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDebitDocumentNumberTo.Text, Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 0, 0, BL_Common.Common.Enum_SituationID.Five);
                    }
                    //else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased)))
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDebitDocumentNumberTo.Text, Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    //}
                    //else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased)))
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDebitDocumentNumberTo.Text, Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    //}
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDebitDocumentNumberTo.Text, 0, 0, "", 0, BL_Common.Common.Enum_SituationID.None);

                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, 0, txtDebitDocumentNumberTo.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, 0);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)))
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtDebitDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtDebitDocumentNumberTo.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 0);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtDebitDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtDebitDocumentNumberTo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Six, Convert.ToInt32(hdfCustomerID.Value));
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDebitDocumentNumberTo.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 2, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDebitDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDebitDocumentNumberTo.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 4, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument)))
                    {
                        //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtDebitDocumentNumberFrom.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberFrom.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtDebitDocumentNumberFrom.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 0);
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, txtDebitDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDebitDocumentNumberTo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtDebitDocumentNumberTo.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 0);
                    }
                    hdfDebitDocumentNumberToID.Value = My_DataRow["ID"].ToString();
                    if (Convert.ToInt16(cmbDebitDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)))
                    {
                        txtDebitDocumentNumberTo.Text = My_DataRow["Code"].ToString();
                    }
                    else
                    {
                        txtDebitDocumentNumberTo.Text = My_DataRow["TransactionNumber"].ToString();
                    }

                    if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                    {
                        dtpDebitDocumentDateTo.SelectedDate = null;
                    }
                    else
                    {
                        dtpDebitDocumentDateTo.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                    }
                    if (My_DataRow["ID"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }

            }
            else
            {

                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtDocumentNumberFrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfCustomerID.Value == ""))
                {

                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }
                else if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text == "")
                {

                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }
                else
                {
                    if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtDocumentNumberFrom.Text.Trim(), Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                    }
                    else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtDocumentNumberFrom.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDocumentNumberFrom.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 2, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDocumentNumberFrom.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), false, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDocumentNumberFrom.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 3, BL_Common.Common.Enum_SituationID.None);
                    }
                    //else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment)))
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDocumentNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDocumentNumberFrom.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 4, BL_Common.Common.Enum_SituationID.None);
                    //}
                    hdfDocumentNumberFromID.Value = My_DataRow["ID"].ToString();
                    txtDocumentNumberFrom.Text = My_DataRow["TransactionNumber"].ToString();

                    if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                    {
                        dtpDocumentDateFrom.SelectedDate = null;
                    }
                    else
                    {
                        dtpDocumentDateFrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                    }
                    if (My_DataRow["ID"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtDocumentNumberTo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {

                if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfCustomerID.Value == ""))
                {

                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }
                else if (cmbCustomerType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text == "")
                {

                    ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }
                else
                {
                    if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtDocumentNumberTo.Text.Trim(), Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                    }
                    else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDocumentNumberTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtDocumentNumberTo.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDocumentNumberTo.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 2, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDocumentNumberTo.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), false, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDocumentNumberTo.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 3, BL_Common.Common.Enum_SituationID.None);
                    }
                    //else if (Convert.ToInt16(cmbCreditDocumentType.SelectedValue) == Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment)))
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtDocumentNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumberTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtDocumentNumberTo.Text, Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 4, BL_Common.Common.Enum_SituationID.None);
                    //}
                    hdfDocumentNumberTo.Value = My_DataRow["ID"].ToString();
                    txtDocumentNumberTo.Text = My_DataRow["TransactionNumber"].ToString();
                    if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                    {
                        dtpDocumentDateTo.SelectedDate = null;
                    }
                    else
                    {
                        dtpDocumentDateTo.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                    }
                    if (My_DataRow["ID"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
            }
            else
            {

                ajxmngr.Alert((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Reverse, 0, txtReversalNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Ten);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.RoleTypeID, objLogin_Information.LoginUserID, 0, 0, 0, 0, 0, txtReversalNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Ten);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfAdjustmentVoucherID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                txtAdjustmentVoucherNumber.Text = "";
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher + "," + 0 + ")");

                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtAdjustmentVoucherNumber.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "CUSTOMER ADJUSTMENT VOUCHER DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.CustomerAdjustmentVoucher;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    {
                        // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTCustomerAdjustmentVoucher);
                    }

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, hlnkHelp);

                    // ViewState["Set_Edit_Row_Debit"] = true;
                    // ViewState["Set_Edit_Row_Credit"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["CustomerAdjustmentVoucherID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ConfirmationPostBack"] = false;


                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["ConfirmationPostBack_CustomerType"] = false;
                    ViewState["ConfirmationPostBack_CustomerCode"] = false;
                    ViewState["ConfirmationPostBack_SalesPersonCode"] = false;
                    ViewState["ConfirmationPostBack_CustomerName"] = false;

                    ViewState["Remember_OU"] = "";
                    ViewState["Remember_CustomerType"] = "";
                    ViewState["Remember_CustomerCode"] = "";
                    ViewState["Remember_SalesPersonCode"] = "";
                    ViewState["Remember_CustomerName"] = "";
                    ViewState["ProperRefAccordingToCurrency"] = true;

                    ViewState["RecordToBeDeleted"] = false;

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Default_Value_In_Controls();
                    Set_Control_Value_AsPerLoginRoleType();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet_Credit(Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), 0);
                    Set_Grid_Value_From_DataSet_Debit(Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), 0);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDebitDocumentInformation, null);
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtAdjustmentVoucherNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    Page_Locking_Setup();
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

        private int Insert_Record(bool varFromAuthorized, out int varCustomerAdjustmentVoucherID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            string varTransactionnumberout = "";
            varCustomerAdjustmentVoucherID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.RM_ACC_TCustomerAdjustmentVoucher_Insert(
                            BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
                            objLogin_Information.LoginCompanyID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            objLogin_Information.LoginReferenceID,
                            objLogin_Information.LoginLanguageID,
                            1,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                            txtAdjustmentVoucherNumber.Text.Trim(),
                            Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt16(cmbCreditDocumentType.SelectedValue),
                            txtReversalNumber.Text.Trim(),
                            Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                            Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            txtCustomerName.Text.Trim(), Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                            Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue),
                             Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim()),
                            txtRemarks.Text.Trim(), txtReversalRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet), (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet).Copy()),
                            out varTransactionnumberout);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["CustomerAdjustmentVoucherNo"] = varTransactionnumberout;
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record
        private int Update_Record(bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_Account.RM_ACC_TCustomerAdjustmentVoucher_Update(
                        BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
                        Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]),
                        Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginLanguageID, txtAdjustmentVoucherNumber.Text.Trim(),
                        Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToInt16(cmbCreditDocumentType.SelectedValue),
                        Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        txtCustomerName.Text.Trim(), Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue),
                         Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim()),
                        txtRemarks.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, Convert.ToBoolean(ViewState["RecordToBeDeleted"]),
                        (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet), (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet).Copy())
                        );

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
                        Set_Control_Value_From_DataSet((ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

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

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        //#region Cancel_Record

        //protected void Cancel_Record()
        //{

        //    objWS_Account = new WS_DentaSoft.WS_Account();
        //    DataSet Sql_MyDataSet = new DataSet();
        //    Sql_MyDataSet = (ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet);

        //    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        if (Update_Into_DataSet() == true)
        //        {
        //            Set_Control_Value_From_DataSet(ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet, pvarDataSet_RowCounter);
        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        }
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //}

        //#endregion

        //#region Authorize_Record

        //protected void Authorize_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, 0, false, 0, null) == 0)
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

        //protected void Reverse_Record()
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;

        //    //varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Reversal, 0, Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpReversalDate.SelectedDate))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, null, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblAdjustmentVoucherNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //}

        //#endregion
        //#region Reverse_Record

        //protected void Reverse_Record(object sender)
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCustomerAdjustmentVoucher_Reversal, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCustomerAdjustmentVoucher_Reversal, 0, Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        //        txtReversalNumber.Text = varOutputReversalTransactionNumber;
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        if (Update_Into_DataSet())
        //        {
        //            Set_Operation_Button();
        //        }
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblAdjustmentVoucherNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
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


        //#region Hold_Record

        //protected void Hold_Record()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldFailed)]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //}

        //#endregion

        //#region Release_Record

        //protected void Release_Record()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleasedSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleaseFailed)]["Description"].ToString());

        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //}

        //#endregion



        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TCustomer_adjustment_voucher.rpt"));
            if (objWS_Report.Customer_Adjustment_Voucher(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerAdjustmentVoucherID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerAdjustmentVoucherID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet_Credit() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (Update_Into_Detail_DataSet_Debit() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            int varCustomerAdjustmentVoucherID = 0;
                            int varError_Number = 0;
                            //switch (Convert.ToByte(cmbStatus.SelectedValue))
                            //{
                            //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            //{
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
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
                                varError_Number = Insert_Record(true, out varCustomerAdjustmentVoucherID);
                            }
                            //}
                            // break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            //    {
                            //        Update_Record(true);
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
                            //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            //    {
                            //        Reverse_Record(sender);
                            //    }
                            //    break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            //    {
                            //        Cancel_Record();
                            //    }
                            //    break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Hold:
                            //    {
                            //        Hold_Record();
                            //    }
                            //    break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Release:
                            //    {
                            //        Release_Record();
                            //    }
                            //    break;
                            // }
                        }
                    }
                }
            }
        }

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        if ((Update_Into_Detail_DataSet_Credit() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
        //        {
        //            if (Update_Into_Detail_DataSet_Debit() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {

        //                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //                {
        //                    int varError_Number = 0;
        //                    int varCustomerAdjustmentVoucherID = 0;
        //                    //switch (Convert.ToByte(cmbStatus.SelectedValue))
        //                    //{
        //                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                            if ((bool)ViewState["ScreenInEditMode"] == true)
        //                            {
        //                                varError_Number = Update_Record(true);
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
        //                                varError_Number = Insert_Record(true, out varCustomerAdjustmentVoucherID);
        //                                if (varError_Number == 0)
        //                                {
        //                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
        //                                }
        //                                else
        //                                {
        //                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
        //                                }
        //                            }
        //                            //break;
        //                    //}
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
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.RM_ACC_TCustomerAdjustmentVoucher_Search(
                        BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginCompanyID,
                        objLogin_Information.LoginPurchaseOrganizationID,
                        objLogin_Information.LoginRoleTypeID,
                        objLogin_Information.LoginUserID,
                        0,
                        objLogin_Information.LoginReferenceID,
                        0,
                        0,
                        0,
                        txtAdjustmentVoucherNumber.Text.Trim(),
                        objLogin_Information.NullDate,
                        "",
                        objLogin_Information.NullDate,
                        txtReversalNumber.Text,
                        objLogin_Information.NullDate,
                        0, 0, "", 0,
                        0,
                        "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);

                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.RM_ACC_TCustomerAdjustmentVoucher_Search(
                        BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginCompanyID,
                        objLogin_Information.LoginPurchaseOrganizationID,
                        objLogin_Information.LoginRoleTypeID,
                        objLogin_Information.LoginUserID,
                        0,
                        objLogin_Information.LoginReferenceID,
                        0,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtAdjustmentVoucherNumber.Text.Trim(),
                        Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        txtReversalNumber.Text.Trim(),
                        Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                        Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        txtCustomerName.Text.Trim(), Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue),
                        txtRemarks.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = Sql_MyDataSet;
                    Session["RM_Acc_TCutomerAdjustmentVoucher_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();
                    //cmbInvoiceCategory.Enabled = true;

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());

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
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_Acc_TCutomerAdjustmentVoucher_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();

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

                Set_Control_Value_From_DataSet((ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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

                Set_Control_Value_From_DataSet((ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Sql_MyDataSet = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                    Set_Control_Value_From_DataSet((ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #region Grid Events

        protected void grdDebitDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDebitDocumentInformation.DataSource = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"];
            }
        }

        protected void grdDebitDocumentInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row_Debit"]) == true)
            {
                for (int i = 0; i < grdDebitDocumentInformation.Items.Count; i++)
                {
                    grdDebitDocumentInformation.Items[i].Edit = true;
                }
                grdDebitDocumentInformation.Rebind();
                //SetSelectColumnForAttributes_Debit();
                //txtCalculateDebitAmount(source, e);
                ViewState["Set_Edit_Row_Debit"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdDebitDocumentInformation,
            pconst_grdDebitDocumentInformation_RefDocDate,
            pconst_grdDebitDocumentInformation_DocumentAmount,
            pconst_grdDebitDocumentInformation_ExchangeRate,
            pconst_grdDebitDocumentInformation_Amount,
            pconst_grdDebitDocumentInformation_BaseAmount,
            pconst_grdDebitDocumentInformation_BalanceAmount,
            pconst_grdDebitDocumentInformation_CreationDate,
            pconst_grdDebitDocumentInformation_ModificationDate);
        }

        private void SetSelectColumnForAttributes_Debit()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet;
            for (int i = 0; i < grdDebitDocumentInformation.Items.Count; i++)
            {
                (grdDebitDocumentInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Select]);
            }
            // CheckChanged();
        }

        private void SetSelectColumnForAttributes_Credit()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet;
            for (int i = 0; i < grdCreditDocumentInformation.Items.Count; i++)
            {
                (grdCreditDocumentInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Select]);
            }
            // CheckChanged();
        }

        protected void grdDebitDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdDebitDocumentInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;
                // ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_Amount].Controls[0] as TextBox).AutoPostBack = true;
                // ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_Amount].Controls[0] as TextBox).TextChanged += new EventHandler(txtDebitAmount_TextChanged);
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, BL_Common.Common.Enum_Operators.Multiply, (item[pconst_grdDebitDocumentInformation_Amount].Controls[0] as TextBox), (item[pconst_grdDebitDocumentInformation_ExchangeRate].Controls[0] as TextBox), (item[pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_ExchangeRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_Amount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as TextBox));

            }
        }

        protected void grdDebitDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDebitDocumentInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDebitDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //(grdDebitDocumentInformation.Items[pconst_grdDebitDocumentInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;   
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                // ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_ExchangeRate].Controls[0] as TextBox).Enabled = false; ;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_DocumentAmount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_DocumentAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_BalanceAmount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_BalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                // ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                // ((e.Item as GridEditableItem)[pconst_grdDebitDocumentInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdDebitDocumentInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdDebitDocumentInformation_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdDebitDocumentInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, true, Session, item, true, pconst_grdDebitDocumentInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdDebitDocumentInformation_ExchangeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);
                txtCalculateDebitAmount(sender, e);

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdDebitDocumentInformation,
                //pconst_grdDebitDocumentInformation_RefDocDate,
                //pconst_grdDebitDocumentInformation_DocumentAmount,
                //pconst_grdDebitDocumentInformation_ExchangeRate,
                //pconst_grdDebitDocumentInformation_Amount,
                //pconst_grdDebitDocumentInformation_BaseAmount,
                //pconst_grdDebitDocumentInformation_BalanceAmount,
                //pconst_grdDebitDocumentInformation_CreationDate,
                //pconst_grdDebitDocumentInformation_ModificationDate);
            }
        }

        protected void grdDebitDocumentInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdDebitDocumentInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["CustomerAdjustmentVoucherDetailID"] = (grdDebitDocumentInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDebitDocumentInformation_CustomerAdjustmentVoucherDetailID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                ViewState["CustomerAdjustmentVoucherDetailID"] = grdDebitDocumentInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDebitDocumentInformation_CustomerAdjustmentVoucherDetailID].Text;
            }

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            //ViewState["AdjustmentSelected"] = (sender as CheckBox).Checked;
            txtCalculateDebitAmount(sender, e);
        }

        protected void grdDebitDocumentInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdDebitDocumentInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                            //ViewState["AdjustmentSelected"] = true;
                        }
                        //dataItem.Selected = true;
                    }
                }

            }
            else
            {
                foreach (GridDataItem dataItem in grdDebitDocumentInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        //ViewState["AdjustmentSelected"] = false ;
                    }
                }

            }
            txtCalculateDebitAmount(sender, e);
        }

        protected void txtDebitAmount_TextChanged(GridEditableItem varGridEditableItem)
        {
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdDebitDocumentInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdDebitDocumentInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdDebitDocumentInformation_Amount].Controls[0] as TextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as TextBox;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbCurrency.SelectedValue = (varGridEditableItem[pconst_grdDebitDocumentInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue;
            if (txtAmount.Text != "")
            {
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                }
                else
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim()))).ToString();
                CalculateDebitAmount();
                // (varGridEditableItem[pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())).ToString();
            }
        }

        protected void txtCalculateDebitAmount(object sender, EventArgs e)
        {
            CalculateDebitAmount();
        }

        protected void CalculateDebitAmount()
        {
            Update_Into_Detail_DataSet_Debit();
            decimal varTotalAmount = 0;
            decimal varTotalBaseAmount = 0;

            foreach (DataRow row in (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows)
            {
                if (Convert.ToBoolean(row["Select"]) == true)
                {
                    //varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdDebitDocumentInformation_BaseAmount]);
                    //varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row[pconst_grdDebitDocumentInformation_TotalBaseAmount]);

                    varTotalAmount = varTotalAmount + Convert.ToDecimal(row["Amount"]);
                    varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row["Amount"]);
                }
            }

            if (grdDebitDocumentInformation.Columns[pconst_grdDebitDocumentInformation_ColIndex_Amount].UniqueName == pconst_grdDebitDocumentInformation_Amount)
            {
                ViewState["DebitTotalAmount"] = varTotalAmount;
            }
            if (grdDebitDocumentInformation.Columns[pconst_grdDebitDocumentInformation_ColIndex_BaseAmount].UniqueName == pconst_grdDebitDocumentInformation_BaseAmount)
            {
                txtDebitAmountAdjusted.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalBaseAmount.ToString());
            }
            //grdDebitDocumentInformation.Rebind();
        }

        //protected void grdDebitDocumentInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        //{
        //    decimal varTotalAmount = 0;
        //    decimal varTotalBaseAmount = 0;

        //    foreach (DataRow row in (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Debit].Rows)
        //    {
        //        if (Convert.ToBoolean(row[pconst_grdDebitDocumentInformation_Select]) == true)
        //        {
        //            varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdDebitDocumentInformation_BaseAmount]);
        //            varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row[pconst_grdDebitDocumentInformation_TotalBaseAmount]);
        //        }
        //    }

        //    if (e.Column.UniqueName == pconst_grdDebitDocumentInformation_Amount)
        //    {
        //        e.Result = varTotalAmount;
        //        ViewState["DebitTotalAmount"] = varTotalAmount;
        //    }
        //    if (e.Column.UniqueName == pconst_grdDebitDocumentInformation_BaseAmount)
        //    {
        //        e.Result = varTotalBaseAmount;
        //        txtDebitAmountAdjusted.Text = varTotalBaseAmount.ToString();
        //    }
        //}

        protected void grdCreditDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCreditDocumentInformation.DataSource = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"];
            }
        }

        protected void grdCreditDocumentInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row_Credit"]) == true)
            {
                for (int i = 0; i < grdCreditDocumentInformation.Items.Count; i++)
                {
                    grdCreditDocumentInformation.Items[i].Edit = true;
                }
                grdCreditDocumentInformation.Rebind();
                // SetSelectColumnForAttributes_Credit();
                ViewState["Set_Edit_Row_Credit"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdCreditDocumentInformation,
            pconst_grdCreditDocumentInformation_RefDocDate,
            pconst_grdCreditDocumentInformation_DocumentAmount,
            pconst_grdCreditDocumentInformation_ExchangeRate,
            pconst_grdCreditDocumentInformation_Amount,
            pconst_grdCreditDocumentInformation_BaseAmount,
            pconst_grdCreditDocumentInformation_BalanceAmount,
            pconst_grdCreditDocumentInformation_CreationDate,
            pconst_grdCreditDocumentInformation_ModificationDate);
        }

        protected void grdCreditDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCreditDocumentInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                //((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_Amount].Controls[0] as TextBox).AutoPostBack = true;
                // ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_Amount].Controls[0] as TextBox).TextChanged += new EventHandler(txtCreditAmount_TextChanged);
                // BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, BL_Common.Common.Enum_Operators.Multiply, (item[pconst_grdCreditDocumentInformation_Amount].Controls[0] as TextBox), (item[pconst_grdCreditDocumentInformation_ExchangeRate].Controls[0] as TextBox), (item[pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as TextBox));

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_ExchangeRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_Amount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as TextBox));

            }
        }

        protected void grdCreditDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCreditDocumentInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCreditDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //(grdCreditDocumentInformation.Items[pconst_grdCreditDocumentInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;   
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_ExchangeRate].Controls[0] as TextBox).Enabled = false; ;
                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_DocumentAmount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_DocumentAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_BalanceAmount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_BalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                // ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                // ((e.Item as GridEditableItem)[pconst_grdCreditDocumentInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //if ((item[pconst_grdCreditDocumentInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdCreditDocumentInformation_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdCreditDocumentInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, true, Session, item, true, pconst_grdCreditDocumentInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdCreditDocumentInformation_ExchangeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);
                txtCalculateCreditAmount(sender, e);

                // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdCreditDocumentInformation,
                //pconst_grdCreditDocumentInformation_RefDocDate,
                //pconst_grdCreditDocumentInformation_DocumentAmount,
                //pconst_grdCreditDocumentInformation_ExchangeRate,
                //pconst_grdCreditDocumentInformation_Amount,
                //pconst_grdCreditDocumentInformation_BaseAmount,
                //pconst_grdCreditDocumentInformation_BalanceAmount,
                //pconst_grdCreditDocumentInformation_CreationDate,
                //pconst_grdCreditDocumentInformation_ModificationDate);
            }
        }

        protected void grdCreditDocumentInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdCreditDocumentInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["CustomerAdjustmentVoucherDetailID"] = (grdCreditDocumentInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdCreditDocumentInformation_CustomerAdjustmentVoucherDetailID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                ViewState["CustomerAdjustmentVoucherDetailID"] = grdCreditDocumentInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdCreditDocumentInformation_CustomerAdjustmentVoucherDetailID].Text;
            }

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            // ViewState["AdjustmentSelected_Credit"] = (sender as CheckBox).Checked;
            txtCalculateCreditAmount(sender, e);

        }

        protected void grdCreditDocumentInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCreditDocumentInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                            // ViewState["AdjustmentSelected_Credit"] = true;
                        }
                        //dataItem.Selected = true;
                    }

                }

            }
            else
            {
                foreach (GridDataItem dataItem in grdCreditDocumentInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        // ViewState["AdjustmentSelected_Credit"] = false;
                    }
                }

            }
            txtCalculateCreditAmount(sender, e);
        }

        protected void txtCalculateCreditAmount(object sender, EventArgs e)
        {
            CalculateCreditAmount();

        }
        protected void CalculateCreditAmount()
        {
            Update_Into_Detail_DataSet_Credit();
            decimal varTotalAmount = 0;
            decimal varTotalBaseAmount = 0;

            foreach (DataRow row in (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows)
            {
                if (Convert.ToBoolean(row["Select"]) == true)
                {
                    //varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdCreditDocumentInformation_BaseAmount]);
                    //varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row[pconst_grdCreditDocumentInformation_TotalBaseAmount]);
                    varTotalAmount = varTotalAmount + Convert.ToDecimal(row["Amount"]);
                    varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row["Amount"]);
                }
            }

            if (grdCreditDocumentInformation.Columns[pconst_grdCreditDocumentInformation_ColIndex_Amount].UniqueName == pconst_grdCreditDocumentInformation_Amount)
            {
                ViewState["CreditTotalAmount"] = varTotalAmount;
            }

            if (grdCreditDocumentInformation.Columns[pconst_grdDebitDocumentInformation_ColIndex_BaseAmount].UniqueName == pconst_grdCreditDocumentInformation_BaseAmount)
            {
                txtCreditAmountAdjusted.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalBaseAmount.ToString());
            }
        }

        protected void txtCreditAmount_TextChanged(GridEditableItem varGridEditableItem)
        {
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdCreditDocumentInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdCreditDocumentInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdCreditDocumentInformation_Amount].Controls[0] as TextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as TextBox;
            cmbCurrency.SelectedValue = (varGridEditableItem[pconst_grdCreditDocumentInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (txtAmount.Text != "")
            {
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                }
                else
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpAdjustmentVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAdjustmentVoucherDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim()))).ToString();
                CalculateCreditAmount();

                //(varGridEditableItem[pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())).ToString();
            }

        }

        //protected void grdCreditDocumentInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        //{
        //    decimal varTotalAmount = 0;
        //    decimal varTotalBaseAmount = 0;

        //    foreach (DataRow row in (Session["RM_Acc_TCutomerAdjustmentVoucherDetail"] as DataSet).Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucherDetail_Credit].Rows)
        //    {
        //        if (Convert.ToBoolean(row[pconst_grdCreditDocumentInformation_Select]) == true)
        //        {
        //            varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdCreditDocumentInformation_BaseAmount]);
        //            varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row[pconst_grdCreditDocumentInformation_TotalBaseAmount]);
        //        }
        //    }

        //    if (e.Column.UniqueName == pconst_grdCreditDocumentInformation_Amount)
        //    {
        //        e.Result = varTotalAmount;
        //        ViewState["CreditTotalAmount"] = varTotalAmount;
        //    }

        //    if (e.Column.UniqueName == pconst_grdCreditDocumentInformation_BaseAmount)
        //    {
        //        e.Result = varTotalBaseAmount;
        //        txtCreditAmountAdjusted.Text = varTotalBaseAmount.ToString();
        //    }
        //}


        #region Update_Into_Detail_DataSet_Credit //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Credit()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                for (int i = 0; i < grdCreditDocumentInformation.Items.Count; i++)
                {
                    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Select] = (grdCreditDocumentInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    //(ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Amount.Remove(pconst_grdCreditDocumentInformation_Amount.IndexOf("#"))] = Convert.ToDecimal((grdCreditDocumentInformation.Items[i][pconst_grdCreditDocumentInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdCreditDocumentInformation.Items[i][pconst_grdCreditDocumentInformation_Amount].Controls[0] as TextBox).Text));
                    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i][pconst_grdCreditDocumentInformation_Amount.Remove(pconst_grdCreditDocumentInformation_Amount.IndexOf("#"))] = Convert.ToDecimal((grdCreditDocumentInformation.Items[i][pconst_grdCreditDocumentInformation_Amount].Controls[0] as TextBox).Text);
                    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet).Tables[0].Rows[i][pconst_grdCreditDocumentInformation_BaseAmount] = Convert.ToDecimal((grdCreditDocumentInformation.Items[i][pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdCreditDocumentInformation.Items[i][pconst_grdCreditDocumentInformation_BaseAmount].Controls[0] as TextBox).Text));
                }
                ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] = (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Credit"] as DataSet);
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

        #region Update_Into_Detail_DataSet_Debit //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Debit()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                for (int i = 0; i < grdDebitDocumentInformation.Items.Count; i++)
                {
                    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Select] = (grdDebitDocumentInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Amount.Remove(pconst_grdDebitDocumentInformation_Amount.IndexOf("#"))] = Convert.ToDecimal((grdDebitDocumentInformation.Items[i][pconst_grdDebitDocumentInformation_Amount].Controls[0] as TextBox).Text);

                    //(ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i][pconst_grdDebitDocumentInformation_Amount.Remove(pconst_grdDebitDocumentInformation_Amount.IndexOf("#"))] = Convert.ToDecimal((grdDebitDocumentInformation.Items[i][pconst_grdDebitDocumentInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdDebitDocumentInformation.Items[i][pconst_grdDebitDocumentInformation_Amount].Controls[0] as TextBox).Text));

                    (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet).Tables[0].Rows[i][pconst_grdDebitDocumentInformation_BaseAmount] = Convert.ToDecimal((grdDebitDocumentInformation.Items[i][pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdDebitDocumentInformation.Items[i][pconst_grdDebitDocumentInformation_BaseAmount].Controls[0] as TextBox).Text));

                }
                ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] = (ViewState["RM_Acc_TCutomerAdjustmentVoucherDetail_Debit"] as DataSet);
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
        #endregion

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }
        #endregion


        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher), (ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        if (varSearchComponent[1] == grdCreditDocumentInformation.ID)
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCreditDocumentInformation_Row"];
                            if (e1 != null)
                            {
                                txtCreditAmount_TextChanged((e1.Item as GridEditableItem));
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdCreditDocumentInformation.ID, false);
                            }
                        }
                        if (varSearchComponent[1] == grdDebitDocumentInformation.ID)
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDebitDocumentInformation_Row"];
                            if (e1 != null)
                            {
                                txtDebitAmount_TextChanged((e1.Item as GridEditableItem));
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdDebitDocumentInformation.ID, false);
                            }
                        }
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtAdjustmentVoucherNumber.Text = ViewState["CustomerAdjustmentVoucherNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerAdjustmentVoucherNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerAdjustmentVoucherNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerAdjustmentVoucherNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerAdjustmentVoucherNo"];
                                }
                            }
                            ViewState["CustomerAdjustmentVoucherNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetAllDebitDocumentDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetCreditDetails.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                Set_Grid_Value_From_DataSet_Debit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                Set_Grid_Value_From_DataSet_Credit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["Remember_OU"].ToString();
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCustomerType.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetAllDebitDocumentDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetCreditDetails.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                Set_Grid_Value_From_DataSet_Debit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                Set_Grid_Value_From_DataSet_Credit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                cmbCustomerType_SelectedIndexChanged(sender, e);
                                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            else
                            {
                                cmbCustomerType.SelectedValue = ViewState["Remember_CustomerType"].ToString();
                            }
                            ViewState["ConfirmationPostBack_CustomerType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerCode"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetAllDebitDocumentDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetCreditDetails.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                Set_Grid_Value_From_DataSet_Debit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                Set_Grid_Value_From_DataSet_Credit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                txtCustomerCode_TextChanged(sender, e);
                                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            else
                            {
                                txtCustomerCode.Text = ViewState["Remember_CustomerCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_CustomerCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        // region for salesperson
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SalesPersonCode"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSalesPersonCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetAllDebitDocumentDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetCreditDetails.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                Set_Grid_Value_From_DataSet_Debit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                Set_Grid_Value_From_DataSet_Credit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                txtSalesPersonCode_TextChanged(sender, e);
                                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            else
                            {
                                txtSalesPersonCode.Text = ViewState["Remember_SalesPersonCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_SalesPersonCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerName"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerName.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetAllDebitDocumentDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetCreditDetails.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                Set_Grid_Value_From_DataSet_Debit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                Set_Grid_Value_From_DataSet_Credit(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, 0, 0);
                                txtCustomerName_TextChanged(sender, e);
                                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            else
                            {
                                txtCustomerName.Text = ViewState["Remember_CustomerName"].ToString();
                            }
                            ViewState["ConfirmationPostBack_CustomerName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CurrencyChanged"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetAllDebitDocumentDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetCreditDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbDocumentCurrency.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtDebitAmountAdjusted.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCreditAmountAdjusted.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperRefAccordingToCurrency"] = false;
                                Set_Grid_Value_From_DataSet_Debit(0, objLogin_Information.LoginReferenceID, true, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(cmbDocumentCurrency.SelectedValue));
                                txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                Set_Grid_Value_From_DataSet_Credit(0, objLogin_Information.LoginReferenceID, true, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(cmbDocumentCurrency.SelectedValue));
                                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            //else
                            //{
                            //    Set_Grid_Value_From_DataSet_Debit(0, objLogin_Information.LoginReferenceID, false, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(ViewState["DocumentCurrencyID"]));
                            //    Set_Grid_Value_From_DataSet_Credit(0, objLogin_Information.LoginReferenceID, false, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(ViewState["DocumentCurrencyID"]));
                            //}
                            ViewState["ConfirmationPostBack_CurrencyChanged"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CurrencyChanged_Credit"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetCreditDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbDocumentCurrency.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCreditAmountAdjusted.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperRefAccordingToCurrency"] = false;
                                Set_Grid_Value_From_DataSet_Credit(0, objLogin_Information.LoginReferenceID, true, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(cmbDocumentCurrency.SelectedValue));
                                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            //else
                            //{
                            //    Set_Grid_Value_From_DataSet_Credit(0, objLogin_Information.LoginReferenceID, false, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(ViewState["DocumentCurrencyID"]));
                            //}
                            ViewState["ConfirmationPostBack_CurrencyChanged_Credit"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CurrencyChanged_Debit"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetAllDebitDocumentDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbDocumentCurrency.ID, false);
                            // BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtDebitAmountAdjusted.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperRefAccordingToCurrency"] = false;
                                Set_Grid_Value_From_DataSet_Debit(0, objLogin_Information.LoginReferenceID, true, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(cmbDocumentCurrency.SelectedValue));
                                txtDebitAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            //else
                            //{
                            //    Set_Grid_Value_From_DataSet_Debit(0, objLogin_Information.LoginReferenceID, false, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(ViewState["DocumentCurrencyID"]));
                            //}
                            ViewState["ConfirmationPostBack_CurrencyChanged_Debit"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CreditDocumentType_Credit"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetCreditDetails.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCreditDocumentType.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCreditAmountAdjusted.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                ViewState["ProperRefAccordingToCredit"] = false;
                                Set_Grid_Value_From_DataSet_Credit(0, objLogin_Information.LoginReferenceID, true, (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(cmbDocumentCurrency.SelectedValue));
                                txtCreditAmountAdjusted.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            else
                            {
                                cmbCreditDocumentType.SelectedValue = ViewState["Remember_CreditDocumenttype"].ToString();
                                ViewState["ProperRefAccordingToCredit"] = true;
                            }
                            CreditDocumentType_Changed();
                            ViewState["ConfirmationPostBack_CreditDocumentType_Credit"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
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
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                ViewState["Remember_OU"] = txtOrganizationUnitCode.Text.ToString();
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";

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
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(cmbDocumentCurrency);
                                                varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_35, varSearchComponent.Length);
                                                ViewState["Remember_CustomerCode"] = txtCustomerCode.Text.ToString();

                                                if (Convert.ToByte(cmbDocumentCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentCurrency.SelectedValue) == 0)
                                                {
                                                    cmbDocumentCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                                }

                                                currencyChange();
                                                if (hdfCustomerID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Possible_Control(txtCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }

                                            }
                                            if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtCustomerName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                ViewState["Remember_CustomerName"] = txtCustomerName.Text.ToString();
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
                                                ViewState["Remember_SalesPersonCode"] = txtSalesPersonCode.Text.ToString();
                                                if (hdfSalesPersonID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Possible_Control(txtSalesPersonCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher:
                                        {
                                            if (varSearchComponent[2].ToString() == txtAdjustmentVoucherNumber.ID.ToString())
                                            {
                                                //varControlArrayList.Add(hdfAdjustmentVoucherID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtAdjustmentVoucherNumber);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtAdjustmentVoucherNumber.Text.Trim() != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                                                }
                                            }

                                            //if (varSearchComponent[2].ToString() == txtAdjustmentVoucherNumber.ID.ToString())
                                            //{
                                            //    varControlArrayList.Add(hdfAdjustmentVoucherID);
                                            //    varControlArrayList.Add(hdfAdjustmentVoucherID);
                                            //    varControlArrayList.Add(txtReversalNumber);
                                            //    varControlArrayList.Add(dtpReversalDate);

                                            //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            //    if (hdfAdjustmentVoucherID.Value != "")
                                            //    {
                                            //        ViewState["Search_From_TextChange"] = true;
                                            //        btnSearch_Click(sender, e);
                                            //    }
                                            //    else
                                            //    {
                                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
                                            //    }
                                            //}
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_14, varSearchComponent.Length);
                                                if (txtDocumentNumberFrom.Text != "")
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
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDocumentNumberTo);
                                                varControlArrayList.Add(dtpDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_14, varSearchComponent.Length);
                                                if (txtDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDocumentNumberFrom.Text != "")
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
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDocumentNumberTo);
                                                varControlArrayList.Add(dtpDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDebitDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtDebitDocumentNumberTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);
                                                varControlArrayList.Add(dtpDebitDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDebitDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberFrom.Text != "")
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
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);
                                                varControlArrayList.Add(dtpDebitDocumentDateTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtDocumentNumberFrom.Text != "")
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
                                                varControlArrayList.Add(txtDocumentNumberTo);
                                                varControlArrayList.Add(dtpDocumentDateTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDebitDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberFrom.Text != "")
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
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);
                                                varControlArrayList.Add(dtpDebitDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (txtDocumentNumberFrom.Text != "")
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
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDocumentNumberTo);
                                                varControlArrayList.Add(dtpDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (txtDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetCreditDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDebitDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberFrom.Text != "")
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
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);
                                                varControlArrayList.Add(dtpDebitDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {
                                                //varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDebitDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberFrom.Text != "")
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
                                                //varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);
                                                varControlArrayList.Add(dtpDebitDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerDebitCreditNote:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);
                                                varControlArrayList.Add(dtpDebitDocumentDateFrom);


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_10, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberFrom.Text != "")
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
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);
                                                varControlArrayList.Add(dtpDebitDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_10, varSearchComponent.Length);
                                                if (txtDebitDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDebitDocumentNumberFromID);
                                                varControlArrayList.Add(hdfDebitDocumentNumberFromReferenceID);
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (txtDebitDocumentNumberFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtDebitDocumentNumberTo.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfDebitDocumentNumberToID);
                                                varControlArrayList.Add(hdfDebitDocumentNumberToReference);
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (txtDebitDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfDebitDocumentNumberFromID);
                                                varControlArrayList.Add(hdfDebitDocumentNumberFromReferenceID);
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtDebitDocumentNumberFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtDebitDocumentNumberTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDebitDocumentNumberToID);
                                                varControlArrayList.Add(hdfDebitDocumentNumberToReference);
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtDebitDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfDebitDocumentNumberFromID);
                                                varControlArrayList.Add(hdfDebitDocumentNumberFromReferenceID);
                                                varControlArrayList.Add(txtDebitDocumentNumberFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtDebitDocumentNumberFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtDebitDocumentNumberTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDebitDocumentNumberToID);
                                                varControlArrayList.Add(hdfDebitDocumentNumberToReference);
                                                varControlArrayList.Add(txtDebitDocumentNumberTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtDebitDocumentNumberTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetAllDebitDocumentDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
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
        }

        //protected void btnrdwinClose_Click1(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    ArrayList varControlArrayList = new ArrayList();

        //    if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
        //    {
        //    string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
        //        if (varSearchComponent.Length > 1)
        //        {
        //            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
        //            {
        //                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
        //                    {
        //                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher);
        //                        hdfSoftwareSubComponentID.Value = "";
        //                        return;
        //                    }
        //                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSearchComponent:
        //                    {
        //                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
        //                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
        //                        {
        //                            switch (Convert.ToInt16(varSearchComponent[1]))
        //                            {
        //                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit:
        //                                    {
        //                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfOrganizationUnitID);
        //                                            varControlArrayList.Add(txtOrganizationUnitCode);
        //                                            varControlArrayList.Add(txtOrganizationUnit);
        //                                            varControlArrayList.Add(hdfOUCalendarStartingDate);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfOrganizationUnitID.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
        //                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //                                                {
        //                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //                                                    Set_Numbering_System_ViewState();
        //                                                }
        //                                            }
        //                                            else
        //                                            {
        //                                                cmbNumberingSystem.Items.Clear();
        //                                                txtNumberingSystem.Text = "";

        //                                            }
        //                                        }
        //                                    }
        //                                    break;

        //                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
        //                                    {
        //                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfCustomerID);
        //                                            varControlArrayList.Add(txtCustomerCode);
        //                                            varControlArrayList.Add(txtCustomerDescription);
        //                                            varControlArrayList.Add(cmbDebitDocumentCurrency);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
        //                                            if (hdfCustomerID.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitDocumentCurrency);
        //                                            }
        //                                        }

        //                                    }
        //                                    break;

        //                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher:
        //                                    {
        //                                        if (varSearchComponent[2].ToString() == txtAdjustmentVoucherNumber.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfAdjustmentVoucherID);
        //                                            varControlArrayList.Add(txtAdjustmentVoucherNumber);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
        //                                            if (hdfAdjustmentVoucherID.Value != "")
        //                                            {
        //                                                ViewState["Search_From_TextChange"] = true;
        //                                                btnSearch_Click(sender, e);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
        //                                            }
        //                                        }

        //                                        if (varSearchComponent[2].ToString() == txtAdjustmentVoucherNumber.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfAdjustmentVoucherID);
        //                                            varControlArrayList.Add(hdfAdjustmentVoucherID);
        //                                            varControlArrayList.Add(txtReversalNumber);
        //                                            varControlArrayList.Add(dtpReversalDate);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
        //                                            if (hdfAdjustmentVoucherID.Value != "")
        //                                            {
        //                                                ViewState["Search_From_TextChange"] = true;
        //                                                btnSearch_Click(sender, e);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentVoucherNumber);
        //                                            }
        //                                        }
        //                                    }
        //                                    break;

        //                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance:
        //                                    { 
        //                                        if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfDebitDocumentNumberFromID);
        //                                            varControlArrayList.Add(hdfDebitDocumentNumberFromReferenceID);
        //                                            varControlArrayList.Add(txtDebitDocumentNumberFrom);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfDocumentNumberFromID.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
        //                                            }
        //                                        }
        //                                        else if (varSearchComponent[2].ToString() == txtDebitDocumentNumberTo.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfDebitDocumentNumberToID);
        //                                            varControlArrayList.Add(hdfDebitDocumentNumberToReference);
        //                                            varControlArrayList.Add(txtDebitDocumentNumberTo);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfDocumentNumberTo.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
        //                                            }
        //                                        }
        //                                    }
        //                                    break;
        //                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerDebitCreditNote:
        //                                    {
        //                                        if (varSearchComponent[2].ToString() == txtDebitDocumentNumberFrom.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfDebitDocumentNumberFromID);
        //                                            varControlArrayList.Add(hdfDebitDocumentNumberFromReferenceID);
        //                                            varControlArrayList.Add(txtDebitDocumentNumberFrom);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfDocumentNumberFromID.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberFrom);
        //                                            }
        //                                        }
        //                                        else if (varSearchComponent[2].ToString() == txtDebitDocumentNumberTo.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfDebitDocumentNumberToID);
        //                                            varControlArrayList.Add(hdfDebitDocumentNumberToReference);
        //                                            varControlArrayList.Add(txtDebitDocumentNumberTo);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfDocumentNumberTo.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitDocumentNumberTo);
        //                                            }
        //                                        }
        //                                        else if (varSearchComponent[2].ToString() == txtDocumentNumberFrom.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfDocumentNumberFromID);
        //                                            varControlArrayList.Add(hdfDocumentNumberFromReference);
        //                                            varControlArrayList.Add(txtDocumentNumberFrom);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfDocumentNumberFromID.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
        //                                            }
        //                                        }
        //                                        else if (varSearchComponent[2].ToString() == txtDocumentNumberTo.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfDocumentNumberTo);
        //                                            varControlArrayList.Add(hdfDocumentNumberToReference);
        //                                            varControlArrayList.Add(txtDocumentNumberTo);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfDocumentNumberTo.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
        //                                            }
        //                                        }
        //                                    }
        //                                    break;
        //                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerDirectInvoice:
        //                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerDebitCreditNote:
        //                                    {
        //                                        if (varSearchComponent[2].ToString() == txtDocumentNumberFrom.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfDocumentNumberFromID);
        //                                            varControlArrayList.Add(hdfDocumentNumberFromReference);
        //                                            varControlArrayList.Add(txtDocumentNumberFrom);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfDocumentNumberFromID.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberFrom);
        //                                            }
        //                                        }
        //                                        else if (varSearchComponent[2].ToString() == txtDocumentNumberTo.ID.ToString())
        //                                        {
        //                                            varControlArrayList.Add(hdfDocumentNumberTo);
        //                                            varControlArrayList.Add(hdfDocumentNumberToReference);
        //                                            varControlArrayList.Add(txtDocumentNumberTo);

        //                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                            if (hdfDocumentNumberTo.Value != "")
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocumentCurrency);
        //                                            }
        //                                            else
        //                                            {
        //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumberTo);
        //                                            }
        //                                        }
        //                                    }
        //                                    break;
        //                            }
        //                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
        //                            hdfSoftwareSubComponentID.Value = "";
        //                        }

        //                    }
        //                    break;
        //            }

        //        }


        //    }

        //}

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }



        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            //Set_Calendar_Property(sender, varSelectedDate);
        //            Set_Focus_To_Next_Possible_Control((sender as TextBox));
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calAdjustmentVoucherDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceAdjustmentVoucherDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calAdjustmentVoucherDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Possible_Control(dtpAdjustmentVoucherDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Possible_Control(dtpEntryDate);
        //}

        //protected void calDebitDocumentDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDebitDocumentDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDebitDocumentDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Possible_Control(dtpDebitDocumentDateFrom);
        //}
        //protected void calDebitDocumentDateTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDebitDocumentDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDebitDocumentDateTo.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Possible_Control(dtpDebitDocumentDateTo);
        //}

        //protected void calDocumentDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDocumentDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDocumentDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Possible_Control(dtpDocumentDateFrom);
        //}

        //protected void calDocumentDateTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDocumentDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDocumentDateTo.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Possible_Control(dtpDocumentDateTo);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Possible_Control(dtpReversalDate);
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpAdjustmentVoucherDate.ID)
        //    {
        //        calAdjustmentVoucherDate.VisibleDate = varDate;
        //        calAdjustmentVoucherDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpDocumentDateFrom.ID)
        //    {
        //        calDocumentDateFrom.VisibleDate = varDate;
        //        calDocumentDateFrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpDocumentDateTo.ID)
        //    {
        //        calDocumentDateTo.VisibleDate = varDate;
        //        calDocumentDateTo.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpDebitDocumentDateFrom.ID)
        //    {
        //        calDebitDocumentDateFrom.VisibleDate = varDate;
        //        calDebitDocumentDateFrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpDebitDocumentDateTo.ID)
        //    {
        //        calDebitDocumentDateTo.VisibleDate = varDate;
        //        calDebitDocumentDateTo.SelectedDate = varDate;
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
           int  varOrganizationunitID = 0;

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
            varCurrencyID = Convert.ToByte(cmbDocumentCurrency.SelectedValue);
            varChartofaccountID = Convert.ToInt32(objLogin_Information.LoginCompanyChartOfAccountID.ToString());
            varCompanyID = Convert.ToInt32(objLogin_Information.LoginCompanyID.ToString());
            varOrganizationunitID = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
            WS_DentaSoft.WS_Reports objWS_Report;
            objWS_Report = new WS_DentaSoft.WS_Reports();


            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement.rpt"));
            if (objWS_Report.Ledger_Statement_Detail_Account_Activity_New(Session, this, myReportDocument,
            varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness,
            varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID,
            varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate,
            varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName,
            varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText,varOrderBy,varShowRemarksParticular, varOrganizationunitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnOpenGL);
                return;
            }

        }

        #region Delete_From_DataSet
        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter].Delete();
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
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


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
                Sql_MyDataSet = (DataSet)ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"];
                try
                {
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows.Count;

                    int varDeletedSupplierAdvanceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["CustomerAdjustmentVoucherID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_Acc_TCutomerAdjustmentVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.RM_ACC_TCustomerAdjustmentVoucher_Delete(varDeletedSupplierAdvanceID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["RM_Acc_TCutomerAdjustmentVoucher_DataSet"] = Sql_MyDataSet;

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


        protected void dtpAdjustmentVoucherDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //Check for Lock setup
          
            Page_Locking_Setup();
            //
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (dtpAdjustmentVoucherDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher), Convert.ToInt32(objLogin_Information.LoginUserID), dtpAdjustmentVoucherDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpAdjustmentVoucherDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAdjustmentVoucherDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["RM_Acc_TCutomerAdjustmentVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

    }
}