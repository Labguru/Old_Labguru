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
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TSupplierDebitCreditNoteWOInvoice : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices = 0;
        const byte pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        int pvarDataSet_RowCounter;

        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Edit = "Edit";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete = "Delete";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierDebitCreditNoteWOInvDetailID = "SupplierDebitCreditNoteWOInvDetailID";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ReferenceID = "ReferenceID";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierDebitCreditNoteWOInvID = "SupplierDebitCreditNoteWOInvID";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID = "OnetimeRegularID#";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegular = "OnetimeRegular";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierID = "SupplierID";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierIDComp = "SupplierID#";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode = "SupplierCode";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier = "Supplier";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierName = "SupplierName";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNameComp = "SupplierName#";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierName1 = "SupplierName1";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency = "AllowOtherCurrency";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Currency = "Currency";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount = "Amount#";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate = "ExchangeRate#";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount = "BaseAmount";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID = "PurposeUserDefineTypeID";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode = "PurposeUserDefineTypeCode@";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType = "PurposeUserDefineType$$";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeID = "SupplierNoteTypeUserDefineTypeID";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode = "SupplierNoteTypeUserDefineTypeCode@";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType = "SupplierNoteTypeUserDefineType$$";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteNumber = "SupplierNoteNumber";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteNumber1 = "SupplierNoteNumber1";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate = "SupplierNoteDate";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark = "Remark";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark1 = "Remark1";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Createdby = "Createdby";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ModificationDate = "ModificationDate";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate_TextBoxID = "txtSupplierNoteDate";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate_CalendarID = "calSupplierNoteDate";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategoryID = "PurchaseCategoryID";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategorycode = "PurchaseCategorycode";
        const string pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory = "PurchaseCategory";
        //========================================================================================================================

        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierDebitCreditNoteWOInvDetailID = 2;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierDebitCreditNoteWOInvID = 4;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_OnetimeRegularID = 5;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_OnetimeRegular = 6;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID = 7;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierCode = 8;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Supplier = 9;        //
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategoryID = 10;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategorycode = 11;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategory = 12;        //
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName = 13;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName1 = 14;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccountID = 15;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccountCode = 16;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccount = 17;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_AllowOtherCurrency = 18;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_CurrencyID = 19;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Currency = 20;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Amount = 21;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_ExchangeRate = 22;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_BaseAmount = 23;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineTypeID = 24;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineTypeCode = 25;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineType = 26;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteTypeUserDefineTypeID = 27;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteTypeUserDefineTypeCode = 28;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteTypeUserDefineType = 29;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteNumber = 30;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteNumber1 = 31;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteDate = 32;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Remark = 33;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Remark1 = 34;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Createdby = 35;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_CreationDate = 36;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_ModifyBy = 37;
        const int pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_ModificationDate = 38;




        //For TCD

        const string pconst_grdInvoiceTCD_Edit = "Edit";
        const string pconst_grdInvoiceTCD_Delete = "Delete";
        const string pconst_grdInvoiceTCD_TCDID = "TCDID#";
        const string pconst_grdInvoiceTCD_GroupTCDID = "GroupTCDID";
        const string pconst_grdInvoiceTCD_TCDCode = "TCDCode@";
        const string pconst_grdInvoiceTCD_TCD = "TCD$";
        const string pconst_grdInvoiceTCD_TCDType = "TCDType";
        const string pconst_grdInvoiceTCD_HasEffectOnNetRate = "HasEffectOnNetRate";
        const string pconst_grdInvoiceTCD_Percentage = "Percentage";
        const string pconst_grdInvoiceTCD_Amount = "Amount";
        const string pconst_grdInvoiceTCD_SupplierID = "SupplierID";
        const string pconst_grdInvoiceTCD_SupplierCode = "SupplierCode";
        const string pconst_grdInvoiceTCD_Supplier = "Supplier";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdInvoiceTCD_CommonGroupTCDDetailID = "CommonGroupTCDDetailID";
        const string pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdInvoiceTCD_ModuleID = "ModuleID";
        const string pconst_grdInvoiceTCD_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdInvoiceTCD_Fixed = "Fixed";
        const string pconst_grdInvoiceTCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdInvoiceTCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdInvoiceTCD_TCDLevelID = "TCDLevelID";
        const string pconst_grdInvoiceTCD_SerialNo = "SerialNo";
        const string pconst_grdInvoiceTCD_Remark = "Remark";
        const string pconst_grdInvoiceTCD_TCDAppliedOnID = "TCDAppliedOnID";
        const string pconst_grdInvoiceTCD_TCDAccountRuleID = "TCDAccountRuleID";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_SupplierIsMandatory = "SupplierIsMandatory";
        const string pconst_grdInvoiceTCD_Value = "Value";
        const string pconst_grdInvoiceTCD_SlabBased = "SlabBased";
        //For TCD
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingSystem.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationunit.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSupplierDebitCreditNoteWOInvno.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvSupplierDebitCreditNoteWOInvdate.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvNoteType.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvPurchaseTypeGroup.ErrorMessage = "Please Provide Purchase Type Group Code.";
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet) == null ? null : (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet) == null ? null : (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                // BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        //#region Text changed code

        //protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        //{
        //    if (txtRecord_Top.Text != "")
        //    {
        //        txtRecord.Text = txtRecord_Top.Text;
        //    }
        //    else
        //    {
        //        txtRecord_Top.Text = "";
        //    }
        //}

        //protected void txtRecord_TextChanged(object sender, EventArgs e)
        //{
        //    if (txtRecord.Text != "")
        //    {
        //        txtRecord_Top.Text = txtRecord.Text;
        //    }
        //    else
        //    {
        //        txtRecord.Text = "";
        //    }
        //}

        //#endregion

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
                ViewState["SupplierDebitCreditNoteWOInvID"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteWOInvID"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["OrganizationUnitID"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();


                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState(false);

                txtSupplierDebitCreditNoteWOInvoiceno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpSupplierDebitCreditNoteWOInvdate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionDate"]);

                //<<rupesh
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();
                //>>

                //Set_Calendar_Property(txtSupplierDebitCreditNoteWOInvdate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"]);

                //Set_Calendar_Property(txtReferenceEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"]));

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                hdfPurchaseTypeGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["PurchaseCategoryID"].ToString();
                txtPurchaseTypeGroupcode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["PurchaseCategoryCode"].ToString();
                txtPurchaseTypeGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["PurchaseCategory"].ToString();

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() == "")
                {
                    dtpReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                cmbNoteType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["SupplierCreditDebitSoftwareSubComponentID"].ToString();
                cmbNoteType.Enabled = false;

                btnAccountEffect.Visible = true;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), false);
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]));
                Sql_MyDataSet_Detail = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"];

                if (hdfPurchaseTypeGroupID.Value == "0" && hdfPurchaseTypeGroupID.Value == "")
                {
                    txtPurchaseTypeGroupcode.ReadOnly = false;
                    imgbtnPurchaseTypeGroup.Enabled = true;
                }
                else
                {
                    txtPurchaseTypeGroupcode.ReadOnly = true;
                    imgbtnPurchaseTypeGroup.Enabled = false;
                }
                ActivateRelatedButtons();
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["BaseAmount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"].ToString();
                txtDiscount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["DiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();


                //if (Sql_MyDataSet_Detail.Tables[0].Rows.Count > 0)
                //{
                //    decimal varCreditSum = 0, varDebitSum = 0;
                //    for (int i = 0; i < Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows.Count; i++)
                //    {
                //        if (Convert.ToByte(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCredit]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                //        {
                //            varCreditSum = varCreditSum + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount]);
                //        }
                //        if (Convert.ToByte(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCredit]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                //        {
                //            varDebitSum = varDebitSum + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount]);
                //        }
                //    }
                //    txtDebitBaseamount.Text = varDebitSum.ToString();
                //    txtCreditbaseamount.Text = varCreditSum.ToString();
                //}

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                //txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows.Count.ToString());
                //lblRecord_Top.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows.Count.ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierDebitCreditNoteWOInvoiceno);
                //statusChanged();
                ActivateRelatedButtons();
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["PurchaseCategoryID"] = hdfPurchaseTypeGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["PurchaseCategoryCode"] = txtPurchaseTypeGroupcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["PurchaseCategory"] = txtPurchaseTypeGroup.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtSupplierDebitCreditNoteWOInvoiceno.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["BaseAmount"] = txtGrossAmount.Text.Trim() == "" ? "0" : txtGrossAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"] = txtTCDAmount.Text.Trim() == "" ? "0" : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["DiscountAmount"] = txtDiscount.Text == "" ? "0" : txtDiscount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? "0" : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] = Sql_MyDataSet;
                //Set_Reversal_Information();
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;


                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //cmbNoteType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage);
            cmbNoteType.SelectedValue = "12108";
            ViewState["NoteType"] = cmbNoteType.SelectedValue;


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
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                cmbNoteType.Enabled = true;
                cmbNoteType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtNumberingTypeDescription.Text = "";
                txtSupplierDebitCreditNoteWOInvoiceno.Text = "";
                hdfSupplierDebitCreditNoteWOInvID.Value = "";
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";

                dtpReferenceEntryDate.SelectedDate = null;
                dtpSupplierDebitCreditNoteWOInvdate.SelectedDate = null;

                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                ViewState["AuthorizationBy"] = 0;
                ViewState["AuthorizationDate"] = null;
                ViewState["SupplierDebitCreditNoteWOInvID"] = 0;
                ViewState["SupplierDebitCreditNoteTCDID"] = 0;

                //$$$ If code generation setting is automatic.
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["Detail_Info_Changed"] = false;
                lblSupplierDebitCreditNoteWOInvNo.Font.Bold = true;
                rqfvSupplierDebitCreditNoteWOInvno.Enabled = true;
                //*** Screen wise changes

                ViewState["grdSupplierDebitCreditNoteWOInvDetailInformation_ItemsCount"] = 0;

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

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
                lblStatusSet.Text = "";
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtGrossAmount.Text = "";
                txtNetAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtNetAmount.Text = "";
                btnAccountEffect.Visible = false;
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
                    rqfvSupplierDebitCreditNoteWOInvno.Enabled = false;
                }
                else
                {
                    rqfvSupplierDebitCreditNoteWOInvno.Enabled = true;
                }

                //Set_Calendar_Property(txtSupplierDebitCreditNoteWOInvdate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReferenceEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

                cmbNumberingSystem.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";
                hdfPurchaseTypeGroupID.Value = "";
                txtPurchaseTypeGroupcode.Text = "";
                txtPurchaseTypeGroup.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                //lblRecord_Top.Text = "";
                //txtRecord_Top.Text = "";
                txtPurchaseTypeGroupcode.ReadOnly = false;
                imgbtnPurchaseTypeGroup.Enabled = true;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] = null;

                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["SupplierDebitCreditNoteWOInvID"] = 0;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                // statusChanged();
                ActivateRelatedButtons();
                Session["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataAdapter"] = null;
                ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), false);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]));
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varReferenceID,
                int varSupplierDebitCreditNoteWOInvID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdSupplierDebitCreditNoteWOInvDetailInformation);
                if (varSupplierDebitCreditNoteWOInvID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSupplierDebitCreditNoteWOInvDetailInformation);
                    ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varSupplierDebitCreditNoteWOInvID == 0 && varFromClearScreen == false)
                {
                    (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail_Original"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter

                    //==CHANGE
                    SQL_MyDataSet_Detail_Information = objWS_Account.PM_ACC_TSupplierDebitCreditNoteWOInvoice_Search_Detail_Information(objLogin_Information.LoginOrganizationUnitID, 0, varReferenceID, varSupplierDebitCreditNoteWOInvID);

                    ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$ Check Privileges
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //$$ Check Privileges

                //Date Validations
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblSupplierDebitCreditNoteWOInvdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierDebitCreditNoteWOInvdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReferenceEntryDate, lblSupplierDebitCreditNoteWOInvdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //Date Validations

                //$$ Reversal date Validation
                /////Reversal info.... 
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //    if (dtpReversalDate.SelectedDate == null)
                //    {
                //        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    DataSet Sql_MyDataSet = new DataSet();
                //    Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"];

                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblSupplierDebitCreditNoteWOInvdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    byte varReturnVal_Rev = 0;

                //    varReturnVal_Rev = objWS_Account.Check_PM_acc_tsupplierdebitcreditnotewoinv(Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                //    switch (varReturnVal_Rev)
                //    {
                //        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                //            {
                //                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //    }

                //}
                //$$ Reversal date Validation

                //$$ Grid Validation
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSupplierDebitCreditNoteWOInvDetailInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Grid Validation

                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0], pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Check Grid For Sufficient Row

                //Repeated Row Validation
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdSupplierDebitCreditNoteWOInvDetailInformation, (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //$$ DebitCredit Validation

                //decimal vatDebit = 0;
                //decimal varCredit = 0;
                //decimal varTotalDebitCredit = 0;
                //vatDebit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCredit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete, false));
                //varCredit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCredit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete, false));
                //varTotalDebitCredit = vatDebit - varCredit;

                //if (varTotalDebitCredit != 0)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //$$ DebitCredit Validation

                // <<<<<<<<<<<cost center related validations

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete]) == false)
                //    {
                //        int varSupplierDebitCreditNoteWOInvDetailID;
                //        decimal varAmount;
                //        varSupplierDebitCreditNoteWOInvDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierDebitCreditNoteWOInvDetailID]);
                //        varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount.Remove(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount.Length - 1)]);

                //        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet).Tables.Contains(i.ToString()) == false)
                //        {
                //            WS_MetaCube.WS_General objWS_General = new WS_MetaCube.WS_General();
                //            SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv), Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varSupplierDebitCreditNoteWOInvDetailID);

                //            if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                //            {
                //                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCreditID, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount.Remove(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount.Length - 1), pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CostCenter, true);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            }
                //        }
                //        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet).Tables.Contains(i.ToString()) == true)
                //        {
                //            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCreditID, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount.Remove(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount.Length - 1), pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //            {
                //                BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount, true);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //    }
                //}

                //>>>>>>>>>>>>>>>>>>>>>>>
                //Repeated Row Validation

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                //{
                DataSet My_SQLDataSet = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet);

                //For Supplier Deactivate
                byte varReturnValue = 0;
                for (int i = 0; i < My_SQLDataSet.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    {
                        if (Convert.ToByte(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["OnetimeRegularID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                        {
                            varReturnValue = objWS_Common.Saving_Validation_For_Supplier
                                (BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv,
                                Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierID"].ToString()),
                                objLogin_Information.LoginCompanyID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                      //  Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["PurchaseCategoryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["PurchaseCategoryID"].ToString())
                        //  if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory), Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                        // Convert.ToInt32(objLogin_Information.LoginReferenceID), 0, 0, 0, 0, Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()), 0,
                        //Convert.ToDateTime(dtpSupplierDebitCreditNoteWOInvdate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                        //Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        //{
                        //    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + (txtPurchaseTypeGroupcode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPurchaseTypeGroupcode.Text));
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategorycode, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                       // }


                        if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpSupplierDebitCreditNoteWOInvdate.SelectedDate), Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()),
                            Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                        objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                        ))
                        {
                            ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtPurchaseTypeGroupcode.Text);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    //// For Suppiler 30/08/2017
                    if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                    Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierID"].ToString()),
                    objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToDateTime(dtpSupplierDebitCreditNoteWOInvdate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                    0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                varReturnValue = objWS_Account.PM_ACC_TSupplierDebitCreditNoteWOInvoice_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value));

                //$$ Organization Unit Deactivate validation ***
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
                //$$ Organization Unit Deactivate validation ***

                //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***
                //$$ Account Invalid User & Account Not Allowed Validation ***
                if (grdSupplierDebitCreditNoteWOInvDetailInformation.Items.Count > 0)
                {
                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;
                    varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv,
                        (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail], true,
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString())), 0,
                        Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0,
                        0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    //For Supplier Deactivate

                    // GL, Purpose and Supplier Note Type Checking
                    for (int i = 0; i < My_SQLDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        {
                            if (My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierNoteDate"] != null
                                && Convert.ToString(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierNoteDate"]) != "")
                            {
                                if (Convert.ToDateTime(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierNoteDate"]).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString())).Date)
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                            varReturnValue = objWS_Account.PM_ACC_TSupplierDebitCreditNoteWOInvoice_SavingValidationsDetail(Convert.ToByte(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["OnetimeRegularID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["OnetimeRegularID"].ToString()),
                            Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierID"].ToString()),
                            Convert.ToDateTime(dtpSupplierDebitCreditNoteWOInvdate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString()))),
                            objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["GeneralLedgerAccountID"].ToString()),
                            objLogin_Information.LoginCompanyID,
                            Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["PurposeUserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["PurposeUserDefineTypeID"].ToString()),
                            Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierNoteTypeUserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["SupplierNoteTypeUserDefineTypeID"].ToString()),
                            Convert.ToByte(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                // break;
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());

                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                // break;
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, i, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                            }
                        }
                    }
                    // GL, Purpose and Supplier Note Type Checking
                }
                //if ((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count > 0)
                //{
                //    for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete]) == false &&
                //            BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                //            Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0,
                //            objLogin_Information.LocalCurrencyID
                //            //Convert.ToInt32(cmbCurrency.SelectedValue)
                //            , 0,
                //            Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                //        {
                //            ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCD"]);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }

                //    }
                //}
                if ((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete]) == false &&
                           //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                           Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                            BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                            Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0,
                            objLogin_Information.LocalCurrencyID
                            //Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString())// Convert.ToInt32(cmbCurrency.SelectedValue)
                            , 0,
                            Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase,
                            Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.TDS ? (byte)BL_Common.Common.Enum_DebitCredit.Credit : (byte)BL_Common.Common.Enum_DebitCredit.Debit,
                            // (byte)BL_Common.Common.Enum_DebitCredit.Debit,
                            Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCD"]);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierDebitCreditNoteWOInvoiceno);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }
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

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSupplierDebitCreditNoteWOInvoiceno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierDebitCreditNoteWOInvoiceno);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierDebitCreditNoteWOInvdate);
                }
            }
            else if (sender == txtSupplierDebitCreditNoteWOInvoiceno)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSupplierDebitCreditNoteWOInvoiceno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierDebitCreditNoteWOInvoiceno);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierDebitCreditNoteWOInvdate);
                }
            }
            else if (sender == dtpSupplierDebitCreditNoteWOInvdate)
            {
                if (dtpSupplierDebitCreditNoteWOInvdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierDebitCreditNoteWOInvdate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == dtpReferenceEntryDate)
            {
                if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               int varReferenceID,
               int varSupplierDebitCreditNoteWOInvID,
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varReferenceID, varSupplierDebitCreditNoteWOInvID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSupplierDebitCreditNoteWOInvDetailInformation.DataSource = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"];
                    grdSupplierDebitCreditNoteWOInvDetailInformation.VirtualItemCount = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdSupplierDebitCreditNoteWOInvDetailInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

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
                lblSupplierDebitCreditNoteWOInvNo.Font.Bold = true;
                lblSupplierDebitCreditNoteWOInvNo.Font.Italic = true;
                rqfvSupplierDebitCreditNoteWOInvno.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblSupplierDebitCreditNoteWOInvNo.Font.Bold = false;
                lblSupplierDebitCreditNoteWOInvNo.Font.Italic = false;
                rqfvSupplierDebitCreditNoteWOInvno.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, txtSupplierDebitCreditNoteWOInvoiceno, txtSupplierDebitCreditNoteWOInvoiceno.ID, imgbtnSupplierDebitCreditNoteWOInvno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv_Reversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode, txtPurchaseTypeGroupcode.ID, imgbtnPurchaseTypeGroup.ID, "", 0, "");
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv);
        }
        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpSupplierDebitCreditNoteWOInvdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpReferenceEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtSupplierDebitCreditNoteWOInvdate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtReferenceEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
        }
        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv + "," + 0 + ")");
                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtSupplierDebitCreditNoteWOInvoiceno.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "SUPPLIER DEBIT CREDIT NOTE WITHOUT INVOICE DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.SupplierDebitCreditNoteWithoutInvoice;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
        //    //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv + "," + Convert.ToInt32(ViewState["OrganizationUnitID"]) + ")");            
        //    lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + ")");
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierDebitCreditNoteWOInvDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows.Add(DataSet_Row);

                                ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdSupplierDebitCreditNoteWOInvDetailInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Edit] = true;
                                ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSupplierDebitCreditNoteWOInvDetailInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete].ToString()));
                    ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                }

                //txtDebitBaseamount.Text = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCredit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete, false)).ToString();
                //txtCreditbaseamount.Text = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCredit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete, false)).ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                if (varColumnUniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierIDComp)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNameComp)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNameComp, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate, false);
                }
                //if (varColumnUniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategoryID)
                //{
                //    ajxmngr.Alert("Please Provide Purchase Type ");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory, false);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters
                //==CHANGE
                varError_Number = objWS_Account.PM_ACC_TSupplierDebitCreditNoteWOInvoice_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteWOInvID"]),
                                        Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        txtSupplierDebitCreditNoteWOInvoiceno.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString())), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                                        txtRemark.Text, txtReversalRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, Convert.ToInt32(hdfPurchaseTypeGroupID.Value), (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet),
                                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet).Copy()),
                                        ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet).Copy()), (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text));

                varError_Number = 0;
                Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If update into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                    //Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                //if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                //}
                //else 
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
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
            string varSupplierDebitCreditNoteWOInvNo;
            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters
                //==CHANGE
                varSupplierDebitCreditNoteWOInvNo = "";
                varError_Number = objWS_Account.PM_ACC_TSupplierDebitCreditNoteWOInvoice_Insert(Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 1,
                    Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), txtSupplierDebitCreditNoteWOInvoiceno.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString())), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                    varFromAuthorized, Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? "0" : hdfPurchaseTypeGroupID.Value), (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet)), ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet).Copy()), out varSupplierDebitCreditNoteWOInvNo, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text));
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["SupplierDebitCreditNoteWOInvNo"] = varSupplierDebitCreditNoteWOInvNo;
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
                    //Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                //if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                //}
                //else 
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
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

        //#region Cancel_Record

        //protected void Cancel_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"]).Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }
        //}

        //#endregion

        //#region Reverse_Record

        //protected void Reverse_Record()
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv_Reversal, 0, Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"]).Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        ((DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"]).Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
        //        txtReversalNumber.Text = varOutputReversalTransactionNumber;
        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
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
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //}

        //#endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNoteType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.SupplierDebitCreditNote_NoteType, false, true);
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
        //        txtReversalDate.Text = "";
        //        txtReversalRemark.Text = "";
        //        pnlReversalInfo.Enabled = false;
        //    }
        //}

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv) + ",'" + ViewState["SupplierDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv) + ",'" + ViewState["SupplierDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv) + ",'" + ViewState["SupplierDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //        //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv) + ",'" + ViewState["SupplierDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //    }
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;

            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv) + ",'" + ViewState["SupplierDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true," + varSituationID + ")", true);
        }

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTSupplierDebitCreditNoteWOInvoices);


                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Remark1].Visible = false;
                        grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteNumber1].Visible = false;
                    }

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTSupplierDebitCreditNoteWOInvoices, 12175, 2, "Ar", "Metacube", "Common_i18N");

                    ViewState["OrganizationUnitID"] = 0;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SupplierDebitCreditNoteWOInvID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["AuthorizationBy"] = 0;
                    ViewState["SupplierDebitCreditNoteTCDID"] = 0;
                    ViewState["AuthorizationDate"] = null;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["grdSupplierDebitCreditNoteWOInvDetailInformation_ItemsCount"] = 0;
                    ViewState["Detail_Info_Changed"] = false;


                    ViewState["DefaultNumberingSystemValue"] = cmbNumberingSystem.SelectedValue;
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();

                    Set_Operation_Button();
                    //Set_Reversal_Information();
                    ActivateRelatedButtons();

                    //Grid New Code

                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["NoteType"] = cmbNoteType.SelectedValue;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), true);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]));
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtSupplierDebitCreditNoteWOInvoiceno.Text = Request["TransactionNumber"].ToString();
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
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        #region Operation Button


        //protected void btnPrint_Click(object sender, EventArgs e)
        //{
        //    objWS_Report = new WS_MetaCube.WS_Reports();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    ReportDocument myReportDocument = new ReportDocument();
        //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TJournal_voucher.rpt"));
        //    if (objWS_Report.Journal_Voucher(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        //        return;
        //    }
        //}


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TSupplier_Debit_Credit_Note_Without_Invoice.rpt"));
            if (objWS_Report.Supplier_Debit_Credit_Note_Without_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_General = new WS_DentaSoft.WS_General();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Page.IsValid)
            {
                int varError_Number = 0;

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                        btnCalculate_Click(null, null);
                        //switch (Convert.ToByte(cmbStatus.SelectedValue))
                        //{
                        // case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        //{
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
                            varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
                        }
                        //}
                        // break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        //    {
                        //        Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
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
                        //        Reverse_Record();
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                        //    {
                        //        Cancel_Record();
                        //    }
                        //    break;
                        //}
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
                //==CHANGE

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.PM_ACC_TSupplierDebitCreditNoteWOInvoice_Search(0, 0, 0, 0, 0, txtSupplierDebitCreditNoteWOInvoiceno.Text.Trim(), objLogin_Information.NullDate,
                    "", objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, "", "", 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.PM_ACC_TSupplierDebitCreditNoteWOInvoice_Search(0, 0, Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    0, txtSupplierDebitCreditNoteWOInvoiceno.Text.Trim(), Convert.ToDateTime(dtpSupplierDebitCreditNoteWOInvdate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString()))), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                    Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] = Sql_MyDataSet;
                    Session["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objLogin_Information = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            byte varReturnVal_Rev = 0; string varErrormessage = "";
            varErrormessage = objWS_Account.Check_PM_acc_tsupplierdebitcreditnotewoinv(Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            //switch (varReturnVal_Rev)
            //{
            //    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
            //        {
            //            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
            //            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //            return;
            //        }
            //}
            if (varErrormessage != "")
            {
                ajxmngr.Alert(varErrormessage);
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;

                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_Account = new WS_DentaSoft.WS_Account();
                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows.Count;

                    int varDeletedSupplierDebitCreditNoteWOInvID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[(int)ViewState["DataSet_RowCounter"]]["SupplierDebitCreditNoteWOInvID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.PM_ACC_TSupplierDebitCreditNoteWOInvoice_Delete(varDeletedSupplierDebitCreditNoteWOInvID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] = Sql_MyDataSet;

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
                            if (objLogin_Information.RoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        if (objLogin_Information.RoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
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
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    if (objLogin_Information.RoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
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
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows.Count)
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

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        btnCalculate_Click(null, null);
        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            int varError_Number = 0;

        //            switch (Convert.ToByte(cmbStatus.SelectedValue))
        //            {
        //                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                    if ((bool)ViewState["ScreenInEditMode"] == true)
        //                    {
        //                        varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
        //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //                        }
        //                    }
        //                    break;
        //            }
        //        }
        //    }
        //}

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

        #endregion

        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TSupplierDebitCreditNoteWOInvoices].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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

        protected void imgbtnSupplierDebitCreditNoteWOInvno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierDebitCreditNoteWOInvoiceno_textChanged(sender, e);
        }

        protected void txtSupplierDebitCreditNoteWOInvoiceno_textChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, txtSupplierDebitCreditNoteWOInvoiceno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierDebitCreditNoteWOInvoiceno.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, txtSupplierDebitCreditNoteWOInvoiceno.Text.Trim(), BL_Common.Common.Enum_SituationID.One);

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfSupplierDebitCreditNoteWOInvID.Value = My_DataRow["ID"].ToString();
                    txtSupplierDebitCreditNoteWOInvoiceno.Text = My_DataRow["TransactionNumber"].ToString();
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

        protected void imgbtnPurchaseTypeGroup_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseTypeGroupcode_TextChanged(sender, e);
        }

        protected void txtPurchaseTypeGroupcode_TextChanged(object sender, EventArgs e)
        {
            DataSet DataSet_Get_TCDPurchaseSale = new DataSet();
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtPurchaseTypeGroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseTypeGroupcode.ID, out My_DataRow, true, true);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseTypeGroupcode.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));
            hdfPurchaseTypeGroupID.Value = My_DataRow["ID"].ToString();
            txtPurchaseTypeGroupcode.Text = My_DataRow["Code"].ToString();
            txtPurchaseTypeGroup.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                DataSet_Get_TCDPurchaseSale = new BL_Common.Form_Common_Method().Get_TCDPurchaseSale(Convert.ToInt32(hdfPurchaseTypeGroupID.Value), 0, null);
                if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count > 0)
                {
                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                       Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                    for (int i = 0; i < DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count; i++)
                    {
                        if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count != 0)
                        {
                            ViewState["InvoiceTCDID"] = DataSet_Get_TCDPurchaseSale.Tables[0].Rows[i]["TCDID"].ToString();
                            ViewState["InvoiceTCDCode"] = DataSet_Get_TCDPurchaseSale.Tables[0].Rows[i]["TCDCode"].ToString();

                            AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                                Convert.ToString(ViewState["InvoiceTCDCode"]),
                                Convert.ToString(ViewState["PreviousTCDCode"]), 0);
                        }
                    }
                }
                else
                {
                    (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    txtTCDAmount.Text = "0.00";
                    txtDiscount.Text = "0.00";
                    txtNetAmount.Text = (
                                (
                                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                 Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                ) -
                                (

                                 Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                ).ToString();
                    grdInvoiceTCD.Rebind();

                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
            }
            else
            {
                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                                  Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
            }

        }

        private void AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(string TCDCode, string PreviousTCDCode, int AddOrRemove)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



            if (AddOrRemove == 0)
            {

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];

                if (TCDCode != "")
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD,
                    TCDCode, true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                    HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCDCode.ToString()), out My_DataRow);

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = true;
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete] = "True";
                            }
                        }
                        else
                        {
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                            }
                        }

                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToString(My_DataRow["Code"]) == Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]))
                        {
                            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete] = "False";
                            ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;

                            grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                            grdInvoiceTCD.DataBind();
                            return;
                        }
                    }

                    if (My_DataRow != null && My_DataRow["Code"].ToString() != "")
                    {
                        DataTable dt = SQL_MyDataSet_Detail_Information.Tables[0].Copy();
                        dt.Rows.Clear();
                        dt.Rows.Add();

                        BL_Common.Common.Get_InvoiceTCDDetailsOFPurchaseOrSaleType(dt, My_DataRow);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dt.Rows[0].ItemArray);
                            //OR //SQL_MyDataSet_Detail_Information.Tables[0].ImportRow(dt.Rows[0]);
                            ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;

                            grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                            grdInvoiceTCD.DataBind();
                        }

                    }
                }
                else //Remove PreviousTCDCode Exists
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete] = "True";
                                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];

                                grdInvoiceTCD.DataBind();
                            }
                        }
                        else
                        {
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];

                                grdInvoiceTCD.DataBind();
                            }

                        }

                    }
                }

            }
            else if (AddOrRemove == 1)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];

                if (SQL_MyDataSet_Detail_Information.Tables[0] != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == TCDCode
                                || Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete] = "True";
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            //if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == TCDCode)
                            //{
                            //    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                            //}
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Clear();
                        }
                    }
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;

                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    grdInvoiceTCD.DataBind();
                }
            }
        }


        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState(true);
        }

        //protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    Set_Reversal_Information();
        //    Set_Focus_To_Next_Control(sender as Control);
        //}

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //statusChanged();
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //btnLanguage.Attributes.Remove("onclick");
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

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {

            if (grdSupplierDebitCreditNoteWOInvDetailInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
                ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            ViewState["ConfirmationPostBack_OU"] = false;
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, txtReversalNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Ten);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfSupplierDebitCreditNoteWOInvID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();

                ViewState["Search_From_TextChange"] = true;

                txtSupplierDebitCreditNoteWOInvoiceno.Text = "";
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
        }

        #endregion

        #region GRID TEXT CHANGE

        protected void txtgrdPurchaseTypeGroupcode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            RadComboBox cmbOneTimeRegular = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (sender as TextBox).Text.ToString(), false, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

                ViewState["SearchComponentButtonClicked"] = false;

                (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategoryID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategorycode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategoryID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                }
            }
            else
            {
                (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategoryID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategorycode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            RadComboBox cmbOneTimeRegular = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if (hdfOrganizationUnitID.Value != "")
            {
                if ((cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    DataRow My_DataRow;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (sender as TextBox).Text.ToString(), false, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

                    ViewState["SearchComponentButtonClicked"] = false;

                    (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                    (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                    (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LocalCurrencyID : My_DataRow["CurrencyID"]);
                    //(varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? false : My_DataRow["AllowOtherCurrency"]);
                    //(varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());

                    currencyChange(varGridEditableItem);

                    if ((varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                    {
                        (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                    }
                    else
                    {
                        if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivate(Convert.ToInt32((varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text)) == true)
                        {
                            (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox).Text = "";


                            ajxmngr.Alert("Supplier is Deactivate");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                            return;
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox));
                    }

                }
                else
                {
                    (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox).Text = "";

                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                }
            }
            else
            {
                (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            Set_Supplier(varGridEditableItem);
        }
        protected void txtSupplierName_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (hdfOrganizationUnitID.Value != "")
            {

                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (sender as TextBox).Text.ToString(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

                (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox).Text = My_DataRow["SupplierName"].ToString();


                if ((varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                ViewState["SearchComponentButtonClicked"] = false;
            }
            else
            {
                (varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            Set_Supplier(varGridEditableItem);
        }

        protected void txtPurposeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()), out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None,);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype,(sender as TextBox).Text.ToString(),false,Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()),out My_DataRow,0,1,1);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()), out My_DataRow,
                   (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose,
                    1, 1, 0, (sender as TextBox).Text.ToString(), 0, 1,
                    BL_Common.Common.Enum_SituationID.One);

                ViewState["SearchComponentButtonClicked"] = false;

                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtSupplierNoteTypeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode.ToString()), out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()), out My_DataRow);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode.ToString()), out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType,
                    1, 1, 0, (sender as TextBox).Text.ToString(), 0, 1,
                    BL_Common.Common.Enum_SituationID.One);
                ViewState["SearchComponentButtonClicked"] = false;

                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteNumber].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }




        #endregion


        #region  grid information

        protected void grdSupplierDebitCreditNoteWOInvDetailInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSupplierDebitCreditNoteWOInvDetailInformation.DataSource = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"];
            }
        }

        protected void grdSupplierDebitCreditNoteWOInvDetailInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSupplierDebitCreditNoteWOInvDetailInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSupplierDebitCreditNoteWOInvDetailInformation, (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail], pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Edit, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete, i);
                    //for (int j = 0; j < (grdSupplierDebitCreditNoteWOInvDetailInformation.Items[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate].Controls.Count); j++)
                    //{
                    //    if ((grdSupplierDebitCreditNoteWOInvDetailInformation.Items[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate].Controls[j] is TextBox))
                    //    {
                    //        if ((grdSupplierDebitCreditNoteWOInvDetailInformation.Items[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdSupplierDebitCreditNoteWOInvDetailInformation.Items[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdSupplierDebitCreditNoteWOInvDetailInformation.Items[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }
                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdSupplierDebitCreditNoteWOInvDetailInformation, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CreationDate, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ModificationDate);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["SearchComponentButtonClicked"] = true;
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierDebitCreditNoteWOInv_Row"];
                if (varGridSearchComponent[2] != grdInvoiceTCD.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                    {
                        txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                    {
                        if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierCode].UniqueName.ToString()))
                        {
                            txtSupplierCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox), e);
                        }
                        else if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierName.ToString())
                            || Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName.ToString()))
                        {
                            txtSupplierName_TextChanged(((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox), e);
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                    {
                        if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineType].UniqueName.ToString()))
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                txtPurposeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox), e);
                            }
                            else
                            {
                                txtPurposeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox), e);
                            }
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                    {
                        if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteTypeUserDefineType].UniqueName.ToString()))
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                txtSupplierNoteTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox), e);
                            }
                            else
                            {
                                txtSupplierNoteTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox), e);
                            }
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup))
                    {
                        txtgrdPurchaseTypeGroupcode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox), e);
                    }
                }
            }
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] == grdInvoiceTCD.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void dsOneTimeRegularID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOneTimeRegularID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, (byte)objLogin_Information.LoginLanguageID, true);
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

        protected void grdSupplierDebitCreditNoteWOInvDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSupplierDebitCreditNoteWOInvDetailInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSupplierDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (grdSupplierDebitCreditNoteWOInvDetailInformation.MasterTableView.IsItemInserted == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
                }

                (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);

                Set_Supplier(item);

                if (Convert.ToInt32((item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                    (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                }

                if ((item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                {
                    (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                }

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (Convert.ToByte((item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox), (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark1].Controls[0] as TextBox));
                    }
                    else if (Convert.ToByte((item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierName].Controls[0] as TextBox), (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (Convert.ToByte((item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox), (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as TextBox));
                    }
                    else if (Convert.ToByte((item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSupplierDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox), (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as TextBox));
                    }
                }

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdSupplierDebitCreditNoteWOInvDetailInformation, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate_TextBoxID, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteDate_CalendarID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, item, grdSupplierDebitCreditNoteWOInvDetailInformation, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CreationDate, pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ModificationDate);
                ViewState["RowIndex"] = grdSupplierDebitCreditNoteWOInvDetailInformation.Items.Count;
            }

            //if (e.Item is GridCommandItem)
            //{
            //    Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //    hdfFixedColumnText1.Value = pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode + "," + pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        protected void grdSupplierDebitCreditNoteWOInvDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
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
                ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] = null;
                ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail_Original"] as DataSet).Copy();
                ViewState["TSupplierDebitCreditNoteWOInvoice_Detail_SerialNo"] = 0;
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

                    if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else if (cmbNoteType.SelectedValue == "" || cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                    }
                    else
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSupplierDebitCreditNoteWOInvDetailInformation, true) == false)
                        {
                            e.Canceled = true;
                        }
                    }
                    Check_For_Grid_New_Row(e);
                }
            }
        }

        protected void grdSupplierDebitCreditNoteWOInvDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSupplierDebitCreditNoteWOInv_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCurrency_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccountCode].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(OneTimeRegular);

                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Check_Currency);

                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplierCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_Supplier].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID);


                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdPurchaseTypeGroupcode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategory].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategory.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID);



                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox), HttpUtility.UrlEncode(grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPurposeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineType].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose);

                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplierNoteTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteTypeUserDefineType].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtPurposeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineType].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose);

                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplierNoteTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierNoteTypeUserDefineType].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSupplierDebitCreditNoteWOInvDetailInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType);
                }


                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox), (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox), (item[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox));

                //Set_Supplier(item);
            }
        }

        protected void cmbNoteType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdSupplierDebitCreditNoteWOInvDetailInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_NoteType"] = true;
                return;
            }
            ViewState["NoteType"] = cmbNoteType.SelectedValue;
            ViewState["ConfirmationPostBack_NoteType"] = false;
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox;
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
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpSupplierDebitCreditNoteWOInvdate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
        }

        protected void Check_Currency(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox;
            //RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadTextBox txtRemark = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as RadTextBox;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (txtAmount.Text != "")
            {
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())).ToString();
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
        }

        protected void OneTimeRegular(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            TextBox txtAmount = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadComboBox cmbOneTimeRegular = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;

            SetSupplierControl(sender, e);
            ViewState["SupplierType"] = cmbOneTimeRegular.SelectedValue;




            //RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

            //txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
            //if (txtAmount.Text != "")
            //{
            //    if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
            //    {
            //        (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (-1)).ToString();
            //        (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (-1)).ToString();
            //    }
            //    else if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
            //    {
            //        (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (1)).ToString();
            //        (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (1)).ToString();
            //    }
            //}
            //if ((varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled == true)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox);
            //}
            //else if ((varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly == false)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as RadNumericTextBox);
            //}
        }

        protected void currencyChange(GridEditableItem varGridEditableItem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;

            if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = true;
                txtExchangeRate.BorderStyle = BorderStyle.None;
            }
            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
                txtExchangeRate.BorderStyle = BorderStyle.None;
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpSupplierDebitCreditNoteWOInvdate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
                txtExchangeRate.BorderStyle = BorderStyle.Solid;
            }
        }

        private void SetSupplierControl(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            RadComboBox cmbOneTimeRegular = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;
            RadNumericTextBox txtSupplierID = varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox;
            TextBox txtSupplierCode = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox;
            TextBox txtSupplier = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox;
            TextBox txtSupplierName = varGridEditableItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                txtSupplierID.Text = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                txtSupplierCode.ReadOnly = true;
                txtSupplierName.ReadOnly = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
            }
            else if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                txtSupplierCode.ReadOnly = false;
                txtSupplierName.Text = "";
                txtSupplierName.ReadOnly = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else
            {
                txtSupplierID.Text = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                txtSupplierCode.ReadOnly = true;
                txtSupplierName.Text = "";
                txtSupplierName.ReadOnly = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
            }
            Set_Supplier(varGridEditableItem);
        }


        private void Set_Supplier(GridEditableItem varGridItem)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadComboBox cmbOneTimeRegular = varGridItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;
            RadNumericTextBox txtSupplierID = varGridItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox;
            TextBox txtSupplierCode = varGridItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox;
            TextBox txtSupplier = varGridItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox;
            TextBox txtSupplierName = varGridItem[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox;

            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName = pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNameComp;
                grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName = pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierID;

                if (txtSupplierID.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtSupplierID.Text = "";
                    txtSupplierCode.Text = "";
                    txtSupplier.Text = "";
                }
                txtSupplierCode.ReadOnly = true;
                txtSupplierCode.BorderStyle = BorderStyle.None;

                txtSupplierName.Text = "";
                txtSupplierName.ReadOnly = false;
                txtSupplierName.BorderStyle = BorderStyle.Solid;
            }
            else if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName = pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierIDComp;
                grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName = pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierName;
                if (txtSupplierName.Text != "")
                {
                    txtSupplierName.Text = "";
                }
                txtSupplierCode.ReadOnly = false;
                txtSupplierCode.BorderStyle = BorderStyle.Solid;
                txtSupplierName.ReadOnly = true;
                txtSupplierName.BorderStyle = BorderStyle.None;
            }
            else
            {
                grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName = pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierIDComp;
                grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName = pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNameComp;
                if (txtSupplierName.Text != "")
                {
                    txtSupplierName.Text = "";
                }
                txtSupplierCode.ReadOnly = false;
                txtSupplierCode.BorderStyle = BorderStyle.Solid;
                txtSupplierName.ReadOnly = false;
                txtSupplierName.BorderStyle = BorderStyle.Solid;
            }
        }


        //protected void CalculateAmount(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

        //    RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as RadNumericTextBox;
        //    RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
        //    TextBox txtBaseAmt = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox;
        //    RadTextBox txtRemark = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as RadTextBox;
        //    RadTextBox txtRemark1 = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark1].Controls[0] as RadTextBox;
        //    RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

        //    txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())).ToString();
        //    if (txtAmount.Text != "")
        //    {
        //        if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
        //        {
        //            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (-1)).ToString();
        //            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (-1)).ToString();
        //        }
        //        else if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
        //        {
        //            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (1)).ToString();
        //            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (1)).ToString();
        //        }
        //    }
        //    if ((sender as RadNumericTextBox).ID == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate.ToString())
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as RadNumericTextBox);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as TextBox);
        //    }
        //}

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //RadComboBox cmbDebitCreditID = varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            My_DataRow = null;
            byte varAccoutDefinitionUsageTypeID = 0;

            if (cmbNoteType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote)))
            {
                varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Revenue);
            }
            else if (cmbNoteType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote)))
            {
                varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Expense);
            }
            else
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                return;
            }

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, varAccoutDefinitionUsageTypeID, 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);

            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            //(varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LocalCurrencyID : My_DataRow["CurrencyID"]);
            //(varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? false : My_DataRow["AllowOtherCurrency"]);
            //(varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());

            ViewState["ImageButtonClicked"] = false;

            if (Convert.ToByte((varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
            else
            {
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
            }

            if ((varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
            }
            if (((varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdSupplierDebitCreditNoteWOInvDetailInformation, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState(false);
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

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv), (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_NoteType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true);
                                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                                   Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                cmbNoteType.SelectedValue = ViewState["NoteType"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_NoteType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                hdfOrganizationUnitID.Value = ViewState["OrganizationUnitID"].ToString();
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                                txtOrganizationUnit.Text = ViewState["OrganizationUnit"].ToString();
                                hdfOUCalendarStartingDate.Value = ViewState["OUCalendarStartingDate"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtSupplierDebitCreditNoteWOInvoiceno.Text = ViewState["SupplierDebitCreditNoteWOInvNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SupplierDebitCreditNoteWOInvNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SupplierDebitCreditNoteWOInvNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SupplierDebitCreditNoteWOInvNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SupplierDebitCreditNoteWOInvNo"];
                                }
                            }
                            ViewState["SupplierDebitCreditNoteWOInvNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv);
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

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD_QuickSearch:
                                    {
                                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceTCD.ID, false);
                                        if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_TCDCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_HasEffectOnNetRate].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleReferenceID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDLevelID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SerialNo].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Value].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_RoundTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierIsMandatory].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SlabBased].Controls[0] as CheckBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = false;
                                                }
                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = false;
                                                }

                                                if (((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                                                    ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                                                }

                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdInvoiceTCD_Row"] = null;
                                        }
                                        hdfSearchComponent.Value = "";
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    {
                                        if (varSearchComponent_Grid[2] == grdSupplierDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox);
                                                //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox);
                                                //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            if (((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                            {
                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                }
                                                else if (((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate));
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                }
                                                else
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = false;
                                                }

                                                if (((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                                                }
                                            }
                                            else
                                            {
                                                if (((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                    ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate));
                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                            }
                                            Session["grdSupplierDebitCreditNoteWOInv_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierDebitCreditNoteWOInvoiceno.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierDebitCreditNoteWOInvID);
                                            varControlArrayList.Add(txtSupplierDebitCreditNoteWOInvoiceno);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfSupplierDebitCreditNoteWOInvID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtSupplierDebitCreditNoteWOInvoiceno);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            Clear_Page_Control();
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtReversalNumber);
                                            varControlArrayList.Add(dtpReversalDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);

                                            ViewState["Search_From_TextChange"] = true;

                                            txtSupplierDebitCreditNoteWOInvoiceno.Text = "";
                                            btnSearch_Click(sender, e);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                                        if (varSearchComponent_Grid[2] == grdSupplierDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                currencyChange((e1.Item as GridEditableItem));

                                                if (((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivate(Convert.ToInt32(((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text)) == true)
                                                    {
                                                        ((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Supplier].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Text = "";


                                                        ajxmngr.Alert("Supplier is Deactivate");
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierCode].Controls[0] as TextBox);
                                                        return;
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox);
                                                }
                                            }
                                        }
                                        if (varSearchComponent_Grid[2] == grdSupplierDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_SupplierName].UniqueName].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                }
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory:
                                //    {
                                //        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                                //        if (varSearchComponent_Grid[2] == grdSupplierDebitCreditNoteWOInvDetailInformation.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierDebitCreditNoteWOInv_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory)
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategoryID].UniqueName].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategorycode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox);

                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                if (((e1.Item as GridEditableItem)[grdSupplierDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_ColIndex_PurchaseCategoryID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurchaseCategory].Controls[0] as TextBox);
                                //                }
                                //                else
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                //                }

                                //            }
                                //        }
                                //    }
                                //    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtPurchaseTypeGroupcode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfPurchaseTypeGroupID);
                                //            varControlArrayList.Add(txtPurchaseTypeGroupcode);
                                //            varControlArrayList.Add(txtPurchaseTypeGroup);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfPurchaseTypeGroupID.Value == "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                //            }
                                //        }

                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchaseTypeGroupcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchaseTypeGroupID);
                                            varControlArrayList.Add(txtPurchaseTypeGroupcode);
                                            varControlArrayList.Add(txtPurchaseTypeGroup);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfPurchaseTypeGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                                                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                                    Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                                            }
                                            else
                                            {
                                                DataSet DataSet_Get_TCDPurchaseSale = new BL_Common.Form_Common_Method().Get_TCDPurchaseSale(Convert.ToInt32(hdfPurchaseTypeGroupID.Value), 0, null);
                                                if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count > 0)
                                                {
                                                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                       Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                                                    for (int i = 0; i < DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count; i++)
                                                    {
                                                        if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count != 0)
                                                        {
                                                            ViewState["InvoiceTCDID"] = DataSet_Get_TCDPurchaseSale.Tables[0].Rows[i]["TCDID"].ToString();
                                                            ViewState["InvoiceTCDCode"] = DataSet_Get_TCDPurchaseSale.Tables[0].Rows[i]["TCDCode"].ToString();

                                                            AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                                                                Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                Convert.ToString(ViewState["PreviousTCDCode"]), 0);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                                                    txtTCDAmount.Text = "0.00";
                                                    txtDiscount.Text = "0.00";
                                                    txtNetAmount.Text = (
                                                                (
                                                                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                                                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                                                 Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                                                ) -
                                                                (

                                                                 Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                                                ).ToString();
                                                    grdInvoiceTCD.Rebind();

                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent_Grid[2] == grdSupplierDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }

                                        if (varSearchComponent_Grid[2] == grdSupplierDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineType].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_SupplierNoteNumber].Controls[0] as TextBox));
                                                }
                                            }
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

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtSupplierDebitCreditNoteWOInvdate.ID)
        //    {
        //        calSupplierDebitCreditNoteWOInvdate.VisibleDate = varDate;
        //        calSupplierDebitCreditNoteWOInvdate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReferenceEntryDate.ID)
        //    {
        //        calReferenceEntryDate.VisibleDate = varDate;
        //        calReferenceEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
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
                    Set_Focus_To_Next_Control(sender as TextBox);
                    //Set_Calendar_Property(sender as TextBox, varSelectedDate);
                }
            }
            catch (Exception ex)
            {
                (sender as TextBox).Text = "";
                ajxmngr.Alert(ex.Message);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void grdSupplierDebitCreditNoteWOInvDetailInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            if ((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row["Amount"]);
                    }
                }
                if (e.Column.UniqueName == pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Amount)
                {
                    e.Result = varTotalNetAmount.ToString();
                    txtGrossAmount.Text = varTotalNetAmount.ToString();
                    txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(varTotalNetAmount) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) +
                                     (
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                }
            }
        }

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
                grdSupplierDebitCreditNoteWOInvDetailInformation.Rebind();
                return;
            }
            if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount_New(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0], null, null, true);
                grdInvoiceTCD.Rebind();
                CalculateTCDAmount((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet),
                    Convert.ToDouble(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscount.Text)),
                    Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
            }
            objWS_General.Dispose();
        }
        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i]["Amount"]);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_TCDAmount] = Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text));//((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_TCAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Discount] = ((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TSupplierDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Edit] = true;
                }
            }

            ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
        }
        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceTCD);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varDirectSaleTCDID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, 0, 0, 0,
                    objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv,
                    Convert.ToInt32(ViewState["SupplierDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]),
                    0,
                    Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
            }
            return returnVal;
        }
        #endregion
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0, varTotalDiscountAmount = 0;
            if ((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToBoolean(row["Delete"]) == false)
                    {
                        if (Convert.ToByte(row["TCDAppliedOnID"]) != (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount_With_TCD)
                        {
                            if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                            {
                                varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                            }
                            else
                            {
                                varTotalDiscountAmount = varTotalDiscountAmount + Convert.ToDecimal(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                            }
                        }
                    }
                }
                txtTCDAmount.Text = (varTotalAmount).ToString();
                txtDiscount.Text = varTotalDiscountAmount.ToString();

                txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) -
                                    (

                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = varTotalAmount;

                }

            }
        }
        protected void grdInvoiceTCD_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_General = new WS_DentaSoft.WS_General();
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_TCD(e);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = null;
                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdInvoiceTCD.EditItems.Count != 0) || (grdInvoiceTCD.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.CancelCommandName)
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                }
            }

        }

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice_TCD"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceTCD, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0], pconst_grdInvoiceTCD_Edit, pconst_grdInvoiceTCD_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdInvoiceTCD,
                pconst_grdInvoiceTCD_Percentage,
                pconst_grdInvoiceTCD_Amount);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                if ((item[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                }
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), (item[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCD_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
            }
        }

        protected void txtTCD_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD_QuickSearch,
            (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
            HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCDCode.ToString()), out My_DataRow, (sender as TextBox).Text, 0, 0, 0);

            (varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox).Text = My_DataRow["TCDCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).Text = My_DataRow["TCD"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).Text = My_DataRow["TCDType"].ToString();

            (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).Text = My_DataRow["Percentage"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).Text = My_DataRow["Amount"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["SupplierID"].ToString(); ;
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["SupplierCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Supplier"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["GeneralLedgerAccountID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["GeneralLedgerAccountCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["GeneralLedgerAccount"].ToString();
            //(varGridEditableItem[pconst_grdInvoiceTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["CommonGroupTCDDetailID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleSoftwareSubComponentID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleReferenceID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Text = My_DataRow["Fixed"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDTypeID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDBasisID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDLevelID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDLevelID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SerialNo].Controls[0] as RadNumericTextBox).Text = My_DataRow["SerialNo"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox).Text = My_DataRow["Remark"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAppliedOnID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAccountRuleID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Value].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_RoundTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RoundTypeID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierIsMandatory].Controls[0] as CheckBox).Text = My_DataRow["SupplierIsMandatory"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SlabBased].Controls[0] as CheckBox).Text = My_DataRow["SlabBased"].ToString();

            if (Convert.ToByte((varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = false;
            }
            if (Convert.ToByte((varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = false;
            }

            if ((varGridEditableItem[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
            }

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_HasEffectOnNetRate].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["HasEffectOnNetRate"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
            }
        }

        protected void Update_Single_Row_In_Dataset_TCD(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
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
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                                {
                                    DataSet_Row[pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = 0;
                                    DataSet_Row[pconst_grdInvoiceTCD_Delete] = false;
                                    DataSet_Row[pconst_grdInvoiceTCD_Edit] = false;
                                    int count1 = 0;
                                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                    {
                                        if (DataSet_Row["TCDID"].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"].ToString())
                                        {
                                            count1++;
                                            break;
                                        }
                                    }

                                    if (count1 > 0)
                                    {
                                        ajxmngr.Alert("TCD already exists in grid.");
                                        count1 = 0;
                                        return;
                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
                                    }
                                }
                                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                                {
                                    int count = 0;
                                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                    {
                                        if (DataSet_Row["TCDID"] == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"])
                                        {
                                            count++;
                                            break;
                                        }
                                    }
                                    if (count > 0)
                                    {
                                        ajxmngr.Alert("TCD already exists in grid.");
                                        count = 0;
                                        return;
                                    }
                                    else
                                    {
                                        DataSet_Row[pconst_grdInvoiceTCD_Edit] = true;
                                    }
                                }
                                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInvoiceTCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];
                    if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString()));
                    }
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Set_Invoice_TCD()
        {
            if (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] != null)
            {
                if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]));
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }

                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                     ) +
                                      (
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]));
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtDiscount.Text = "";
                    txtNetAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                }
                grdInvoiceTCD.Rebind();
                objWS_General.Dispose();
            }
        }
        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, varDirectSaleTCDID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        protected void Check_For_Grid_New_Row(GridCommandEventArgs e)
        {
            int varDeleteCount = 0;
            for (int i = 0; i < (ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdSupplierDebitCreditNoteWOInvDetailInformation_Delete]) == true)
                {
                    varDeleteCount++;
                }
            }
            if (grdSupplierDebitCreditNoteWOInvDetailInformation.Items.Count - varDeleteCount == 1)
            {
                e.Canceled = true;
                ajxmngr.Alert("Only One Record Allowed In Grid.");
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
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, txtSupplierDebitCreditNoteWOInvoiceno.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv_Reversal);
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

        protected void dtpSupplierDebitCreditNoteWOInvdate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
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
            if (dtpSupplierDebitCreditNoteWOInvdate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv), Convert.ToInt32(objLogin_Information.LoginUserID), dtpSupplierDebitCreditNoteWOInvdate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;              
                dtpSupplierDebitCreditNoteWOInvdate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierDebitCreditNoteWOInvdate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;                 
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
            }
        }


    }
}
