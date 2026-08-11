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
    public partial class pg_rm_acc_TCustomerDebitCreditNoteWOInvoice : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices = 0;
        const byte pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_MetaCube.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Edit = "Edit";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete = "Delete";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerDebitCreditNoteWOInvDetailID = "CustomerDebitCreditNoteWOInvDetailID";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ReferenceID = "ReferenceID";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerDebitCreditNoteWOInvID = "CustomerDebitCreditNoteWOInvID";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID = "OnetimeRegularID#";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegular = "OnetimeRegular";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerID = "CustomerID";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerIDComp = "CustomerID#";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode = "CustomerCode";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer = "Customer";



        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupID = "SaleTypeGroupID#";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode = "SaleTypeGroupCode";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup = "SaleTypeGroup";


        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName = "CustomerName";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNameComp = "CustomerName#";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName1 = "CustomerName1";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName1Comp = "CustomerName1#";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeID = "SalesPersonEmployeeID";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode = "SalesPersonEmployeeCode";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployee = "SalesPersonEmployee";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency = "AllowOtherCurrency";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Currency = "Currency";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount = "Amount#";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate = "ExchangeRate#";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount = "BaseAmount";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CostCenter = "CostCenter";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID = "PurposeUserDefineTypeID";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode = "PurposeUserDefineTypeCode";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType = "PurposeUserDefineType";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeID = "CustomerNoteTypeUserDefineTypeID";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode = "CustomerNoteTypeUserDefineTypeCode";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType = "CustomerNoteTypeUserDefineType";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteNumber = "CustomerNoteNumber";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteNumber1 = "CustomerNoteNumber1";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate = "CustomerNoteDate#";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark = "Remark";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark1 = "Remark1";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Createdby = "Createdby";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ModificationDate = "ModificationDate";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OpenLedgerStatement_GeneralLedgerAccountID = "GeneralLedgerAccountIDOLS";
        //========================================================================================================================

        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCreditID = "DebitCreditID";

        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate_TextBoxID = "txtCustomerNoteDate";
        const string pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate_CalenderID = "calCustomerNoteDate";


        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerDebitCreditNoteWOInvDetailID = 2;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerDebitCreditNoteWOInvID = 4;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_OnetimeRegularID = 5;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_OnetimeRegular = 6;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID = 7;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerCode = 8;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Customer = 9;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID = 10;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupCode = 11;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroup = 12;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName = 13;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName1 = 14;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SalesPersonEmployeeID = 15;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SalesPersonEmployeeCode = 16;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SalesPersonEmployee = 17;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccountID = 18;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccountCode = 19;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccount = 20;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_AllowOtherCurrency = 21;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CurrencyID = 22;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Currency = 23;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Amount = 24;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_ExchangeRate = 25;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_BaseAmount = 26;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CostCenter = 27;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineTypeID = 28;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineTypeCode = 29;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineType = 30;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteTypeUserDefineTypeID = 31;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteTypeUserDefineTypeCode = 32;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteTypeUserDefineType = 33;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteNumber = 34;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteNumber1 = 35;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteDate = 36;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Remark = 37;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Remark1 = 38;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Createdby = 39;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CreationDate = 40;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_ModifyBy = 45;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_ModificationDate = 46;
        const int pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_OpenLedgerStatement_GeneralLedgerAccountID = 46;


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
                rqfvNumberingSystem.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationunit.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCustomerDebitCreditNoteWOInvno.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCustomerDebitCreditNoteWOInvdate.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                // rqfvReversalDate.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvNoteType.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet) == null ? null : (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet) == null ? null : (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                //    BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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
                ViewState["CustomerDebitCreditNoteWOInvID"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteWOInvID"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["OrganizationUnitID"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();

                // Added by Sudhir
                bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ModuleReferenceID"]));
                objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;
                // End

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtCustomerDebitCreditNoteWOInvoiceno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpCustomerDebitCreditNoteWOInvdate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionDate"]);


                //<<rupesh
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();
                //>>
                //Set_Calendar_Property(txtCustomerDebitCreditNoteWOInvdate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();

                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"]);
                //Set_Calendar_Property(txtReferenceEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"]));

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                btnAccountEffect.Visible = true;
                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["BaseAmount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"].ToString();
                txtDiscount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["DiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();

                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                cmbNoteType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["CustomerCreditDebitSoftwareSubComponentID"].ToString();
                cmbNoteType.Enabled = false;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), false);
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]));
                Sql_MyDataSet_Detail = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"];
                ActivateRelatedButtons();
                //if (Sql_MyDataSet_Detail.Tables[0].Rows.Count > 0)
                //{
                //    decimal varCreditSum = 0, varDebitSum = 0;
                //    for (int i = 0; i < Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows.Count; i++)
                //    {
                //        if (Convert.ToByte(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCredit]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                //        {
                //            varCreditSum = varCreditSum + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount]);
                //        }
                //        if (Convert.ToByte(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCredit]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                //        {
                //            varDebitSum = varDebitSum + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount]);
                //        }
                //    }
                //    txtDebitBaseamount.Text = varDebitSum.ToString();
                //    txtCreditbaseamount.Text = varCreditSum.ToString();
                //}

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows.Count.ToString());
                //lblRecord_Top.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows.Count.ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerDebitCreditNoteWOInvoiceno);
                //statusChanged();
                ActivateRelatedButtons();
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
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
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtCustomerDebitCreditNoteWOInvoiceno.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["BaseAmount"] = txtGrossAmount.Text.Trim() == "" ? "0" : txtGrossAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"] = txtTCDAmount.Text.Trim() == "" ? "0" : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["DiscountAmount"] = txtDiscount.Text == "" ? "0" : txtDiscount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? "0" : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text.Trim();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            //cmbNoteType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage);
            cmbNoteType.SelectedValue = "12081";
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

                //ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                cmbNoteType.Enabled = true;
                cmbNoteType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtNumberingTypeDescription.Text = "";
                txtCustomerDebitCreditNoteWOInvoiceno.Text = "";
                hdfCustomerDebitCreditNoteWOInvID.Value = "";
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                lblStatusSet.Text = "";
                dtpReferenceEntryDate.SelectedDate = null;
                dtpCustomerDebitCreditNoteWOInvdate.SelectedDate = null;
                btnAccountEffect.Visible = false;

                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                ViewState["AuthorizationBy"] = 0;
                ViewState["AuthorizationDate"] = null;
                ViewState["CustomerDebitCreditNoteWOInvID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                //$$$ If code generation setting is automatic.
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["Detail_Info_Changed"] = false;
                lblCustomerDebitCreditNoteWOInvNo.Font.Bold = true;
                rqfvCustomerDebitCreditNoteWOInvno.Enabled = true;
                //*** Screen wise changes

                ViewState["grdCustomerDebitCreditNoteWOInvDetailInformation_ItemsCount"] = 0;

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

                //Set_Calendar_Property(txtCustomerDebitCreditNoteWOInvdate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReferenceEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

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
                    rqfvCustomerDebitCreditNoteWOInvno.Enabled = false;
                }
                else
                {
                    rqfvCustomerDebitCreditNoteWOInvno.Enabled = true;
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
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtGrossAmount.Text = "";
                txtNetAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtNetAmount.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                //lblRecord_Top.Text = "";
                //txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] = null;

                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["CustomerDebitCreditNoteWOInvID"] = 0;
                ViewState["CustomerDebitCreditNoteTCDID"] = 0;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                //statusChanged();
                ActivateRelatedButtons();
                Session["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataAdapter"] = null;
                ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), false);
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]));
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
                int varCustomerDebitCreditNoteWOInvID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdCustomerDebitCreditNoteWOInvDetailInformation);
                if (varCustomerDebitCreditNoteWOInvID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerDebitCreditNoteWOInvDetailInformation);
                    ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varCustomerDebitCreditNoteWOInvID == 0 && varFromClearScreen == false)
                {
                    (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail_Original"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter

                    //==CHANGE

                    //change by rupesh for CAI customer  
                    //add hidden field OU ID below method
                    SQL_MyDataSet_Detail_Information = objWS_Account.RM_ACC_TCustomerDebitCreditNoteWOInvoice_Search_Detail_Information(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, varReferenceID, varCustomerDebitCreditNoteWOInvID);

                    ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                //$$ Check Privileges
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //$$ Check Privileges

                //Date Validations
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if(txtAdjustmentAmount.Text != "" && txtAdjustmentAmount.Text != null)
                {
                    if (double.Parse(txtAdjustmentAmount.Text) > 0) //Adjustment Amount validation add by rupesh
                    {
                        
                        if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                            Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate),
                            2,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                            ) == false)
                        {
                            ajxmngr.Alert("Geleral Ledger Account Not Exists For Adjustment Amount");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerDebitCreditNoteWOInvoiceno);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                //System Round off Checking
                if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                    Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate),
                    7,
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                    ) == false)
                {
                    ajxmngr.Alert("Geleral Ledger Account Not Exists For System Adjustment Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerDebitCreditNoteWOInvoiceno);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblCustomerDebitCreditNoteWOInvdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerDebitCreditNoteWOInvdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReferenceEntryDate, lblCustomerDebitCreditNoteWOInvdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //Date Validations

                //$$ Reversal date Validation
                //********\\\\
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //    if (dtpReversalDate.SelectedDate == null)
                //    {
                //        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    DataSet Sql_MyDataSet = new DataSet();
                //    Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"];

                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblCustomerDebitCreditNoteWOInvdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    byte varReturnVal_Rev = 0;

                //    varReturnVal_Rev = objWS_Account.Check_RM_acc_tcustomerdebitcreditnotewoinv(Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                //    switch (varReturnVal_Rev)
                //    {
                //        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                //            {
                //                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                //            }
                //    }
                //}
                //********\\\\
                //$$ Reversal date Validation

                //$$ Grid Validation
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCustomerDebitCreditNoteWOInvDetailInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Grid Validation

                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0], pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Check Grid For Sufficient Row

                //Repeated Row Validation
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCustomerDebitCreditNoteWOInvDetailInformation, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SalesPersonEmployeeID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //$$ DebitCredit Validation

                //decimal vatDebit = 0;
                //decimal varCredit = 0;
                //decimal varTotalDebitCredit = 0;
                //vatDebit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCredit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete, false));
                //varCredit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCredit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete, false));
                //varTotalDebitCredit = vatDebit - varCredit;

                //if (varTotalDebitCredit != 0)
                //{
                //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //$$ DebitCredit Validation

                //  <<<<<<<<<<<cost center related validations

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete]) == false)
                    {
                        int varCustomerDebitCreditNoteWOInvDetailID;
                        decimal varAmount;
                        varCustomerDebitCreditNoteWOInvDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerDebitCreditNoteWOInvDetailID]);
                        varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount.Remove(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount.Length - 1)]);

                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet).Tables.Contains(i.ToString()) == false)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv), Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false);

                            if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                            {
                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCreditID, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount.Remove(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount.Length - 1), pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet).Tables.Contains(i.ToString()) == true)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCreditID, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount.Remove(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount.Length - 1), pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }


                //>>>>>>>>>>>>>>>>>>>>>>>
                //Repeated Row Validation

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                //{
                DataSet My_SQLDataSet = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet);

                //For Customer Deactivate
                byte varReturnValue = 0;
                for (int i = 0; i < My_SQLDataSet.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    {
                        if (Convert.ToByte(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["OnetimeRegularID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                        {
                            varReturnValue = objWS_Common.Saving_Validation_For_Customer
                                (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv,
                                Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString()),
                                objLogin_Information.LoginCompanyID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }


                        // Validation For Sales Person

                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SalesPersonEmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SalesPersonEmployeeID"].ToString()), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(objLogin_Information.LoginWarehouseID), 0, Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString()), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }

                varReturnValue = objWS_Account.RM_ACC_TCustomerDebitCreditNoteWOInvoice_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value));

                //$$ Organization Unit Deactivate validation ***
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
                //$$ Organization Unit Deactivate validation ***

                //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***
                //$$ Account Invalid User & Account Not Allowed Validation ***
                if (grdCustomerDebitCreditNoteWOInvDetailInformation.Items.Count > 0)
                {
                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;
                    varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv,
                        (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail], true,
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString())), 0,
                        Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0,
                        0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varOutputRowCounter, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    //For Customer Deactivate

                    // GL, Purpose and Customer Note Type Checking
                    for (int i = 0; i < My_SQLDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        {
                            if (My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerNoteDate"] != null
                                && Convert.ToString(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerNoteDate"]) != "")
                            {
                                if (Convert.ToDateTime(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerNoteDate"]).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString())).Date)
                                {
                                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                            varReturnValue = objWS_Account.RM_ACC_TCustomerDebitCreditNoteWOInvoice_SavingValidationsDetail(Convert.ToByte(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["OnetimeRegularID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["OnetimeRegularID"].ToString()),
                            Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString()),
                            Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString()))),
                            objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["GeneralLedgerAccountID"].ToString()),
                            objLogin_Information.LoginCompanyID,
                            Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["PurposeUserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["PurposeUserDefineTypeID"].ToString()),
                            Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerNoteTypeUserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerNoteTypeUserDefineTypeID"].ToString()),
                            Convert.ToByte(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                            objWS_Finance = new WS_DentaSoft.WS_Finance();
                            if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ModuleReferenceID"]),
                               Convert.ToByte(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()),
                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                                Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                                Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString()),
                                Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                            {
                                ajxmngr.Alert("Customer Account is not available");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            objWS_Finance = new WS_DentaSoft.WS_Finance();
                            if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ModuleReferenceID"]),
                               Convert.ToByte(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()),
                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount),
                                Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                                Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CustomerID"].ToString()),
                                Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                            {
                                ajxmngr.Alert("Customer Account is not available");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            //add by rupesh 19Oct2021 For Sale Type Group
                            if (Convert.ToInt32(Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString())) > 0)
                            {
                                if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate),
                                    Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString())
                                    , Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString()),
                                objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
                                {
                                    ajxmngr.Alert("Applied General Ledger Account is not proper for Customer's Sale Type Group");
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            //   if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup), Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString()),
                            //  Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()), 0,
                            // Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            //Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            //   {
                            //       ajxmngr.Alert("Applied General Ledger Account is not proper for : " + (My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString()));
                            //       BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode, true);
                            //       return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //   }

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                                    {
                                        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                //break;
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                                    {
                                        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());

                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                //break;
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                                    {
                                        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                            }

                            //if (
                            //   new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate),
                            //   Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString()),
                            //   Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString()),
                            //   objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)))
                            //{
                            //    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + (My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["SaleTypeGroupID"].ToString()));
                            //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode, true);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                        }
                    }

                    // GL, Purpose and Customer Note Type Checking
                }
                if ((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete]) == false) &&
                           //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                           Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                            BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                            Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0,
                            // Convert.ToInt32(My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_SQLDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["CurrencyID"].ToString())
                            //Convert.ToInt32(cmbCurrency.SelectedValue)
                            objLogin_Information.LocalCurrencyID
                            , 0,
                            Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCD"]);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                    }
                }

                DataSet SQLDataSet = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet);

                if (SQLDataSet != null && SQLDataSet.Tables[0].Rows.Count > 0)
                {
                    if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate), Convert.ToInt32(SQLDataSet.Tables[0].Rows[0][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID.Replace("#", "")]), Convert.ToInt32(SQLDataSet.Tables[0].Rows[0][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupID.Replace("#", "")].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQLDataSet.Tables[0].Rows[0][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupID.Replace("#", "")].ToString()),
                            objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
                    {
                        ajxmngr.Alert("Applied General Ledger Account is not proper for : " + SQLDataSet.Tables[0].Rows[0][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, 0, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                else
                {
                    ajxmngr.Alert("No Record Found in Detail.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtCustomerDebitCreditNoteWOInvoiceno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerDebitCreditNoteWOInvoiceno);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (dtpCustomerDebitCreditNoteWOInvdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerDebitCreditNoteWOInvdate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtCustomerDebitCreditNoteWOInvoiceno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerDebitCreditNoteWOInvoiceno);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (dtpCustomerDebitCreditNoteWOInvdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerDebitCreditNoteWOInvdate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation);
                }
            }
            else if (sender == txtCustomerDebitCreditNoteWOInvoiceno)
            {
                if (txtCustomerDebitCreditNoteWOInvoiceno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerDebitCreditNoteWOInvoiceno);
                }
                else if (dtpCustomerDebitCreditNoteWOInvdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerDebitCreditNoteWOInvdate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation);
                }
            }
            else if (sender == dtpCustomerDebitCreditNoteWOInvdate)
            {
                if (dtpCustomerDebitCreditNoteWOInvdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerDebitCreditNoteWOInvdate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation);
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
               int varCustomerDebitCreditNoteWOInvID,
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varReferenceID, varCustomerDebitCreditNoteWOInvID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCustomerDebitCreditNoteWOInvDetailInformation.DataSource = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"];
                    // grdCustomerDebitCreditNoteWOInvDetailInformation.VirtualItemCount = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdCustomerDebitCreditNoteWOInvDetailInformation.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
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

        private void Set_Numbering_System_ViewState()
        {
            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystem.SelectedValue == ""))
            {
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblCustomerDebitCreditNoteWOInvNo.Font.Bold = true;
                lblCustomerDebitCreditNoteWOInvNo.Font.Italic = true;
                rqfvCustomerDebitCreditNoteWOInvno.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblCustomerDebitCreditNoteWOInvNo.Font.Bold = false;
                lblCustomerDebitCreditNoteWOInvNo.Font.Italic = false;
                rqfvCustomerDebitCreditNoteWOInvno.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtCustomerDebitCreditNoteWOInvoiceno, txtCustomerDebitCreditNoteWOInvoiceno.ID, imgbtnCustomerDebitCreditNoteWOInvno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv_Reversal);
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv);
        }
        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpCustomerDebitCreditNoteWOInvdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpReferenceEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtCustomerDebitCreditNoteWOInvdate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtReferenceEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

        }
        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv + "," + 0 + ")");


                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtCustomerDebitCreditNoteWOInvoiceno.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "CUSTOMER DEBIT CREDIT NOTE WITHOUT INVOICE DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.CustomerDebitCreditNoteWithoutInvoice;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
        //    //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv + "," + Convert.ToInt32(ViewState["OrganizationUnitID"]) + ")");            
        //    lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + ")");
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerDebitCreditNoteWOInvDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows.Add(DataSet_Row);

                                ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                                //grdCustomerDebitCreditNoteWOInvDetailInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Edit] = true;
                                ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomerDebitCreditNoteWOInvDetailInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete].ToString()));
                    ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                }

                //txtDebitBaseamount.Text = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCredit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete, false)).ToString();
                //txtCreditbaseamount.Text = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCredit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete, false)).ToString();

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
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerIDComp)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNameComp)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNameComp, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName1Comp)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName1Comp, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeID)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode, false);
                }
                //if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID)
                //{
                //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode, false);
                //}
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate)
                {
                    ajxmngr.Alert("Please Provide Customer Note Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupID)
                {
                    ajxmngr.Alert("Please Provide Sale Type Group Code.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, varItemIndex, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode, false);
                }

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
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters
                //==CHANGE
                varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNoteWOInvoice_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteWOInvID"]),
                                        Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        txtCustomerDebitCreditNoteWOInvoiceno.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString())), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                                        txtRemark.Text, txtReversalRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet),
                                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet).Copy()),
                                        ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet).Copy()), (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue));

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
                        Set_Control_Value_From_DataSet((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                ajxmngr.Alert(ex.Message);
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
            string varCustomerDebitCreditNoteWOInvNo;
            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters
                //==CHANGE
                varCustomerDebitCreditNoteWOInvNo = "";
                varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNoteWOInvoice_Insert(Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 1,
                    Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), txtCustomerDebitCreditNoteWOInvoiceno.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString())), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                        varFromAuthorized, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet)),
                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet).Copy()),
                out varCustomerDebitCreditNoteWOInvNo, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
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
                    ViewState["CustomerDebitCreditNoteWOInvNo"] = varCustomerDebitCreditNoteWOInvNo;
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
                ajxmngr.Alert(ex.Message);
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

        //#region Cancel_Record

        //protected void Cancel_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"]).Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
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

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv_Reversal, 0, Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        //        //ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"]).Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        ((DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"]).Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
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

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNoteType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.CustomerDebitCreditNote_NoteType, false, true);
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
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv) + ",'" + ViewState["CustomerDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv) + ",'" + ViewState["CustomerDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv) + ",'" + ViewState["CustomerDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //        //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv) + ",'" + ViewState["CustomerDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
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

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv) + ",'" + ViewState["CustomerDebitCreditNoteWOInvID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true," + varSituationID + ")", true);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, hlnkHelp);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTCustomerDebitCreditNoteWOInvoices, 12173, Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.Arabic), "", "Metacube", "Common_i18N");
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTCustomerDebitCreditNoteWOInvoices);
                    }

                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Remark1].Visible = false;
                        grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName1].Visible = false;
                        grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteNumber1].Visible = false;
                    }
                    ViewState["OrganizationUnitID"] = 0;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CustomerDebitCreditNoteWOInvID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["AuthorizationBy"] = 0;
                    ViewState["AuthorizationDate"] = null;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["grdCustomerDebitCreditNoteWOInvDetailInformation_ItemsCount"] = 0;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["CustomerDebitCreditNoteTCDID"] = 0;

                    ViewState["DefaultNumberingSystemValue"] = cmbNumberingSystem.SelectedValue;
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();

                    Set_Operation_Button();
                    //Set_Reversal_Information();
                    ActivateRelatedButtons();

                    //Grid New Code                   
                    ViewState["NoteType"] = cmbNoteType.SelectedValue;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), true);
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]));
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    btnAccountEffect.Visible = false;
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtCustomerDebitCreditNoteWOInvoiceno.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    dtpCustomerDebitCreditNoteWOInvdate_SelectedDateChanged(null, null);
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
        //    if (objWS_Report.Journal_Voucher(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TCustomer_Debit_Credit_Note_Without_Invoice.rpt"));
            if (objWS_Report.Customer_Debit_Credit_Note_Without_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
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
                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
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
                        ////case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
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
                    SearchResult = objWS_Account.RM_ACC_TCustomerDebitCreditNoteWOInvoice_Search(0, 0, 0, 0, 0, txtCustomerDebitCreditNoteWOInvoiceno.Text.Trim(), objLogin_Information.NullDate,
                    "", objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.RM_ACC_TCustomerDebitCreditNoteWOInvoice_Search(0, 0, Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    0, txtCustomerDebitCreditNoteWOInvoiceno.Text.Trim(), Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString()))), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] = Sql_MyDataSet;
                    Session["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
            string varReturnVal_Rev = "";

            varReturnVal_Rev = objWS_Account.Check_RM_acc_tcustomerdebitcreditnotewoinv(Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            if (varReturnVal_Rev != "")
            {
                {
                    ajxmngr.Alert(varReturnVal_Rev);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return;
                }
                //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                //    {
                //        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //        return;

                //    }
            }
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                int varTotalCount = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows.Count;

                int varDeletedCustomerDebitCreditNoteWOInvID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[(int)ViewState["DataSet_RowCounter"]]["CustomerDebitCreditNoteWOInvID"]);
                int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

                //$$$ If delete from dataset is successful
                if (Delete_From_DataSet(Sql_MyDataSet))
                {
                    //*** Screen wise changes for parameter

                    varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNoteWOInvoice_Delete(varDeletedCustomerDebitCreditNoteWOInvID, varDeletedReferenceID);

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] = Sql_MyDataSet;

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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows.Count)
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
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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

                Set_Control_Value_From_DataSet((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerDebitCreditNoteWOInvoices].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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

        protected void imgbtnCustomerDebitCreditNoteWOInvno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerDebitCreditNoteWOInvoiceno_textChanged(sender, e);
        }

        protected void txtCustomerDebitCreditNoteWOInvoiceno_textChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtCustomerDebitCreditNoteWOInvoiceno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerDebitCreditNoteWOInvoiceno.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, txtCustomerDebitCreditNoteWOInvoiceno.Text.Trim(),0, BL_Common.Common.Enum_SituationID.One);

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfCustomerDebitCreditNoteWOInvID.Value = My_DataRow["ID"].ToString();
                    txtCustomerDebitCreditNoteWOInvoiceno.Text = My_DataRow["TransactionNumber"].ToString();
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

        //protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    statusChanged();
        //    btnLanguage.Attributes.Remove("onclick");

        //}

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

            if (grdCustomerDebitCreditNoteWOInvDetailInformation.Items.Count > 0)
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
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            ViewState["ConfirmationPostBack_OU"] = false;
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, txtReversalNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Ten);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfCustomerDebitCreditNoteWOInvID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();

                ViewState["Search_From_TextChange"] = true;

                txtCustomerDebitCreditNoteWOInvoiceno.Text = "";
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
        }

        #endregion

        #region GRID TEXT CHANGE

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            RadComboBox cmbOneTimeRegular = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;

            if (hdfOrganizationUnitID.Value != "")
            {
                if ((cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    DataRow My_DataRow;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, (sender as TextBox).Text.ToString(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, (sender as TextBox).Text.ToString(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                    ViewState["SearchComponentButtonClicked"] = false;

                    (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = My_DataRow["CurrencyID"].ToString();
                    //
                    (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["SaleTypeGroupID"].ToString();
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).Text = My_DataRow["SaleTypeGroupCode"].ToString();
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Text = My_DataRow["SaleTypeGroup"].ToString();
                    //
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OpenLedgerStatement_GeneralLedgerAccountID].Controls[0] as TextBox).Text = My_DataRow["GeneralLedgerAccountID"].ToString();
                    currencyChange(varGridEditableItem);

                    if ((varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                    {
                        //(varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                        (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = My_DataRow["CurrencyID"].ToString();
                        (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Text = "";

                        ViewState["IsCompleteSearch"] = false;
                        (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                        grdInvoiceTCD.Rebind();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                    }
                    else
                    {
                        if ((varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text == "0")
                        {

                            ViewState["IsCompleteSearch"] = false;
                            (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                            grdInvoiceTCD.Rebind();

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                            ViewState["IsCompleteSearch"] = true;
                            txtSaleTypeGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox), e);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
                        }
                    }

                }
                else
                {
                    (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Text = "";
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                }
            }
            else
            {
                (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            Set_Customer(varGridEditableItem);
        }
        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (hdfOrganizationUnitID.Value != "")
            {

                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, (sender as TextBox).Text.ToString(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);

                (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox).Text = My_DataRow["CustomerName"].ToString();


                if ((varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
                }
                ViewState["SearchComponentButtonClicked"] = false;
            }
            else
            {
                (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            Set_Customer(varGridEditableItem);
        }

        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value == "")
            {
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode.ToString()), out My_DataRow);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode.ToString()), out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );

            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox));
            }
        }

        protected void txtPurposeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()), out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()), out My_DataRow,
                   (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose,
                    1, 1, 0, (sender as TextBox).Text.ToString(), 0, 1,
                    BL_Common.Common.Enum_SituationID.One);
                ViewState["SearchComponentButtonClicked"] = false;

                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtCustomerNoteTypeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode.ToString()), out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode.ToString()), out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType,
                    1, 1, 0, (sender as TextBox).Text.ToString(), 0, 1,
                    BL_Common.Common.Enum_SituationID.One);

                ViewState["SearchComponentButtonClicked"] = false;

                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteNumber].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox).Text = "";

                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }




        #endregion


        #region  grid information

        protected void grdCustomerDebitCreditNoteWOInvDetailInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerDebitCreditNoteWOInvDetailInformation.DataSource = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"];
            }
        }

        protected void grdCustomerDebitCreditNoteWOInvDetailInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCustomerDebitCreditNoteWOInvDetailInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomerDebitCreditNoteWOInvDetailInformation, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0], pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Edit, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdCustomerDebitCreditNoteWOInvDetailInformation,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CreationDate,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ModificationDate);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["SearchComponentButtonClicked"] = true;
            if (hdfSearchComponent.Value != "")
            {
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] != grdInvoiceTCD.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                    {
                        txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                    {
                        txtSalesPersonCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                    {
                        if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerCode].UniqueName.ToString()))
                        {
                            txtCustomerCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox), e);
                        }
                        else if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName.ToString())
                            || Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName.ToString()))
                        {
                            txtCustomerName_TextChanged(((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox), e);
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                    {
                        if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineTypeCode].UniqueName.ToString()))
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                txtPurposeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox), e);
                            }
                            else
                            {
                                txtPurposeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox), e);
                            }
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                    {
                        if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteTypeUserDefineTypeCode].UniqueName.ToString()))
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                txtCustomerNoteTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox), e);
                            }
                            else
                            {
                                txtCustomerNoteTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox), e);
                            }
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup))
                    {
                        txtSaleTypeGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox), e);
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

        protected void grdCustomerDebitCreditNoteWOInvDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerDebitCreditNoteWOInvDetailInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (grdCustomerDebitCreditNoteWOInvDetailInformation.MasterTableView.IsItemInserted == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
                }

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                Set_Customer(item);

                if (Convert.ToInt32((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                    (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Enabled = false;

                }
                (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox).Enabled = false;
                if ((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                {
                    (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                }

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (Convert.ToByte((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox), (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark1].Controls[0] as TextBox));
                    }
                    else if (Convert.ToByte((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox), (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (Convert.ToByte((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox), (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as TextBox));
                    }
                    else if (Convert.ToByte((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox), (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as TextBox));
                    }
                }
                ViewState["RowIndex"] = grdCustomerDebitCreditNoteWOInvDetailInformation.Items.Count;


                //(item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdCustomerDebitCreditNoteWOInvDetailInformation, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate_TextBoxID, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdCustomerDebitCreditNoteWOInvDetailInformation,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CreationDate,
                   pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ModificationDate);

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Enabled = true;
                }
            }

            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode + "," + pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

            }
        }

        protected void grdCustomerDebitCreditNoteWOInvDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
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
                ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] = null;
                ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail_Original"] as DataSet).Copy();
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

                    if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else if (cmbNoteType.SelectedValue == "" || cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                    }
                    else
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCustomerDebitCreditNoteWOInvDetailInformation, true) == false)
                        {
                            e.Canceled = true;
                        }
                    }
                    Check_For_Grid_New_Row(e);
                }
            }
        }

        protected void grdCustomerDebitCreditNoteWOInvDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCustomerDebitCreditNoteWOInv_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCurrency_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccountCode].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).ID = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate;
                //((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).TextChanged += new EventHandler(CalculateAmount);

                //((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox).TextChanged += new EventHandler(CalculateAmount);

                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(OneTimeRegular);

                // ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                // ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Check_Currency);

                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_Customer].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID);

                //((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox).AutoPostBack = false;
                // ((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerName_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, ((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox), HttpUtility.UrlEncode(grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesPersonCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SalesPersonEmployee].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSaleTypeGroupCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupCode].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPurposeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineType].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerNoteTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteTypeUserDefineType].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtPurposeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_PurposeUserDefineType].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerNoteTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerNoteTypeUserDefineType].UniqueName].Controls[0] as TextBox), false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType);
                }

                // (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox).Enabled = false;
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox));

                //Set_Customer(item);
            }
        }

        protected void cmbNoteType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdCustomerDebitCreditNoteWOInvDetailInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_NoteType"] = true;
                return;
            }
            ViewState["NoteType"] = cmbNoteType.SelectedValue;
            ViewState["ConfirmationPostBack_NoteType"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox;
            txtExchangeRate.Text = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                txtExchangeRate.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
        }

        protected void Check_Currency(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox;
            //RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadTextBox txtRemark = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as RadTextBox;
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
            //RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox;
            //  RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;
            // TextBox txtBaseAmt = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadComboBox cmbOneTimeRegular = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;

            SetCustomerControl(sender, e);
            ViewState["CustomerType"] = cmbOneTimeRegular.SelectedValue;




            //RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

            //txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
            //if (txtAmount.Text != "")
            //{
            //    if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
            //    {
            //        (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (-1)).ToString();
            //        (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (-1)).ToString();
            //    }
            //    else if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
            //    {
            //        (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (1)).ToString();
            //        (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (1)).ToString();
            //    }
            //}
            //if ((varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled == true)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox);
            //}
            //else if ((varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly == false)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox);
            //}
        }

        protected void currencyChange(GridEditableItem varGridEditableItem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;

            if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtExchangeRate.Text = "";
                txtExchangeRate.Enabled = false;
                txtExchangeRate.BorderStyle = BorderStyle.None;
            }
            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                txtExchangeRate.Enabled = false;
                txtExchangeRate.BorderStyle = BorderStyle.None;
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpCustomerDebitCreditNoteWOInvdate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.Enabled = true;
                txtExchangeRate.BorderStyle = BorderStyle.Solid;
            }
        }

        private void SetCustomerControl(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            RadComboBox cmbOneTimeRegular = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;
            RadNumericTextBox txtCustomerID = varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox;
            TextBox txtCustomerCode = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox;
            TextBox txtCustomer = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer].Controls[0] as TextBox;
            TextBox txtCustomerName = varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                txtCustomerID.Text = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerName.ReadOnly = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            }
            else if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                txtCustomerCode.ReadOnly = false;
                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                txtCustomerID.Text = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
            }
            Set_Customer(varGridEditableItem);
        }


        private void Set_Customer(GridEditableItem varGridItem)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadComboBox cmbOneTimeRegular = varGridItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OnetimeRegularID].Controls[0] as RadComboBox;
            RadNumericTextBox txtCustomerID = varGridItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox;
            TextBox txtCustomerCode = varGridItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox;
            TextBox txtCustomer = varGridItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer].Controls[0] as TextBox;
            TextBox txtCustomerName = varGridItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox;
            TextBox txtCustomerName1 = varGridItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName1].UniqueName].Controls[0] as TextBox;
            int varModuleDetailID = Convert.ToInt32((varGridItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerDebitCreditNoteWOInvDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerDebitCreditNoteWOInvDetailID].Controls[0] as RadNumericTextBox).Text);

            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNameComp;
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {//
                    grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName1].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName1Comp;
                }
                else
                {
                    grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName1].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName1;
                }
                grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerID;

                if (txtCustomerID.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtCustomerID.Text = "";
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";
                }
                txtCustomerCode.ReadOnly = true;
                txtCustomerCode.BorderStyle = BorderStyle.None;
                if (varModuleDetailID == 0)
                {
                    txtCustomerName.Text = "";
                }
                txtCustomerName.ReadOnly = false;
                txtCustomerName.BorderStyle = BorderStyle.Solid;
                txtCustomerName1.ReadOnly = false;
                txtCustomerName1.BorderStyle = BorderStyle.Solid;
            }
            else if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerIDComp;
                grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName;
                grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName1].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName1;
                if (txtCustomerName.Text != "")
                {
                    txtCustomerName.Text = "";
                }
                if (txtCustomerName1.Text != "")
                {
                    txtCustomerName1.Text = "";
                }
                txtCustomerCode.ReadOnly = false;
                txtCustomerCode.BorderStyle = BorderStyle.Solid;
                txtCustomerName.ReadOnly = true;
                txtCustomerName.BorderStyle = BorderStyle.None;
                txtCustomerName1.ReadOnly = true;
                txtCustomerName1.BorderStyle = BorderStyle.None;
            }
            else
            {
                grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerIDComp;
                grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName;
                grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName1].UniqueName = pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerName1;
                if (txtCustomerName.Text != "")
                {
                    txtCustomerName.Text = "";
                }
                if (txtCustomerName1.Text != "")
                {
                    txtCustomerName1.Text = "";
                }
                txtCustomerCode.ReadOnly = false;
                txtCustomerCode.BorderStyle = BorderStyle.Solid;
                txtCustomerName.ReadOnly = false;
                txtCustomerName.BorderStyle = BorderStyle.Solid;
                txtCustomerName1.ReadOnly = false;
                txtCustomerName1.BorderStyle = BorderStyle.Solid;
            }
        }


        //protected void CalculateAmount(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

        //    RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox;
        //    RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox;
        //    TextBox txtBaseAmt = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_BaseAmount].Controls[0] as TextBox;
        //    RadTextBox txtRemark = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as RadTextBox;
        //    RadTextBox txtRemark1 = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark1].Controls[0] as RadTextBox;
        //    RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

        //    txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())).ToString();
        //    if (txtAmount.Text != "")
        //    {
        //        if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
        //        {
        //            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (-1)).ToString();
        //            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (-1)).ToString();
        //        }
        //        else if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
        //        {
        //            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (1)).ToString();
        //            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (1)).ToString();
        //        }
        //    }
        //    if ((sender as RadNumericTextBox).ID == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate.ToString())
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as TextBox);
        //    }
        //}

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //RadComboBox cmbDebitCreditID = varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            My_DataRow = null;
            byte varAccoutDefinitionUsageTypeID = 0;

            if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, Convert.ToInt32(BL_Common.Common.Enum_Acc_MAccountGroup.Expense), 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
                varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Revenue);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);

            }
            else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, Convert.ToInt32(BL_Common.Common.Enum_Acc_MAccountGroup.Revenue), 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
                varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Expense);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);

            }
            else
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                return;
            }
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), Convert.ToDateTime(txtCustomerDebitCreditNoteWOInvdate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtCustomerDebitCreditNoteWOInvdate.Text))), objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, 0);

            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LocalCurrencyID : My_DataRow["CurrencyID"]);
            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? false : My_DataRow["AllowOtherCurrency"]);
            (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = My_DataRow["ExchangeRate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (Convert.ToByte((varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate));
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Enabled = false;
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
            else
            {
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Enabled = true;
            }

            if ((varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
            }
            if (((varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdCustomerDebitCreditNoteWOInvDetailInformation, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv), (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                                 Convert.ToString(ViewState["InvoiceTCDCode"]),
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
                                txtCustomerDebitCreditNoteWOInvoiceno.Text = ViewState["CustomerDebitCreditNoteWOInvNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerDebitCreditNoteWOInvNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerDebitCreditNoteWOInvNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerDebitCreditNoteWOInvNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerDebitCreditNoteWOInvNo"];
                                }
                            }
                            ViewState["CustomerDebitCreditNoteWOInvNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv);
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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
                                        if (varSearchComponent_Grid[2] == grdCustomerDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox);
                                                //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox);
                                                //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            if (((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                            {
                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Enabled = false;
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                }
                                                else if (((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate));
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Enabled = false;
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                }
                                                else
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Enabled = true;
                                                }

                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                                                }
                                            }
                                            else
                                            {
                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate));
                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                            }
                                            Session["grdCustomerDebitCreditNoteWOInv_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerDebitCreditNoteWOInvoiceno.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerDebitCreditNoteWOInvID);
                                            varControlArrayList.Add(txtCustomerDebitCreditNoteWOInvoiceno);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfCustomerDebitCreditNoteWOInvID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtCustomerDebitCreditNoteWOInvoiceno);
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

                                            txtCustomerDebitCreditNoteWOInvoiceno.Text = "";
                                            btnSearch_Click(sender, e);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent_Grid[2] == grdCustomerDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployee].Controls[0] as TextBox);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent_Grid[2] == grdCustomerDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Customer].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox);
                                                //
                                                varControlArrayList.Add(null);//SaleTypeID
                                                varControlArrayList.Add(null);//SaleTypeCode
                                                varControlArrayList.Add(null);//SaleTypeDescription
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OpenLedgerStatement_GeneralLedgerAccountID].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox);
                                                //
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_39, varSearchComponent.Length);
                                                currencyChange((e1.Item as GridEditableItem));

                                                if (((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    ((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).Text = "";
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Text = "";

                                                    ViewState["IsCompleteSearch"] = false;
                                                    (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                                                    grdInvoiceTCD.Rebind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    if (((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" || ((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text == "0")
                                                    {
                                                        ViewState["IsCompleteSearch"] = false;
                                                        (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                                                        grdInvoiceTCD.Rebind();

                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {

                                                        ViewState["IsCompleteSearch"] = true;
                                                        txtSaleTypeGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox), e);

                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox);
                                                    }
                                                }
                                            }
                                        }
                                        if (varSearchComponent_Grid[2] == grdCustomerDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerName].UniqueName].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox);
                                                }
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent_Grid[2] == grdCustomerDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineType].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_PurposeUserDefineTypeCode].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }

                                        if (varSearchComponent_Grid[2] == grdCustomerDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineType].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteNumber].Controls[0] as TextBox));
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup:
                                    {
                                        if (varSearchComponent_Grid[2] == grdCustomerDebitCreditNoteWOInvDetailInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerDebitCreditNoteWOInv_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                string varSaleTypeGroupID = ((e1.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text;
                                                if (varSaleTypeGroupID == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox);
                                                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                                     Convert.ToString(ViewState["PreviousTCDCode"]), 1);

                                                }
                                                else
                                                {
                                                    DataSet DataSet_Get_TCDPurchaseSale = new BL_Common.Form_Common_Method().Get_TCDPurchaseSale(Convert.ToInt32(varSaleTypeGroupID), 1, null);
                                                    if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count > 0)
                                                    {
                                                        AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                                                          Convert.ToString(ViewState["InvoiceTCDCode"]),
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox);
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

        //protected void calCustomerDebitCreditNoteWOInvdate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceCustomerDebitCreditNoteWOInvdate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calCustomerDebitCreditNoteWOInvdate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtCustomerDebitCreditNoteWOInvdate);
        //}

        //protected void calReferenceEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReferenceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReferenceEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReferenceEntryDate);
        //}
        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}

        //protected void calCustomerNoteDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceCustomerNoteDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceCustomerNoteDate");
        //    pceCustomerNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as TextBox));
        //}
        //protected void txtCustomerNoteDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Remark].Controls[0] as TextBox));
        //        }

        //        (itm[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate].FindControl("calCustomerNoteDate") as Calendar).SelectedDate = varSelectedDate;
        //        (itm[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate].FindControl("calCustomerNoteDate") as Calendar).VisibleDate = varSelectedDate;

        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calCustomerNoteDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{

        //    Page page = HttpContext.Current.CurrentHandler as Page;

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate].FindControl("txtCustomerNoteDate") as TextBox));
        //    //ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "onPopupLostFocus(" + (itm[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerNoteDate].FindControl("txtCustomerNoteDate") as TextBox) + ",event);", true);

        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtCustomerDebitCreditNoteWOInvdate.ID)
        //    {
        //        calCustomerDebitCreditNoteWOInvdate.VisibleDate = varDate;
        //        calCustomerDebitCreditNoteWOInvdate.SelectedDate = varDate;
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

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varAccountID, varCustomerDebitCreditNoteWOInvDetailID;
            byte varCurrencyID;
            decimal varAmount, varExchangeRate;

            varAccountID = Convert.ToInt32((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
            varAmount = Convert.ToDecimal((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox).Text));
            varCustomerDebitCreditNoteWOInvDetailID = Convert.ToInt32((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerDebitCreditNoteWOInvDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerDebitCreditNoteWOInvDetailID].Controls[0] as RadNumericTextBox).Text);
            varCurrencyID = Convert.ToByte((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue);
            varExchangeRate = Convert.ToDecimal((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox).Text));

            if (varAccountID == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox));
                }
                return;
            }
            else if (varCurrencyID == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                return;
            }
            else if (varExchangeRate == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ExchangeRate].Controls[0] as TextBox));
                return;
            }
            else if (varAmount == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount].Controls[0] as TextBox));
                return;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv) + "," + Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]) + "," + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "," + varCustomerDebitCreditNoteWOInvDetailID + ",'" + Server.UrlEncode((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + 0 + ",false)", true);
        }
        protected void txtSaleTypeGroupCode_TextChanged(object sender, EventArgs e)//Vivek
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode.ToString()), out My_DataRow, 0);
                ViewState["SearchComponentButtonClicked"] = false;

                (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                string varSaleTypeGroupID = (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text;

                if (varSaleTypeGroupID == "")
                {

                    ViewState["ImageButtonClicked"] = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                   Convert.ToString(ViewState["InvoiceTCDCode"]),
                   Convert.ToString(ViewState["PreviousTCDCode"]), 1);


                }
                else
                {
                    DataSet DataSet_Get_TCDPurchaseSale = new BL_Common.Form_Common_Method().Get_TCDPurchaseSale(Convert.ToInt32(varSaleTypeGroupID), 1, null);
                    if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count > 0)
                    {
                        AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                          Convert.ToString(ViewState["InvoiceTCDCode"]),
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

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_SaleTypeGroupID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroupCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_SaleTypeGroup].Controls[0] as TextBox).Text = "";
                ajxmngr.Alert("Please Provide Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode].Controls[0] as TextBox));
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
                            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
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
                        ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = true;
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
                        //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        //{
                        //    if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == TCDCode)
                        //    {
                        //        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                        //    }
                        //}

                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Clear();

                    }
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;

                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    grdInvoiceTCD.DataBind();
                }
            }
        }
        //TCD ADDED BY Sudhir
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
                grdCustomerDebitCreditNoteWOInvDetailInformation.Rebind();
                return;
            }
            if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount_New(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0], null, null, true);
                grdInvoiceTCD.Rebind();
                CalculateTCDAmount((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet),
                    Convert.ToDouble(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscount.Text)),
                    Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
            }
            objWS_General.Dispose();
        }
        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i]["Amount"]);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_TCDAmount] = Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text));//((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_TCAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Discount] = ((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_TCustomerDebitCreditNoteWOInvoicedetail].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Edit] = true;
                }
            }

            ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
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
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, 0, 0, 0,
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
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv,
                    Convert.ToInt32(ViewState["CustomerDebitCreditNoteWOInvID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]),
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
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]));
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
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]));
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


        protected void grdCustomerDebitCreditNoteWOInvDetailInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            if ((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row["Amount"]);
                    }
                }
                if (e.Column.UniqueName == pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Amount)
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
        //End Sudhir

        protected void Check_For_Grid_New_Row(GridCommandEventArgs e)
        {
            int varDeleteCount = 0;
            for (int i = 0; i < (ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_Delete]) == true)
                {
                    varDeleteCount++;
                }
            }
            if (grdCustomerDebitCreditNoteWOInvDetailInformation.Items.Count - varDeleteCount == 1)
            {
                e.Canceled = true;
                ajxmngr.Alert("Only One Record Allowed In Grid.");
            }
        }

        protected void btnOpenGL_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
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
            int varOrderBy =1;
            bool varShowRemarksParticular = false;
            int varOrganizationunitID = 0;

            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Detail"];
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OpenLedgerStatement_GeneralLedgerAccountID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OpenLedgerStatement_GeneralLedgerAccountID].ToString()) == 0)
                {
                    ajxmngr.Alert("Ledger Account not mapped with provided Customer.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnOpenGL);
                    return;
                }
                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerID].ToString()) == 0)
                {
                    ajxmngr.Alert("Please Provide Customer.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerDebitCreditNoteWOInvDetailInformation, i, pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode);
                    return;
                }
                //if (Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //{
                //    ajxmngr.Alert("Ledger Account not mapped with provided Customer.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Button));
                //    return;
                //}
                varGLAccountID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OpenLedgerStatement_GeneralLedgerAccountID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_OpenLedgerStatement_GeneralLedgerAccountID].ToString());
                //varGLAccountID = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value);
                varFromDate = DateTime.Now.AddDays(-365);
                varToDate = DateTime.Now;
                varCurrencyID = Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"].ToString());

                varChartofaccountID = Convert.ToInt32(objLogin_Information.LoginCompanyChartOfAccountID.ToString());
                varCompanyID = Convert.ToInt32(objLogin_Information.LoginCompanyID.ToString());
                WS_DentaSoft.WS_Reports objWS_Report;
                objWS_Report = new WS_DentaSoft.WS_Reports();

                varOrganizationunitID = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);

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
        }
        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtCustomerDebitCreditNoteWOInvoiceno.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv_Reversal);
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

        protected void dtpCustomerDebitCreditNoteWOInvdate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //Check for Lock setup
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (dtpCustomerDebitCreditNoteWOInvdate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv), Convert.ToInt32(objLogin_Information.LoginUserID), dtpCustomerDebitCreditNoteWOInvdate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                dtpCustomerDebitCreditNoteWOInvdate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerDebitCreditNoteWOInvdate);
                return;
            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["RM_ACC_TCustomerDebitCreditNoteWOInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
            }
            //
        }
    }
}
