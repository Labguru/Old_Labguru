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
    public partial class pg_rm_acc_TCustomerCreditNote_HSN : System.Web.UI.Page
    {

        #region Varibles_Declaration
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_MetaCube.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN = 0;
        const byte pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        string FolderPath = string.Empty;

        const string pconst_grdAccountingInformation_Select = "Select";
        //const string pconst_grdAccountingInformation_Edit = "Edit";
        //const string pconst_grdAccountingInformation_Delete = "Delete";
        const string pconst_grdAccountingInformation_CustomerCreditNoteDetailID = "CustomerCreditNoteDetailID";
        const string pconst_grdAccountingInformation_ReferenceID = "ReferenceID";
        const string pconst_grdAccountingInformation_CustomerCreditNoteID = "CustomerCreditNoteID";
        const string pconst_grdAccountingInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdAccountingInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountingInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountingInformation_AllowOtherCurrency = "AllowOtherCurrency";
        const string pconst_grdAccountingInformation_Amount = "Amount";
        const string pconst_grdAccountingInformation_CostCenter = "CostCenter";
        const string pconst_grdAccountingInformation_TotalAmount = "Amount";
        const string pconst_grdAccountingInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdAccountingInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdAccountingInformation_RefDocID = "RefDocID";
        const string pconst_grdAccountingInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdAccountingInformation_RefDocNo = "RefDocNo";
        const string pconst_grdAccountingInformation_RefDocDate = "RefDocDate";
        const string pconst_grdAccountingInformation_RefDocAmount = "RefDocAmount";
        const string pconst_grdAccountingInformation_RefDocBalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdAccountingInformation_Remark = "Remark";
        const string pconst_grdAccountingInformation_Remark1 = "Remark1";
        const string pconst_grdAccountingInformation_Createdby = "Createdby";
        const string pconst_grdAccountingInformation_CreationDate = "CreationDate";
        const string pconst_grdAccountingInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAccountingInformation_ModificationDate = "ModificationDate";
        const string pconst_grdAccountingInformation_TCDAmount = "TCDAmount";
        const string pconst_grdAccountingInformation_TCAmount = "TCAmount";
        const string pconst_grdAccountingInformation_Discount = "ItemTCDDiscountAmount";

        const string pconst_grdAccountingInformation_IGSTRate = "IGSTRate";
        const string pconst_grdAccountingInformation_IGSTAmount = "IGSTAmount";
        const string pconst_grdAccountingInformation_CGSTRate = "CGSTRate";
        const string pconst_grdAccountingInformation_CGSTAmount = "CGSTAmount";
        const string pconst_grdAccountingInformation_SGSTRate = "SGSTRate";
        const string pconst_grdAccountingInformation_SGSTAmount = "SGSTAmount";


        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCostCenterDetail_Amount = "Amount";



        const int pconst_grdAccountingInformation_ColIndex_Select = 0;
        const int pconst_grdAccountingInformation_ColIndex_CustomerCreditNoteDetailID = 1;
        const int pconst_grdAccountingInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdAccountingInformation_ColIndex_CustomerCreditNoteID = 3;
        const int pconst_grdAccountingInformation_ColIndex_ItemID = 4;
        const int pconst_grdAccountingInformation_ColIndex_ItemCode = 5;
        const int pconst_grdAccountingInformation_ColIndex_Item = 6;
        const int pconst_grdAccountingInformation_ColIndex_BarcodeID = 7;
        const int pconst_grdAccountingInformation_ColIndex_BarcodeDetailID = 8;
        const int pconst_grdAccountingInformation_ColIndex_BarcodeNo = 9;
        const int pconst_grdAccountingInformation_ColIndex_RevenueTypeAccountDefinationID = 10;
        const int pconst_grdAccountingInformation_ColIndex_RevenueTypeAccountDefinationCode = 11;
        const int pconst_grdAccountingInformation_ColIndex_RevenueTypeAccountDefination = 12;
        const int pconst_grdAccountingInformation_ColIndex_JobEntryID = 13;
        const int pconst_grdAccountingInformation_ColIndex_JobEntryReferenceID = 14;
        const int pconst_grdAccountingInformation_ColIndex_JobDesignID = 15;
        const int pconst_grdAccountingInformation_ColIndex_JobEntryNo = 16;
        const int pconst_grdAccountingInformation_ColIndex_JobEntryReferenceEntryNo = 17;
        const int pconst_grdAccountingInformation_ColIndex_Patient = 18;
        const int pconst_grdAccountingInformation_ColIndex_CustomerID = 19;
        const int pconst_grdAccountingInformation_ColIndex_CustomerCode = 20;
        const int pconst_grdAccountingInformation_ColIndex_Customer = 21;
        const int pconst_grdAccountingInformation_ColIndex_ReferenceCustomerID = 22;
        const int pconst_grdAccountingInformation_ColIndex_ReferenceCustomerCode = 23;
        const int pconst_grdAccountingInformation_ColIndex_ReferenceCustomer = 24;
        const int pconst_grdAccountingInformation_ColIndex_ProductID = 25;
        const int pconst_grdAccountingInformation_ColIndex_ProductCode = 26;
        const int pconst_grdAccountingInformation_ColIndex_Product = 27;
        const int pconst_grdAccountingInformation_ColIndex_Tooth = 28;
        const int pconst_grdAccountingInformation_ColIndex_UOMID = 29;
        const int pconst_grdAccountingInformation_ColIndex_UOMCode = 30;
        const int pconst_grdAccountingInformation_ColIndex_UOM = 31;
        const int pconst_grdAccountingInformation_ColIndex_AllowOtherCurrency = 32;
        const int pconst_grdAccountingInformation_ColIndex_Units = 33;
        const int pconst_grdAccountingInformation_ColIndex_Rate = 34;
        const int pconst_grdAccountingInformation_ColIndex_ItemTCDDiscountAmount = 35;
        const int pconst_grdAccountingInformation_ColIndex_Amount = 36;
        const int pconst_grdAccountingInformation_ColIndex_IsStockReturn = 37;
        const int pconst_grdAccountingInformation_ColIndex_BalanceAmount = 38;


        const int pconst_grdAccountingInformation_ColIndex_CGSTRate = 39;
        const int pconst_grdAccountingInformation_ColIndex_CGSTAmount = 40;
        const int pconst_grdAccountingInformation_ColIndex_SGSTRate = 41;
        const int pconst_grdAccountingInformation_ColIndex_SGSTAmount = 42;
        const int pconst_grdAccountingInformation_ColIndex_IGSTRate = 43;
        const int pconst_grdAccountingInformation_ColIndex_IGSTAmount = 44;
        const int pconst_grdAccountingInformation_ColIndex_CGSTSaleTypeID = 45;
        const int pconst_grdAccountingInformation_ColIndex_CGSTSaleTypeTCDID = 46;
        const int pconst_grdAccountingInformation_ColIndex_SGSTSaleTypeID = 47;
        const int pconst_grdAccountingInformation_ColIndex_SGSTSaleTypeTCDID = 48;
        const int pconst_grdAccountingInformation_ColIndex_IGSTSaleTypeID = 49;
        const int pconst_grdAccountingInformation_ColIndex_IGSTSaleTypeTCDID = 50;


        const int pconst_grdAccountingInformation_ColIndex_CostCenter = 51;
        const int pconst_grdAccountingInformation_ColIndex_RefDocSoftwareSubComponentID = 52;
        const int pconst_grdAccountingInformation_ColIndex_RefDocSoftwareSubComponent = 53;
        const int pconst_grdAccountingInformation_ColIndex_RefDocID = 54;
        const int pconst_grdAccountingInformation_ColIndex_RefDocReferenceID = 55;
        const int pconst_grdAccountingInformation_ColIndex_RefDocDetailID = 56;
        const int pconst_grdAccountingInformation_ColIndex_RefDocNo = 57;
        const int pconst_grdAccountingInformation_ColIndex_RefDocDate = 58;
        const int pconst_grdAccountingInformation_ColIndex_RefDocAmount = 59;
        const int pconst_grdAccountingInformation_ColIndex_RefDocBalanceAmount = 60;


        const int pconst_grdAccountingInformation_ColIndex_Remark = 61;
        const int pconst_grdAccountingInformation_ColIndex_Remark1 = 62;
        const int pconst_grdAccountingInformation_ColIndex_CreatedBy = 63;
        const int pconst_grdAccountingInformation_ColIndex_CreationDate = 64;
        const int pconst_grdAccountingInformation_ColIndex_ModifyBy = 65;
        const int pconst_grdAccountingInformation_ColIndex_ModificationDate = 66;
        WS_DentaSoft.WS_Admin objWS_Admin;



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
        const string pconst_grdInvoiceTCD_CalculateGST = "CalculateGST";

        //For TCD

        //For Unused Coupon
        //const string pconst_grdCCDetails_Edit = "Edit";
        //const string pconst_grdCCDetails_Delete = "Delete";
        const string pconst_grdCCDetails_Percentage = "Percentage";
        const string pconst_grdCCDetails_Amount = "Amount";
        const string pconst_grdCCDetails_CouponNo = "CouponNo";
        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationunit.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationUnitDetail.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvNoteType.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvNoteNumber.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNoteDate.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCustomerCodeDetail.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvSalesPerson.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString();
                rqfvSalesPersonDetail.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString();
                rqfvPayTerm.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvCurrencyDetail.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvCustomerNameDetail.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvCustomerTypeDetail.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvcmbReferencedocumenttype.ErrorMessage = (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();

                ////$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute(short varSSCF)
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSSCF + "')");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSSCF + "')");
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

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #endregion


        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] == null ? null : (ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] as DataSet).Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] == null ? null : (ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] as DataSet).Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, false);
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //  BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));


                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                throw ex;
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
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["CustomerCreditNoteID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerCreditNoteID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationunitcode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationunitcode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNoteType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerCreditSoftwareSubComponentID"].ToString();
                cmbNumberingType.Items.Clear();
                Set_Combo_Value_OnTextChange();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.LoginLanguageID, true);
                cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();

                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtCustomerName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerName"].ToString();
                }
                else
                {
                    hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                    txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                    txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                }
                SetCustomerControl();
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                ViewState["CustomerID"] = hdfCustomerID.Value;
                ViewState["CustomerCode"] = txtCustomerCode.Text;
                ViewState["Customer"] = txtCustomerDescription.Text;
                ViewState["CustomerName"] = txtCustomerName.Text;
                ViewState["RecordToBeDeleted"] = false;

                txtNoteNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpNoteDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Amount"].ToString());
                hdfPurposeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeID"].ToString();
                txtPurposeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeCode"].ToString();
                txtPurposeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PurposeUserDefineType"].ToString();

                hdfCustomerNoteTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineTypeID"].ToString();
                txtCustomerNoteTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineTypeCode"].ToString();
                txtCustomerNoteTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineType"].ToString();

                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["BaseAmount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"].ToString();
                txtDiscount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["DiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtGSTAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();

                txtCustomerNoteNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteNumber"].ToString();

                ViewState["BranchID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["BranchID"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"] == DBNull.Value)
                {
                    dtpCustomerNoteDate.SelectedDate = null;
                }
                else
                {
                    dtpCustomerNoteDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"]);
                }
                hdfSaleTypeGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SaleTypeGroupID"].ToString();
                txtSaleTypeGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SaleTypeGroupCode"].ToString();
                txtSaleTypeGroupDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SaleTypeGroup"].ToString();
                hdfSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();

                ViewState["SalesPersonCode"] = txtSalesPersonCode.Text;

                hdfPaytermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPaytermCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayterm.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                cmbcategory.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CategoryID"].ToString(); //rp
                cmbcategory_SelectedIndexChanged(null, null);
                cmbSubCategory.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SubCategoryID"].ToString();
                cmbSubCategory_SelectedIndexChanged(null, null);
                cmbSecondaryCategory.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SecondaryCategoryID"].ToString();
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                currencyChange();
                if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCurrency.Enabled = false;
                }
                else
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                    txtExchangeRate.Enabled = false;
                    cmbCurrency.Enabled = true;
                }
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtParticulars.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                chkAutoAdjust.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["AutoAdjust"].ToString());
                chkCAUC.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["IsUCCN"].ToString());

                if(chkCAUC.Checked)
                {
                    chkCAUC.Visible = true;
                    lnkCouponCodes.Visible = true;
                }
                else
                {
                    chkCAUC.Visible = false;
                    lnkCouponCodes.Visible = false;
                }

                ViewState["UnusedCouponCodes"] = null;

                txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                       Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();

                txtGSTAmount_SC.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount_SC"].ToString());


                //ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, null);
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0, (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet));
                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;
                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                //txtDebitBaseamount.Text = Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text), 0).ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows.Count.ToString());

                
                ViewState["GSTAmount_SC_IGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_IGST"].ToString());
                ViewState["GSTAmount_SC_CGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_CGST"].ToString());
                ViewState["GSTAmount_SC_SGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_SGST"].ToString());

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    txtCustomerCode.Enabled = false;
                    imgbtnCustomerCode.Enabled = false;
                    txtSaleTypeGroupCode.Enabled = false;
                    imgbtnSaleTypeGroupCode.Enabled = false;
                }
                else
                {
                    txtCustomerCode.Enabled = true;
                    imgbtnCustomerCode.Enabled = true;
                    txtSaleTypeGroupCode.Enabled = true;
                    imgbtnSaleTypeGroupCode.Enabled = true;
                }
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                ViewState["StatusID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ActivateRelatedButtons();
                Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = false;
                cmbNoteType.Enabled = false;
                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //objWS_Logistic = new WS_DentaSoft.WS_Logistic();
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_CostCenterDetailDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            if (objLogin_Information.LoginRoleTypeID == 2 &&
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0 &&
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != objLogin_Information.LoginOrganizationUnitID &&
                        BL_Common.Common.const_CheckSession == true)
            {
                ajxmngr.Alert("It seems that you are using Labguru in Multiple Tabs which is not allowed on this page.Kindly re-start Labguru in Single Tab only and proceed.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            SQL_MyDataSet_Detail_Information = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet);
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (txtAdjustmentAmount.Text != "" && txtAdjustmentAmount.Text != null)
                {

                    if (double.Parse(txtAdjustmentAmount.Text) > 0) //Adjustment Amount add by rupesh
                    {

                        if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                            Convert.ToDateTime(dtpNoteDate.SelectedDate),
                            2,
                            Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
                            ) == false)
                        {
                            ajxmngr.Alert("Geleral Ledger Account Not Exists For Adjustment Amount");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                //System Round off Checking
                if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                    Convert.ToDateTime(dtpNoteDate.SelectedDate),
                    7,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
                    ) == false)
                {
                    ajxmngr.Alert("Geleral Ledger Account Not Exists For System Adjustment Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToByte(cmbCurrency.SelectedValue),
                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToDateTime(dtpNoteDate.SelectedDate),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)) == false)
                {
                    ajxmngr.Alert("Customer Account is not available");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToByte(cmbCurrency.SelectedValue),
                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToDateTime(dtpNoteDate.SelectedDate),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)) == false)
                {
                    ajxmngr.Alert("Customer Account is not available");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblNoteDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblNoteDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0], pconst_grdAccountingInformation_Select) == false))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())) < objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())) > objLogin_Information.LoginFinYearEndingDate)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((dtpCustomerNoteDate.SelectedDate != null))
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString())) < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())))
                    {
                        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerNoteDate);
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
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN), Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = SQL_MyDataSet_MultiLanguage_Information;

                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] == null)
                {
                    WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                    SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN), Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, false);

                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] != null)
                {
                    if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet).Tables.Contains("-1".ToString()) == true)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet).Tables["-1".ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                DateTime varInvoiceDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocDate1"]) == null ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocDate1"]);
                DateTime varNoteDate = Convert.ToDateTime(dtpNoteDate.SelectedDate);
                if (varNoteDate.Date < varInvoiceDate.Date)
                {
                    ajxmngr.Alert("Credit Note date can't be less than original invoice date .. ! ");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Select]) == true)
                    {

                        int Referencedocumenttype = Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue);
                        decimal varAmt = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount]);
                        decimal varBalUnits = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]);
                        bool varIsStockReturn = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsStockReturn"].ToString() == "" ? false : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsStockReturn"]);

                        if (Referencedocumenttype == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)
                        {
                            if (varAmt == 0)
                            {
                                if (varIsStockReturn == false)
                                {
                                    ajxmngr.Alert("Stock return selection is compulsory when CN Base amount is zero .. ! ");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, "IsStockReturn", true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                            if (varIsStockReturn == true && varBalUnits == 0)
                            {
                                ajxmngr.Alert("Stock return selection is not allowed when unit is zero .. ! ");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, "IsStockReturn", true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }


                        int varOldUnits = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OldUnits"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OldUnits"]);
                        int varUnits = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]);
                        if (varUnits > varOldUnits)
                        {
                            ajxmngr.Alert("Units can't be greater than original invoice Units .. ! ");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, "Units", true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        decimal varOldRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OldRate"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OldRate"]);
                        decimal varRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]);

                        if (varRate > varOldRate)
                        {
                            ajxmngr.Alert("Rate can't be greater than original invoice Rate .. ! ");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, "Rate", true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //bool varIsStockReturn = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsStockReturn"].ToString() == "" ? false : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsStockReturn"]);
                        decimal varBalanceAmt = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmount"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmount"]);
                        //decimal varAmt = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount]);
                        if (varAmt > varBalanceAmt)
                        {
                            ajxmngr.Alert("Amount cannot be greater than balance amount .. ! ");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //if (varIsStockReturn == true && varAmt != varBalanceAmt)
                        //{
                        //    ajxmngr.Alert("Partial credit not allow when stock is return ... ! ");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }
                }

                decimal RefDocBalanceAmt = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocBalanceAmount"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocBalanceAmount"]);
                decimal NetAmount = Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text);

                if (NetAmount > RefDocBalanceAmt)
                {
                    ajxmngr.Alert("Net Amount can't be greater than Org. invoice balance Amount .. ! ");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Select]) == true)
                    {
                        int varCustomerCreditNoteDetailID;
                        decimal varAmount;
                        varCustomerCreditNoteDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_CustomerCreditNoteDetailID]);
                        varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount]);

                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet).Tables.Contains(i.ToString()) == false)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetailDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN), Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerCreditNoteDetailID, false);

                            if (SQL_MyDataSet_CostCenterDetailDetail_Information.Tables[0].Rows.Count > 0)
                            {
                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetailDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_Select) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet).Tables.Contains(i.ToString()) == true)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_Select) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                byte varReturnValue = 0;
                varReturnValue = objWS_Common.Saving_Validation_For_Customer
                    (BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN,
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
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
                }


                // Validation For Sales Person
                if (Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value) != 0)
                {
                    varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(objLogin_Information.LoginWarehouseID), 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    switch (varReturnValue)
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
                varReturnValue = objWS_Account.RM_ACC_TCustomerDebitCreditNote_SavingValidations(objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfPaytermID.Value == "" ? "0" : hdfPaytermID.Value), Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value), Convert.ToInt32(hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(cmbCustomerType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"].ToString()), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                        {
                            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                        {
                            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                        {
                            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                        {
                            if ((hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                            }
                            else if (txtCustomerName.Text.Trim() != "")
                            {
                                ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                                //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else
                            {
                                ajxmngr.Alert("General Ledger Account not defined");
                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                        {
                            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerNoteTypeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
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

                }


                int referenceDocumentType = Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue);
                if (referenceDocumentType == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
                {
                    if (Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value) > 0)
                    {
                        if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpNoteDate.SelectedDate), Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value),
                        objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)))
                        {
                            ajxmngr.Alert("Applied General Ledger Account is not proper for Customer's Sale Type Group");
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else
                    {
                        if (new BL_Common.Form_Common_Method().Check_SaleTypeGroupID((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value)))
                        {
                            ajxmngr.Alert("Customer Sale Type Group is not defined");
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if ((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete]) == false &&
                           //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                           Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                           BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                            Convert.ToDateTime(dtpEntryDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                            (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
                            ) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCD"]);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }

                if (referenceDocumentType == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
                {
                    //validation for ProductWise Gst Add by rupesh start

                    string[] arrproduct = new string[7];
                    arrproduct[0] = pconst_grdAccountingInformation_Select;
                    arrproduct[1] = "CustomerID";
                    arrproduct[2] = "Customer";
                    arrproduct[3] = "CurrencyID";
                    arrproduct[4] = "JobEntryReferenceID";
                    arrproduct[5] = "ProductID";
                    arrproduct[6] = "Product";
                    DataTable dtProduct;

                    string[] vargstProductWiseEffectDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();
                    DateTime gstProductWiseEffectDate = new DateTime(Convert.ToInt32(vargstProductWiseEffectDate[0]), Convert.ToInt32(vargstProductWiseEffectDate[1]), Convert.ToInt32(vargstProductWiseEffectDate[2]));
                    dtProduct = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].DefaultView.ToTable(true, arrproduct);

                    //for (int i = 0; i < dtProduct.Rows.Count; i++)
                    //{
                    if (Convert.ToDateTime(dtpNoteDate.SelectedDate).Date > gstProductWiseEffectDate.Date)
                    {

                        for (int k = 0; k < dtProduct.Rows.Count; k++)
                        {
                            if (Convert.ToBoolean(dtProduct.Rows[k][pconst_grdAccountingInformation_Select]) == true)
                            {
                                //  add by rupesh start
                                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                                DataSet dspp_CreditNoteHSN_GetProductGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice),
                                   Convert.ToInt32(dtProduct.Rows[k]["ProductID"].ToString()),
                                    Convert.ToInt32(dtProduct.Rows[k]["CustomerID"].ToString()),
                                    Convert.ToInt32(dtProduct.Rows[k]["CurrencyID"].ToString()), 0
                                     , Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));

                                if (dspp_CreditNoteHSN_GetProductGSTRate != null && dspp_CreditNoteHSN_GetProductGSTRate.Tables[1].Rows.Count > 0)
                                {
                                    for (int j = 0; j < dspp_CreditNoteHSN_GetProductGSTRate.Tables[1].Rows.Count; j++)
                                    {
                                        //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TCDID"]),
                                        //    Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                        //    Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                        //    (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        //{
                                        //    ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TypeCode"]);
                                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        //}

                                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType), Convert.ToInt32(dspp_CreditNoteHSN_GetProductGSTRate.Tables[1].Rows[j]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dspp_CreditNoteHSN_GetProductGSTRate.Tables[1].Rows[j]["TypeID"].ToString()),
                                         Convert.ToInt32(dtProduct.Rows[k]["JobEntryReferenceID"].ToString()), 0, 0, 0, 0, Convert.ToInt32(dtProduct.Rows[k]["CurrencyID"].ToString()), 0,
                                         Convert.ToDateTime(dtpNoteDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                          Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        {
                                            ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dspp_CreditNoteHSN_GetProductGSTRate.Tables[1].Rows[j]["TypeCode"].ToString() + "\n" +
                                                 "Customer : " + dtProduct.Rows[k]["Customer"].ToString() + "\n"
                                               + "Product  : " + dtProduct.Rows[k]["Product"].ToString()
                                                );
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                                ViewState["StateID"] = dspp_CreditNoteHSN_GetProductGSTRate.Tables[0].Rows[0]["StateID"];

                                if (Convert.ToInt32(ViewState["StateID"]) == 3)//OU State Not Found
                                {

                                    ajxmngr.Alert("Organization Unit State not found. Kindly Contact to Administrator.");
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                if (Convert.ToInt32(ViewState["StateID"]) == 2)//State Not Found for customer or supplier
                                {

                                    ajxmngr.Alert("Provided Customer State not found :" + (dtProduct.Rows[k]["Customer"].ToString()));
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                //if (Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_IGSTRate]) == 0 ||
                                //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_CGSTRate]) == 0 ||
                                //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_SGSTRate]) == 0)
                                if (dspp_CreditNoteHSN_GetProductGSTRate.Tables[1].Rows.Count == 0)
                                {

                                    ajxmngr.Alert("Product Tax not mapped for Code : " + (dtProduct.Rows[k]["Product"].ToString()));
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                // add by rupesh end

                            }
                        }
                    }

                }
                // }
                if (referenceDocumentType == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice && chkCAUC.Checked == true && ViewState["UnusedCouponCodes"] == null)
                {
                    ajxmngr.Alert("Please select coupons / All coupons are used in this invoice number ");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if(referenceDocumentType == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice && chkCAUC.Checked == true && ViewState["UnusedCouponCodes"] != null)
                {
                    DataRow[] varRow = (ViewState["UnusedCouponCodes"] as DataSet).Tables[0].Select("Select = true");

                    if (varRow.Length == 0)
                    {
                        ajxmngr.Alert("Please select coupons / All coupons are used in this invoice number ");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }


                //ProductWise Gst end

           

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
    try
    {
        Sql_MyDataSet = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"];
        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerCreditNoteID"] = ViewState["CustomerCreditNoteID"];
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationunitcode.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text;
        //Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerCreditSoftwareSubComponentID"] = Convert.ToInt16(cmbNoteType.SelectedValue);
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingDescription.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtNoteNumber.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()));
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeID"] = hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeCode"] = txtPurposeCode.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PurposeUserDefineType"] = txtPurposeDescription.Text;

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineTypeID"] = hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineTypeCode"] = txtCustomerNoteTypeCode.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineType"] = txtCustomerNoteTypeDescription.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["AutoAdjust"] = chkAutoAdjust.Checked;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteNumber"] = txtCustomerNoteNumber.Text;
        //\\
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SaleTypeGroupID"] = hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SaleTypeGroupCode"] = txtSaleTypeGroupCode.Text.Trim();
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SaleTypeGroup"] = txtSaleTypeGroupDescription.Text.Trim();

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["BaseAmount"] = txtGrossAmount.Text.Trim() == "" ? "0" : txtGrossAmount.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"] = txtTCDAmount.Text.Trim() == "" ? "0" : txtTCDAmount.Text.Trim();
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["DiscountAmount"] = txtDiscount.Text == "" ? "0" : txtDiscount.Text.Trim();
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? "0" : txtNetAmount.Text.Trim();
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount"] = txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text.Trim();
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text.Trim();

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CategoryID"] = cmbcategory.SelectedValue == "" ? "0" : cmbcategory.SelectedValue; //rp

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SubCategoryID"] = cmbSubCategory.SelectedValue == "" ? "0" : cmbSubCategory.SelectedValue; //rp
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SecondaryCategoryID"] = cmbSecondaryCategory.SelectedValue == "" ? "0" : cmbSecondaryCategory.SelectedValue; //rp
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["BranchID"] = ViewState["BranchID"];
        //\\
        if (dtpCustomerNoteDate.SelectedDate == null)
        {
            Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"] = DBNull.Value;
        }
        else
        {
            Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString()));
        }

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerID"] = (hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerName"] = txtCustomerName.Text;

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value);
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesPersonCode.Text.Trim();
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesPerson.Text.Trim();

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PayTermID"] = hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPaytermCode.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayterm.Text;

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text;
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text);
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Remark"] = txtParticulars.Text;

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount_SC"] = txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGSTAmount_SC.Text.Trim());

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_IGST"] = ViewState["GSTAmount_SC_IGST"];

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_CGST"] = ViewState["GSTAmount_SC_CGST"];

        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_SGST"] = ViewState["GSTAmount_SC_SGST"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
        if (dtpReversalDate.SelectedDate == null)
        {
            Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
        }
        else
        {
            Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
        }
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

        Sql_MyDataSet.AcceptChanges();
        ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] = Sql_MyDataSet;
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

#region Set_Grid_Value_From_DataSet//Grid New Code

private void Set_Grid_Value_From_DataSet(int varCustomerCreditNoteID, int varReferenceID, bool varFromPageLoad, byte varSituationID, DataSet varDetailDataset)
{
    try
    {
        if (Search_Detail_Information(varCustomerCreditNoteID, varReferenceID, varFromPageLoad, varSituationID, varDetailDataset) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        {


            ViewState["ItemBaseORNot"] = "0";
            //BL_Common.Grid_Common_Function.Clear_Grid(grdAccountingInformation);

            grdAccountingInformation.DataSource = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"];
            grdAccountingInformation.DataBind();
            ViewState["Set_Edit_Delete_Column"] = true;



            if ((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows.Count != 0)
            {
                ViewState["ReferenceDocumentID"] = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["RefDocID"].ToString();
                ViewState["ReferenceDocumentRefID"] = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                string varRefDocSoftwareSubComponentID = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();

                if (varRefDocSoftwareSubComponentID != "" && Convert.ToBoolean((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["Select"].ToString()) == true)
                {
                    cmbReferencedocumenttype.SelectedValue = varRefDocSoftwareSubComponentID;
                    GridColumnChange();
                }

                bool varIsGSTCN = Convert.ToBoolean((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["IsGSTCN"].ToString());

                chkGenerateGSTAmt.Checked = varIsGSTCN;

                txtBulkDiscountPerc.Text = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["BulkDiscountPerc"].ToString();


                if (varIsGSTCN)
                {
                    chkGenerateGSTAmt.Enabled = false;
                    //chkGenerateGSTAmt.Checked = false;
                    //btnCalculateBaseAmount.Enabled = false;
                    ViewState["IsGSTCN"] = varIsGSTCN;
                }
                else
                {
                    ViewState["IsGSTCN"] = varIsGSTCN;
                }

                int varRow = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Select("RevenueTypeAccountDefinationID <> 0").Count();
                if (varRow != 0)
                {
                    ViewState["RevenueTypeAccountDefinationID"] = true;
                }
                else
                {
                    ViewState["RevenueTypeAccountDefinationID"] = false;
                }
                cmbCurrency.SelectedValue = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["CurrencyID"].ToString();
                txtExchangeRate.Text = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["ExchangeRate"].ToString();
                txtExchangeRate.Enabled = false;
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

private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
    (
        int varCustomerCreditNoteID, int varReferenceID, bool varFromClearScreen, byte varSituationID, DataSet varDetailDataset
    )
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
    try
    {
        if (varCustomerCreditNoteID == 0 && varFromClearScreen == true && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
        {
            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountingInformation);
            ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information.Copy();
            ViewState["Rm_acc_TCustomerCreditNote_HSNDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        }
        else if (varCustomerCreditNoteID == 0 && varFromClearScreen == false && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
        {
            (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows.Clear();
            ViewState["Rm_acc_TCustomerCreditNote_HSNDetail_Original"] = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Copy();
        }
        else
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            //Grid New Code
            //*** Screen wise changes for parameter
            returnVal = objWS_Account.RM_ACC_TCustomerCreditNote_Hsn_Search_Detail_Information
                (
                    Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                    0,
                    varReferenceID,
                    varCustomerCreditNoteID,
                    Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                    Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    txtCustomerName.Text.Trim(),
                    Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue),
                    txtRefDocNoForm.Text.Trim(),
                    txtRefDocNoTo.Text.Trim(),
                    Convert.ToDateTime(dtpRefdatefrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdatefrom.SelectedDate.ToString()))),
                    Convert.ToDateTime(dtpRefdateto.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdateto.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtRefDocBalAmtFrom.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRefDocBalAmtFrom.Text),
                    Convert.ToDecimal(txtRefDocBalAmtTo.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRefDocBalAmtTo.Text),
                    Convert.ToInt32(hdfDefaultAccounID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultAccounID.Value),
                    Convert.ToBoolean(chkAutoAdjust.Checked),
                    varSituationID,
                    varDetailDataset,
                    out SQL_MyDataSet_Detail_Information,
                    out SQL_MyDataAdapter,
                      Convert.ToByte(cmbcategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbcategory.SelectedValue)
                      ,txtImpressionNo.Text.Trim()
                      );//rp

            //(Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
            ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
            ViewState["Rm_acc_TCustomerCreditNote_HSNDetail_Original"] = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Copy();
            if ((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows.Count == 0)
            {
                ajxmngr.Alert("No Record(s) Found.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows.Count; i++)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Amount]);
                    double varIGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_IGSTRate]);
                    double varCGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_CGSTRate]);
                    double varSGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_SGSTRate]);

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_IGSTAmount] = Math.Round((((varAmount - 0) * varIGSTRate) / 100), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_CGSTAmount] = Math.Round((((varAmount - 0) * varSGSTRate) / 100), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_SGSTAmount] = Math.Round((((varAmount - 0) * varCGSTRate) / 100), 2);
                }
                ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
            }
            /*if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                {
                    (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                }
                else
                {
                    ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
                }
                ViewState["Rm_acc_TCustomerCreditNote_HSNDetail_Original"] = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Copy();
            }*/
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

#region Search_DefaultUDT()

private void Search_Default_UDT()
{
    objWS_Admin = new WS_DentaSoft.WS_Admin();
    DataSet Sql_MyDataSet = new DataSet();
    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

    SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);
    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    {
        hdfPurposeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
        txtPurposeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Code"].ToString();
        txtPurposeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Description"].ToString();
    }
    else
    {
        hdfPurposeID.Value = "";
        txtPurposeCode.Text = "";
        txtPurposeDescription.Text = "";
    }

    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
    SQL_MyDataAdapter = null;
    Sql_MyDataSet = null;



    SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);
    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    {
        hdfCustomerNoteTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
        txtCustomerNoteTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Code"].ToString();
        txtCustomerNoteTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["Description"].ToString();
    }
    else
    {
        hdfCustomerNoteTypeID.Value = "";
        txtCustomerNoteTypeCode.Text = "";
        txtCustomerNoteTypeDescription.Text = "";
    }



}

#endregion


//private void statusChanged()
//{
//    if ((bool)ViewState["ScreenInEditMode"] == true)
//    {
//        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
//        {
//            pnlReversalInfo.Enabled = true;
//            //lblReversalNumber.Font.Bold = false;
//            lblReversalDate.Font.Bold = true;
//            //lblReversalRemark.Font.Bold = true;
//            //rqfvReversalRemark.Enabled = true;
//            rqfvReversalDate.Enabled = true;
//            //
//            //if(Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
//            //{
//            //    Set_MultiLanguage_Attribute((short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier);
//            //}
//            //else
//            //{
//            //Set_MultiLanguage_Attribute((short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark);
//            //}

//        }
//        else
//        {
//            pnlReversalInfo.Enabled = false;
//            //lblReversalRemark.Font.Bold = false;
//            lblReversalDate.Font.Bold = false;
//            //rqfvReversalRemark.Enabled = false;
//            rqfvReversalDate.Enabled = false;
//            //
//        }
//    }
//    else
//    {
//        pnlReversalInfo.Enabled = true;
//        //lblReversalRemark.Font.Bold = false;
//        lblReversalDate.Font.Bold = false;
//        //rqfvReversalRemark.Enabled = false;
//        rqfvReversalDate.Enabled = false;
//        //
//    }
//}

private void Clear_Page_Control(params bool[] arrArgumentClearPage)
{
    try
    {
        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //*** Screen wise changes
        //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //cmbNoteType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        txtNumberingDescription.Text = "";
        //ViewState["StatusID"] = cmbStatus.SelectedValue;
        ViewState["StatusID"] = 0;
        cmbNumberingType.Enabled = true;
        ViewState["CustomerDebitCreditNoteTCDID"] = 0;
        ViewState["btnGetDatils"] = false;
        if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
        {
            hdfOrganizationunitID.Value = "";
            txtOrganizationunitcode.Text = "";
            txtOrganizationunitdescription.Text = "";
            txtOrganizationunitcode.ReadOnly = false;
            imgbtnOrganizationunit.Enabled = true;
            cmbNumberingType.Items.Clear();
        }
        lblStatusSet.Text = "";
        txtNoteNumber.Text = "";
        dtpNoteDate.SelectedDate = null;
        txtReferenceEntryNumber.Text = "";
        dtpEntryDate.SelectedDate = null;
        lnkbtnViewErrorDetails.Visible = false;

        hdfPurposeID.Value = "";
        txtPurposeCode.Text = "";
        txtPurposeDescription.Text = "";
        hdfCustomerDrCrNoteID.Value = "";

        hdfCustomerNoteTypeID.Value = "";
        txtCustomerNoteTypeCode.Text = "";
        txtCustomerNoteTypeDescription.Text = "";

        hdfSalesPersonID.Value = "";
        txtSalesPersonCode.Text = "";
        txtSalesPerson.Text = "";
        txtImpressionNo.Text = "";

        txtBulkDiscountPerc.Text = "0";
        if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
        {
            chkGenerateGSTAmt.Enabled = true;
            chkGenerateGSTAmt.Checked = false;
            txtBulkDiscountPerc.Enabled = true;
            btnCalculateBaseAmount.Enabled = true;
        }
        else
        {
            chkGenerateGSTAmt.Enabled = false;
            chkGenerateGSTAmt.Checked = false;
            txtBulkDiscountPerc.Enabled = false;
            btnCalculateBaseAmount.Enabled = false;
        }



        //cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

        hdfCustomerID.Value = "";
        txtCustomerCode.Text = "";
        txtCustomerDescription.Text = "";

        hdfSaleTypeGroupID.Value = "";
        txtSaleTypeGroupCode.Text = "";
        txtSaleTypeGroupDescription.Text = "";

        txtCustomerName.Text = "";

        txtCustomerNoteNumber.Text = "";
        dtpCustomerNoteDate.SelectedDate = null;

        hdfPaytermID.Value = "";
        txtPaytermCode.Text = "";
        txtPayterm.Text = "";

        cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        txtExchangeRate.Text = "";

        chkAutoAdjust.Checked = false;

        txtParticulars.Text = "";
        txtGrossAmount.Text = "";
        txtTCDAmount.Text = "";
        txtDiscount.Text = "";
        txtGrossAmount.Text = "";
        txtNetAmount.Text = "";
        txtAdjustmentAmount.Text = "";
        txtNetAmount.Text = "";
        txtNetAmountinINR.Text = "";
        txtGSTAmount.Text = "";
        btnAccountEffect.Visible = false;
        btnAccountEffect_Top.Visible = false;

        txtGSTAmount_SC.Text = "";
        ViewState["GSTAmount_SC_IGST"] = 0;
        ViewState["GSTAmount_SC_CGST"] = 0;
        ViewState["GSTAmount_SC_SGST"] = 0;

                //Grid New Code
                ViewState["CustomerCreditNoteID"] = 0;
        ViewState["BranchID"] = 0;
        ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
        //ViewState["Set_Edit_Delete_Column"] = true;
        ViewState["Detail_Info_Changed"] = false;
        ViewState["RecordToBeDeleted"] = false;
        ViewState["CustomerType"] = 0;
        ViewState["CustomerID"] = 0;
        ViewState["CustomerCode"] = "";
        ViewState["Customer"] = "";
        ViewState["CustomerName"] = "";
        ViewState["SalesPersonCode"] = "";
        ViewState["RecordToBeDeleted"] = false;
        ViewState["Remember_OU"] = "";
        ViewState["Currency"] = "";
        ViewState["RefDocType"] = 0;
        ViewState["RevenueTypeAccountDefinationID"] = false;
        //(ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows.Clear();
        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, null);
        Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0, (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet));
        txtGrossAmount.Text = "";

        //Set_Calendar_Property(dtpNoteDate, objLogin_Information.ServerDate);
        //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
        //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);
        //Set_Calendar_Property(dtpCustomerNoteDate, objLogin_Information.ServerDate);
        //Set_Calendar_Property(dtpRefdatefrom, objLogin_Information.ServerDate);
        //Set_Calendar_Property(dtpRefdateto, objLogin_Information.ServerDate);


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
        cmbReferencedocumenttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        chkCAUC.Checked = false;
        chkCAUC.Visible = false;
        lnkCouponCodes.Visible = false;
        ViewState["UnusedCouponCodes"] = null;
        cmbcategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        cmbSubCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        cmbSecondaryCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
        {
            Set_Default_Value_In_Controls();
        }
        Set_Numbering_System_ViewState();

        cmbNumberingType.Enabled = true;
        //cmbNoteType.Enabled = true;

        txtRefDocBalAmtFrom.Text = "";
        hdfRefDocFromReferenceID.Value = "";
        txtRefDocBalAmtTo.Text = "";
        hdfRefDocNoToReferenceID.Value = "";
        hdfRefDocNoFromID.Value = "";
        hdfRefDocNoToID.Value = "";
        txtRefDocNoForm.Text = "";
        txtRefDocNoTo.Text = "";
        dtpRefdatefrom.SelectedDate = null;
        dtpRefdateto.SelectedDate = null;
        txtDefaultAccount.Text = "";
        txtExchangeRate.Enabled = false;
        hdfAllowOtherCurrency.Value = "";
        hdfDefaultAccounID.Value = "";
        txtDefaultAccountDescription.Text = "";
        ViewState["ScreenInEditMode"] = false;
        ViewState["DataSet_RowCounter"] = -1;
        //statusChanged();
        ActivateRelatedButtons();
        pnlReversalInfo.Enabled = true;
        // lblReversalRemark.Font.Bold = false;
        lblReversalDate.Font.Bold = false;
        //rqfvReversalRemark.Enabled = false;
        //rqfvReversalDate.Enabled = false;

        txtReversalNumber.Text = "";
        dtpReversalDate.SelectedDate = null;
        txtReversalRemark.Text = "";
        hdfGeneralLedgerAccountID.Value = "";

        txtCustomerCode.Enabled = true;
        imgbtnCustomerCode.Enabled = true;
        txtSaleTypeGroupCode.Enabled = true;
        imgbtnSaleTypeGroupCode.Enabled = true;

        Session["Rm_acc_TCustomerCreditNote_HSN_DataAdapter"] = null;
        ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] = null;
        Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
        Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
        Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
        Set_Focus_To_Next_Control(txtOrganizationunitcode);

        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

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

protected void Fill_Combo()
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN), objLogin_Information.LoginLanguageID, true);
    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNoteType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.CustomerDebitCreditNote_NoteType, false, true);
    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.LoginLanguageID, true);
    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.LoginLanguageID, true);
    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbcategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.auto_fi_Acc_Creditnotecategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0, 0);
    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSecondaryCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SecondaryCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

    //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.LoginLanguageID, true);
}
protected void Set_Combo_Value_OnTextChange()
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    if (hdfOrganizationunitID.Value != "")
    {
        // *************this code is commented as numbering system for this page will not be dependent on note type....

        //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
        //{
        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
        //}
        //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
        //{
        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
        //}

        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

    }
}


protected void Set_Default_Value_In_Controls()
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
    //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
    //cmbNoteType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage);
    cmbNoteType.SelectedValue = "12081";
    foreach (RadComboBoxItem item in cmbNoteType.Items)
    {
        if (item.Value == "12072")
        {
            item.Enabled = false;
        }
    }
    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.LoginLanguageID, true);
    cmbNoteType.Enabled = false;
    dtpNoteDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
    dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
    //Set_Calendar_Property(dtpNoteDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
    //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

    cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
    Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
    SetCustomerControl();
    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
    {
        txtOrganizationunitcode.Text = objLogin_Information.LoginOrganizationUnitCode;
        txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
        hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
        txtOrganizationunitcode.ReadOnly = true;
        imgbtnOrganizationunit.Enabled = false;
        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        {
            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();

        }
        else
        {
            txtNumberingDescription.Text = "";
            cmbNumberingType.Items.Clear();
        }

    }
    else
    {
        txtOrganizationunitcode.Text = "";
        txtOrganizationunitdescription.Text = "";
        hdfOrganizationunitID.Value = "";
        txtOrganizationunitcode.ReadOnly = false;
        imgbtnOrganizationunit.Enabled = true;
    }
    currencyChange();
    if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        cmbCurrency.Enabled = false;
    }
    else
    {
        txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
        txtExchangeRate.Enabled = false;
        cmbCurrency.Enabled = true;
    }

    Search_Default_UDT();
    if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
    {
        chkAutoAdjust.Checked = true;
    }
    else
    {
        chkAutoAdjust.Checked = false;
    }

    if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
    {
        chkCAUC.Visible = true;
        lnkCouponCodes.Visible = true;
    }
    else
    {
        chkCAUC.Visible = false;
        lnkCouponCodes.Visible = false;
    }

            cmbcategory_SelectedIndexChanged(null, null);
}

protected void Set_Focus_To_Next_Control(object sender)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    if (sender == txtOrganizationunitcode || sender == imgbtnOrganizationunit)
    {
        if (txtOrganizationunitcode.Text == "" && txtOrganizationunitcode.ReadOnly == false)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
        }
        else if ((cmbNoteType.SelectedValue == "" || cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && cmbNoteType.Enabled == true)
        {
            Set_Focus_To_Next_Control(cmbNoteType);
        }
        else if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && cmbNoteType.Enabled == true)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
        }
        else if (dtpNoteDate.SelectedDate.ToString() == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
        }
        else if (dtpEntryDate.SelectedDate.ToString() == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
        }
        else
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        }
    }
    else if (sender == cmbNumberingType)
    {
        if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
        }
        else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
        }
        else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
        }

        else if (dtpNoteDate.SelectedDate.ToString() == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
        }
        else if (dtpEntryDate.SelectedDate.ToString() == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
        }
        else
        {
            Set_Focus_To_Next_Control(cmbCustomerType);
        }
    }
    else if (sender == txtNoteNumber || sender == imgbtnNoteNumber)
    {
        if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
        }
        else if (dtpNoteDate.SelectedDate.ToString() == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
        }
        else
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
        }
    }
    //else if (sender == cmbStatus)
    //{
    //    if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbStatus.SelectedValue == "")
    //    {
    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
    //    }
    //    else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Common_Status.Reverse)))
    //    {
    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
    //    }
    //    else if (cmbNumberingType.SelectedValue == "" || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
    //    {
    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
    //    }
    //    else if (dtpNoteDate.SelectedDate.ToString() == "")
    //    {
    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
    //    }
    //    else if (dtpEntryDate.SelectedDate.ToString() == "")
    //    {
    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);

    //    }
    //    else
    //    {
    //        Set_Focus_To_Next_Control(cmbCustomerType);
    //    }
    //}
    else if (sender == dtpNoteDate)
    {
        if (dtpNoteDate.SelectedDate.ToString() == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
        }
        else if (dtpEntryDate.SelectedDate.ToString() == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);

        }
        else
        {
            Set_Focus_To_Next_Control(cmbCustomerType);
        }
    }
    else if (sender == dtpEntryDate)
    {
        if (dtpEntryDate.SelectedDate.ToString() == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);

        }
        else
        {
            Set_Focus_To_Next_Control(cmbCustomerType);
        }
    }
    else if (sender == cmbNoteType)
    {
        if (cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNoteType.SelectedValue == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
        }
        else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
        }
        else
        {
            Set_Focus_To_Next_Control(cmbNumberingType);
        }

    }
    else if (sender == cmbCustomerType)
    {
        if (cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNoteType.SelectedValue == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
        }
        else if (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false)
        {
            Set_Focus_To_Next_Control(txtCustomerCode);
        }
        else if (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false)
        {
            Set_Focus_To_Next_Control(txtCustomerName);
        }
    }
    else if (sender == txtCustomerCode || sender == imgbtnCustomerCode)
    {
        if (txtCustomerCode.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        }
        else
        {
            Set_Focus_To_Next_Control(cmbCurrency);
        }
    }
    else if (sender == txtCustomerName || sender == imgbtnCustomerName)
    {
        if (txtCustomerName.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
        }
        else
        {
            Set_Focus_To_Next_Control(cmbCurrency);
        }
    }
    else if (sender == txtCustomerNoteTypeCode || sender == imgbtnCustomerNoteTypeCode)
    {
        if (txtCustomerNoteTypeCode.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerNoteTypeCode);
        }
        else
        {
            Set_Focus_To_Next_Control(txtSalesPersonCode);
        }
    }
    else if (sender == txtPurposeCode || sender == imgbtnPurposeCode)
    {
        if (txtPurposeCode.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
        }
        else
        {
            Set_Focus_To_Next_Control(cmbCurrency);
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtPayterm);
        }
    }
    else if (sender == txtPaytermCode || sender == imgbtnPayterm)
    {
        if (txtPaytermCode.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
        }
        else
        {
            Set_Focus_To_Next_Control(cmbCurrency);
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbPayMode);
        }
    }

    else if (sender == txtSalesPersonCode || sender == imgbtnSalesPerson)
    {
        if (txtSalesPersonCode.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
        }
        else
        {
            Set_Focus_To_Next_Control(cmbCurrency);
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbPayMode);
        }
    }

    else if (sender == cmbCurrency)
    {

        if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
        }
        else
        {
            if (txtExchangeRate.ReadOnly == false && txtExchangeRate.Enabled == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
            else if (txtGrossAmount.Text.Trim() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGrossAmount);
            }
            else if (chkAutoAdjust.Checked == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGrossAmount);
            }
            else
            {
                Set_Focus_To_Next_Control(cmbReferencedocumenttype);
            }
        }
    }

    else if (sender == cmbReferencedocumenttype)
    {
        if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
        }
        else
        {
            Set_Focus_To_Next_Control(txtRefDocNoForm);
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
        }
    }
    else if (sender == txtRefDocNoForm)
    {
        if (txtRefDocNoForm.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
        }
        else
        {
            Set_Focus_To_Next_Control(txtRefDocNoTo);
            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
        }
    }
    else if (sender == txtRefDocNoTo)
    {
        if (txtRefDocNoTo.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
        }
        else
        {
            Set_Focus_To_Next_Control(txtDefaultAccount);
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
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
            Set_Focus_To_Next_Control(dtpRefdateto);
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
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
            Set_Focus_To_Next_Control(txtDefaultAccount);
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
        }
    }
    else if (sender == txtDefaultAccount)
    {
        if (txtDefaultAccount.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
        }
        else
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
        }
    }
    else
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
    }

}


protected void Set_Atribute_For_Search_Component_And_Link_Window()
{
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, txtNoteNumber, txtNoteNumber.ID, imgbtnNoteNumber.ID, "", 0, "");
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode, txtOrganizationunitcode.ID, imgbtnOrganizationunit.ID, "", 0, "");
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPurposeCode, txtPurposeCode.ID, imgbtnPurposeCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose);
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtCustomerNoteTypeCode, txtCustomerNoteTypeCode.ID, imgbtnCustomerNoteTypeCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType);
    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPaytermCode, txtPaytermCode.ID, imgbtnPayterm.ID, "", 0, "");
    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPaytermCode, txtPaytermCode.ID, imgbtnPayterm.ID, "", 0, "");

    //   BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtDefaultAccount, txtDefaultAccount.ID, imgbtnDefaultAccount.ID, "", 0, "");
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtDefaultAccount, txtDefaultAccount.ID, imgbtnDefaultAccount.ID, "", 0, "");

    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.Ten, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_DebitCreditNote_Reversal);
    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPerson.ID, "", 0, "");
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPerson.ID, "", 0, "");

    // By Vikram
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingDescription, txtNumberingDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN);
    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtSaleTypeGroupCode, txtSaleTypeGroupCode.ID, imgbtnSaleTypeGroupCode.ID, "", 0, "");//Vivek
}

protected void imgbtnNoteNumber_click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    DataRow My_DataRow;
    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, txtNoteNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtNoteNumber.ID, out My_DataRow);
    ViewState["ImageButtonClicked"] = false;
    if (My_DataRow["TransactionNumber"].ToString() != "")
    {
        hdfCustomerDrCrNoteID.Value = My_DataRow["ID"].ToString();
        txtNoteNumber.Text = My_DataRow["TransactionNumber"].ToString();
        dtpNoteDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
        ViewState["Search_From_TextChange"] = true;
        btnSearch_Click(sender, e);
    }
    else
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
    }
}




protected void imgbtnOrganizationunit_click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtOrganizationunitcode_TextChanged(sender, e);
}
protected void imgbtnPurposeCode_click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtPurposeCode_TextChanged(sender, e);
}

protected void imgbtnCustomerCode_click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtCustomerCode_TextChanged(sender, e);
}

protected void imgbtnSalesPerson_Click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtSalesPersonCode_TextChanged(sender, e);
}

protected void imgbtnCustomerNoteTypeCode_click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtCustomerNoteTypeCode_TextChanged(sender, e);
}

protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtReversalNumber_TextChanged(sender, e);
}
protected void imgbtnPayterm_click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtPaytermCode_TextChanged(sender, e);
}
protected void imgbtnRefDocNoForm_Click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtRefDocNoForm_TextChanged(sender, e);
}

protected void imgbtnDefaultAccount_Click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtDefaultAccount_TextChanged(sender, e);
}
protected void imgbtnCustomerName_Click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtCustomerName_TextChanged(sender, e);
}
protected void imgbtnSaleTypeGroupCode_click(object sender, EventArgs e)
{
    ViewState["ImageButtonClicked"] = true;
    txtSaleTypeGroupCode_TextChanged(sender, e);
}
protected void txtSaleTypeGroupCode_TextChanged(object sender, EventArgs e)//Vivek
{
    if (txtCustomerCode.Text != "")
    {
        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        DataRow My_DataRow;

        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtSaleTypeGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeGroupCode.ID, out My_DataRow, 0);

        hdfSaleTypeGroupID.Value = My_DataRow["ID"].ToString();
        txtSaleTypeGroupCode.Text = My_DataRow["Code"].ToString();
        txtSaleTypeGroupDescription.Text = My_DataRow["Description"].ToString();

        if (txtSaleTypeGroupCode.Text == "")
        {
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
        }
        else
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
        }
    }
    else
    {
        txtSaleTypeGroupCode.Text = "";
        txtSaleTypeGroupDescription.Text = "";
        ajxmngr.Alert("Please Provide Customer.");
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
    }
}
protected void btnGetDetail_Click(object sender, EventArgs e)
{
    try
    {
        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);

        if (Convert.ToInt32(cmbcategory.SelectedValue == "" ? "0" : cmbcategory.SelectedValue) == 0)
        {
            ajxmngr.Alert("Please Select Category.");
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbcategory);
            return;
        }
        if (Convert.ToInt32(cmbSubCategory.SelectedValue == "" ? "0" : cmbSubCategory.SelectedValue) == 0)
        {
            ajxmngr.Alert("Please Select Sub Category.");
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);
            return;
        }
                //if (Convert.ToInt32(cmbSecondaryCategory.SelectedValue == "" ? "0" : cmbSecondaryCategory.SelectedValue) == 0)
                //{
                //    ajxmngr.Alert("Please Select Secondary Category.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSecondaryCategory);
                //    return;
                //}


        //if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice && chkCAUC.Checked == true && (ViewState["UnusedCouponCodes"] == null))
        //{
        //    ajxmngr.Alert("All coupons are used in this invoice number");
        //    return;
        //}

                if (txtRefDocNoForm.Text != "")
        {
            if (Convert.ToBoolean(ViewState["RecordToBeDeleted"]) == true)
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.One, ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] == null ? null : (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet));
            }
            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.One, ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] == null ? null : (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet));
            }
            int varReferencedocumenttype = Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue);
            ViewState["btnGetDatils"] = true;

            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), true, varReferencedocumenttype, (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet));


            for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = "0";
            }

        }
        else
        {
            ajxmngr.Alert("Please Provide Invoice No.");
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
        }
    }
    catch (Exception ex)
    {
        ajxmngr.Alert(ex.Message);
        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
    }
}

#region Activate_Related_Buttons

private void ActivateRelatedButtons()
{
    if ((bool)ViewState["ScreenInEditMode"] == true)
    {
        //lnkbtnUploadDocument.Enabled = true;
        //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerCreditNoteID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN + "," + 0 + ")");


        string pattern = "[\\~#%&*{}/:<>?|\"-]";
        string replacement = "-";
        Regex regEx = new Regex(pattern);
        string varCode = Regex.Replace(regEx.Replace(txtNoteNumber.Text.Trim(), replacement), @"\s+", " ");
        lnkbtnUploadDocument.Enabled = true;
        string varFormName = "CUSTOMER CREDIT NOTE / SALE RETURN";
        int varFolderID = (int)BL_Common.Common.Enum_FolderID.CustomerCreditNoteSaleReturn;
        lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerCreditNoteID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
            SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
            ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

            //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, hlnkHelp);
            //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerDebitCreditNote);

            Fill_Combo();

            Set_Validator_Error_Message();
            ViewState["IsGSTCN"] = false;
            ViewState["StatusID"] = 0;
            //ViewState["StatusID"] = cmbStatus.SelectedValue;
            ViewState["RecordWise_Max_AmendmentNo"] = 0;
            ViewState["Set_Edit_Delete_Column"] = true;
            ViewState["Set_Edit_Delete_Column_CC"] = true;
            ViewState["Detail_Info_Changed"] = false;
            ViewState["CustomerType"] = "";
            ViewState["RefDocType"] = "";
            ViewState["ScreenInEditMode"] = false;
            ViewState["DataSet_RowCounter"] = -1;
            ViewState["CustomerID"] = 0;
            ViewState["CustomerCode"] = "";
            ViewState["SalesPersonCode"] = "";
            ViewState["Customer"] = "";
            ViewState["CustomerName"] = "";
            ViewState["CustomerCreditNoteID"] = 0;
            ViewState["BranchID"] = 0;
            ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
            ViewState["RecordToBeDeleted"] = false;
            ViewState["Remember_OU"] = "";
            ViewState["Currency"] = "";
            ViewState["CustomerDebitCreditNoteTCDID"] = 0;
            ViewState["btnGetDatils"] = false;
            ViewState["RevenueTypeAccountDefinationID"] = false;
            ViewState["GSTAmount_SC_IGST"] = 0;
            ViewState["GSTAmount_SC_CGST"] = 0;
            ViewState["GSTAmount_SC_SGST"] = 0;
                    DateTime dt = new BL_Common.Form_Common_Method().GSTEffectiveDate_CustomerInvoice();
            ViewState["GSTEffectiveDate_CustomerInvoice"] = dt.ToString("yyyy-MM-dd");
            ViewState["UnusedCouponCodes"] = null;

            Set_Default_Value_In_Controls();
            Set_Combo_Value_OnTextChange();
            cmbcategory_SelectedIndexChanged(null, null);
            //statusChanged();
            ActivateRelatedButtons();
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, (byte)BL_Common.Common.Enum_SituationID.None, null);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountingInformation, null);
            Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0, (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet));
            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
            lnkbtnViewErrorDetails.Visible = false;
            Set_Atribute_For_Search_Component_And_Link_Window();

            Set_Operation_Button();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);

            Search_Default_UDT();
            //if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
            //{
            //    ViewState["AutomaticNumberingSystem"] = true;
            //    rqfvNoteNumber.Enabled = false;

            //}
            //else
            //{
            //    ViewState["AutomaticNumberingSystem"] = false;
            //    rqfvNoteNumber.Enabled = true;

            //}

            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

            if (Request["TransactionNumber"] != null)
            {
                ViewState["Search_From_TextChange"] = true;
                txtNoteNumber.Text = Request["TransactionNumber"].ToString();
                btnSearch_Click(sender, e);
            }
            dtpNoteDate_SelectedDateChanged(null, null);
        }
        catch (Exception ex)
        {
            ajxmngr.Alert(ex.Message);
            // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
        }
        finally
        {
            objWS_Account = null;
            objLogin_Information = null;
        }
    }
}

#region Insert_Record
private int Insert_Record(bool varFromAuthorized, out int varCustomerCreditNoteID)
{
    objWS_Account = new WS_DentaSoft.WS_Account();

    string varTransactionnumberout = "";
    varCustomerCreditNoteID = 0;
    int varError_Number = 0;
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    objWS_General = new WS_DentaSoft.WS_General();
    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
    try
    {

        //*** Screen wise changes for parameters
        varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNote_HSN_Insert(
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    //objLogin_Information.LoginCompanyFinYearReferenceID,
                    //Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    1,
                    Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                    Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                    txtNoteNumber.Text.Trim(),
                    Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(),
                    Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                    Convert.ToInt32(hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value),
                    chkAutoAdjust.Checked,
                    Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                    Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    txtCustomerName.Text.Trim(),
                    txtCustomerNoteNumber.Text.Trim(),
                    Convert.ToDateTime(dtpCustomerNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString()))),
                    Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text),
                    Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                    txtParticulars.Text.Trim(),
                    (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value),
                    (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet),
                    ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet).Copy()),
                    out varTransactionnumberout, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                                Convert.ToDecimal(txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text),
                                Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue),
                                chkGenerateGSTAmt.Checked,
                                Convert.ToInt32(cmbcategory.SelectedValue == "" ? "0" : cmbcategory.SelectedValue),
                                 Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text),
                                  Convert.ToInt32(cmbSubCategory.SelectedValue == "" ? "0" : cmbSubCategory.SelectedValue),
                                   Convert.ToInt32(cmbSecondaryCategory.SelectedValue == "" ? "0" : cmbSecondaryCategory.SelectedValue),
                                   Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]),
                            Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]),
                            Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"]), chkCAUC.Checked, txtRefDocNoForm.Text, (ViewState["UnusedCouponCodes"] as DataSet));

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
        {
            if (varFromAuthorized)
            {
                //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                //ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            ViewState["FromAuthorized"] = varFromAuthorized;
            ViewState["CustomerCreditNoteNo"] = varTransactionnumberout;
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
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

            }
        }

    }
    catch (Exception ex)
    {
        varError_Number = -1;
        ajxmngr.Alert(ex.Message);
        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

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
        varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNote_HSN_Update(
                Convert.ToInt32(ViewState["CustomerCreditNoteID"]),
                Convert.ToInt32(ViewState["ReferenceID"]),
                1,
                Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                txtNoteNumber.Text.Trim(),
                Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                txtReferenceEntryNumber.Text.Trim(),
                Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                Convert.ToInt32(hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value),
                chkAutoAdjust.Checked,
                Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                txtCustomerName.Text.Trim(),
                txtCustomerNoteNumber.Text,
                Convert.ToDateTime(dtpCustomerNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString()))),
                Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text),
                Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                txtParticulars.Text.Trim(),
                (bool)ViewState["AutomaticNumberingSystem"], Convert.ToBoolean(ViewState["RecordToBeDeleted"]), varFromAuthorized, Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value),
                (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet),
                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] as DataSet).Copy()), (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                                Convert.ToDecimal(txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text),
                                Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue),
                                Convert.ToInt32(cmbcategory.SelectedValue == "" ? "0" : cmbcategory.SelectedValue),
                                 Convert.ToInt32(cmbSubCategory.SelectedValue == "" ? "0" : cmbSubCategory.SelectedValue),
                                  Convert.ToInt32(cmbSecondaryCategory.SelectedValue == "" ? "0" : cmbSecondaryCategory.SelectedValue),
                                  Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]),
                            Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]),
                            Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"]));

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
                Set_Control_Value_From_DataSet((ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                //Set_Control_Value_From_DataSet((Session["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
            }
            //$$$ If update into dataset is not sucessful
            else
            {
                Clear_Page_Control();


                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            }
            Set_Operation_Button();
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
        }
    }
    catch (Exception ex)
    {
        varError_Number = -1;
        ajxmngr.Alert(ex.Message);
        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
    }
    finally
    {
        objWS_Account = null;
        objLogin_Information = null;
    }
    return varError_Number;
}
#endregion

protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    DataRow My_DataRow;
    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, objLogin_Information.LoginReferenceID, 0, 0, txtReversalNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Ten);
    if (My_DataRow["ID"].ToString() != "")
    {
        hdfCustomerDrCrNoteID.Value = My_DataRow["ID"].ToString();
        txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
        ViewState["Search_From_TextChange"] = true;
        txtNoteNumber.Text = "";
        btnSearch_Click(sender, e);
    }
    else
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
    }
    ViewState["ImageButtonClicked"] = false;

}

protected void btnSave_Click(object sender, EventArgs e)
{
    //Grid New Code
    if (Page.IsValid)
    {
        objWS_General = new WS_DentaSoft.WS_General();
        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] != null))
        {
            //DataRow[] varRow = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Select("Select = true and IsStockReturn = true");
            //if (varRow.Length != 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myconfirm", "FnConfirm();", true);
            //}
            //string confirmValue = Request.Form["confirm_value"];

            //if (confirmValue == "Yes")
            //{
            //ViewState["Save_Confirmation"] = false;
            //
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                btnCalculate_Click(null, null);
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;

                    int varCustomerCreditNoteID = 0;
                    int varError_Number = 0;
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
                        }
                    }
                    else
                    {
                        varError_Number = Insert_Record(true, out varCustomerCreditNoteID);
                    }
                }
            }
            //}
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
        if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
        {
            SearchResult = objWS_Account.RM_ACC_TCustomerDebitCreditNote_HSN_Search(
                Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID),
                //Convert.ToInt32(hdfCustomerDrCrNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerDrCrNoteID.Value),
                0,
                //objLogin_Information.LoginCompanyFinYearReferenceID,
                0,
                0, 0,
                txtNoteNumber.Text.Trim(),
                objLogin_Information.NullDate,
                "",
                objLogin_Information.NullDate,
                txtReversalNumber.Text.Trim(),
                objLogin_Information.NullDate,
                0,
                0,
                0,
                0,
                0,
                "",
                "",
                objLogin_Information.NullDate,
                0,
                0,
                "",
                "", 0,
                out Sql_MyDataSet,
                out SQL_MyDataAdapter);
            ViewState["Search_From_TextChange"] = false;
        }
        //Search_Component
        else
        {
            //*** Screen wise changes for parameter
            SearchResult = objWS_Account.RM_ACC_TCustomerDebitCreditNote_HSN_Search(
                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                0,
                0,
                Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                txtNoteNumber.Text.Trim(),
                Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                txtReferenceEntryNumber.Text.Trim(),
                Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                txtReversalNumber.Text.Trim(),
                Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                Convert.ToInt32(hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value),
                Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                txtCustomerName.Text.Trim(),
                txtCustomerNoteNumber.Text.Trim(),
                Convert.ToDateTime(dtpCustomerNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString()))),
                Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                txtParticulars.Text.Trim(), txtReversalRemark.Text.Trim(), 0, out Sql_MyDataSet,
                out SQL_MyDataAdapter);
        }
        //$$$ If in search system found records
        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        {
            ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] = Sql_MyDataSet;
            Session["Rm_acc_TCustomerCreditNote_HSN_DataAdapter"] = SQL_MyDataAdapter;

            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            ViewState["ScreenInEditMode"] = true;
            ViewState["btnGetDatils"] = false;

            Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
            Set_Operation_Button();
            btnSave.Enabled = false;
            btnSave_Top.Enabled = false;
            chkGenerateGSTAmt.Enabled = false;
            txtBulkDiscountPerc.Enabled = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);

            lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
    }
    finally
    {
        objWS_Account = null;
        Sql_MyDataSet = null;
        SQL_MyDataAdapter = null;
        objLogin_Information = null;
    }

}
protected void btnPrint_Click(object sender, EventArgs e)
{
    if (txtNoteNumber.Text.Trim() == "")
    {
        ajxmngr.Alert("Print not available");
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
        return;

    }
    if (Convert.ToInt32(ViewState["StatusID"]) == 0 || Convert.ToInt32(ViewState["StatusID"]) == 1)
    {
        ajxmngr.Alert("Credit note not yet authorized, You can print only after it is authorized.");
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
        return;

    }

    string varOUName = "";
    string varOUNameForLogo = "";
    objWS_Report = new WS_DentaSoft.WS_Reports();
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    int varReferencedocumenttype = Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue);

    ReportDocument myReportDocument = new ReportDocument();

    if (varReferencedocumenttype == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)
    {
        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_Credit.rpt"));
    }
    else if (varReferencedocumenttype == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
    {
        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_pp_CustomerInvoice_Credit.rpt"));

        varOUName = txtOrganizationunitdescription.Text;
        varOUNameForLogo = txtOrganizationunitcode.Text;  //change by rupesh get ou Logo by Ou code
        FolderPath = "/OULogo/";
        myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (varOUNameForLogo) + ".jpg") + "\"";
        string varFolderPath = "/QRCode/";
        myReportDocument.DataDefinition.FormulaFields["QRCode"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + varFolderPath) + (varOUName) + ".jpg") + "\"";
    }
    else if (varReferencedocumenttype == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
    {
        if (Convert.ToBoolean(ViewState["RevenueTypeAccountDefinationID"]) == true)
        {
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_TCustomerDirectInvoice_NIB_Credit.rpt"));
        }
        else
        {
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_TCustomerDirectInvoice_IB_Credit.rpt"));
        }
    }


    if (objWS_Report.Customer_Debit_Credit_Note_HSN(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(ViewState["CustomerCreditNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), varReferencedocumenttype,
                Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), Convert.ToInt32(cmbCurrency.SelectedValue == "" ? "0" : cmbCurrency.SelectedValue),
               Convert.ToInt32(ViewState["BranchID"].ToString() == "" ? "0" : ViewState["BranchID"]), varOUName) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
    {
        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
        return;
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
            SQL_MyDataAdapter = (SqlDataAdapter)Session["Rm_acc_TCustomerCreditNote_HSN_DataAdapter"];
            SQL_MyDataAdapter.Fill(Sql_MyDataSet);

            //$$$ If in search system found records
            if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
            {
                ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] = Sql_MyDataSet;

                if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows.Count)
                {
                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                }
                Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        Set_Control_Value_From_DataSet((ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

        Set_Navigate_Button();

        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
    }
    catch (Exception ex)
    {
        ajxmngr.Alert(ex.Message);
        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
    }
}

protected void lnkbtnNext_Click(object sender, EventArgs e)
{
    try
    {
        ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

        Set_Control_Value_From_DataSet((ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
        Set_Navigate_Button();

        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
    }
    catch (Exception ex)
    {
        ajxmngr.Alert(ex.Message);
        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
    }
}

protected void lnkbtnGo_Click(object sender, EventArgs e)
{
    int varMoveToRecordCounter;
    DataSet Sql_MyDataSet = new DataSet();

    try
    {
        Sql_MyDataSet = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"];

        varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

        //$$$ If provided record count information valid.
        if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows.Count) && ((varMoveToRecordCounter) >= 0))
        {
            ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

            Set_Control_Value_From_DataSet((ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

            Set_Navigate_Button();

            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
        }
        //$$$ If provided record count information is not valid.
        else
        {

            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
        }
    }
    catch (Exception ex)
    {
        ajxmngr.Alert(ex.Message);
        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
    }
}

private void SetSelectColumn()
{
    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
    SQL_MyDataSet_Detail_Information = ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet;
    if (SQL_MyDataSet_Detail_Information != null)
    {
        for (int i = 0; i < grdAccountingInformation.MasterTableView.Items.Count; i++)
        {
            (grdAccountingInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Select]);
        }
    }
}


protected void grdAccountingInformation_PreRender(object source, EventArgs e)
{
    if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
    {
        for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
        {
            grdAccountingInformation.Items[i].Edit = true;
        }
        grdAccountingInformation.Rebind();
        ViewState["Set_Edit_Delete_Column"] = false;
    }
}

//Grid New Code
protected void grdAccountingInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
{
    if (e.RebindReason == GridRebindReason.ExplicitRebind)
    {
        grdAccountingInformation.DataSource = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0];
    }
}

//Grid New Code
//$$$ Sets edit grid row controls style property as per requirement.
protected void grdAccountingInformation_ItemDataBound(object sender, GridItemEventArgs e)
{
    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountingInformation, e);
    BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
    {
        GridEditableItem item = (GridEditableItem)e.Item;

        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAccountingInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, "Rate", BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, "Units", BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

        ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
        ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

        ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).ReadOnly = true;
        ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

        ((e.Item as GridEditableItem)["BalanceAmount"].Controls[0] as TextBox).ReadOnly = true;
        ((e.Item as GridEditableItem)["BalanceAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

        //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Enabled = false;
        //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

        ((e.Item as GridEditableItem)["ItemTCDDiscountAmount"].Controls[0] as TextBox).ReadOnly = true;
        ((e.Item as GridEditableItem)["ItemTCDDiscountAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
        //((e.Item as GridEditableItem)["Units"].Controls[0] as TextBox).ReadOnly = true;
        //((e.Item as GridEditableItem)["Units"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
        //((e.Item as GridEditableItem)["Rate"].Controls[0] as TextBox).ReadOnly = true;
        //((e.Item as GridEditableItem)["Rate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
        ((e.Item as GridEditableItem)["RefDocDate"].Controls[0] as TextBox).ReadOnly = true;
        ((e.Item as GridEditableItem)["RefDocDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

        ViewState["RowIndex"] = grdAccountingInformation.Items.Count;
        if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
        {
            ((e.Item as GridEditableItem)["JobEntryReferenceEntryNo"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["Patient"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["ReferenceCustomer"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["ProductCode"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["Product"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["Tooth"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["CGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["CGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["SGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["SGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["IGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["IGSTAmount"].Controls[0] as TextBox).ReadOnly = true;

            ((e.Item as GridEditableItem)["JobEntryReferenceEntryNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["Patient"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["ReferenceCustomer"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["ProductCode"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["Product"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["Tooth"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["JobEntryNo"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["JobEntryNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["CGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["CGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["SGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["SGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["IGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["IGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
        }
        else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)
        {
            ((e.Item as GridEditableItem)["Item"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["BarcodeNo"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["CGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["CGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["SGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["SGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["IGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["IGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["UOMCode"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["UOM"].Controls[0] as TextBox).ReadOnly = true;


            ((e.Item as GridEditableItem)["UOM"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["UOMCode"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["Item"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["BarcodeNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["CGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["CGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["SGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["SGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["IGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["IGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
        }
        else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
        {
            ((e.Item as GridEditableItem)["RevenueTypeAccountDefination"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["RevenueTypeAccountDefination"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            ((e.Item as GridEditableItem)["Item"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["Item"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            ((e.Item as GridEditableItem)["UOMCode"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["UOM"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["UOM"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["UOMCode"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            ((e.Item as GridEditableItem)["CGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["CGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["SGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["SGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["IGSTRate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["IGSTAmount"].Controls[0] as TextBox).ReadOnly = true;

            ((e.Item as GridEditableItem)["CGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["CGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["SGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["SGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["IGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["IGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            if (chkCAUC.Checked)
            {                
                ((e.Item as GridEditableItem)["Units"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["Rate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["Amount"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["Select"].FindControl("chkSelectAll") as CheckBox).Checked = true;
                ((e.Item as GridEditableItem)["Select"].FindControl("chkSelectAll") as CheckBox).Enabled = false;


                ((e.Item as GridEditableItem)["Units"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)["Rate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)["Amount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)["Select"].FindControl("chkSelectAll") as CheckBox).BorderStyle = BorderStyle.None;


            }
        }

        if (((e.Item as GridEditableItem)["IsStockReturn1"].Controls[0] as CheckBox).Checked == true)
        {
            ((e.Item as GridEditableItem)["IsStockReturn"].Controls[0] as CheckBox).Enabled = false;
        }

        if (((e.Item as GridEditableItem)["Select"].FindControl("chkSelectAll") as CheckBox).Checked == true &&
                                    Convert.ToInt32(((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CustomerCreditNoteDetailID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CustomerCreditNoteDetailID].Controls[0] as RadNumericTextBox).Text) != 0)
        {
            //((CheckBox)(e.Item as GridEditableItem).FindControl("headerChkbox")).Enabled = false;
            ((e.Item as GridEditableItem)["Select"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
            //((e.Item as GridEditableItem).FindControl("headerChkbox") as CheckBox).Enabled = false;
            ((e.Item as GridEditableItem)["Amount"].Controls[0] as TextBox).Enabled = false;
            ((e.Item as GridEditableItem)["Amount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            ((e.Item as GridEditableItem)["Rate"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["Rate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            ((e.Item as GridEditableItem)["Units"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["Units"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            //((e.Item as GridEditableItem)["ItemTCDDiscountAmount"].Controls[0] as TextBox).ReadOnly = true;
            //((e.Item as GridEditableItem)["ItemTCDDiscountAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            ((e.Item as GridEditableItem)["Remark"].Controls[0] as TextBox).ReadOnly = true;
            ((e.Item as GridEditableItem)["Remark"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            ((e.Item as GridEditableItem)["IsStockReturn"].Controls[0] as CheckBox).Enabled = false;
            btnSave.Enabled = false;
            btnSave_Top.Enabled = false;
           }
              
           ((e.Item as GridEditableItem)["IsStockReturn"].Controls[0] as CheckBox).Attributes.Add("onclick", "return ClickConfirmation();");

    }
}
protected void grdAccountingInformation_ItemCreated(object sender, GridItemEventArgs e)
{
    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
    {
        GridEditableItem item = (GridEditableItem)e.Item;
        //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount_Discount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)["Units"].Controls[0] as TextBox), ((e.Item as GridEditableItem)["Rate"].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_Discount].Controls[0] as TextBox));
        BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdAccountingInformation, pconst_grdAccountingInformation_Amount);
        //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)["Units"].Controls[0] as TextBox), ((e.Item as GridEditableItem)["Rate"].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
    }
}

protected void cmbRefDocSoftwareSubComponent_SelectedIndexChanged(object sender, EventArgs e)
{
    GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

    if (Convert.ToInt16((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) != 0)
    {
        if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
        }
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);
    }
    else
    {
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = false;
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox);
    }
    (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
    (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
    (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = "";
    (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = "";
    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";

}

protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
{
    //**** Call Reference_QuickSearch ***
    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
    DataRow My_DataRow;
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

    if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
    {
        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, (sender as TextBox).Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToString(txtCustomerName.Text.Trim()), 0, 0, BL_Common.Common.Enum_SituationID.None);

        (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
        if (My_DataRow["TransactionDate"].ToString() != "")
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
        else
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["Amount"].ToString());
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = My_DataRow["BalanceAmount"].ToString();

    }
    else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
    {
        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, (sender as TextBox).Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

        (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
        if (My_DataRow["TransactionDate"].ToString() != "")
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
        else
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["Amount"].ToString());
        (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = My_DataRow["BalanceAmount"].ToString();
    }

    hdfSearchComponent.Value = "";

    ViewState["SearchComponentButtonClicked"] = false;
    if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text != "")
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox);
    else
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);

}

protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
{
    //statusChanged();
    // Set_Focus_To_Next_Control(cmbStatus);
}
protected void cmbReferencedocumenttype_SelectedIndexChanged(object sender, EventArgs e)
{
    txtRefDocNoForm.Text = "";
    hdfRefDocNoFromID.Value = "";
    hdfRefDocFromReferenceID.Value = "";
    dtpRefdatefrom.SelectedDate = null;
    txtImpressionNo.Text = "";
    txtRefDocNoTo.Text = "";
    hdfRefDocNoToID.Value = "";
    hdfRefDocNoToReferenceID.Value = "";
    dtpRefdateto.SelectedDate = null;
    txtRefDocBalAmtFrom.Text = "";
    txtRefDocBalAmtTo.Text = "";
    txtDefaultAccount.Text = "";
    hdfDefaultAccounID.Value = "";

    Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);

    if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) != 0)
    {
        ViewState["RefDocType"] = cmbReferencedocumenttype.SelectedValue;
    }

    if (grdAccountingInformation.Items.Count != 0)
    {
        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
        ViewState["ConfirmationPostBack_RefDoc"] = true;
        return;
    }

    txtBulkDiscountPerc.Text = "0";
    if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
    {
        chkGenerateGSTAmt.Enabled = true;
        chkGenerateGSTAmt.Checked = false;
        txtBulkDiscountPerc.Enabled = true;
        btnCalculateBaseAmount.Enabled = true;
        //txtImpressionNo.Enabled = true;
        lblImpressionNo.Text = "Imp No.";
        chkCAUC.Visible = false;
        chkCAUC.Checked = false;
        lnkCouponCodes.Visible = false;
    }
    else
    {
        chkGenerateGSTAmt.Enabled = false;
        chkGenerateGSTAmt.Checked = false;
        txtBulkDiscountPerc.Enabled = false;
        btnCalculateBaseAmount.Enabled = false;
        //txtImpressionNo.Enabled = false;
        lblImpressionNo.Text = "Item Code";

        if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
        {
            chkCAUC.Visible = true;
            lnkCouponCodes.Visible = true;
        }
        else
        {
            chkCAUC.Visible = false;
            chkCAUC.Checked = false;
            lnkCouponCodes.Visible = false;
        }
    }

    
    GridColumnChange();
}

public void GridColumnChange()
{
    if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
    {
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IsStockReturn].Visible = false;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_JobEntryNo].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_JobEntryReferenceEntryNo].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Patient].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_ReferenceCustomer].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_ProductCode].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Product].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Tooth].Visible = true;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Item].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_BarcodeNo].Visible = false;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_RevenueTypeAccountDefination].Visible = false;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_UOM].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTAmount].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTAmount].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTAmount].Visible = true;
    }
    else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)
    {
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IsStockReturn].Visible = true;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Item].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_BarcodeNo].Visible = true;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_JobEntryNo].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_JobEntryReferenceEntryNo].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Patient].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_ReferenceCustomer].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_ProductCode].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Product].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Tooth].Visible = false;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_RevenueTypeAccountDefination].Visible = false;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTAmount].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTAmount].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTAmount].Visible = true;
    }
    else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
    {
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_RevenueTypeAccountDefination].Visible = true;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IsStockReturn].Visible = false;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Item].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_BarcodeNo].Visible = false;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_JobEntryNo].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_JobEntryReferenceEntryNo].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Patient].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_ReferenceCustomer].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_ProductCode].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Product].Visible = false;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Tooth].Visible = false;

        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTAmount].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTAmount].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTRate].Visible = true;
        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTAmount].Visible = true;
    }
    grdAccountingInformation.Rebind();
}

private void Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise()
{

    if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
    {
        //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
    }
    else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
    {
        //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

    }
    else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale)))
    {
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
    }
    else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
    }

    else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)))
    {
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

    }
    else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument)))
    {
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
    }
    else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)))
    {
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
    }
    else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)))
    {
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
    }
    //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note)))
    //{
    //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
    //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
    //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

    //}
    //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note)))
    //{
    //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
    //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
    //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

    //}
}

protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
{
    if (grdAccountingInformation.Items.Count != 0 && hdfCustomerID.Value != "")
    {
        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
        ViewState["ConfirmationPostBack_RefDocType"] = true;
        return;
    }
    else
    {
        SetCustomerControl();
        ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
    }


}

private void SetCustomerControl()
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
    {
        hdfCustomerID.Value = "";
        //hdfCustomerBranchID.Value = "";
        lblCustomerCode.Font.Bold = false;
        //lblCustomerBranch.Font.Bold = false;
        txtCustomerCode.Text = "";
        txtCustomerDescription.Text = "";
        //txtCustomerBranchCode.Text = "";
        // txtCustomerBranch.Text = "";
        txtCustomerCode.ReadOnly = true;
        //txtCustomerBranchCode.ReadOnly = true;
        imgbtnCustomerCode.Enabled = false;
        imgbtnCustomerName.Enabled = true;
        //imgbtnCustomerBranch.Enabled = false;

        txtCustomerName.ReadOnly = false;
        lblCustomerName.Font.Bold = true;

        rqfvCustomerCodeDetail.Enabled = false;
        rqfvCustomerNameDetail.Enabled = true;
        rqfvCustomerCode.Enabled = false;

        rqfvCustomerName.Enabled = true;
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);

        //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //{
        //    Set_MultiLanguage_Attribute(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier));
        //}
        //else
        //{
        //    Set_MultiLanguage_Attribute(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.GateEntry_Purchase_Order));
        //}

    }
    else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
    {
        lblCustomerCode.Font.Bold = true;
        //lblCustomerBranch.Font.Bold = true;

        txtCustomerCode.ReadOnly = false;
        //txtCustomerBranchCode.ReadOnly = false;
        imgbtnCustomerCode.Enabled = true;
        //imgbtnCustomerBranch.Enabled = true;

        txtCustomerName.Text = "";
        txtCustomerName.ReadOnly = true;
        lblCustomerName.Font.Bold = false;
        imgbtnCustomerName.Enabled = false;

        rqfvCustomerNameDetail.Enabled = false;

        rqfvCustomerCodeDetail.Enabled = true;
        rqfvCustomerName.Enabled = false;

        rqfvCustomerCode.Enabled = true;

        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

    }
    else
    {
        hdfCustomerID.Value = "";
        // hdfCustomerBranchID.Value = "";
        txtCustomerCode.Text = "";
        txtCustomerDescription.Text = "";
        // txtCustomerBranchCode.Text = "";
        // txtCustomerBranch.Text = "";
        txtCustomerCode.ReadOnly = true;
        // txtCustomerBranchCode.ReadOnly = true;
        imgbtnCustomerCode.Enabled = false;
        imgbtnCustomerName.Enabled = false;
        // imgbtnCustomerBranch.Enabled = false;
        lblCustomerCode.Font.Bold = false;
        // lblCustomerBranch.Font.Bold = false;

        txtCustomerName.Text = "";
        txtCustomerName.ReadOnly = true;
        lblCustomerName.Font.Bold = false;

        rqfvCustomerCodeDetail.Enabled = false;

        rqfvCustomerNameDetail.Enabled = false;
        rqfvCustomerCode.Enabled = false;

        rqfvCustomerName.Enabled = false;
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);

    }
}

protected void txtRefDocNoForm_TextChanged(object sender, EventArgs e)
{

    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    DataRow My_DataRow = null;
    //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

    //New Code - Nikhil
    if (hdfOrganizationunitID.Value == "" || hdfOrganizationunitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
        return;
    }
    if (cmbCustomerType.SelectedValue == "" || cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
        return;
    }
    if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text.Trim() == "")
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
        return;
    }
    if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfCustomerID.Value == "" || hdfCustomerID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        return;
    }

    //New Code - Nikhil


    if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
    }
    else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
    {
        if (chkCAUC.Checked)
        {
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Thirteen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToString(txtCustomerName.Text.Trim()), 0, 0, BL_Common.Common.Enum_SituationID.Thirteen, 0);
        }
        else
        {
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToString(txtCustomerName.Text.Trim()), 0, 0, BL_Common.Common.Enum_SituationID.Twelve, 0);
        }

        hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
        hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
        txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
        if (My_DataRow["TransactionDate"].ToString() != "")
            dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
        else
            dtpRefdatefrom.SelectedDate = null;
        txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();

    }
    else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
    {
        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
        objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_SituationID.Twelve);

        hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
        hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
        txtRefDocNoForm.Text = My_DataRow["Code"].ToString();

        if (My_DataRow["TransactionDate"].ToString() != "")
            dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
        else
            dtpRefdatefrom.SelectedDate = null;

    }
    else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
    {
        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtRefDocNoForm.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow,
        objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtRefDocNoForm.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Twelve, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

        hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
        hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
        txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();

        if (My_DataRow["TransactionDate"].ToString() != "")
            dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
        else
            dtpRefdatefrom.SelectedDate = null;

    }
    ViewState["ImageButtonClicked"] = false;

    if (hdfRefDocNoFromID.Value != "")
    {
        objWS_Account = new WS_DentaSoft.WS_Account();
        string varErrorMsg = "";

        varErrorMsg = objWS_Account.Check_CreditNote_Available
                     (Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoFromID.Value),
                      Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocFromReferenceID.Value),
                      Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue)
                      );
        if (varErrorMsg != "")
        {
            hdfRefDocNoFromID.Value = "";
            hdfRefDocFromReferenceID.Value = "";
            txtRefDocNoForm.Text = "";
            txtRefDocBalAmtFrom.Text = "";
            dtpRefdatefrom.SelectedDate = null;

            ajxmngr.Alert(varErrorMsg);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
            return;
        }
    }

    if (hdfRefDocNoFromID.Value == "" || hdfRefDocNoFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        txtRefDocNoForm.Text = "";
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
    }
    else
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
    }

}
protected void txtDefaultAccount_TextChanged(object sender, EventArgs e)
{
    DataRow My_DataRow = null;

    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtDefaultAccount.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultAccount.ID, out My_DataRow, objLogin_Information.LoginCompanyID, txtDefaultAccount.Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtDefaultAccount.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultAccount.ID, out My_DataRow,
   //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate,objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
   BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtDefaultAccount.Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Income_Expenditure, false, 0, 0, 0);

    hdfDefaultAccounID.Value = My_DataRow["ID"].ToString();
    txtDefaultAccount.Text = My_DataRow["Code"].ToString();
    txtDefaultAccountDescription.Text = My_DataRow["Description"].ToString();
    hdfAllowOtherCurrency.Value = My_DataRow["AllowOtherCurrency"].ToString();


    ViewState["ImageButtonClicked"] = false;
    if (hdfDefaultAccounID.Value == "" || hdfDefaultAccounID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
    }
    else
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
    }

}

//Grid New Code
private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    try
    {
        //if (varColumnUniqueName == pconst_grdAccountingInformation_GeneralLedgerAccountID && Convert.ToInt32(ViewState["ItemBaseORNot"].ToString()) == 12140)
        //{
        //    ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

        //    //if (objLogin_Information.MultiLanguageSupported == true)
        //    //{
        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccountCode, false);
        //    //}
        //    //else
        //    //{
        //    //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccount, false);
        //    //}
        //}
        if (varColumnUniqueName == pconst_grdAccountingInformation_RefDocSoftwareSubComponentID)
        {
            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_RefDocSoftwareSubComponentID, false);
        }
        if (varColumnUniqueName == pconst_grdAccountingInformation_RefDocNo)
        {
            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_RefDocNo, false);
        }

        if (varColumnUniqueName == pconst_grdAccountingInformation_Amount)
        {
            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_Amount, false);
        }

    }
    catch (Exception ex)
    {
        ajxmngr.Alert(ex.Message);
        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
        throw ex;
    }
}

//multilanguage
//Grid New Code
//private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
//{
//    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
//    try
//    {
//        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
//        {
//            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"];
//            DataRow DataSet_Row = null;
//            string varCompulsary_Column_UniqueName;

//            if (e.Item.OwnerTableView.IsItemInserted)
//            {
//                DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
//            }
//            else
//            {
//                DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
//            }

//            BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

//            if (varCompulsary_Column_UniqueName != "")
//            {
//                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
//                e.Canceled = true;
//            }
//            else
//            {
//                if (e.Canceled == false)
//                {
//                    ViewState["Detail_Info_Changed"] = true;
//                    if (e.Item.OwnerTableView.IsItemInserted)
//                    {
//                        DataSet_Row[pconst_grdAccountingInformation_Delete] = false;
//                        DataSet_Row[pconst_grdAccountingInformation_CustomerCreditNoteDetailID] = 0;
//                        //DataSet_Row[pconst_grdAccountingInformation_ActualRate] = grdAccountingInformation.Items[e.Item.ItemIndex][pconst_grdAccountingInformation_ActualRate].ToString();

//                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

//                        ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
//                        grdAccountingInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
//                    }
//                    else
//                    {
//                        DataSet_Row[pconst_grdAccountingInformation_Edit] = true;
//                        ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
//                    }
//                    //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountingInformation.Items.Count + " );", true);
//                }
//            }
//        }
//        else if (e.CommandName == RadGrid.DeleteCommandName)
//        {
//            ViewState["Detail_Info_Changed"] = true;
//            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"];
//            SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete].ToString()));
//            ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
//        }
//    }
//    catch (Exception ex)
//    {

//        e.Canceled = true;
//        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
//        ajxmngr.Alert(ex.Message);


//    }
//    finally
//    {
//        SQL_MyDataSet_Detail_Information = null;
//    }
//}

protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
{
    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
    DataRow My_DataRow = null;
    System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    byte varAccoutDefinitionUsageTypeID = 0;

    if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
    {
        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, Convert.ToInt32(BL_Common.Common.Enum_Acc_MAccountGroup.Expense), 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
        varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Revenue);
        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);

    }
    else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
    {
        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, Convert.ToInt32(BL_Common.Common.Enum_Acc_MAccountGroup.Revenue), 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
        varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Expense);
        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);

    }
    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate,objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

    (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
    (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
    (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
    (varGridEditableItem[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? false : My_DataRow["AllowOtherCurrency"]);

    hdfSearchComponent.Value = "";

    ViewState["SearchComponentButtonClicked"] = false;
    if ((varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
    {
        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varGridEditableItem.ItemIndex, pconst_grdAccountingInformation_Amount, false);
    }
    else
    {
        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varGridEditableItem.ItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccountCode, false);
    }
}


//protected void txtCostCenter_TextChanged(object sender, EventArgs e)
//{
//    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
//    DataRow My_DataRow;
//    System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

//    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_CostCenterCode.ToString()), out My_DataRow);
//    (varGridEditableItem[pconst_grdAccountingInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
//    (varGridEditableItem[pconst_grdAccountingInformation_CostCenterCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
//    (varGridEditableItem[pconst_grdAccountingInformation_CostCenter].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
//    ViewState["SearchComponentButtonClicked"] = false;
//}

//protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
//{//**** Call Reference_QuickSearch ***
//    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
//    DataRow My_DataRow;
//    System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

//    if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
//    {
//        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow);
//        (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
//        (varGridEditableItem[pconst_grdAccountingInformation_ReferenceID].Controls[0] as TextBox).Text = My_DataRow["ReferenceID"].ToString();
//        (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
//        (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = My_DataRow["TransactionDate"].ToString();
//        //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();

//    }
//    else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
//    {
//        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow);
//        (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
//        (varGridEditableItem[pconst_grdAccountingInformation_ReferenceID].Controls[0] as TextBox).Text = My_DataRow["ReferenceID"].ToString();
//        (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
//        (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = My_DataRow["TransactionDate"].ToString();
//        //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();

//    }
//    ViewState["SearchComponentButtonClicked"] = false;
//}

protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
{
    //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    //DataRow My_DataRow;
    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, cmbNumberingType.SelectedValue, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), cmbNumberingType.ID, out My_DataRow, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(cmbNumberingType.SelectedValue));
    //ViewState["ImageButtonClicked"] = false;
    //txtNumberingDescription.Text = My_DataRow["Description"].ToString();
    txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
    Set_Numbering_System_ViewState();
}
protected void cmbNoteType_SelectedIndexChanged(object sender, EventArgs e)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    cmbNumberingType.Items.Clear();
    //if (hdfOrganizationunitID.Value != "")
    //{
    //    //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
    //    //{
    //    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

    //    //}
    //    //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
    //    //{
    //    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

    //    //}

    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

    //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //    {
    //        txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
    //        Set_Numbering_System_ViewState();
    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);

    //    }
    //    else
    //    {
    //        txtNumberingDescription.Text = "";
    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
    //        //Set_Focus_To_Next_Control(sender as Control);
    //        //Set_Focus_To_Next_Control();
    //    }
    //}
    //else
    //{
    //    //txtCustomerCode.Text = "";
    //    ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
    //}
    // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.LoginLanguageID, true);
    cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
    if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
    {
        chkAutoAdjust.Checked = true;
    }
    else
    {
        chkAutoAdjust.Checked = false;
    }
}
private void Set_Numbering_System_ViewState()
{
    if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
    {
    }
    else if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingType.Manual)))
    {
        ViewState["AutomaticNumberingSystem"] = false;
        lblNoteNumber.Font.Bold = true;
        lblNoteNumber.Font.Italic = false;
        rqfvNoteNumber.Enabled = true;
    }
    else
    {
        ViewState["AutomaticNumberingSystem"] = true;
        lblNoteNumber.Font.Bold = false;
        lblNoteNumber.Font.Italic = true;
        rqfvNoteNumber.Enabled = false;
    }
    Set_Focus_To_Next_Control(txtOrganizationunitcode);
}


protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
{
    if (grdAccountingInformation.Items.Count != 0)
    {
        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
        ViewState["ConfirmationPostBack_RefDocCode"] = true;
        return;
    }
    if (hdfOrganizationunitID.Value != "")
    {
        if ((cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            hdfSaleTypeGroupID.Value = My_DataRow["SaleTypeGroupID"].ToString();
            txtSaleTypeGroupCode.Text = My_DataRow["SaleTypeGroupCode"].ToString();
            txtSaleTypeGroupDescription.Text = My_DataRow["SaleTypeGroup"].ToString();
            ViewState["CustomerID"] = hdfCustomerID.Value;
            ViewState["CustomerCode"] = txtCustomerCode.Text;
            ViewState["Customer"] = txtCustomerDescription.Text;
            hdfGeneralLedgerAccountID.Value = My_DataRow["GeneralLedgerAccountID"].ToString();
            if (hdfSaleTypeGroupID.Value != "" || hdfSaleTypeGroupID.Value != "0")
            {
                lblSaleTypeGroupCode.Font.Bold = true;
                txtSaleTypeGroupCode.Enabled = true;
                txtSaleTypeGroupDescription.Enabled = true;
            }
            currencyChange();
            if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbCurrency.Enabled = false;
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.Enabled = false;
                cmbCurrency.Enabled = true;
            }

            if (hdfCustomerID.Value == "")
            {
                cmbCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
            }

        }
        else
        {
            txtCustomerCode.Text = "";
            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
        }
    }
    else
    {
        txtCustomerCode.Text = "";
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
    }
}
protected void txtCustomerName_TextChanged(object sender, EventArgs e)
{
    //if (grdAccountingInformation.Items.Count != 0)
    //{
    //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
    //    ViewState["ConfirmationPostBack_RefDocName"] = true;
    //    return;
    //}
    if (hdfOrganizationunitID.Value != "")
    {

        DataRow My_DataRow;
        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, txtCustomerName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
        txtCustomerName.Text = My_DataRow["CustomerName"].ToString();
        ViewState["CustomerName"] = txtCustomerName.Text;
        if (txtCustomerName.Text == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
        }
        else
        {
            Set_Focus_To_Next_Control(txtCustomerName);
        }
        ViewState["ImageButtonClicked"] = false;
    }
    else
    {
        txtCustomerName.Text = "";
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
    }
}

protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    if (hdfOrganizationunitID.Value == "")
    {
        txtSalesPersonCode.Text = "";
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
        return;
    }

    DataRow My_DataRow;
    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);
    // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);
    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow,
       (byte)BL_Common.Common.Enum_SituationID.Nineteen, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
       );
    hdfSalesPersonID.Value = My_DataRow["ID"].ToString();
    txtSalesPersonCode.Text = My_DataRow["Code"].ToString();
    txtSalesPerson.Text = My_DataRow["Description"].ToString();
    //Set_Focus_To_Next_Control(txtSalesPersonCode);
    if (hdfSalesPersonID.Value == "")
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
    }
    else
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
    }
    ViewState["ImageButtonClicked"] = false;

    ViewState["SalesPersonCode"] = txtSalesPersonCode.Text;
}

protected void txtPurposeCode_TextChanged(object sender, EventArgs e)
{
    if (hdfOrganizationunitID.Value != "")
    {
        DataRow My_DataRow;
        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPurposeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurposeCode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose, txtPurposeCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);
        ViewState["ImageButtonClicked"] = false;
        hdfPurposeID.Value = My_DataRow["ID"].ToString();
        txtPurposeCode.Text = My_DataRow["Code"].ToString();
        txtPurposeDescription.Text = My_DataRow["Description"].ToString();
        if (hdfPurposeID.Value == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
        }
        else
        {
            Set_Focus_To_Next_Control(cmbCurrency);
        }
    }
    else
    {
        txtPurposeCode.Text = "";
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
    }

}

protected void txtCustomerNoteTypeCode_TextChanged(object sender, EventArgs e)
{
    if (hdfOrganizationunitID.Value != "")
    {
        DataRow My_DataRow;
        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtCustomerNoteTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerNoteTypeCode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType, txtCustomerNoteTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
        ViewState["ImageButtonClicked"] = false;
        hdfCustomerNoteTypeID.Value = My_DataRow["ID"].ToString();
        txtCustomerNoteTypeCode.Text = My_DataRow["Code"].ToString();
        txtCustomerNoteTypeDescription.Text = My_DataRow["Description"].ToString();
        if (hdfCustomerNoteTypeID.Value == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerNoteTypeCode);
        }
        else
        {
            Set_Focus_To_Next_Control(txtCustomerNoteTypeCode);
        }
    }
    else
    {
        txtCustomerNoteTypeCode.Text = "";
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
    }

}


protected void txtOrganizationunitcode_TextChanged(object sender, EventArgs e)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    if (grdAccountingInformation.Items.Count != 0)
    {
        //BL_Common.Error_Message.ShowConfirm((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
        ViewState["ConfirmationPostBack_OU"] = true;
        return;
    }

    DataRow My_DataRow;
    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationunitcode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationunitcode.Text.Trim());
    ViewState["ImageButtonClicked"] = false;
    hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
    txtOrganizationunitcode.Text = My_DataRow["Code"].ToString();
    txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();


    if (hdfOrganizationunitID.Value == "")
    {
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
        cmbNumberingType.Items.Clear();
        txtNumberingDescription.Text = "";
    }
    else
    {
        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitdescription);
        //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
        //{
        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
        //}
        //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
        //{
        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
        //}

        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        {
            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);

        }
        else
        {
            txtNumberingDescription.Text = "";
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            //Set_Focus_To_Next_Control(sender as Control);
            //Set_Focus_To_Next_Control();
        }
    }
    if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
    {
        hdfCustomerID.Value = "";
        txtCustomerCode.Text = "";
        txtCustomerDescription.Text = "";

        cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
        currencyChange();
        if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        {
            cmbCurrency.Enabled = false;
        }
        else
        {
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
            txtExchangeRate.Enabled = false;
            cmbCurrency.Enabled = true;
        }
        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);
    }
    ViewState["Remember_OU"] = txtOrganizationunitcode.Text.Trim();
    //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
    Set_Focus_To_Next_Control(txtOrganizationunitcode);
}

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
        if (cmbNumberingType.Items.Count == 1 && cmbNumberingType.Items[0].Text == "")
        {
            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }
        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
    }
}

#endregion

protected void txtPaytermCode_TextChanged(object sender, EventArgs e)
{
    if (hdfOrganizationunitID.Value != "")
    {
        DataRow My_DataRow;
        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPaytermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPaytermCode.ID, out My_DataRow, 0, 0, txtPaytermCode.Text, 0, 0, false, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
        ViewState["ImageButtonClicked"] = false;
        hdfPaytermID.Value = My_DataRow["ID"].ToString();
        txtPaytermCode.Text = My_DataRow["Code"].ToString();
        txtPayterm.Text = My_DataRow["Description"].ToString();
        if (hdfPaytermID.Value == "")
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
        }
        else
        {
            Set_Focus_To_Next_Control(txtPurposeCode);
        }
    }
    else
    {
        txtPayterm.Text = "";
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
    }
}

protected void dsRefDocSoftwareSubComponentID_Init(object sender, EventArgs e)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.LoginLanguageID, true);
}

protected void btnSearchComponent_Click(object sender, EventArgs e)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    if (hdfSearchComponent.Value != "")
    {
        string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

        ViewState["SearchComponentButtonClicked"] = true;
        if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
            if (objLogin_Information.MultiLanguageSupported == true)
            {
                txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
            }
            else
            {
                txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox), e);
            }
        }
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
        else
        {
            if (hdfSearchComponent.Value != "")
            {
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue))
                {
                    txtRefDocNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), e);
                }
                else if (Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice) || Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                    {
                        txtRefDocNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        ViewState["SearchComponentButtonClicked"] = false;
    }
}

protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    if (grdAccountingInformation.Items.Count != 0)
    {
        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
        ViewState["ConfirmationPostBack_Currency"] = true;
        return;
    }
    currencyChange();
    if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        cmbCurrency.Enabled = false;
    }
    else
    {
        txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
        txtExchangeRate.Enabled = false;
        cmbCurrency.Enabled = true;
    }
    ViewState["Currency"] = cmbCurrency.SelectedValue;
    Set_Focus_To_Next_Control(cmbCurrency);
}

protected void currencyChange()
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


    if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
    {
        txtExchangeRate.Text = "";
        txtExchangeRate.Enabled = false;
    }
    if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
    {
        txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
        txtExchangeRate.Enabled = false;
    }
    else
    {
        txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
        txtExchangeRate.Enabled = true;
    }
}

#region Search_For_NumberingSystem
protected void Search_For_NumberingSystem()
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
    //{
    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
    //}
    //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
    //{
    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
    //}

    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    {
        txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
        Set_Numbering_System_ViewState();
    }
    else
    {
        cmbNumberingType.Items.Clear();
        txtNumberingDescription.Text = "";
        ViewState["AutomaticNumberingSystem"] = false;
        Set_Focus_To_Next_Control(txtOrganizationunitcode);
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

    switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
    {
        //By Vikram
        #region ForNumberingSystem

        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
            {
                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0)
                {
                    Search_For_NumberingSystem();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                }
                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN), (ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
            {
                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN);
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
                        txtNoteNumber.Text = ViewState["CustomerCreditNoteNo"].ToString();
                        ViewState["Search_From_TextChange"] = true;
                        btnSearch_Click(sender, e);
                        if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerCreditNoteNo"];
                        }
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerCreditNoteNo"];
                        }
                    }
                    else
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                        if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerCreditNoteNo"];
                        }
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerCreditNoteNo"];
                        }
                    }
                    ViewState["CustomerCreditNoteNo"] = "";
                    ViewState["ConfirmationPostBack_Save"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                }

                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                {
                    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                    {
                        Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                        Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                        txtOrganizationunitcode_TextChanged(sender, e);
                    }
                    else
                    {
                        txtOrganizationunitcode.Text = ViewState["Remember_OU"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                    }
                    ViewState["ConfirmationPostBack_OU"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationunitcode.ID.ToString(), false);
                }
                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Currency"]) == true)
                {
                    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                    {
                        Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                        Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                        currencyChange();
                        if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            cmbCurrency.Enabled = false;
                        }
                        else
                        {
                            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                            txtExchangeRate.Enabled = false;
                            cmbCurrency.Enabled = true;
                        }
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID.ToString(), false);
                        Set_Focus_To_Next_Control(cmbCurrency);
                    }
                    else
                    {
                        cmbCurrency.SelectedValue = ViewState["Currency"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    ViewState["ConfirmationPostBack_Currency"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID.ToString(), false);

                }
                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SalesPersonCode"]) == true)
                {
                    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                    {
                        txtSalesPersonCode_TextChanged(sender, e);
                        Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                        Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID.ToString(), false);
                        Set_Focus_To_Next_Control(txtSalesPersonCode);
                    }
                    else
                    {
                        txtSalesPersonCode.Text = ViewState["SalesPersonCode"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    ViewState["ConfirmationPostBack_SalesPersonCode"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID.ToString(), false);

                }
                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                {
                    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                    {
                        //hdfCustomerID.Value = "";
                        //txtCustomerCode.Text = "";
                        //txtCustomerDescription.Text = "";
                        //txtCustomerName.Text = "";
                        //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        SetCustomerControl();
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ViewState["RecordToBeDeleted"] = true;
                        }

                        Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                        Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                        ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                    }
                    else
                    {
                        cmbCustomerType.SelectedValue = ViewState["CustomerType"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                    }
                    ViewState["ConfirmationPostBack_RefDocType"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCustomerType.ID.ToString(), false);
                }
                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocCode"]) == true)
                {
                    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                    {
                        //hdfCustomerID.Value = "";
                        //txtCustomerCode.Text = "";
                        //txtCustomerDescription.Text = "";
                        ////txtCustomerName.Text = "";
                        //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        //SetCustomerControl();
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ViewState["RecordToBeDeleted"] = true;
                        }



                        Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                        Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                        txtCustomerCode_TextChanged(sender, e);

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else
                    {
                        //hdfCustomerID.Value = ViewState["CustomerID"].ToString();
                        txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                        //txtCustomerDescription.Text = ViewState["Customer"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    ViewState["ConfirmationPostBack_RefDocCode"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID.ToString(), false);
                }
                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocName"]) == true)
                {
                    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                    {
                        //hdfCustomerID.Value = "";
                        //txtCustomerCode.Text = "";
                        //txtCustomerDescription.Text = "";
                        txtCustomerName.Text = "";
                        //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        //SetCustomerControl();
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ViewState["RecordToBeDeleted"] = true;
                        }

                        Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                        Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                        txtCustomerName_TextChanged(sender, e);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else
                    {
                        txtCustomerName.Text = ViewState["CustomerName"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    ViewState["ConfirmationPostBack_RefDocName"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerName.ID.ToString(), false);
                }

                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDoc"]) == true)
                {
                    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ViewState["RecordToBeDeleted"] = true;
                        }
                        Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                        Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN)] = null;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                    }
                    else
                    {
                        cmbReferencedocumenttype.SelectedValue = ViewState["RefDocType"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                    }
                    ViewState["ConfirmationPostBack_RefDoc"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbReferencedocumenttype.ID.ToString(), false);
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

                    //string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                    if (varSearchComponent.Length > 1)
                    {
                        switch (Convert.ToInt16(varSearchComponent[1]))
                        {
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN:
                                {
                                    if (varSearchComponent[2].ToString() == txtNoteNumber.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfCustomerDrCrNoteID);
                                        //varControlArrayList.Add(hdfSundryReceiptRefer);
                                        varControlArrayList.Add(txtNoteNumber);
                                        varControlArrayList.Add(dtpNoteDate);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (hdfCustomerDrCrNoteID.Value != "")
                                        {
                                            ViewState["Search_From_TextChange"] = true;
                                            txtReversalNumber.Text = "";
                                            btnSearch_Click(sender, e);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                                        }
                                    }
                                    if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfCustomerDrCrNoteID);
                                        //varControlArrayList.Add(hdfSundryReceiptRefer);
                                        varControlArrayList.Add(txtReversalNumber);
                                        //varControlArrayList.Add(dtpNoteDate);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (txtReversalNumber.Text.Trim() != "")
                                        {
                                            ViewState["Search_From_TextChange"] = true;
                                            txtNoteNumber.Text = "";
                                            btnSearch_Click(sender, e);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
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
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox);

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
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                {
                                    if (varSearchComponent[2].ToString() == txtSalesPersonCode.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfSalesPersonID);
                                        varControlArrayList.Add(txtSalesPersonCode);
                                        varControlArrayList.Add(txtSalesPerson);

                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                        if (hdfSalesPersonID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                                        }
                                        ViewState["SalesPersonCode"] = txtSalesPersonCode.Text;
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
                                        varControlArrayList.Add(cmbCurrency);

                                        varControlArrayList.Add(null);//SaleTypeID
                                        varControlArrayList.Add(null);//SaleTypeCode
                                        varControlArrayList.Add(null);//SaleTypeDescription
                                        varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                        varControlArrayList.Add(hdfSaleTypeGroupID);
                                        varControlArrayList.Add(txtSaleTypeGroupCode);
                                        varControlArrayList.Add(txtSaleTypeGroupDescription);
                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_39, varSearchComponent.Length);

                                        currencyChange();
                                        if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                        {
                                            cmbCurrency.Enabled = false;
                                        }
                                        else
                                        {
                                            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                                            txtExchangeRate.Enabled = false;
                                            cmbCurrency.Enabled = true;
                                        }

                                        ViewState["CustomerID"] = hdfCustomerID.Value;
                                        ViewState["CustomerCode"] = txtCustomerCode.Text;
                                        ViewState["Customer"] = txtCustomerDescription.Text;
                                        if (hdfCustomerID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                        }
                                    }
                                    if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                    {
                                        varControlArrayList.Add(txtCustomerName);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (txtCustomerName.Text == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                                        }
                                        else
                                        {
                                            Set_Focus_To_Next_Control(txtCustomerName);
                                        }
                                        ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                    }
                                }
                                break;
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup://Vivek
                                {
                                    if (varSearchComponent[2].ToString() == txtSaleTypeGroupCode.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfSaleTypeGroupID);
                                        varControlArrayList.Add(txtSaleTypeGroupCode);
                                        varControlArrayList.Add(txtSaleTypeGroupDescription);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                        if (txtSaleTypeGroupCode.Text != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                                        }
                                    }
                                }
                                break;
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                {
                                    if (varSearchComponent[2].ToString() == txtPaytermCode.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfPaytermID);
                                        varControlArrayList.Add(txtPaytermCode);
                                        varControlArrayList.Add(txtPayterm);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (hdfCustomerID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
                                        }
                                        else
                                        {
                                            Set_Focus_To_Next_Control(txtPurposeCode);
                                        }
                                    }
                                }
                                break;

                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                {
                                    if (varSearchComponent[2].ToString() == txtOrganizationunitcode.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfOrganizationunitID);
                                        varControlArrayList.Add(txtOrganizationunitcode);
                                        varControlArrayList.Add(txtOrganizationunitdescription);

                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (hdfOrganizationunitID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                        }
                                        Set_Combo_Value_OnTextChange();
                                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                        {
                                            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                            Set_Numbering_System_ViewState();
                                            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                            }
                                            else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtOrganizationunitcode);
                                            }
                                        }
                                        else
                                        {
                                            txtNumberingDescription.Text = "";
                                            Set_Focus_To_Next_Control(txtOrganizationunitcode);
                                            //Set_Focus_To_Next_Control(sender as Control);
                                            //Set_Focus_To_Next_Control();
                                        }
                                    }
                                }
                                break;
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                {
                                    if (varSearchComponent[2].ToString() == txtPurposeCode.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfPurposeID);
                                        varControlArrayList.Add(txtPurposeCode);
                                        varControlArrayList.Add(txtPurposeDescription);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (hdfPurposeID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
                                        }
                                        else
                                        {
                                            Set_Focus_To_Next_Control(txtPurposeCode);
                                        }
                                    }

                                    if (varSearchComponent[2].ToString() == txtCustomerNoteTypeCode.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfCustomerNoteTypeID);
                                        varControlArrayList.Add(txtCustomerNoteTypeCode);
                                        varControlArrayList.Add(txtCustomerNoteTypeDescription);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (hdfCustomerNoteTypeID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerNoteTypeCode);
                                        }
                                        else
                                        {
                                            Set_Focus_To_Next_Control(txtCustomerNoteTypeCode);
                                        }
                                    }
                                }
                                break;
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                                {
                                    if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoFromID);
                                        varControlArrayList.Add(hdfRefDocFromReferenceID);
                                        varControlArrayList.Add(txtRefDocNoForm);
                                        varControlArrayList.Add(dtpRefdatefrom);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        if (hdfRefDocNoToID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                        }
                                        if (hdfRefDocNoFromID.Value != "")
                                        {
                                            objWS_Account = new WS_DentaSoft.WS_Account();
                                            string varErrorMsg = "";

                                            varErrorMsg = objWS_Account.Check_CreditNote_Available
                                                         (Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoFromID.Value),
                                                          Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocFromReferenceID.Value),
                                                          Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue)
                                                          );
                                            if (varErrorMsg != "")
                                            {
                                                hdfRefDocNoFromID.Value = "";
                                                hdfRefDocFromReferenceID.Value = "";
                                                txtRefDocNoForm.Text = "";
                                                dtpRefdatefrom.SelectedDate = null;
                                                ajxmngr.Alert(varErrorMsg);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                return;
                                            }
                                        }
                                    }
                                    else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoToID);
                                        varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                        varControlArrayList.Add(txtRefDocNoTo);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                        if (hdfRefDocNoToID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                    }
                                }
                                break;


                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument:
                                {
                                    if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoFromID);
                                        varControlArrayList.Add(hdfRefDocFromReferenceID);
                                        varControlArrayList.Add(txtRefDocNoForm);
                                        varControlArrayList.Add(dtpRefdatefrom);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        if (hdfRefDocNoToID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                        }
                                    }
                                    else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoToID);
                                        varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                        varControlArrayList.Add(txtRefDocNoTo);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                        if (hdfRefDocNoToID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                    }
                                }
                                break;
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale:
                                {
                                    if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoFromID);
                                        varControlArrayList.Add(hdfRefDocFromReferenceID);
                                        varControlArrayList.Add(txtRefDocNoForm);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                        if (hdfRefDocFromReferenceID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                        }
                                        if (hdfRefDocNoFromID.Value != "")
                                        {
                                            objWS_Account = new WS_DentaSoft.WS_Account();
                                            string varErrorMsg = "";

                                            varErrorMsg = objWS_Account.Check_CreditNote_Available
                                                         (Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoFromID.Value),
                                                          Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocFromReferenceID.Value),
                                                          Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue)
                                                          );
                                            if (varErrorMsg != "")
                                            {
                                                hdfRefDocNoFromID.Value = "";
                                                hdfRefDocFromReferenceID.Value = "";
                                                txtRefDocNoForm.Text = "";
                                                ajxmngr.Alert(varErrorMsg);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                return;
                                            }
                                        }

                                    }
                                    else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoToID);
                                        varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                        varControlArrayList.Add(txtRefDocNoTo);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                        if (hdfRefDocNoToID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                    }
                                }
                                break;

                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                                {
                                    if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoFromID);
                                        varControlArrayList.Add(hdfRefDocFromReferenceID);
                                        varControlArrayList.Add(txtRefDocNoForm);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                        if (hdfRefDocFromReferenceID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                        }
                                    }
                                    else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoToID);
                                        varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                        varControlArrayList.Add(txtRefDocNoTo);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                        if (hdfRefDocNoToID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                    }
                                }
                                break;

                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                                {


                                    if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoFromID);
                                        varControlArrayList.Add(hdfRefDocFromReferenceID);
                                        varControlArrayList.Add(txtRefDocNoForm);
                                        varControlArrayList.Add(dtpRefdatefrom);
                                        varControlArrayList.Add(null);
                                        varControlArrayList.Add(txtRefDocBalAmtFrom);
                                        //if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice).ToString())
                                        //{
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                        //}
                                        //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice).ToString())
                                        //{
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                        //}
                                        //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased).ToString())
                                        //{
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                        //}
                                        //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased).ToString())
                                        //{
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);
                                        //}
                                        if (hdfRefDocNoFromID.Value != "")
                                        {
                                            objWS_Account = new WS_DentaSoft.WS_Account();
                                            string varErrorMsg = "";

                                            varErrorMsg = objWS_Account.Check_CreditNote_Available
                                                         (Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoFromID.Value),
                                                          Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocFromReferenceID.Value),
                                                          Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue)
                                                          );
                                            if (varErrorMsg != "")
                                            {
                                                hdfRefDocNoFromID.Value = "";
                                                hdfRefDocFromReferenceID.Value = "";
                                                txtRefDocNoForm.Text = "";
                                                dtpRefdatefrom.SelectedDate = null;
                                                txtRefDocBalAmtFrom.Text = "";
                                                ajxmngr.Alert(varErrorMsg);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                return;
                                            }
                                        }

                                        if (hdfRefDocNoFromID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                        }
                                    }
                                    else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoToID);
                                        varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                        varControlArrayList.Add(txtRefDocNoTo);
                                        varControlArrayList.Add(dtpRefdateto);
                                        varControlArrayList.Add(null);
                                        varControlArrayList.Add(txtRefDocBalAmtTo);
                                        //if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice).ToString())
                                        //{
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                        //}
                                        //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice).ToString())
                                        //{
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                        //}
                                        //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased).ToString())
                                        //{
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                        //}
                                        //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased).ToString())
                                        //{
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);
                                        //}
                                        if (hdfRefDocNoToID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                                        }
                                    }
                                    else if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                    {
                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                        if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_RefDocNo)
                                        {
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox);

                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox);
                                            //if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice).ToString())
                                            //{
                                            //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            //}
                                            //else if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice).ToString())
                                            //{
                                            //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            //}
                                            //else if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased).ToString())
                                            //{
                                            //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            //}
                                            //else if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased).ToString())
                                            //{
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            //}
                                            if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox));
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox));
                                            }
                                            hdfSearchComponent.Value = "";
                                        }
                                        Session["grdAccountingInformation_Row"] = null;
                                    }
                                }

                                break;

                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale:
                                {
                                    if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoFromID);
                                        varControlArrayList.Add(hdfRefDocFromReferenceID);
                                        varControlArrayList.Add(txtRefDocNoForm);
                                        varControlArrayList.Add(dtpRefdatefrom);
                                        varControlArrayList.Add(null);
                                        varControlArrayList.Add(txtRefDocBalAmtFrom);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                        if (hdfRefDocNoFromID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                    }
                                    else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfRefDocNoToID);
                                        varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                        varControlArrayList.Add(txtRefDocNoTo);
                                        varControlArrayList.Add(dtpRefdateto);
                                        varControlArrayList.Add(null);
                                        varControlArrayList.Add(txtRefDocBalAmtTo);

                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                        if (hdfRefDocNoToID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                                        }
                                    }
                                }
                                break;

                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                {
                                    //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


                                    if (varSearchComponent[2].ToString() == txtDefaultAccount.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfDefaultAccounID);
                                        varControlArrayList.Add(txtDefaultAccount);
                                        varControlArrayList.Add(txtDefaultAccountDescription);
                                        varControlArrayList.Add(hdfAllowOtherCurrency);

                                        // varControlArrayList.Add(null);

                                        // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                        if (hdfDefaultAccounID.Value == "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                        }

                                    }
                                    else //if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                    {
                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                        if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_GeneralLedgerAccountCode)
                                        {
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                                            }
                                            hdfSearchComponent.Value = "";
                                        }
                                        Session["grdAccountingInformation_Row"] = null;
                                    }
                                }
                                break;


                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                //    {
                                //        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                //        if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_CostCenterCode)
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenterID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenterCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenter].Controls[0] as TextBox);

                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                hdfSearchComponent.Value = "";
                                //            }
                                //            Session["grdAccountingInformation_Row"] = null;
                                //        }
                                //    }
                                //    break;
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                }

            }
            break;
    }
}


protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
{
    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
}

// case when payment to custmomer

protected void lnkbtnCostCenter_Click(object sender, EventArgs e)
{

    if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == 0)
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
        return;
    }
    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerID.Value == "")
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        return;
    }
    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text.Trim() == "")
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
        return;
    }

    if (txtGrossAmount.Text == "")
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGrossAmount);
        return;
    }
    Page page = HttpContext.Current.CurrentHandler as Page;
    ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(-1," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN) + "," + Convert.ToInt32(ViewState["CustomerCreditNoteID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtCustomerDescription.Text.Trim() == "" ? txtCustomerName.Text.Trim() : txtCustomerDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text.Trim())) + "',0,false)", true);
}

// case when payment to others
// cost center related code......

protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
{
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    LinkButton imgbtnview = sender as LinkButton;
    GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
    int varAccountID, varCustomerCreditNoteDetailID;
    decimal varAmount;

    varAccountID = Convert.ToInt32((item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
    varAmount = Convert.ToDecimal((item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text));
    varCustomerCreditNoteDetailID = Convert.ToInt32((item[pconst_grdAccountingInformation_CustomerCreditNoteDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_CustomerCreditNoteDetailID].Controls[0] as RadNumericTextBox).Text);

    if (varAccountID == 0)
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

        if (objLogin_Information.MultiLanguageSupported == true)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
        }
        else
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox));
        }
        return;
    }
    else if (varAmount == 0)
    {
        ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
        return;
    }

    Page page = HttpContext.Current.CurrentHandler as Page;
    ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN) + "," + Convert.ToInt32(ViewState["CustomerCreditNoteID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varCustomerCreditNoteDetailID + ",'" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "',0, false)", true);
}
//>>>>>>.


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
//             //Set_Calendar_Property(sender, varSelectedDate);
//             Set_Focus_To_Next_Control((sender as TextBox));
//        }
//    }
//    catch
//    {
//        (sender as TextBox).Text = "";
//        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
//        throw;
//    }
//}

//protected void calNoteDate_SelectionChanged(object sender, EventArgs e)
//{
//    pceNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calNoteDate.SelectedDate.ToShortDateString()));
//    Set_Focus_To_Next_Control(dtpNoteDate);
//}

//protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
//{
//    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
//    Set_Focus_To_Next_Control(dtpEntryDate);
//}
//protected void calCustomerNoteDate_SelectionChanged(object sender, EventArgs e)
//{
//    pceCustomerNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calCustomerNoteDate.SelectedDate.ToShortDateString()));
//    Set_Focus_To_Next_Control(dtpCustomerNoteDate);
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
//    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
//}

//private void Set_Calendar_Property(object sender, DateTime varDate)
//{
//    if ((sender as TextBox).ID == dtpNoteDate.ID)
//    {
//        calNoteDate.VisibleDate = varDate;
//        calNoteDate.SelectedDate = varDate;
//    }
//    else if ((sender as TextBox).ID == dtpEntryDate.ID)
//    {
//        calEntryDate.VisibleDate = varDate;
//        calEntryDate.SelectedDate = varDate;
//    }
//    else if ((sender as TextBox).ID == dtpCustomerNoteDate.ID)
//    {
//        calCustomerNoteDate.VisibleDate = varDate;
//        calCustomerNoteDate.SelectedDate = varDate;
//    }
//    else if ((sender as TextBox).ID == dtpReversalDate.ID)
//    {
//        calReversalDate.VisibleDate = varDate;
//        calReversalDate.SelectedDate = varDate;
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

//}
protected void btnCalculate_Click(object sender, EventArgs e)
{
    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
    objWS_General = new WS_DentaSoft.WS_General();
    txtGSTAmount_SC.Text = "";
    ViewState["GSTAmount_SC_IGST"] = 0;
    ViewState["GSTAmount_SC_CGST"] = 0;
    ViewState["GSTAmount_SC_SGST"] = 0;

            Update_Into_Detail_DataSet();
    if ((txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType) && sender != null)
    {
        ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
        grdAccountingInformation.Rebind();
        txtGSTAmount.Text = "0";
        return;
    }
    if (chkGenerateGSTAmt.Checked == true && Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text) > 0)
    {
        ajxmngr.Alert("Please uncheck on generate credit note on GST or Bulk Discount Percentage set to 0.");
        return;
    }
    //if (Convert.ToInt32(cmbcategory.SelectedValue) == 10 //Stock Return
    //    && (chkGenerateGSTAmt.Checked == true || Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text) > 0))
    //{
    //    ajxmngr.Alert("Please uncheck on generate credit note on GST and  Bulk Discount Percentage set to 0 for Category Stock Return");
    //    return;
    //}
    if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    {
        ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
        ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
        objWS_General.Calculate_Grid_Percentage_Amount_New(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0], null, null, true);
        grdInvoiceTCD.Rebind();
        ViewState["Set_Edit_Delete_Column"] = true;

        CalculateTCDAmount((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet),
            Convert.ToDouble(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscount.Text)),
            Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
            Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));

            CalculateGSTAmountShipping((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet), (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet));

             grdAccountingInformation.Rebind();
    }
    CustomAggregate();
    ViewState["NetAmount"] = txtNetAmount.Text;
    objWS_General.Dispose();
}
private void CalculateGSTAmountShipping(DataSet SQL_MyDataSet_Detail_Information, DataSet TCD_Details)
{
    //try
    //{
    DataTable dt = new DataTable();
    dt = SQL_MyDataSet_Detail_Information.Tables[0];
    decimal CGSTAmount = 0;
    decimal SGSTAmount = 0;
    decimal IGSTAmount = 0;
    decimal GSTAmount = 0;

    decimal varCGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                .Where(row => row["Select"].ToString() == "True")
                .Max(row => row["CGSTRate"]));
    decimal varSGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                .Where(row => row["Select"].ToString() == "True")
                .Max(row => row["SGSTRate"]));
    decimal varIGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                .Where(row => row["Select"].ToString() == "True")
                .Max(row => row["IGSTRate"]));


    //decimal varCGSTRate = Convert.ToDecimal(dt.AsEnumerable().Where(s => s.Field<bool>("Delete").ToString() == "False")
    //                .Max(row => row["CGSTRate"]));
    //    decimal varSGSTRate = Convert.ToDecimal(dt.AsEnumerable().Where(s => s.Field<bool>("Delete").ToString() == "False")
    //                .Max(row => row["SGSTRate"]));
    //    decimal varIGSTRate = Convert.ToDecimal(dt.AsEnumerable().Where(s => s.Field<bool>("Delete").ToString() == "False")
    //                .Max(row => row["IGSTRate"]));

    for (int i = 0; i < TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
    {
        if ((Convert.ToBoolean(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CalculateGST]) == true) && Convert.ToBoolean(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Delete]) == false && Convert.ToInt32(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
        {
            if (varIGSTRate == 0 && Convert.ToDecimal(txtExchangeRate.Text) != 1)
            {
                varIGSTRate = 5;
            }

            decimal varAmount = Convert.ToDecimal(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount]);
            CGSTAmount = Math.Round((((varAmount) * varCGSTRate) / 100), 2);
            SGSTAmount = Math.Round((((varAmount) * varSGSTRate) / 100), 2);
            IGSTAmount = Math.Round((((varAmount) * varIGSTRate) / 100), 2);

            ViewState["GSTAmount_SC_IGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]) + IGSTAmount;
            ViewState["GSTAmount_SC_CGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]) + CGSTAmount;
            ViewState["GSTAmount_SC_SGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"]) + SGSTAmount;

            GSTAmount = GSTAmount + CGSTAmount + SGSTAmount + IGSTAmount;

            CGSTAmount = 0;
            SGSTAmount = 0;
            IGSTAmount = 0;
        }

    }
    txtGSTAmount_SC.Text = Convert.ToString(GSTAmount);
    //}
    //catch (Exception ex)
    //{
    //    ex.Message;
    //    //throw ex.Message;
    //}
}

private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
{
    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows.Count; i++)
    {
        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Select]) == true)
        {

            double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Amount]);
            //   double varItemDiscount = Math.Round(((varAmount * (varInvoiceTCDDiscountAmount == 0 ? 1 : varInvoiceTCDDiscountAmount)) / (varGrossAmount == 0 ? 1 : varGrossAmount)), 2);
            double varItemDiscount = Math.Round(((varAmount * varInvoiceTCDDiscountAmount) / (varGrossAmount == 0 ? 1 : varGrossAmount)), 2);
            double varTCDAmount;
            if (varInvoiceTCDAmount == 0)
            {
                varTCDAmount = 0;
            }
            else
            {
                varTCDAmount = Math.Round(((varAmount * (varInvoiceTCDAmount == 0 ? 1 : varInvoiceTCDAmount)) / (varGrossAmount == 0 ? 1 : varGrossAmount)), 2);
            }

            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_TCDAmount] = varTCDAmount;

            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Discount] = varItemDiscount;
            double varIGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_IGSTRate]);
            double varCGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_CGSTRate]);
            double varSGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_SGSTRate]);

            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_IGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varIGSTRate) / 100), 2);
            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_CGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varSGSTRate) / 100), 2);
            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_SGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varCGSTRate) / 100), 2);
        }
    }

    ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
}

#region Search_Detail_Information_Invoice_TCD //Grid New Code

private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID, bool varFromGetDetail, int varReferencedocumenttype, DataSet Dataset)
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
            //ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information.Copy();
            //ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        }
        else if (varDirectSaleTCDID == 0 && varFromPageLoad == true)
        {
            SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, 0, 0, 0,
            objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
            //ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
            //ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        }
        else if (varFromGetDetail == true && varReferencedocumenttype == 12013)
        {
            SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice,
            Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
            0,
            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
            //ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
            //ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        }
        else if (varFromGetDetail == true && varReferencedocumenttype == 3046)
        {
            SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
            Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
            0,
            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
            //ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
            //ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        }
        else if (varFromGetDetail == true && varReferencedocumenttype == 12021)
        {
            SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice,
            Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
            0,
            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
            //ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
            //ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        }
        else if (varFromGetDetail == true && varReferencedocumenttype == 5172)
        {
            SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
            Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
            0,
            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
            //ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
            //ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        }
        else
        {
            //Grid New Code
            //*** Screen wise changes for parameter
            SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN,
            Convert.ToInt32(ViewState["CustomerCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]),
            0,
            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
            Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
            //ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
            //ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        }
        if (SQL_MyDataSet_Detail_Information != null)
        {
            decimal Result = 0;
            //if (Dataset.Tables[0].Rows.Count != 0)
            //{
            //    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 1)
            //    {
            //        decimal Amount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdInvoiceTCD_Amount].ToString());
            //        decimal TCDAmt = Convert.ToDecimal(Dataset.Tables[0].Rows[0]["OldTCDAmount"].ToString());
            //        Result = Amount - TCDAmt;
            //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdInvoiceTCD_Amount] = Result;
            //    }
            //}

            for (int i = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i];
                if (Convert.ToInt32(dr[pconst_grdInvoiceTCD_TCDTypeID]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    dr.Delete();
            }
            SQL_MyDataSet_Detail_Information.AcceptChanges();

            decimal TCDAmount = 0;
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax)
                {
                    TCDAmount = TCDAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount].ToString());
                }
                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                {
                    decimal Amount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount].ToString());
                    decimal TCDAmt = 0;//Convert.ToDecimal(Dataset.Tables[0].Rows[i]["OldTCDAmount"].ToString());
                    Result = Amount - TCDAmt;

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount] = Result;

                }
            }

            ViewState["Amount_TCD"] = TCDAmount;
            ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
            ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

                if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                {
                    txtNetAmount.Text = (
                          (
                          Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                          Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                          Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                           Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                          ) -
                          (

                           Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                          ).ToString();
                }
                else
                {
                    txtNetAmount.Text = (
                            (
                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                            Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                            Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text) +
                             Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                            ) -
                            (

                             Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                            ).ToString();
                }

        txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();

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

        (item[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Enabled = false;
        (item[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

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
    Session["grdInvoiceTCD_Row"] = e;

    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
    {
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

    if (Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text) != 0)
    {
        objWS_Account = new WS_DentaSoft.WS_Account();
        DataSet SQL_MyDataSet;
        int TCDID = Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text);

        SQL_MyDataSet = objWS_Account.Get_CalculateGST(TCDID);
        if (SQL_MyDataSet.Tables[0].Rows.Count > 0)
        {
            (varGridEditableItem[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet.Tables[0].Rows[0]["CalculateGST"]);

        }


    }
    else
    {
        (varGridEditableItem[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Text = "false";
    }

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
        if (dtpEntryDate.SelectedDate == null)
        {
            (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
            (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
        }
        else
        {
            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0, (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet));
            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
        }

        if (txtGrossAmount.Text != "")
        {
            objWS_General = new WS_DentaSoft.WS_General();
            objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);

            if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
            {
                txtNetAmount.Text = (
                        (
                        Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                        Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                        ) +
                        (
                        Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                        ).ToString();
            }
            else
            {
                txtNetAmount.Text = (
                        (
                        Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                        Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                        Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text) +
                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                        ) +
                        (
                        Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                        ).ToString();
            }

            txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();

        }
        else
        {
            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0, (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet));
            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
            txtTCDAmount.Text = "";
            txtDiscount.Text = "";
            txtNetAmount.Text = "";
            txtNetAmountinINR.Text = "";
            txtAdjustmentAmount.Text = "";
        }
        grdInvoiceTCD.Rebind();
        objWS_General.Dispose();
    }
}
private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID, bool varFromGetDetail, int varReferencedocumenttype, DataSet Dataset)
{
    try
    {
        if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, varDirectSaleTCDID, varFromGetDetail, varReferencedocumenttype, Dataset) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
    varCurrencyID = Convert.ToByte(cmbCurrency.SelectedValue);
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

        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, txtNoteNumber.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_DebitCreditNote_Reversal);
        grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information;
        grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];

        if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
        {
            Label6.Attributes.Add("style", "display:block");
            grdItemReturn.Attributes.Add("style", "display:block");
            grdItemReturn.DataSource = SQL_MyDataSet_Detail_Information.Tables[2];
        }
        else
        {
            grdItemReturn.Attributes.Add("style", "display:none");
            Label6.Attributes.Add("style", "display:none");
        }

        DataTable table, table1;
        table = SQL_MyDataSet_Detail_Information.Tables[0];
        table1 = SQL_MyDataSet_Detail_Information.Tables[1];

        object sumObject, sumObject1, costCenterCredit, costCenterDebit;

        sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
        sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
        txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject.ToString() == "" ? "0" : sumObject), 2)).ToString();
        txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1.ToString() == "" ? "0" : sumObject1), 2)).ToString();


        if (table1.Rows.Count != 0)
        {
            costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
            costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
            txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
            txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
        }

        grdCostCenterEffect.DataBind();
        grdAccountEffect.DataBind();

        if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
        {
            Label6.Attributes.Add("style", "display:block");
            grdItemReturn.Attributes.Add("style", "display:block");
            grdItemReturn.DataBind();
        }
        else
        {
            Label6.Attributes.Add("style", "display:none");
            grdItemReturn.Attributes.Add("style", "display:none");
        }

        tltpAccountEffect.Visible = true;
        tltpAccountEffect.Show();
    }
    catch (Exception ex)
    {
        ajxmngr.Alert(ex.Message);
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
    }
}

#region Delete_From_DataSet
protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
{
    bool varReturnVal = true;
    try
    {
        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter].Delete();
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

    /* Reversal Validation */
    DataSet Sql_MyDataSet1 = new DataSet();
    Sql_MyDataSet1 = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"];

    string varReturnValue = "";
    for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
    {
        objWS_Account = new WS_DentaSoft.WS_Account();
        //varReturnValue = objWS_Account.RM_ACC_TCustomerDebitCreditNote_SavingValidations_Detail_Delete(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
        //    Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
        //    Convert.ToInt16((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["RefDocSoftwareSubComponentID"]),
        //Convert.ToInt32((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["RefDocID"]),
        //Convert.ToInt32((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["RefDocReferenceID"]), Convert.ToDecimal((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["RefDocAmount"]), Convert.ToDecimal((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["Amount"]), Convert.ToInt16(cmbNoteType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["GeneralLedgerAccountID"]), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

        ////switch (varReturnValue)
        ////{
        ////    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
        ////        {
        ////            ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
        ////            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
        ////            return;
        ////        }
        ////}
        //if (varReturnValue != "")
        //{
        //    ajxmngr.Alert(varReturnValue);
        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
        //    return;
        //}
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
        Sql_MyDataSet = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"];
        try
        {


            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows.Count;

            int varDeletedSupplierAdvanceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["CustomerCreditNoteID"]);
            int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

            string msg1 = objWS_Account.Chk_RM_acc_tcustomercreditnote_HSN_Check_Barcode(varDeletedSupplierAdvanceID, varReferenceID, objLogin_Information.LoginOrganizationUnitID, 0);

            if (msg1 != "")
            {
                ajxmngr.Alert(msg1);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                return;
            }

            //$$$ If delete from dataset is successful
            if (Delete_From_DataSet(Sql_MyDataSet))
            {
                //*** Screen wise changes for parameter
                varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNote_HSN_Delete(varDeletedSupplierAdvanceID, varReferenceID);

                //$$$ If delete from database is successful
                if (varError_Number == 0)
                {
                    Sql_MyDataSet.AcceptChanges();
                    ViewState["Rm_acc_TCustomerCreditNote_HSN_DataSet"] = Sql_MyDataSet;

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
            Sql_MyDataSet1 = null;
        }
    }
}

protected void dtpNoteDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
{
    //Check for Lock setup
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    if (dtpNoteDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN), Convert.ToInt32(objLogin_Information.LoginUserID), dtpNoteDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
    {
        btnSave.Enabled = false;
        btnSave_Top.Enabled = false;
        dtpNoteDate.SelectedDate = null;
        ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
        return;

    }
    else
    {
        if (objLogin_Information.FinancialYearClose == false)
        {
                btnSave.Enabled = Convert.ToBoolean((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                btnSave_Top.Enabled = Convert.ToBoolean((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);

            if (sender != null && ((bool)ViewState["ScreenInEditMode"] == true))
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
            }
        }
    }
    //
}


protected void grdAccountingInformation_ToggleRowSelection(object sender, EventArgs e)
{
    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
    if ((sender as CheckBox).Checked == true)
    {
        (grdAccountingInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).ReadOnly = false;
        (grdAccountingInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAccountingInformation_Remark].Controls[0] as TextBox).ReadOnly = false;
    }
    else
    {
        (grdAccountingInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).ReadOnly = true;
        (grdAccountingInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAccountingInformation_Remark].Controls[0] as TextBox).ReadOnly = true;
    }
    Update_Into_Detail_DataSet();
}

protected void grdAccountingInformation_ToggleSelectedState(object sender, EventArgs e)
{

    if ((sender as CheckBox).Checked)
    {
        foreach (GridDataItem dataItem in grdAccountingInformation.MasterTableView.Items)
        {
            if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
            {
                if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                }
            }
        }

    }
    else
    {
        foreach (GridDataItem dataItem in grdAccountingInformation.MasterTableView.Items)
        {
            if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
            {
                (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
            }
        }

    }
    if ((sender as CheckBox).Checked)
    {
        if (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] != null)
        {
            foreach (DataRow row in (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows)
            {
                row[pconst_grdAccountingInformation_Select] = true;
            }

        }
        foreach (GridDataItem dataItem in grdAccountingInformation.MasterTableView.Items)
        {
            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
            dataItem.Selected = true;
        }
    }
    else
    {
        if (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] != null)
        {
            foreach (DataRow row in (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows)
            {
                row[pconst_grdAccountingInformation_Select] = false;
            }
        }

        foreach (GridDataItem dataItem in grdAccountingInformation.MasterTableView.Items)
        {
            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
            dataItem.Selected = false;
        }
    }
    Update_Into_Detail_DataSet();
}

private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
{
    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
    try
    {

        //if (Convert.ToInt32(cmbcategory.SelectedValue) == 10 //Stock Return
        // && (chkGenerateGSTAmt.Checked == true || Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text) > 0))
        //{
        //    ajxmngr.Alert("Please uncheck on generate credit note on GST and  Bulk Discount Percentage set to 0 for Category Stock Return");
        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //}
        if (//Convert.ToInt32(cmbcategory.SelectedValue) == 10 &&  //Stock Return
       (chkGenerateGSTAmt.Checked == true && Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text) > 0))
        {
            ajxmngr.Alert("Please uncheck on generate credit note on GST or  Bulk Discount Percentage set to 0.");
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        decimal varTotalPrice = 0;
        decimal Creditbaseamount = 0;
        SQL_MyDataSet_Detail_Information = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet);
        for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
        {
            if (chkGenerateGSTAmt.Checked == false && Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text) == 0)
            {
                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSN].Rows[(grdAccountingInformation.PageSize * grdAccountingInformation.CurrentPageIndex) + i][pconst_grdAccountingInformation_Select] = (grdAccountingInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
            }

            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"] = Convert.ToInt32((grdAccountingInformation.Items[i]["Units"].Controls[0] as TextBox).Text == "" ? "0" : (grdAccountingInformation.Items[i]["Units"].Controls[0] as TextBox).Text);//(grdAccountingInformation.Items[i]["Units"].Controls[0] as TextBox).Text;                   
            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"] = Convert.ToDecimal((grdAccountingInformation.Items[i]["Rate"].Controls[0] as TextBox).Text == "" ? "0" : (grdAccountingInformation.Items[i]["Rate"].Controls[0] as TextBox).Text);//(grdAccountingInformation.Items[i]["Rate"].Controls[0] as TextBox).Text;                   

            if (chkGenerateGSTAmt.Checked == false && (Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text)) == 0)
            {
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount] = Convert.ToDecimal((grdAccountingInformation.Items[i]["Amount"].Controls[0] as TextBox).Text == "" ? "0" : (grdAccountingInformation.Items[i]["Amount"].Controls[0] as TextBox).Text);//(grdAccountingInformation.Items[i]["Amount"].Controls[0] as TextBox).Text;                   
            }

            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Remark] = (grdAccountingInformation.Items[i]["Remark"].Controls[0] as TextBox).Text;
            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsStockReturn"] = (grdAccountingInformation.Items[i]["IsStockReturn"].Controls[0] as CheckBox).Checked;
            //Creditbaseamount = Creditbaseamount + Convert.ToDecimal((grdAccountingInformation.Items[i][pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text);
        }
        //txtGrossAmount.Text = varTotalPrice.ToString();
        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        {
            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Select].ToString()) == true)
            {
                Creditbaseamount = Creditbaseamount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount]);
            }
        }

        txtGrossAmount.Text = Math.Round(Creditbaseamount, 2).ToString();
        SQL_MyDataSet_Detail_Information.AcceptChanges();
        ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
    }
    catch (Exception ex)
    {
        ajxmngr.Alert(ex.Message);
        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
    }
    finally
    {
        SQL_MyDataSet_Detail_Information = null;
    }
}

protected void CustomAggregate()
{
    double varTotalNetAmount = 0;

    double varTotalIGSTAmount = 0;
    double varTotalCGSTAmount = 0;
    double varTotalSGSTAmount = 0;

    double varGSTAmount = 0;
    if ((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows.Count > 0)
    {
        foreach (DataRow row in (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows)
        {
            if (Convert.ToBoolean(row[pconst_grdAccountingInformation_Select]) == true)
            {
                varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row["Amount"]);
                varTotalIGSTAmount = varTotalIGSTAmount + Convert.ToDouble(row["IGSTAmount"]);
                varTotalCGSTAmount = varTotalCGSTAmount + Convert.ToDouble(row["CGSTAmount"]);
                varTotalSGSTAmount = varTotalSGSTAmount + Convert.ToDouble(row["SGSTAmount"]);

                varGSTAmount = varTotalIGSTAmount + varTotalCGSTAmount + varTotalSGSTAmount;
            }
        }
        txtGrossAmount.Text = varTotalNetAmount.ToString();

        txtGSTAmount.Text = Convert.ToDecimal(varGSTAmount).ToString();

        if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
        {
            txtNetAmount.Text = (
                    (
                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                    ) -
                    (

                    Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                    ).ToString();
        }
        else
        {
            txtNetAmount.Text = (
                    (
                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                    Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text) +
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                    ) -
                    (

                    Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                    ).ToString();
        }

        txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();


    }
}
public decimal GenerateGSTAmount(decimal AmtTCD)
{
    decimal BasAmt = 0;
    decimal TCD = 0;
    TCD = (AmtTCD / 112) * 12;
    BasAmt = AmtTCD - TCD;
    return BasAmt;
}

private void CalculateBaseAmount(DataSet SQL_MyDataSet_Detail_Information, decimal varTotalBaseAmount)
{
    //object sumObject;
    //DataTable table;
    //table = SQL_MyDataSet_Detail_Information.Tables[0];

    //sumObject = table.Compute("Sum(Units)", "Units<0");
    Decimal varTotalofBalanceCNAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable().Sum(x => x.Field<Decimal>("BalanceAmount")).ToString());
    //if (varBalanceAmount == 0)
    //{
    //    varBalanceAmount = 1;
    //}

    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows.Count; i++)
    {
        Decimal BalanceAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["BalanceAmount"]);
        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Amount] = Math.Round(((varTotalBaseAmount * BalanceAmount) / varTotalofBalanceCNAmount), 2);
        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Select] = true;
        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["Units"] = 0;
        (grdAccountingInformation.Items[i]["Units"].Controls[0] as TextBox).Text = "0";
    }
    ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
}

protected void btnCalculateBaseAmount_Click(object sender, EventArgs e)
{
    if (chkGenerateGSTAmt.Checked == true && Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text) > 0)
    {
        ajxmngr.Alert("Please uncheck on generate credit note on GST or Bulk Discount Percentage set to 0.");
        return;
    }

    if (chkGenerateGSTAmt.Checked)
    {
        decimal varBaseAmt = GenerateGSTAmount(Convert.ToDecimal(ViewState["Amount_TCD"].ToString() == "" ? "0" : ViewState["Amount_TCD"]));
        CalculateBaseAmount((ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet), varBaseAmt);
    }
    else if (Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text) >= 0)
    {
        DataSet dsOriginal = (ViewState["Rm_acc_TCustomerCreditNote_HSNDetail_Original"] as DataSet).Copy();
        CalculateBulkDiscountPerc(dsOriginal, Convert.ToDecimal(txtBulkDiscountPerc.Text == "" ? "0" : txtBulkDiscountPerc.Text));
    }
    // Update_Into_Detail_DataSet();
    btnCalculate_Click(null, null);
    //grdAccountingInformation.Rebind();
}

private void CalculateBulkDiscountPerc(DataSet SQL_MyDataSet_Detail_Information, decimal varBulkDiscountPerc)
{

    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows.Count; i++)
    {

        decimal varCNAmount = Convert.ToDecimal(
             Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Amount]) == "" ? "0" :
              Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Amount])
             );

        decimal varDiscountAmount = Math.Round(((varCNAmount * varBulkDiscountPerc) / Convert.ToDecimal(100.00)), 2);



        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Amount] = varDiscountAmount;
        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i][pconst_grdAccountingInformation_Select] = true;
        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Rm_acc_TCustomerCreditNote_HSNDetail].Rows[i]["Units"] = 0;
        (grdAccountingInformation.Items[i]["Units"].Controls[0] as TextBox).Text = "0";

        if (varBulkDiscountPerc == 0)
        {
            (grdAccountingInformation.Items[i]["Amount"].Controls[0] as TextBox).Text = Convert.ToString(varCNAmount);
        }
    }
    ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
}

protected void cmbcategory_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
{
    if (cmbcategory.SelectedValue != "0")
    {
        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.auto_fi_Acc_Creditnotecategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, cmbcategory.SelectedValue, 0);
        //cmbSecondaryCategory.SelectedValue = "0";
        cmbSecondaryCategory.Items.Clear();
        cmbSubCategory_SelectedIndexChanged(null, null);
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);
    }
    else
    {
        //cmbSubCategory.SelectedValue = "0";
        cmbSubCategory.Items.Clear();
        //cmbSecondaryCategory.SelectedValue = "0";
        cmbSecondaryCategory.Items.Clear();
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbcategory);
    }
}

protected void cmbSubCategory_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
{
    if (cmbSubCategory.SelectedValue != "0")
    {
        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSecondaryCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.auto_fi_Acc_Creditnotecategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2, cmbcategory.SelectedValue, cmbSubCategory.SelectedValue);
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);
    }
    else
    {
        //cmbSecondaryCategory.SelectedValue = "0";
        cmbSecondaryCategory.Items.Clear();
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);
    }
}

protected void btnAttached_Click(object sender, EventArgs e)
{
    objWS_Account = new WS_DentaSoft.WS_Account();
    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
    //SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];

    //if (Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID) == 0 )
    // {
    //     ajxmngr.Alert("File can be upload in OU level login");
    //     BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
    //     return;
    // }

    if (Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue) == 0)
    {
        ajxmngr.Alert("Please Select Numbering Type.");
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
        return;
    }

    if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? "0" : hdfOrganizationunitID.Value) == 0)
    {
        ajxmngr.Alert("Please Provide Organization Unit.");
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
        return;
    }

    if (Convert.ToInt32(cmbNoteType.SelectedValue == "" ? "0" : cmbNoteType.SelectedValue) == 0)
    {
        ajxmngr.Alert("Please Select Note Type.");
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
        return;
    }

    if (Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? "0" : cmbCustomerType.SelectedValue) == 0)
    {
        ajxmngr.Alert("Please Select Customer Type.");
        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
        return;
    }

    DataSet ds_result = new DataSet();


    if (fuBtnUpload.HasFile == true)
    {
        string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
        if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
        {
            string strFileName = fuBtnUpload.FileName;
            string strFileType = varFileExt;
            string strNewPath = string.Empty;

            if (varFileExt.ToLower() == ".xls")
            {
                if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "CustomerCreditNoteHSN")
                {
                    ajxmngr.Alert("File name is not same as dowloaded file name.");
                    return;
                }
            }

            if (varFileExt.ToLower() == ".xlsx")
            {
                if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "CustomerCreditNoteHSN")
                {
                    ajxmngr.Alert("File name is not same as dowloaded file name.");
                    return;
                }
            }

            if (varFileExt.ToLower() == ".xls")
            {
                strFileType = ".xls";//".xlsx";
                strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                strNewPath = Server.MapPath("~/Import/" + strFileName);
            }
            else if (varFileExt.ToLower() == ".xlsx")
            {
                strFileType = ".xlsx";//".xlsx";
                strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                strNewPath = Server.MapPath("~/Import/" + strFileName);
            }
            else
            {
                fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                strNewPath = Server.MapPath("~/Import/" + strFileName);
            }
            ViewState["strFileType"] = strFileType;
            ViewState["strNewPath"] = strNewPath;
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
            varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

            string varErrorMessage;
            ds_result = objWS_Account.CustomerCreditNote_Import
                            (ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(),
                            objLogin_Information.LoginCompanyID, objLogin_Information.LoginReferenceID,
                             objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            objLogin_Information.LoginRoleTypeID,
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginCompanyChartOfAccountID,
                             Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            varEffectiveFrom, varEffectiveTo,
                             objLogin_Information.LoginFinYearStartingDate,
                              objLogin_Information.LoginFinYearEndingDate,
                               objLogin_Information.LocalCurrencyID,
                                objLogin_Information.ServerDate,
                                Convert.ToDateTime((objLogin_Information.LoginOUCalenderStartingDate.ToString() == "01-01-0001 00:00:00"
                                                || objLogin_Information.LoginOUCalenderStartingDate.ToString() == objLogin_Information.NullDate.ToString()) ?
                                                    objLogin_Information.NullDate : objLogin_Information.LoginOUCalenderStartingDate),
                                Convert.ToInt32(cmbCustomerType.SelectedValue == "" ? "0" : cmbCustomerType.SelectedValue),
                                Convert.ToInt32(cmbNoteType.SelectedValue == "" ? "0" : cmbNoteType.SelectedValue),
                                Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text),
                           out varErrorMessage);
            if (varErrorMessage == "")
            {
                ViewState["UploadErrorDetails"] = ds_result.Tables[0];

                if (ds_result != null && ds_result.Tables[1].Rows.Count > 0)
                {
                    string varMessage = Convert.ToString(ds_result.Tables[1].Rows[0]["Message"]);
                    if (ds_result != null && Convert.ToBoolean(ds_result.Tables[1].Rows[0]["IsSuccess"]) == true)
                    {
                        lnkbtnViewErrorDetails.Visible = false;
                        ajxmngr.Alert(varMessage);
                    }
                    else
                    {
                        lnkbtnViewErrorDetails.Visible = true;
                        ajxmngr.Alert(varMessage);
                    }
                }
            }
            else
            {
                ajxmngr.Alert(varErrorMessage);
                return;
            }
        }
        else
        {
            ajxmngr.Alert("File type shoulb be .xslx");
        }
    }
    else
    {
        ajxmngr.Alert("File not found");
    }
}




protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
{
    grdUploadErrorDetails.DataSource = (DataTable)ViewState["UploadErrorDetails"];
    grdUploadErrorDetails.DataBind();
    tltpImportErrorDetails.Show();
}


        #region CDI_UnusedCoupon        

        protected void grdCCDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCCDetails.DataSource = (DataSet)ViewState["UnusedCouponCodes"];

            }
        }

        protected void grdCCDetails_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_CC"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["UnusedCouponCodes"];
                for (int i = 0; i < grdCCDetails.Items.Count; i++)
                {
                    grdCCDetails.Items[i].Edit = true;
                }
                //grdCCDetails.Rebind();
                ViewState["Set_Edit_Delete_Column_CC"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdCCDetails,
                pconst_grdCCDetails_Percentage,
                pconst_grdCCDetails_Amount);
        }

        protected void grdCCDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && (bool)ViewState["ScreenInEditMode"] == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ((item)["Select"].FindControl("chkSelect") as CheckBox).Enabled = false;
            }
        }

        protected void lnkCouponCodes_Click(object sender, EventArgs e)
        {
            if (txtCustomerCode.Text == "")
            {
                ajxmngr.Alert("Please Provide Customer");
                return;
            }
            if (txtRefDocNoForm.Text == "" && (bool)ViewState["ScreenInEditMode"] == false)
            {
                ajxmngr.Alert("Please Provide Invoice No");
                return;
            }
            if (grdAccountingInformation.Items.Count == 0)
            {
                ajxmngr.Alert("Please add data in the grid");
                return;
            }

            try
            {
                int CustomerID = Convert.ToInt32(ViewState["CustomerID"]);
                string TransactionNo = txtRefDocNoForm.Text;

                DataSet SearchResult = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_Account = new WS_DentaSoft.WS_Account();
                 
                if (ViewState["UnusedCouponCodes"] == null)
                {
                    objWS_Account.View_UnusedCouponCodes(CustomerID, TransactionNo, Convert.ToInt32(ViewState["CustomerCreditNoteID"]),
                                                            Convert.ToInt32(ViewState["ReferenceID"]),out SearchResult);
                    ViewState["UnusedCouponCodes"] = SearchResult;
                }

                ViewState["Set_Edit_Delete_Column_CC"] = true;

                grdCCDetails.DataSource = (DataSet)ViewState["UnusedCouponCodes"];
                grdCCDetails.DataBind();

                if((bool)ViewState["ScreenInEditMode"]==true)
                {
                    lblTransactionNo.Text = "Credit Note No. - " + txtNoteNumber.Text;
                }
                else
                {
                    lblTransactionNo.Text = "";
                }

                tltCouponCodes.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }        

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet dsCoupons = (DataSet)ViewState["UnusedCouponCodes"];
                DataSet dsCreditNote = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"];

                double Amount = 0;

                for (int i = 0; i < grdCCDetails.Items.Count; i++)
                {
                    CheckBox chkSelect = (grdCCDetails.Items[i].FindControl("chkSelect") as CheckBox);

                     //(ViewState["UnusedCouponCodes"] as DataSet).Tables[0].Rows[i]["Select"] = chkSelect.Checked; //(grdCCDetails.Items[i]["Select"].Controls[0] as CheckBox).Checked;
                    dsCoupons.Tables[0].Rows[i]["Select"] = chkSelect.Checked;

                    if (chkSelect.Checked)
                    {
                        Amount += Convert.ToDouble(grdCCDetails.Items[i]["Amount"].Text);
                    }
                }

                dsCoupons.AcceptChanges();                

                ViewState["UnusedCouponCodes"] = dsCoupons;

                dsCreditNote.Tables[0].Rows[0]["Amount"] = Amount.ToString();
                dsCreditNote.Tables[0].Rows[0]["Select"] = true;

                dsCreditNote.AcceptChanges();

                ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = dsCreditNote;

                //(ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["Amount"] = Amount.ToString();
                //(ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] as DataSet).Tables[0].Rows[0]["Select"] = true;

                ViewState["Set_Edit_Delete_Column"] = true;

                //grdAccountingInformation.DataSource = (DataSet)ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"];
                grdAccountingInformation.Rebind();
             

            }
            catch(Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion
    }
}
