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


namespace DentaSoft.Account
{

    public partial class pg_rm_acc_TCustomerOrderInvoice : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_RM_acc_tcustomerorderinvoice = 0;
        const byte pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Select = "Select";
        const string pconst_grdItemInformation_CustomerOrderInvoiceDetailID = "CustomerOrderInvoiceDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_CustomerOrderInvoiceID = "CustomerOrderInvoiceID";
        const string pconst_grdItemInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdItemInformation_RefDocID = "RefDocID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_Item1 = "Item1";
        const string pconst_grdItemInformation_FromPS = "FromPackSlip";
        const string pconst_grdItemInformation_CustomerPONo = "CustomerPONo";
        const string pconst_grdItemInformation_CustomerPONo1 = "CustomerPONo1";
        const string pconst_grdItemInformation_UOMID = "UOMID";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_Units = "Units";
        const string pconst_grdItemInformation_FreeUnits = "FreeUnits";
        const string pconst_grdItemInformation_NetWeight = "NetWeight";
        const string pconst_grdItemInformation_GrossWeight = "GrossWeight";
        const string pconst_grdItemInformation_AdhocRate = "AdhocRate";
        const string pconst_grdItemInformation_Rate = "Rate";
        const string pconst_grdItemInformation_CurrencyID = "CurrencyID";
        const string pconst_grdItemInformation_Currency = "Currency";
        const string pconst_grdItemInformation_Amount = "Amount";
        const string pconst_grdItemInformation_DiscountAmount = "DiscountAmount";
        const string pconst_grdItemInformation_ItemNetAmount = "ItemNetAmount";
        const string pconst_grdItemInformation_TCDAmount = "TCDAmount";
        const string pconst_grdItemInformation_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdItemInformation_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdItemInformation_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdItemInformation_NetAmount = "NetAmount";
        const string pconst_grdItemInformation_NetRate = "NetSaleRate";
        const string pconst_grdItemInformation_PenaltyAmount = "PenaltyAmount";
        const string pconst_grdItemInformation_CompareRate = "CompareRate";
        const string pconst_grdItemInformation_Cost = "Cost";
        const string pconst_grdItemInformation_PurchaseInvoiceNo = "PurchaseInvoiceNo";
        const string pconst_grdItemInformation_SaleOrderNo = "SaleOrderNo";
        const string pconst_grdItemInformation_SaleOrderDate = "SaleOrderDate";
        const string pconst_grdItemInformation_RefDocNo = "RefDocNo";
        const string pconst_grdItemInformation_RefDocDate = "RefDocDate";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_NetSaleRate = "NetSaleRate";
        const string pconst_grdItemInformation_BaseUOMUnits = "BaseUOMUnits";
        const string pconst_grdItemInformation_BaseUOMUnitsRate = "BaseUOMUnitsRate";
        const string pconst_grdItemInformation_NetSaleRateInLocal = "NetSaleRateInLocal";
        const string pconst_grdItemInformation_NetSaleRateExcludingOtherGroupTCD = "NetSaleRateExcludingOtherGroupTCD";
        const string pconst_grdItemInformation_NetSaleRateIncludingOtherGroupTCDExcludingTCD = "NetSaleRateIncludingOtherGroupTCDExcludingTCD";
        const string pconst_grdItemInformation_NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal = "NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal";

        const int pconst_grdItemInformation_ColIndex_Select = 0;
        const int pconst_grdItemInformation_ColIndex_CustomerOrderInvoiceDetailID = 1;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdItemInformation_ColIndex_CustomerOrderInvoiceID = 3;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdItemInformation_ColIndex_RefDocID = 5;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 6;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 7;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 9;
        const int pconst_grdItemInformation_ColIndex_ItemID = 10;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 11;
        const int pconst_grdItemInformation_ColIndex_Item = 12;
        const int pconst_grdItemInformation_ColIndex_Item1 = 13;
        const int pconst_grdItemInformation_ColIndex_FromPS = 14;
        const int pconst_grdItemInformation_ColIndex_CustomerPONo = 15;
        const int pconst_grdItemInformation_ColIndex_CustomerPONo1 = 16;
        const int pconst_grdItemInformation_ColIndex_UOMID = 17;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 18;
        const int pconst_grdItemInformation_ColIndex_UOM = 19;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 20;
        const int pconst_grdItemInformation_ColIndex_Units = 21;
        const int pconst_grdItemInformation_ColIndex_FreeUnits = 22;
        const int pconst_grdItemInformation_ColIndex_NetWeight = 23;
        const int pconst_grdItemInformation_ColIndex_GrossWeight = 24;
        const int pconst_grdItemInformation_ColIndex_AdhocRate = 25;
        const int pconst_grdItemInformation_ColIndex_Rate = 26;
        const int pconst_grdItemInformation_ColIndex_CompareRate = 27;
        const int pconst_grdItemInformation_ColIndex_CurrencyID = 28;
        const int pconst_grdItemInformation_ColIndex_Currency = 29;
        const int pconst_grdItemInformation_ColIndex_Amount = 30;
        const int pconst_grdItemInformation_ColIndex_DiscountAmount = 31;
        const int pconst_grdItemInformation_ColIndex_ItemNetAmount = 32;
        const int pconst_grdItemInformation_ColIndex_TCDAmount = 33;
        const int pconst_grdItemInformation_ColIndex_ItemTCDAmount = 34;
        const int pconst_grdItemInformation_ColIndex_ItemTCDDiscountAmount = 35;
        const int pconst_grdItemInformation_ColIndex_SuspenseAmount = 36;
        const int pconst_grdItemInformation_ColIndex_NetAmount = 37;
        const int pconst_grdItemInformation_ColIndex_NetRate = 38;
        const int pconst_grdItemInformation_ColIndex_NetSaleRateExcludingOtherGroupTCD = 39;
        const int pconst_grdItemInformation_ColIndex_PenaltyAmount = 40;
        const int pconst_grdItemInformation_ColIndex_Cost = 41;
        const int pconst_grdItemInformation_ColIndex_PurchaseInvoiceNo = 42;
        const int pconst_grdItemInformation_ColIndex_SaleOrderNo = 43;
        const int pconst_grdItemInformation_ColIndex_SaleOrderDate = 44;
        const int pconst_grdItemInformation_ColIndex_RefDocNo = 45;
        const int pconst_grdItemInformation_ColIndex_RefDocDate = 46;
        const int pconst_grdItemInformation_ColIndex_BaseUOMUnits = 47;
        const int pconst_grdItemInformation_ColIndex_BaseUOMUnitsRate = 48;
        const int pconst_grdItemInformation_ColIndex_NetSaleRateInLocal = 49;
        const int pconst_grdItemInformation_ColIndex_Remark = 50;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 51;
        const int pconst_grdItemInformation_ColIndex_Createdby = 52;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 53;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 54;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 55;
        const int pconst_grdItemInformation_ColIndex_NetSaleRateIncludingOtherGroupTCDExcludingTCD = 56;
        const int pconst_grdItemInformation_ColIndex_NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal = 57;

        //******
        const string pconst_grdInvoiceTCD_GroupTCDID = "GroupTCDID";
        const string pconst_grdInvoiceTCD_TCDID = "TCDID";
        const string pconst_grdInvoiceTCD_TCDCode = "TCDCode@";
        const string pconst_grdInvoiceTCD_TCD = "TCD";
        const string pconst_grdInvoiceTCD_TCD1 = "TCD1";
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
        const string pconst_grdInvoiceTCD_ReferenceID = "ReferenceID";
        const string pconst_grdInvoiceTCD_Fixed = "Fixed";
        const string pconst_grdInvoiceTCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdInvoiceTCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdInvoiceTCD_TCDLevelID = "TCDLevelID";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_SupplierIsMandatory = "SupplierIsMandatory";
        const string pconst_grdInvoiceTCD_Value = "Value";
        const string pconst_grdInvoiceTCD_HasEffectOnNetRate = "HasEffectOnNetRate";

        const int pconst_grdInvoiceTCD_ColIndex_GroupTCDID = 0;
        const int pconst_grdInvoiceTCD_ColIndex_TCDID = 1;
        const int pconst_grdInvoiceTCD_ColIndex_TCDCode = 2;
        const int pconst_grdInvoiceTCD_ColIndex_TCD = 3;
        const int pconst_grdInvoiceTCD_ColIndex_TCD1 = 4;
        const int pconst_grdInvoiceTCD_ColIndex_TCDType = 5;
        const int pconst_grdInvoiceTCD_ColIndex_HasEffectOnNetRate = 6;
        const int pconst_grdInvoiceTCD_ColIndex_Percentage = 7;
        const int pconst_grdInvoiceTCD_ColIndex_Amount = 8;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierID = 9;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierCode = 10;
        const int pconst_grdInvoiceTCD_ColIndex_Supplier = 11;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountID = 12;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountCode = 13;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccount = 14;
        const int pconst_grdInvoiceTCD_ColIndex_CommonGroupTCDDetailID = 15;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleSoftwareSubComponentID = 16;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleID = 17;
        const int pconst_grdInvoiceTCD_ColIndex_ReferenceID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 19;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 20;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 21;
        const int pconst_grdInvoiceTCD_ColIndex_IsDocumentLevel = 22;
        const int pconst_grdInvoiceTCD_ColIndex_IsItemWise = 23;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 24;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvOrganizationunit.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvInvoiceno.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvInvoicedate.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvInvoiceCategory.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvInvoiceGenerationType.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvSaleTypeCode.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvSalesPersonCode.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvCustomerBranch.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();

                rqfvDetailInvoiceCategory.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvDetailInvoiceGenerationType.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvDetailCustomertype.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvDetailCustomerCode.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvDetailCustomerName.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();

                rqfvExchangeRate.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvDetailCurrency.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvDetailSaleTypeCode.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();

                rqfvReversalDate.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString();

                rqfvSaleOrganization.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString();
                rqfvDistributionChannel.ErrorMessage = (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_TCustomerOrderInvoice_Dataset"] == null ? null : (Session["RM_ACC_TCustomerOrderInvoice_Dataset"] as DataSet).Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_TCustomerOrderInvoice_Dataset"] == null ? null : (Session["RM_ACC_TCustomerOrderInvoice_Dataset"] as DataSet).Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls
        public void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtInvoiceDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbInvoice_top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbRoundingOffTo.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            SetCustomerControl(false);
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.Enabled = false;
            cmbInvoiceCategory.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Regular_Invoice).ToString();
            SetSearchCriteriaInvoiceCategory();
            cmbInvoiceGenerationType.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OnePackSlip_OneInvoice).ToString();
            SetSearchCriteriaInvoiceGenerationType();
            Set_Default_OU_Value();

            SqlDataAdapter SQL_MyDataAdapter_SystemConfing = new SqlDataAdapter();
            DataSet Sql_MyDataSet_SystemConfing = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SearchResult = objWS_Admin.Admin_USystemConfiguration_Search(objLogin_Information.LoginCompanyID, out Sql_MyDataSet_SystemConfing, out SQL_MyDataAdapter_SystemConfing);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfWeightUOMID.Value = Sql_MyDataSet_SystemConfing.Tables[0].Rows[0]["PackSlipShowWeightUOMID"].ToString();
                txtWeightUOMCode.Text = Sql_MyDataSet_SystemConfing.Tables[0].Rows[0]["PackSlipShowWeightUOMCode"].ToString();
                txtWeightUOM.Text = Sql_MyDataSet_SystemConfing.Tables[0].Rows[0]["PackSlipShowWeightUOM"].ToString();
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
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = false;

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);

                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();

                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystemDescription.Text = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                SetSystemConfigurationInfoForDefaultSaleType(objLogin_Information.LoginOrganizationUnitID);

            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSaleOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSaleOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSaleOrganization.Text = objLogin_Information.LoginSalesOrganization;

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystemDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion


        #region SystemConfiguration_SoftwareSubcomponent wise Default Sales Type Related...

        private void SetSystemConfigurationInfoForDefaultSaleType(int varOrganizationUnitID)
        {
            if (varOrganizationUnitID != 0)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                SqlDataAdapter SQL_MyDataAdapter_OU = new SqlDataAdapter();
                DataSet Sql_MyDataSet_OU = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                SearchResult = objWS_Admin.Admin_USystemConfiguration_OU_SSCSalesType_Search(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varOrganizationUnitID, out Sql_MyDataSet_OU, out SQL_MyDataAdapter_OU);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfSalesTypeID.Value = Sql_MyDataSet_OU.Tables[0].Rows[0]["SalesTypeID"].ToString();
                    txtSalesTypeCode.Text = Sql_MyDataSet_OU.Tables[0].Rows[0]["SalesTypeCode"].ToString();
                    txtSalesTypeDescription.Text = Sql_MyDataSet_OU.Tables[0].Rows[0]["SalesType"].ToString();
                    //if (Convert.ToBoolean(Sql_MyDataSet_OU.Tables[0].Rows[0]["IsFixed"]) == true)
                    //{
                    //    txtSalesTypeCode.ReadOnly = true;
                    //    imgbtnSaleType.Enabled = false;
                    //}
                    //else
                    //{
                    //    txtSalesTypeCode.ReadOnly = false;
                    //    imgbtnSaleType.Enabled = true;
                    //}
                }
                else
                {
                    hdfSalesTypeID.Value = "";
                    txtSalesTypeCode.Text = "";
                    txtSalesTypeDescription.Text = "";
                }
            }
            else
            {
                hdfSalesTypeID.Value = "";
                txtSalesTypeCode.Text = "";
                txtSalesTypeDescription.Text = "";
            }
        }
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice_reversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSalesTypeCode, txtSalesTypeCode.ID, imgbtnSaleType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPersonCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, txtCommissionGroupCode, txtCommissionGroupCode.ID, imgbtnCommissionGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerBranchCode, txtCustomerBranchCode.ID, imgbtnCustomerBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode, txtOtherGroupTCDCode.ID, imgbtnOtherGroupTCD.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode2, txtCustomerCode2.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode, txtSaleOrganizationCode.ID, imgbtnSaleOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtPenaltySalesPersonCode, txtPenaltySalesPersonCode.ID, imgbtnPenaltySalesPersonCode.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtManufacturerCode, txtManufacturerCode.ID, imgbtnManufacturer.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBank.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystemDescription, txtNumberingSystemDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
        }
        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(short varSoftwareSubcomponentID, short varRefDocSoftwareSubcomponentID, byte varSituationID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varSoftwareSubcomponentID, varRefDocSoftwareSubcomponentID, varSituationID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdItemInformation.DataSource = (DataSet)Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"];
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varSoftwareSubcomponentID, short varRefDocSoftwareSubcomponentID, byte varSituationID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    //Grid New Code
                    //*** Screen wise changes for parameter

                    returnVal = objWS_Account.RM_ACC_TCustomerOrderInvoice_Search_Detail_Information
                        (0,
                         Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                         Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]),
                         Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                         Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                         txtCustomerName.Text.Trim(),
                         varRefDocSoftwareSubcomponentID,
                         txtRefDocNoFrom.Text.Trim(),
                         txtRefDocNoto.Text.Trim(),
                         Convert.ToDateTime(dtpRefDocDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefDocDateFrom.SelectedDate.ToString()))),
                         Convert.ToDateTime(dtpRefDocDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefDocDateTo.SelectedDate.ToString()))),
                         Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                         varSoftwareSubcomponentID,
                         txtSalesOrderNoFrom.Text.Trim(),
                         txtSalesOrderNoTo.Text.Trim(),
                         chkIncludeSalesPerson.Checked,
                         Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                         varSituationID, out SQL_MyDataSet_Detail_Information);

                    Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;

                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    if ((bool)ViewState["GetDetail"] == true)
                    //    {
                    //        CheckForExistingDataAndAddNew(SQL_MyDataSet_Detail_Information);
                    //    }
                    //    else
                    //    {
                    //        Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    //    }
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

        //private void CheckForExistingDataAndAddNew(DataSet SQL_MyDataSet_Detail_Information)
        //{
        //    DataRow dr_Old;
        //    DataRow[] dr_New = null;
        //    short varRefDocSoftwareSubComponentID;
        //    int varRefDocDetailID, varRefDocRefID;
        //    DataSet SQL_MyDataSet_Detail_Information_Old = (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Copy();
        //    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)
        //    {
        //        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //        {

        //            varRefDocSoftwareSubComponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocSoftwareSubComponentID]);
        //            varRefDocDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID]);
        //            varRefDocRefID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocReferenceID]);

        //            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocDetailID=" + varRefDocDetailID + " and RefDocReferenceID=" + varRefDocRefID).Length == 0)
        //            {
        //                dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocDetailID=" + varRefDocDetailID + " and RefDocReferenceID=" + varRefDocRefID);
        //                dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
        //                for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
        //                {
        //                    dr_Old[j] = dr_New[0].ItemArray[j];
        //                }
        //                SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
        //            }
        //        }
        //        Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = SQL_MyDataSet_Detail_Information_Old;
        //    }
        //    else
        //    {
        //        Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
        //    }


        //}

        #endregion

        #region Fill_Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_RM_acc_CustorderInvoiceCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPenaltyType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SD_Penaltytype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundingOffTo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice_top, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), objLogin_Information.LoginLanguageID, false);

            BL_Common.Form_Common_Method.Set_PenaltyCombo_Record(false, (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], cmbPenaltyType);
        }
        #endregion
        protected void cmbRoundingOffTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Decimal varRoundingValue = BL_Common.Form_Common_Method.Get_RoundingValue(Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue), Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString())));
            txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varRoundingValue.ToString());
            txtAdjustmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString()))));
        }
        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["CustomerOrderInvoiceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerOrderInvoiceID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystemDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                for (int i = 0; i < cmbInvoice.Items.Count; i++)
                {
                    if (Convert.ToByte(cmbInvoice.Items[i].Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Commercial_Invoice)
                        || Convert.ToByte(cmbInvoice.Items[i].Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Proforma_Invoice)
                        || Convert.ToByte(cmbInvoice.Items[i].Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Sale_Invoice))
                    {
                        if (Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"]) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                        {
                            cmbInvoice.Items[i].Enabled = true;
                            cmbInvoice_top.Items[i].Enabled = true;
                        }
                        else
                        {
                            cmbInvoice.Items[i].Enabled = false;
                            cmbInvoice_top.Items[i].Enabled = false;
                        }
                    }
                }

                if (Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"]) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                {
                    cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                    cmbInvoice_top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                }
                else
                {
                    cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                    cmbInvoice_top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                }

                hdfSaleOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSaleOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSaleOrganization.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();

                hdfDistributionChannel.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();
                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = false;
                txtDistributionChannelCode.ReadOnly = true;
                imgbtnDistributionChannel.Enabled = false;


                txtInvoiceNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                dtpInvoiceDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(txtInvoiceDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["EntryDate"]));


                cmbInvoiceCategory.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustOrderInvoiceCategoryID"].ToString();
                SetSearchCriteriaInvoiceCategory();
                SetSearchCriteriaInvoiceGenerationType();
                cmbInvoiceGenerationType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustOrderInvoiceGenerationTypeID"].ToString();
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbInvoiceCategory.Enabled = false;
                cmbInvoiceGenerationType.Enabled = false;
                hdfSalesTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesTypeID"].ToString();
                txtSalesTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesTypeCode"].ToString();
                txtSalesTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesType"].ToString();

                //hdfCostAsBenchMark.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CostAsBenchMark"].ToString();
                //hdfPriceListAsBenchMark.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PriceListAsBenchMark"].ToString();
                //hdfParentPriceListID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ParentPriceListID"].ToString();
                //hdfPriceListID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();



                //dtpSaleDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SaleDate"]);
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"] == System.DBNull.Value)
                {
                    dtpDueDate.SelectedDate = null;
                }
                else
                {
                    dtpDueDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]);
                    //Set_Calendar_Property(txtDueDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]));

                }
                //chkIncreaseTargetForCreditSale.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["IncreaseTargetForCreditSale"]);

                hdfSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();
                cmbPenaltyType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltyTypeID"].ToString();

                txtPenaltyAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltyAmount"].ToString());
                //hdfCommissionGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CommissionGroupID"].ToString();
                //txtCommissionGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CommissionGroupCode"].ToString();
                //txtCommissionGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CommissionGroup"].ToString();

                //chkTrustedCustomer.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["TrustedCustomer"]);
                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();
                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Customer"].ToString();

                hdfCustomerBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustomerBranchCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustomerBranch.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();

                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();

                hdfPayTermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTerm.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                if (Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value) != 0)
                {
                    dtpDueDate.Enabled = false;
                }
                else
                {
                    dtpDueDate.Enabled = true;

                }

                hdfGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                hdfOtherGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"].ToString();
                txtOtherGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"].ToString();
                txtOtherGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"].ToString();
                hdfOtherGroupTCDAmount.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"].ToString();
                Session["ItemLevelTCDAmount"] = hdfOtherGroupTCDAmount.Value;
                SetPenaltyTypeControl(false);
                hdfPenaltySalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeID"].ToString();
                txtPenaltySalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeCode"].ToString();
                txtPenaltySalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployee"].ToString();
                ViewState["RecordToBeDeleted"] = false;
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    btnCalculateTCD.Enabled = true;
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                    btnCalculateTCD.Enabled = false;
                }

                txtModeOfShipment.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ModeOfShipment"].ToString();
                txtPlaceOrPortOfLoading.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PlaceOrPortOfLoading"].ToString();
                txtPortOfDestination.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PortOfDestination"].ToString();
                txtFinalDestination.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["FinalDestination"].ToString();
                txtTypesOfGoods.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["TypesOfGoods"].ToString();
                hdfBankID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                txtBankCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                txtBank.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();

                txtNetWeight.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["NetWeight"].ToString());
                txtGrossWeight.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GrossWeight"].ToString());

                hdfManufacturerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ManufacturerSupplierID"].ToString();
                txtManufacturerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ManufacturerSupplierCode"].ToString();
                txtManufacturer.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ManufacturerSupplier"].ToString();

                chkShipperAsManufacturer.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ShipperAsManufacturer"].ToString());

                cmbRoundingOffTo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString();
                txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Amount"].ToString());
                txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString());
                txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString());
                txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString());
                txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString());
                txtAdjustmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString());
                txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString());
                txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"].ToString());
                hdfOtherGroupTCDAmount.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"].ToString();

                if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    txtNetAmountDeductingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)))));

                    //if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
                    //{
                    //    txtNetAmountDeductingOH.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) - (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(txtExchangeRate.Text)));
                    //}
                    //else
                    //{
                    //    txtNetAmountDeductingOH.Text = "";
                    //}
                }

                Set_Blank_Values();
                ActivateRelatedButtons();
                ViewState["NetAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text);
                if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) + "," + Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                }

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));

                }

                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                Set_Reversal_Information();
                SetCustomerControl(false);
                // Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), true);
                Set_Grid_Value_From_DataSet(0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false);
                txtNetWeight.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["NetWeight"].ToString());
                txtGrossWeight.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GrossWeight"].ToString());
                //cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                //cmbInvoice_top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                ViewState["Set_Edit_Delete_Column"] = true;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows.Count.ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows.Count.ToString());
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                //*** Screen wise changes
                ViewState["CustomerOrderInvoiceID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                hdfCreditDays.Value = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystemDescription.Text = "";
                cmbNumberingSystem.Enabled = true;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                txtInvoiceNo.Text = "";
                dtpInvoiceDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                cmbInvoiceCategory.Enabled = true;

                cmbInvoiceCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbInvoiceGenerationType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtRemark.Text = "";
                imgbtnPenaltySalesPersonCode.Enabled = false;
                txtPenaltySalesPersonCode.ReadOnly = true;
                txtPenaltySalesPersonCode.Text = "";
                txtPenaltySalesPerson.Text = "";
                hdfPenaltySalesPersonID.Value = "";
                hdfSalesTypeID.Value = "";
                txtSalesTypeCode.Text = "";
                txtSalesTypeDescription.Text = "";
                ViewState["NetAmount"] = txtNetAmount.Text;
                //dtpSaleDate.SelectedDate = null;
                //chkIncreaseTargetForCreditSale.Checked = false;
                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                hdfSalesPersonID.Value = "";
                txtSalesPersonCode.Text = "";
                txtSalesPerson.Text = "";
                cmbPenaltyType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRoundingOffTo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtPenaltyAmount.Text = "";
                chkIncludeSalesPerson.Checked = false;
                //hdfCommissionGroupID.Value = "";
                //txtCommissionGroupCode.Text = "";
                //txtCommissionGroup.Text = "";

                //chkTrustedCustomer.Checked = false;
                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                cmbInvoiceCategory.Enabled = true;
                cmbInvoiceGenerationType.Enabled = true;
                hdfCustomerBranchID.Value = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfDistributionChannel.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                hdfSaleOrganizationID.Value = "";
                txtSaleOrganizationCode.Text = "";
                txtSaleOrganization.Text = "";
                txtSaleOrganizationCode.ReadOnly = false;
                imgbtnSaleOrganization.Enabled = true;
                txtDistributionChannelCode.ReadOnly = false;
                imgbtnDistributionChannel.Enabled = true;
                txtExchangeRate.Text = "";

                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";

                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";

                hdfOtherGroupTCDID.Value = "";
                txtOtherGroupTCDCode.Text = "";
                txtOtherGroupTCDDescription.Text = "";
                ViewState["RecordToBeDeleted"] = false;
                lnkbtnOtherTCD.Enabled = false;
                lnkbtnOtherTCD.Attributes.Remove("onclick");
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtNetAmount.Text = "";
                txtNetAmountDeductingOH.Text = "";
                hdfOtherGroupTCDAmount.Value = "";
                Session["ItemLevelTCDAmount"] = null;
                dtpDueDate.SelectedDate = null;
                dtpDueDate.Enabled = true;
                btnCalculateTCD.Enabled = false;
                SetCustomerControl(false);
                hdfCostAsBenchMark.Value = "";
                hdfPriceListAsBenchMark.Value = "";
                hdfParentPriceListID.Value = "";
                hdfPriceListID.Value = "";

                txtModeOfShipment.Text = "";
                txtPortOfDestination.Text = "";
                txtPlaceOrPortOfLoading.Text = "";
                txtTypesOfGoods.Text = "";
                txtFinalDestination.Text = "";

                hdfBankID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";

                txtNetWeight.Text = "";
                txtGrossWeight.Text = "";

                hdfManufacturerID.Value = "";
                txtManufacturerCode.Text = "";
                txtManufacturer.Text = "";

                chkShipperAsManufacturer.Checked = false;

                //Set_Calendar_Property(txtInvoiceDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtDueDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtRefDocDateFrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtRefDocDateTo, objLogin_Information.ServerDate);

                Set_Blank_Values();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User) || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                {
                    Set_Default_OU_Value();
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystemDescription.Text = "";
                }
                Set_Reversal_Information();
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                ViewState["Set_Edit_Delete_Column"] = true;
                txtRecord.Text = "";
                txtRecord_Top.Text = "";
                lblRecord.Text = "";
                lblRecord_Top.Text = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] = null;


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["GetDetail"] = false;
                Session["RM_ACC_TCustomerOrderInvoice_DataAdapter"] = null;
                Session["RM_ACC_TCustomerOrderInvoice_Dataset"] = null;

                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                grdItemInformation.DataSource = Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet;
                grdItemInformation.DataBind();
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                ActivateRelatedButtons();

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void cmbInvoice_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice_top.SelectedValue = cmbInvoice.SelectedValue;
        }

        protected void cmbInvoice_top_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice.SelectedValue = cmbInvoice_top.SelectedValue;
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationunit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (dtpInvoiceDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == txtSaleOrganizationCode || sender == imgbtnSaleOrganization)
            {
                if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == txtDistributionChannelCode || sender == imgbtnDistributionChannel)
            {
                if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == txtInvoiceNo || sender == imgbtnInvoiceNo)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == dtpInvoiceDate)
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }

            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == cmbInvoiceCategory)
            {
                if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == cmbInvoiceGenerationType)
            {
                if (cmbInvoiceGenerationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceGenerationType);
                }
                else if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == txtSalesTypeCode || sender == imgbtnSaleType)
            {
                if (txtSalesTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                }
                else if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == txtSalesPerson || sender == imgbtnSalesPersonCode)
            {
                if (txtSalesPerson.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }

            else if (sender == cmbCustomerType)
            {
                if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustomerBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    }
                    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    else if (txtExchangeRate.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomer)
            {
                if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtCustomerName)
            {
                if (txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtCustomerBranchCode || sender == imgbtnCustomerBranch)
            {
                if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbCurrency)
            {
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpDueDate)
            {
                if (dtpDueDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesOrderNoFrom);
                }
            }
            else if (sender == txtSalesOrderNoFrom || sender == imgbtnSalesOrderNoFrom)
            {
                if (txtSalesOrderNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderNoFrom);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesOrderNoTo);
                }
            }
            else if (sender == txtSalesOrderNoTo || sender == imgbtnSalesOrderNoTo)
            {
                if (txtSalesOrderNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderNoTo);
                }
                else if (txtSalesOrderNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderNoFrom);
                }
                else
                {
                    Set_Focus_To_Next_Control(btnGetDetail);
                }
            }
            else if (sender == dtpRefDocDateFrom)
            {
                if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateTo);
                }
            }
            else if (sender == dtpRefDocDateTo)
            {
                if (dtpRefDocDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateTo);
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }

        protected void Set_Blank_Values()
        {
            ViewState["InvoiceCategory"] = cmbInvoiceCategory.SelectedValue;
            ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
            ViewState["CustomerCode"] = txtCustomerCode.Text;
            ViewState["CustomerName"] = txtCustomerName.Text;
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["GrossAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text);
        }

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["RM_ACC_TCustomerOrderInvoice_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtInvoiceNo.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["StatusID"] = cmbStatus.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"] = Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"] = txtSaleOrganizationCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesOrganization"] = txtSaleOrganization.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["DistributionChannelID"] = Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"] = txtDistributionChannelCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["DistributionChannel"] = txtDistributionChannel.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustOrderInvoiceCategoryID"] = cmbInvoiceCategory.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustOrderInvoiceGenerationTypeID"] = cmbInvoiceGenerationType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesTypeID"] = hdfSalesTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesTypeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesTypeCode"] = txtSalesTypeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesType"] = txtSalesTypeDescription.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SaleDate"] = dtpSaleDate.SelectedDate;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CostAsBenchMark"] = hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PriceListAsBenchMark"] = hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PriceListID"] = hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["IncreaseTargetForCreditSale"] = chkIncreaseTargetForCreditSale.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesPerson.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltyTypeID"] = cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltyAmount"] = txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text.Trim());
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CommissionGroupID"] = hdfCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCommissionGroupID.Value;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CommissionGroupCode"] = txtCommissionGroupCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CommissionGroup"] = txtCommissionGroup.Text.Trim();

                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["TrustedCustomer"] = chkTrustedCustomer.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = cmbCustomerType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerID"] = hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustomerBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustomerBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PayTermID"] = hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"] = txtOtherGroupTCDDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"] = hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["BankDetailID"] = Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBank.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ModeOfShipment"] = txtModeOfShipment.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PlaceOrPortOfLoading"] = txtPlaceOrPortOfLoading.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PortOfDestination"] = txtPortOfDestination.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["FinalDestination"] = txtFinalDestination.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["TypesOfGoods"] = txtTypesOfGoods.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["NetWeight"] = txtNetWeight.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetWeight.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["GrossWeight"] = txtGrossWeight.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossWeight.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ManufacturerSupplierID"] = Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ManufacturerSupplierCode"] = txtManufacturerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ManufacturerSupplier"] = txtManufacturer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ShipperAsManufacturer"] = Convert.ToBoolean(chkShipperAsManufacturer.Checked);

                if (dtpDueDate.SelectedDate != null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDueDate.SelectedDate.ToString()));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["RoundTypeID"] = Convert.ToByte(cmbRoundingOffTo.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeID"] = hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeCode"] = txtPenaltySalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployee"] = txtPenaltySalesPerson.Text.Trim();
                Set_Reversal_Information();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["RM_ACC_TCustomerOrderInvoice_Dataset"] = Sql_MyDataSet;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] = null;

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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"];
            // decimal varTotalAmount = 0, varTotalDiscountAmount = 0, varTotalAdjustedAmount = 0;
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$ Check Privileges
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] = SQL_MyDataSet_MultiLanguage_Information;

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    if (dtpReversalDate.SelectedDate == null)
                    {
                        ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }
                    // << Check for item is deactivated or not ...............
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]) == true)
                        {
                            int varReturnValue = 0;
                            varReturnValue = (objWS_Account.RM_ACC_TCustomerOrderInvoice_SavingValidations_Grid_Reverse(Session, Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocSoftwareSubComponentID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocReferenceID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID]))
                                                );
                            if (varReturnValue != 0)
                            {
                                switch (varReturnValue)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        //>>
                                }
                            }
                        }
                    }
                }
                if (GeneratePenalty() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Grid Validation

                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdItemInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (Convert.ToDecimal(txtExchangeRate.Text).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text) != "" && BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType && (cmbPenaltyType.SelectedValue == "" || cmbPenaltyType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPenaltyType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if ((Convert.ToByte(cmbPenaltyType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person)) && (hdfSalesPersonID.Value == "" || hdfSalesPersonID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //{
                //    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Convert.ToByte(cmbPenaltyType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person) && Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value) == 0)
                {
                    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]) == true)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate]) == 0)
                        {
                            ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                        {
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_AdhocRate]) == 0)
                            {
                                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_AdhocRate, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }


                //$$ Date Validations & Amount Validations***
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                {
                    //Date Validations
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReferenceEntryDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //DataSet SQL_MyDataSet_TCDDetail_Information = new DataSet();
                    //SQL_MyDataSet_TCDDetail_Information = (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet);
                    //decimal varTotalDiscountAmount = 0, varTotalDiscount = 0;
                    //for (int i = 0; i < SQL_MyDataSet_TCDDetail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
                    //{
                    //   if (Convert.ToByte(SQL_MyDataSet_TCDDetail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    //    {
                    //        varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_MyDataSet_TCDDetail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Percentage]);
                    //        varTotalDiscountAmount = varTotalDiscountAmount + Convert.ToDecimal(SQL_MyDataSet_TCDDetail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount]);
                    //    }
                    //}

                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varReturnValue = 0;
                    decimal varValue = 0;
                    varReturnValue = objWS_Account.RM_ACC_TCustomerOrderInvoice_SavingValidations(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), 0, Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(cmbCustomerType.SelectedValue), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDueDate.SelectedDate.ToString()))), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                        Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text.Trim())), out varValue, 
                        Convert.ToInt32(hdfSalesTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesTypeID.Value),
                        (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet).Copy(),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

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
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_exceed:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_exceed]["Description"].ToString() + varValue);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceTCD);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountPercentage_Exceed:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountPercentage_Exceed]["Description"].ToString() + varValue);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceTCD);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAurhorizedToGiveDiscount:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAurhorizedToGiveDiscount]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceTCD);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }


                    }


                    // new checking related to customer;
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Customer(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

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

                        if (Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value) != 0)
                        {
                            varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }

                        }

                        //<<<<<< check for customer credit limit
                        objWS_Common = new WS_DentaSoft.WS_Common();
                        bool varValid;
                        byte varOutPutSituationID = 0;
                        decimal varAvaialableAmount = 0;
                        objWS_Common.Check_Customer_Credit_Allowed(objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                        Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                        Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)),
                        Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)),
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varValid, out varAvaialableAmount, out varOutPutSituationID);


                        switch (varOutPutSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Company]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CG]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Four:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CG_CC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Five:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Company_Customer]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Six:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_DC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Seven:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_SO]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Eight:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_SO_DC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Nine:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Ten:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_DC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Eleven:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_SO]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Twelve:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_SO_DC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Thirteen:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Customer]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                    }


                    objWS_Common = new WS_DentaSoft.WS_Common();

                    //bool varValidCredit;
                    //byte varOutPutSituationIDCredit = 0;
                    //decimal varAvaialableAmountCredit = 0;

                    //// checking for customer and organization unit's single transaction amount limit..
                    //if (objWS_Common.Check_Single_Transaction_Credit_Allowed(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    //    Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text),
                    //    Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                    //    Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ACC_CreditDocumentType.Order_Based_Invoice),
                    //    out varValidCredit, out varOutPutSituationIDCredit, out varAvaialableAmountCredit) == false)
                    //{
                    //    if (varOutPutSituationIDCredit == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //    {
                    //        // customer credit term has less limit for order invoice than net amount...   
                    //        ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString() + " " + varAvaialableAmountCredit);
                    //    }
                    //    else if (varOutPutSituationIDCredit == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //    {
                    //        // OU credit term has less limit for order invoice than net amount...   
                    //        ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString() + " " + varAvaialableAmountCredit);
                    //    }
                    //    else if (varOutPutSituationIDCredit == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //    {
                    //        // OU credit limit less  
                    //        ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString() + " " + varAvaialableAmountCredit);
                    //    }

                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNetAmount);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}


                    // new checking related to employee------;
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    if (Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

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

                    // new checking related to employee------; penalty
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    if (Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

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

                    // << Check for item is deactivated or not ...............
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]) == true)
                        {

                            varReturnValue = 0;
                            varReturnValue = (objWS_Account.RM_ACC_TCustomerOrderInvoice_SavingValidations_Grid(Session, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID]), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID]), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocSoftwareSubComponentID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocReferenceID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Units]) + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_FreeUnits]), Convert.ToByte(cmbCurrency.SelectedValue),
                            Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PenaltyAmount]),
                                                Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                                                Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value),
                                                Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value), Convert.ToByte(cmbPenaltyType.SelectedValue),
                                                Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Amount]),
                                                Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_DiscountAmount]),
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                                                ));
                            if (varReturnValue != 0)
                            {
                                switch (varReturnValue)
                                {
                                    case (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_Item:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_Item]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_DiscountAmount, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);

                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    //<< commisson/ Penalty
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                        //>>
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice + "," + 0 + ")");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTCustomerOrderInvoice, 12021, Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.Arabic), "", "Metacube", "Common_i18N");
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTCustomerOrderInvoice);
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CustomerOrderInvoiceID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["NetAmount"] = 0;
                    ViewState["GetDetail"] = false;
                    Fill_Combo();

                    Set_Grid_Value_From_DataSet(0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    }
                    Set_Validator_Error_Message();
                    Set_Default_Value_In_Controls();
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    Set_Reversal_Information();
                    ActivateRelatedButtons();
                    Set_Blank_Values();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    }

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerPONo1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerPONo1].Visible = false;
                    }

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtInvoiceNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();

            switch (Convert.ToByte(cmbInvoice.SelectedValue))
            {
                case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Standard:
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TCustomer_Order_invoice.rpt"));

                        if (objWS_Report.Customer_Order_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                            Convert.ToByte(cmbInvoice.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoice.SelectedValue),
                            (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                            return;
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Sale_Invoice:
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_Sales_Invoice.rpt"));

                        if (objWS_Report.CustomerOrderInvoice_Sales_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                            return;
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Proforma_Invoice:
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TCustomerOrderInvoice_Proforma_Invoice.rpt"));

                        if (objWS_Report.Customer_Order_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                            Convert.ToByte(cmbInvoice.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoice.SelectedValue),
                            (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                            return;
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Commercial_Invoice:
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TCustomerOrderInvoice_Commercial_Invoice.rpt"));

                        if (objWS_Report.Customer_Order_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerOrderInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                            Convert.ToByte(cmbInvoice.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoice.SelectedValue),
                            (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                            return;
                        }
                    }
                    break;

            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            string varTransactionNumber = "";
            if (Page.IsValid)
            {
                int varError_Number = 0;
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] == null || (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }
                    //btnCalculateTCD_Click(sender, e);
                }
                else
                {
                    txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
                    txtTCDAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                    txtDiscountAmount.Text = "";
                    txtSuspenseAmount.Text = "";
                }

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {

                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            if (Session["ItemLevelTCDAmount"] != null)
                            {
                                hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
                            }
                            // btnCalculateTCD_Click(sender, e);
                            // btnGeneratePenalty_Click(sender, e);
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
                                            varError_Number = Insert_Record(false, BL_Common.Common.Enum_Operation_Button.Save, out varTransactionNumber);
                                        }
                                    }
                                    break;
                                case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                    {
                                        varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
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
                                        Reverse_Record(sender);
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

            }
        }

        #region Update_Record......

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            decimal varTotal = 0;
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"];

                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select] = (grdItemInformation.Items[i][pconst_grdItemInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    if ((grdItemInformation.Items[i][pconst_grdItemInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_CustomerPONo] = (grdItemInformation.Items[i][pconst_grdItemInformation_CustomerPONo].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_CustomerPONo1] = (grdItemInformation.Items[i][pconst_grdItemInformation_CustomerPONo1].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Rate] = (grdItemInformation.Items[i][pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Amount] = (grdItemInformation.Items[i][pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_ItemNetAmount] = (grdItemInformation.Items[i][pconst_grdItemInformation_ItemNetAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_ItemNetAmount].Controls[0] as TextBox).Text);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_PenaltyAmount] = (grdItemInformation.Items[i][pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).Text);

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_FreeUnits] = (grdItemInformation.Items[i][pconst_grdItemInformation_FreeUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_FreeUnits].Controls[0] as TextBox).Text);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_AdhocRate] = (grdItemInformation.Items[i][pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).Text);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_DiscountAmount] = (grdItemInformation.Items[i][pconst_grdItemInformation_DiscountAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_DiscountAmount].Controls[0] as TextBox).Text);

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_PurchaseInvoiceNo] = (grdItemInformation.Items[i][pconst_grdItemInformation_PurchaseInvoiceNo].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Remark] = (grdItemInformation.Items[i][pconst_grdItemInformation_Remark].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Remark1] = (grdItemInformation.Items[i][pconst_grdItemInformation_Remark1].Controls[0] as TextBox).Text;
                        varTotal = varTotal + Convert.ToDecimal((grdItemInformation.Items[i][pconst_grdItemInformation_ItemNetAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_ItemNetAmount].Controls[0] as TextBox).Text));
                    }
                }
                txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotal.ToString());
                ViewState["GrossAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text.ToString());
                Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        private int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;

            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)Session["RM_ACC_TCustomerOrderInvoice_Dataset"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.RM_ACC_TCustomerOrderInvoice_Update(
                Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]),
                Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbInvoiceGenerationType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceGenerationType.SelectedValue),
                Convert.ToInt32(hdfSalesTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesTypeID.Value),
                Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDueDate.SelectedDate.ToString()))),
                txtInvoiceNo.Text,
                Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                txtReferenceEntryNumber.Text,
                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                txtCustomerName.Text.Trim(),
                Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text),
                Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)),
                Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)),
                Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text)),
                Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                Convert.ToDecimal(txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text)),
                txtModeOfShipment.Text.Trim(), txtPlaceOrPortOfLoading.Text.Trim(), txtPortOfDestination.Text.Trim(), txtFinalDestination.Text.Trim(),
                txtTypesOfGoods.Text.Trim(), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                Convert.ToDecimal(txtNetWeight.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetWeight.Text)),
                Convert.ToDecimal(txtGrossWeight.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossWeight.Text)),
                Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value),
                    chkShipperAsManufacturer.Checked,
                txtRemark.Text,
                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, false,
                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet),
                (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet).Copy()),
                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet).Copy());

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Control_Value_From_DataSet((Session["RM_ACC_TCustomerOrderInvoice_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                varError_Number = -1;
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }

        #endregion

        #region Insert_Record......

        private int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button, out string varTransactionNumber)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            varTransactionNumber = "";
            //int varCustomerOrderInvoiceID = 0;
            //int varCUstomerOrderInvoiceReferenceID = 0;
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.RM_ACC_TCustomerOrderInvoice_Insert(
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value),
                Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                Convert.ToByte(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                Convert.ToByte(cmbInvoiceGenerationType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceGenerationType.SelectedValue),
                Convert.ToInt32(hdfSalesTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesTypeID.Value),
                Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDueDate.SelectedDate.ToString()))),
                Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                txtInvoiceNo.Text,
                Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                txtReferenceEntryNumber.Text,
                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                txtCustomerName.Text.Trim(),
                Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text),
                Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)),
                Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)),
                Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text)),
                Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                Convert.ToDecimal(txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text)),
                txtRemark.Text,
                txtModeOfShipment.Text.Trim(), txtPlaceOrPortOfLoading.Text.Trim(), txtPortOfDestination.Text.Trim(), txtFinalDestination.Text.Trim(),
                txtTypesOfGoods.Text.Trim(), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                Convert.ToDecimal(txtNetWeight.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetWeight.Text)),
                Convert.ToDecimal(txtGrossWeight.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossWeight.Text)),
                Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value),
                    chkShipperAsManufacturer.Checked,
                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized,
                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet),
               (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet),
               (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet).Copy(),
               (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet).Copy(),
                out varTransactionNumber);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["CustomerOrderInvoiceNo"] = varTransactionNumber;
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
            }
            return varError_Number;
        }

        #endregion

        #region Authorize_Record...

        protected void Authorize_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
            }
        }

        #endregion

        #region Cancel_Record......

        protected void Cancel_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        protected void Set_Reversal_Information()
        {
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                lblReversalDate.Font.Bold = true;
                rqfvReversalDate.Enabled = true;
            }
            else
            {
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
            }
        }

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice_reversal, 0, Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["RM_ACC_TCustomerOrderInvoice_Dataset"]).Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["RM_ACC_TCustomerOrderInvoice_Dataset"]).Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                ((DataSet)Session["RM_ACC_TCustomerOrderInvoice_Dataset"]).Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate.ToString();
                ((DataSet)Session["RM_ACC_TCustomerOrderInvoice_Dataset"]).Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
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

        #endregion

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] == null || (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }

                    //btnCalculateTCD_Click(sender, e);
                }
                else
                {
                    txtTCDAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                    txtDiscountAmount.Text = "";
                    txtSuspenseAmount.Text = "";
                }

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {

                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            int varError_Number = 0;
                            string varTransactionNumber = "";
                            //  btnCalculateTCD_Click(sender, e);
                            //  btnGeneratePenalty_Click(sender, e);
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
                    SearchResult = objWS_Account.RM_ACC_TCustomerOrderInvoice_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0,
                        0, 0, 0, 0, 0, objLogin_Information.NullDate, 0, txtInvoiceNo.Text == "" ? "" : txtInvoiceNo.Text.Trim(), objLogin_Information.NullDate, "",
                        objLogin_Information.NullDate, txtReversalNumber.Text == "" ? "" : txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, "", 0, 0, 0, 0, 0, 0, 0, 0,
                        "", "", "", "", "", 0, 0, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);

                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.RM_ACC_TCustomerOrderInvoice_Search(
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                    Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value), 0,
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToByte(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                    Convert.ToByte(cmbInvoiceGenerationType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceGenerationType.SelectedValue),
                    Convert.ToInt32(hdfSalesTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesTypeID.Value),
                    Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDueDate.SelectedDate.ToString()))),
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    txtInvoiceNo.Text,
                    Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    "", objLogin_Information.NullDate,
                    Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                    Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    txtCustomerName.Text.Trim(),
                    Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                    Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                    Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                    Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                    Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                    txtModeOfShipment.Text.Trim(), txtPlaceOrPortOfLoading.Text.Trim(), txtPortOfDestination.Text.Trim(), txtFinalDestination.Text.Trim(),
                txtTypesOfGoods.Text.Trim(), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value),
                    txtRemark.Text, txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["RM_ACC_TCustomerOrderInvoice_Dataset"] = Sql_MyDataSet;
                    Session["RM_ACC_TCustomerOrderInvoice_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet((Session["RM_ACC_TCustomerOrderInvoice_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
                objLogin_Information = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    objWS_Account = new WS_MetaCube.WS_Account();
            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();

            //    try
            //    {

            //        Sql_MyDataSet = (Session["RM_ACC_TCustomerOrderInvoice_Dataset"] as DataSet);
            //        int varTotalCount = (Session["RM_ACC_TCustomerOrderInvoice_Dataset"] as DataSet).Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows.Count;
            //        int varDeletedCustomerOrderInvoiceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["CustomerOrderInvoiceID"]);
            //        int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_Account.RM_ACC_TCustomerOrderInvoice_Delete(varDeletedCustomerOrderInvoiceID, varDeletedReferenceID);

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["RM_ACC_TCustomerOrderInvoice_Dataset"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    //Set_Control_Value_From_DataSet();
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
            //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //                }
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //        }
            //    }
            //    catch
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //    }
            //    finally
            //    {
            //        objWS_Account = null;
            //        Sql_MyDataSet = null;
            //    }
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TCustomerOrderInvoice_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["RM_ACC_TCustomerOrderInvoice_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((Session["RM_ACC_TCustomerOrderInvoice_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }


        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((Session["RM_ACC_TCustomerOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((Session["RM_ACC_TCustomerOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["RM_ACC_TCustomerOrderInvoice_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoice].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((Session["RM_ACC_TCustomerOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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


        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystem.SelectedValue == ""))
            {
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblInvoiceNo.Font.Bold = true;
                lblInvoiceNo.Font.Italic = true;
                rqfvInvoiceno.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
            else
            {
                txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblInvoiceNo.Font.Bold = false;
                lblInvoiceNo.Font.Italic = false;
                rqfvInvoiceno.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
            }
        }

        #endregion

        #region Text_Change Events

        protected void txtBank_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, 0, txtBankCode.Text, false, false, 0, BL_Common.Common.Enum_SituationID.None);

            hdfBankID.Value = My_DataRow["ID"].ToString();
            txtBankCode.Text = My_DataRow["Code"].ToString();
            txtBank.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (txtBankCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
            }

        }
        protected void imgbtnBank_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBank_TextChanged(sender, e);
        }

        protected void imgbtnManufacturer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtManufacturer_TextChanged(sender, e);
        }

        protected void txtManufacturer_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow,
            //    0, 0, txtBankCode.Text, false, false, 0, BL_Common.Common.Enum_SituationID.None);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtManufacturerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtManufacturerCode.ID, out My_DataRow);


            hdfManufacturerID.Value = My_DataRow["ID"].ToString();
            txtManufacturerCode.Text = My_DataRow["Code"].ToString();
            txtManufacturer.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (txtManufacturerCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void txtSalesTypeCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationUnitID.Value != "")
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    txtSalesTypeCode.Text = "";
                    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return;
                }
                else
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSalesTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesTypeCode.ID, out My_DataRow, 0, txtSalesTypeCode.Text.Trim(), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    ViewState["ImageButtonClicked"] = false;
                    hdfSalesTypeID.Value = My_DataRow["ID"].ToString();
                    txtSalesTypeCode.Text = My_DataRow["Code"].ToString();
                    txtSalesTypeDescription.Text = My_DataRow["Description"].ToString();
                    if (hdfSalesTypeID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);

                    }
                    else
                    {
                        hdfCostAsBenchMark.Value = "";
                        hdfPriceListAsBenchMark.Value = "";
                        hdfParentPriceListID.Value = "";
                        hdfPriceListID.Value = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);

                    }
                }
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GetSalesTypeRelatedInformation(int varSalesTypeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSalesTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesTypeCode.ID, out My_DataRow, varSalesTypeID, txtSalesTypeCode.Text.Trim(), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            hdfCostAsBenchMark.Value = My_DataRow["CostAsBenchMark"].ToString();
            hdfPriceListAsBenchMark.Value = My_DataRow["PriceListAsBenchMark"].ToString();
            hdfParentPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
            hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();

            if (hdfCostAsBenchMark.Value == "" || hdfPriceListAsBenchMark.Value == "" || hdfParentPriceListID.Value == "" || hdfPriceListID.Value == "")
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        protected void txtPayTerm_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow, 0, 0, txtPayTermCode.Text, 0, 0, false, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);
            hdfPayTermID.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTerm.Text = My_DataRow["Description"].ToString();
            //hdfCreditDays.Value = My_DataRow["CreditDays"].ToString();

            if (hdfPayTermID.Value != "" && hdfCreditDays.Value != "")
            {
                dtpDueDate.SelectedDate = Convert.ToDateTime(objLogin_Information.ServerDate.Date.AddDays(Convert.ToDouble(hdfCreditDays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditDays.Value)));
                dtpDueDate.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
            }
            else
            {
                dtpDueDate.SelectedDate = null;
                dtpDueDate.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            ViewState["ImageButtonClicked"] = false;

        }


        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfOrganizationUnitID.Value != "" && grdItemInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                    txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);

                    hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                    txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                    txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                    hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                    txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                    txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystemDescription.Text = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblInvoiceNo.Font.Bold = true;
                    lblInvoiceNo.Font.Italic = true;
                    rqfvInvoiceno.Enabled = true;

                    hdfSaleOrganizationID.Value = "";
                    txtSaleOrganizationCode.Text = "";
                    txtSaleOrganization.Text = "";
                    hdfDistributionChannel.Value = "";
                    txtDistributionChannelCode.Text = "";
                    txtDistributionChannel.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblInvoiceNo.Font.Bold = true;
                lblInvoiceNo.Font.Italic = true;
                rqfvInvoiceno.Enabled = true;

                hdfSaleOrganizationID.Value = "";
                txtSaleOrganizationCode.Text = "";
                txtSaleOrganization.Text = "";
                hdfDistributionChannel.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystemDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                currencyChange();
                hdfCustomerBranchID.Value = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";

                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);
            }

            hdfSalesTypeID.Value = "";
            txtSalesTypeCode.Text = "";
            txtSalesTypeDescription.Text = "";

            SetSystemConfigurationInfoForDefaultSaleType(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
        }

        protected void txtSaleOrganization_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                if (hdfSaleOrganizationID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }

                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtDistributionChannel_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannel.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();


            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());

            }

            Set_Focus_To_Next_Control(sender as Control);
            ViewState["ImageButtonClicked"] = false;
        }


        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) != 0)
                {

                    if (grdItemInformation.Items.Count > 0 && (hdfCustomerID.Value != ""))
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_CustomerCode"] = true;
                        return;
                    }

                    DataRow My_DataRow = null;
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                    hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtCustomer.Text = My_DataRow["Description"].ToString();
                    hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    txtCustomerBranch.Text = My_DataRow["Branch"].ToString();
                    hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                    txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                    txtPayTerm.Text = My_DataRow["PayTerm"].ToString();
                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                    hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();

                    //    hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    //    txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    //    txtCustomer.Text = My_DataRow["Description"].ToString();
                    //    ViewState["CustomerCode"] = txtCustomerCode.Text;
                    //    if (My_DataRow["CurrencyID"].ToString() == "")
                    //    {
                    //        cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();

                    //    }
                    //    else
                    //    {
                    //        cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    //    }
                    //    ViewState["Currency"] = cmbCurrency.SelectedValue;
                    //    currencyChange();

                    //    hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                    //    txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    //    txtCustomerBranch.Text = My_DataRow["Branch"].ToString();
                    //    ViewState["ImageButtonClicked"] = false;
                    //    if (hdfCustomerID.Value != "")
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                    //    }
                    //    else
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    //    }

                    //    if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                    //    {
                    //        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInvoiceDate.Text)), BL_Common.Common.Enum_SituationID.Two);

                    //        if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //        {
                    //            hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                    //            txtPayTermCode.Text = My_DataRow["ParentPayTermCode"].ToString();
                    //            txtPayTerm.Text = My_DataRow["ParentPayTerm"].ToString();
                    //            txtDueDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objLogin_Information.ServerDate.Date.AddDays(Convert.ToDouble(My_DataRow["CreditDays"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CreditDays"])).ToShortDateString());
                    //            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTermCode.ID, (sender as Control).ID, true);
                    //        }
                    //        else
                    //        {
                    //            txtDueDate.Text = "";
                    //        }
                    //        if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //        {
                    //            hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    //            txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                    //            txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();

                    //            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCDCode.ID, (sender as Control).ID, true);
                    //        }
                    //    }


                    //}
                    //else
                    //{
                    //    txtCustomerCode.Text = "";
                    //    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                    //
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow, 0, txtGroupTCDCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCD.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfGroupTCDID.Value != "")
            {
                btnCalculateTCD.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                txtTCDAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                btnCalculateTCD.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
        }


        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Ten);
            txtInvoiceNo.Text = "";
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                btnSearch_Click(sender, e);
            }
            else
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
        }

        protected void txtOtherGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOtherGroupTCDCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOtherGroupTCDCode.ID, out My_DataRow, 0, txtOtherGroupTCDCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
            hdfOtherGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtOtherGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtOtherGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOtherGroupTCDID.Value != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                lnkbtnOtherTCD.Enabled = true;
                lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) + "," + Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
            }
            else
            {
                Session["ItemLevelTCDAmount"] = null;
                hdfOtherGroupTCDAmount.Value = "";
                lnkbtnOtherTCD.Enabled = false;
                lnkbtnOtherTCD.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
            }

        }

        protected void txtCustomerBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "" && hdfCustomerID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow,
                //    Convert.ToInt32(hdfCustomerID.Value), 0, txtCustomerBranchCode.Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerBranchCode.Text.Trim(), 0, false, 0, true);

                hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["Code"].ToString();
                txtCustomerBranch.Text = My_DataRow["Description"].ToString();
                hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                txtPayTerm.Text = My_DataRow["PayTerm"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();


                ViewState["ImageButtonClicked"] = false;

                if (hdfCustomerBranchID.Value != "")
                {
                    searchRelatedInformation(Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), sender);
                }
                else
                {
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    currencyChange();
                }
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());

            }

            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtCustomername_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdItemInformation.Items.Count > 0 && (txtCustomerName.Text != ""))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerName"] = true;
                return;
            }

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomerName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
            txtCustomerName.Text = My_DataRow["CustomerName"].ToString();


            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(sender as Control);
        }

        private void searchRelatedInformation(int varBranchID, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow,
            Convert.ToInt32(hdfCustomerID.Value), varBranchID, txtCustomerBranchCode.Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();

                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCDCode.ID, (sender as Control).ID, true);
            }

            if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                txtPayTermCode.Text = My_DataRow["ParentPayTermCode"].ToString();
                txtPayTerm.Text = My_DataRow["ParentPayTerm"].ToString();
                dtpDueDate.SelectedDate = objLogin_Information.ServerDate.Date.AddDays(Convert.ToDouble(My_DataRow["CreditDays"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CreditDays"]));
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTermCode.ID, (sender as Control).ID, true);
            }
            else
            {
                dtpDueDate.SelectedDate = null;
            }

            if (My_DataRow["CurrencyID"].ToString() != "" && My_DataRow["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                currencyChange();
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbCurrency.ID, (sender as Control).ID, true);
            }

        }

        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (hdfOrganizationUnitID.Value == "")
            {
                txtSalesPersonCode.Text = "";
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, txtSalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtInvoiceDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInvoiceDate.Text))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            ViewState["ImageButtonClicked"] = false;
            hdfSalesPersonID.Value = My_DataRow["ID"].ToString();
            txtSalesPersonCode.Text = My_DataRow["Code"].ToString();
            txtSalesPerson.Text = My_DataRow["Description"].ToString();
            if (hdfSalesPersonID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
            }

        }

        protected void txtPenaltySalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            if (hdfOrganizationUnitID.Value == "")
            {
                txtPenaltySalesPersonCode.Text = "";
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtPenaltySalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPenaltySalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, txtPenaltySalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            ViewState["ImageButtonClicked"] = false;
            hdfPenaltySalesPersonID.Value = My_DataRow["ID"].ToString();
            txtPenaltySalesPersonCode.Text = My_DataRow["Code"].ToString();
            txtPenaltySalesPerson.Text = My_DataRow["Description"].ToString();
            if (hdfPenaltySalesPersonID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGeneratePenalty);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
            }
        }




        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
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
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        { }

        #endregion


        # region  INVOICELEVELTCD

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : (dtpInvoiceDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet_Invoice_TCD//Grid New Code

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataSource = (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.DataBind();

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Invoice_TCD"]) == true)
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    grdInvoiceTCD.Items[i].Edit = true;
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
                grdInvoiceTCD.Rebind();

                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if ((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_HasEffectOnNetRate].Controls[0] as CheckBox).Checked == false)
                    {
                        grdInvoiceTCD.Items[i].ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_ForeColor);
                    }
                }
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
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
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (GridEditableItem)e.Item, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
            }
        }

        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row[pconst_grdInvoiceTCD_HasEffectOnNetRate]) == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                    if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                    if (Convert.ToBoolean(row[pconst_grdInvoiceTCD_HasEffectOnNetRate]) == false)
                    {
                        varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDiscountAmount.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSuspenseAmount.ToString());
                    objWS_General = new WS_DentaSoft.WS_General();
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                    ViewState["NetAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text);

                    Decimal varRoundingValue = BL_Common.Form_Common_Method.Get_RoundingValue(Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue), Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString())));
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varRoundingValue.ToString());
                    txtAdjustmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString()))));

                }

            }


        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

            }
        }
        protected void btnShowColumn_Click(object sender, EventArgs e)
        {
            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_FreeUnits].Visible = !grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_FreeUnits].Visible;
            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PurchaseInvoiceNo].Visible = !grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PurchaseInvoiceNo].Visible;
            Update_Into_Detail_DataSet();
            grdItemInformation.Rebind();
        }


        protected void btnCalculate_Click(object sender, EventArgs e)
        {

            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet);
                objWS_General = new WS_DentaSoft.WS_General();
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdItemInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return;
                }
                CalculateNetWeightAndGrossWeight();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        private void CalculateNetWeightAndGrossWeight()
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
            {
                DataSet SQL_MyDataSet_Detail_Information = (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet);
                decimal varNetWeight = 0;
                decimal varGrossWeight = 0;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Select]) == true)
                    {

                        varNetWeight = varNetWeight + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i]["NetWeight"]);
                        varGrossWeight = varGrossWeight + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i]["GrossWeight"]);
                    }
                }

                txtNetWeight.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varNetWeight.ToString());
                txtGrossWeight.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varGrossWeight.ToString());
            }
        }

        protected void btnCalculateTCD_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());

                if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
                    return;
                }

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] == null || (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }
                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                        objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                        grdInvoiceTCD.Rebind();
                        CalculateTCDAmountAndGeneratePenalty((Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet), Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)));
                    }
                }
                else
                {
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                    ViewState["NetAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text);
                }

                if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    txtNetAmountDeductingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)))));

                    //if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
                    //{
                    //    txtNetAmountDeductingOH.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) - (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(txtExchangeRate.Text)));
                    //}
                    //else
                    //{
                    //    txtNetAmountDeductingOH.Text = "";
                    //}
                }
                else
                {
                    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return;
                }

            }
        }

        protected void btnGeneratePenalty_Click(object sender, EventArgs e)
        {
            GeneratePenalty();
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GeneratePenalty()
        {
            if (Session["ItemLevelTCDAmount"] != null)
            {
                hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
            }
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet);
                objWS_General = new WS_DentaSoft.WS_General();
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdItemInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet SQL_MyDataSet_TCDDetail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] == null || (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }
                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_TCDDetail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] = SQL_MyDataSet_TCDDetail_Information;
                        objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(ViewState["GrossAmount"]), 0, SQL_MyDataSet_TCDDetail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_TCDDetail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_TCDDetail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                        grdInvoiceTCD.Rebind();
                    }
                }
                else
                {
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session["RM_ACC_TCustomerOrderInvoice_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                    ViewState["NetAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text);
                }
                if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    txtNetAmountDeductingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)))));

                }
                else
                {
                    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                ViewState["Set_Edit_Delete_Column"] = true;

                if (CalculateTCDAmountAndGeneratePenalty((Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet), Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CalculateTCDAmountAndGeneratePenalty(DataSet SQL_MyDataSet_Detail_Information, decimal varInvoiceTCDAmount, decimal varGrossAmount, decimal varTotalDiscount)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Session["ItemLevelTCDAmount"] != null)
            {
                hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
            }
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (txtExchangeRate.Text == "" || txtExchangeRate.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (GetSalesTypeRelatedInformation(Convert.ToInt32(hdfSalesTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesTypeID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            decimal varItemPenaltyAmount = 0;
            decimal varTotalPenaltyAmount = 0;
            decimal varItemCost = 0;
            decimal varNetSaleRate = 0, varNetSaleRateLocal = 0, varNetSaleRateExcludingOtherGroupTCD = 0, varTotalUnits = 0, varSalesmanNetRate = 0;
            decimal varRate = 0, varBaseUOMUnits;
            decimal varExchangeRate = 0;
            varExchangeRate = Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim()));

            int varCostingReferenceID = 0;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Select]) == true)
                {
                    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate]) == 0)
                    {
                        ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, false);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_AdhocRate]) == 0)
                        {
                            ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_AdhocRate, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    decimal varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_ItemNetAmount]);

                    decimal varDiscountAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_DiscountAmount]);

                    if (varDiscountAmount >= Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Amount]))
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_Item]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_DiscountAmount, false);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    decimal varUnits = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Units]);
                    decimal varFreeUnits = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_FreeUnits]);
                    varTotalUnits = varUnits + varFreeUnits;
                    varRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Rate]);
                    varBaseUOMUnits = objWS_MaterialManagement.MM_MUOM_Get_BaseUOMUnits(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_UOMID]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    if (varBaseUOMUnits == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    decimal varMinimumRate = 0, varMaximumRate = 0;
                    bool varIsValid;
                    int varValidPriceListID;
                    byte varOutPutSituationID;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_ItemDiscountAmount] = (((varAmount * varTotalDiscount) / varGrossAmount));
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && (Convert.ToBoolean(hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value) == true) && (Convert.ToBoolean(hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value) == false))
                    {
                        if (objWS_MaterialManagement.MM_MItem_Get_ItemCost(Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_ItemID]), varTotalUnits, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varItemCost, out varCostingReferenceID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            varNetSaleRate = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), varRate, varAmount, varTotalDiscount, varUnits, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_FreeUnits]), varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleRateLocal, out varNetSaleRateExcludingOtherGroupTCD, out varSalesmanNetRate);
                            varItemPenaltyAmount = SetPenaltyAmount((varItemCost * varBaseUOMUnits), varNetSaleRateLocal, i, varTotalUnits);
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRate] = Math.Round(varNetSaleRate, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_CompareRate] = Math.Round(varItemCost, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_BaseUOMUnits] = varBaseUOMUnits;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateExcludingOtherGroupTCD] = Math.Round(varNetSaleRateExcludingOtherGroupTCD, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateInLocal] = varNetSaleRateLocal;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateIncludingOtherGroupTCDExcludingTCD] = Math.Round(varSalesmanNetRate, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal] = Math.Round((varSalesmanNetRate * varExchangeRate), 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_BaseUOMUnitsRate] = Math.Round((varNetSaleRateLocal / varBaseUOMUnits), 4);
                            varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_PenaltyAmount]);

                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemCost_Zero]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && (Convert.ToBoolean(hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value) == false) && (Convert.ToBoolean(hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value) == true))
                    {
                        // PriceListRelatedChecking

                        objWS_SalesDistribution.Check_SD_MPricelist_Valid_New(0, 0, 0, 0,
                        0,
                        0,
                        Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value),
                        Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value),
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_ItemID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_UOMID]),
                        varTotalUnits,
                        Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_Rate]),
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.Two),
                        out varIsValid,
                        out varValidPriceListID,
                        out varOutPutSituationID,
                        out varMaximumRate,
                        out varMinimumRate);
                        if (varIsValid == false)
                        {
                            switch (varOutPutSituationID)
                            {
                                case (byte)BL_Common.Common.Enum_SituationID.One:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Two:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Three:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Four:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Five:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Six:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate]["Description"].ToString() + varMinimumRate);
                                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Seven:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Eight:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                        else
                        {
                            varNetSaleRate = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), varRate, varAmount, varTotalDiscount, varUnits, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_FreeUnits]), varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleRateLocal, out varNetSaleRateExcludingOtherGroupTCD, out varSalesmanNetRate);
                            varItemPenaltyAmount = SetPenaltyAmount((varMinimumRate * varExchangeRate), varNetSaleRateLocal, i, varTotalUnits);
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRate] = Math.Round(varNetSaleRate, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_CompareRate] = Math.Round(varMinimumRate, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_BaseUOMUnits] = varBaseUOMUnits;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateExcludingOtherGroupTCD] = Math.Round(varNetSaleRateExcludingOtherGroupTCD, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateIncludingOtherGroupTCDExcludingTCD] = Math.Round(varSalesmanNetRate, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal] = Math.Round((varSalesmanNetRate * varExchangeRate), 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateInLocal] = varNetSaleRateLocal;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_BaseUOMUnitsRate] = Math.Round((varNetSaleRateLocal / varBaseUOMUnits), 4);

                            varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_PenaltyAmount]);

                        }
                    }
                    else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        varNetSaleRate = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), varRate, varAmount, varNetSaleRateLocal, varUnits, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_FreeUnits]), varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleRateLocal, out varNetSaleRateExcludingOtherGroupTCD, out varSalesmanNetRate);

                        varItemPenaltyAmount = SetPenaltyAmount((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_AdhocRate]) * varExchangeRate), varNetSaleRateLocal, i, varTotalUnits);

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRate] = Math.Round(varNetSaleRate, 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_CompareRate] = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_AdhocRate]), 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_BaseUOMUnits] = varBaseUOMUnits;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateExcludingOtherGroupTCD] = Math.Round(varNetSaleRateExcludingOtherGroupTCD, 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateInLocal] = varNetSaleRateLocal;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateIncludingOtherGroupTCDExcludingTCD] = Math.Round(varSalesmanNetRate, 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal] = Math.Round((varSalesmanNetRate * varExchangeRate), 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_BaseUOMUnitsRate] = Math.Round((varNetSaleRateLocal / varBaseUOMUnits), 4);
                        varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_acc_tcustomerorderinvoiceDetail].Rows[i][pconst_grdItemInformation_PenaltyAmount]);

                    }
                }
            }
            grdItemInformation.Rebind();

            txtPenaltyAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Math.Round(varTotalPenaltyAmount, 4).ToString());
            Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private decimal CalculateSellingPriceAfterDiscountFreeUnits(decimal varExchangeRate, decimal varRate, decimal varAmount, decimal varInvoiceDiscount, decimal varUnits, decimal varFreeUnits, decimal varInvoiceGrossAmount, decimal varOtherTCDAmount, decimal varBaseUOMUnits, decimal varInvoiceTCDAmount, out decimal varNetSaleRateLocal, out decimal varNetSaleRateExcludingOtherGroupTCD, out decimal varSalesmanNetRate)
        {
            return BL_Common.Form_Common_Method.GetItemSellingPrice(varExchangeRate, varRate, varAmount, varInvoiceDiscount, varUnits, varFreeUnits, varInvoiceGrossAmount, varOtherTCDAmount, varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleRateLocal, out varNetSaleRateExcludingOtherGroupTCD, out varSalesmanNetRate);
        }

        # endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                short varSoftwareSubcomponentID, varRefDocSoftwareSubcomponentID = 0; ;
                if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneOrder_OneInvoice) && txtSalesOrderNoFrom.Text == "")
                {
                    ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderNoFrom);
                    return;
                }
                if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Regular_Invoice))
                {
                    if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OnePackSlip_OneInvoice) && txtRefDocNoFrom.Text == "")
                    {
                        ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                        return;
                    }

                    varSoftwareSubcomponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder);
                    if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneOrder_OneInvoice) || Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OnePackSlip_OneInvoice))
                    {
                        varRefDocSoftwareSubcomponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip);
                    }
                }
                else
                {
                    if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneDropshipReceipt_OneInvoice) && txtRefDocNoFrom.Text == "")
                    {
                        ajxmngr.Alert((Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                        return;
                    }
                    varSoftwareSubcomponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder);
                    if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneDropshipReceipt_OneInvoice) || Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneOrder_OneInvoice))
                    {
                        varRefDocSoftwareSubcomponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt);
                    }
                }
                ViewState["GetDetail"] = true;
                Set_Grid_Value_From_DataSet(varSoftwareSubcomponentID, varRefDocSoftwareSubcomponentID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
                set_OtherInfoRelatedToPackSlip();
                CalculateNetWeightAndGrossWeight();
                ViewState["Set_Edit_Delete_Column"] = true;
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        #region imgbtn Click Events
        protected void imgbtnOrganizationunit_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnSalesType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesTypeCode_TextChanged(sender, e);
        }
        protected void imgbtnPayTerm_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTerm_TextChanged(sender, e);
        }

        protected void imgbtnInvoiceNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInvoiceNo_textChanged(sender, e);
        }
        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomername_TextChanged(sender, e);
        }

        protected void imgbtnCustomerBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerBranchCode_TextChanged(sender, e);
        }
        protected void imgbtnSalesPersonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesPersonCode_TextChanged(sender, e);
        }

        protected void imgbtnSaleOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleOrganization_TextChanged(sender, e);
        }

        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannel_TextChanged(sender, e);
        }

        //protected void imgbtnCommissionGroup_Click(object sender, ImageClickEventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtCommissionGroupCode_TextChanged(sender, e);
        //}

        protected void imgbtnGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }
        protected void imgbtnOtherGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOtherGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void imgbtnSalesOrderNoFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrderNoFrom_TextChanged(sender, e);
        }
        protected void imgbtnSalesOrderNoTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrderNoTo_TextChanged(sender, e);
        }
        protected void imgbtnPenaltySalesPersonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPenaltySalesPersonCode_TextChanged(sender, e);
        }
        protected void imgbtnRefDocNoFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoFrom_TextChanged(sender, e);
        }
        protected void imgbtntRefDocNoto_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoto_TextChanged(sender, e);
        }


        #endregion

        #region Grid Events..............

        protected void grdItemInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet);
            }
        }
        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdItemInformation_AdhocRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdItemInformation_PenaltyAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdItemInformation_DiscountAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_FreeUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).Enabled = false;
                //  (item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdItemInformation_Mark].Controls[0] as TextBox).ReadOnly = true;

                if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadNumericTextBox).Text) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    (item[pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    (item[pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToDecimal((item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).Text) > Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    (item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).BackColor = System.Drawing.Color.Red;
                }
                else
                {
                    (item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).BackColor = System.Drawing.Color.White;
                }

                if (Convert.ToBoolean((item[pconst_grdItemInformation_FromPS].Controls[0] as TextBox).Text == "" ? "false" : (item[pconst_grdItemInformation_FromPS].Controls[0] as TextBox).Text) && (item[pconst_grdItemInformation_CustomerPONo].Controls[0] as TextBox).Text != "")
                {
                    (item[pconst_grdItemInformation_CustomerPONo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdItemInformation_CustomerPONo].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_CustomerPONo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }

                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_ItemNetAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_ItemNetAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_SaleOrderDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_SaleOrderDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if ((item[pconst_grdItemInformation_SaleOrderDate].Controls[0] as TextBox).Text != "")
                {
                    (item[pconst_grdItemInformation_SaleOrderDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdItemInformation_SaleOrderDate].Controls[0] as TextBox).Text).ToShortDateString();
                }

                //(item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if ((item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                {
                    (item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                }

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation,
                //pconst_grdItemInformation_Units,
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocRate].UniqueName,
                //pconst_grdItemInformation_Rate,
                //pconst_grdItemInformation_PenaltyAmount,
                //pconst_grdItemInformation_Amount,
                //pconst_grdItemInformation_DiscountAmount,
                //pconst_grdItemInformation_ItemNetAmount,
                //pconst_grdItemInformation_CreationDate,
                //pconst_grdItemInformation_ModificationDate,
                //pconst_grdItemInformation_SaleOrderDate,
                //pconst_grdItemInformation_RefDocDate);

            }
        }
        protected void grdItemInformation_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = null;
                Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] = (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset_Original"] as DataSet).Copy();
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
                    if (grdItemInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_CalculatingAmountWithDiscount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, (item[pconst_grdItemInformation_Units].Controls[0] as TextBox), (item[pconst_grdItemInformation_Rate].Controls[0] as TextBox), (item[pconst_grdItemInformation_DiscountAmount].Controls[0] as TextBox), (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox), (item[pconst_grdItemInformation_ItemNetAmount].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocRate].UniqueName, pconst_grdItemInformation_FreeUnits);
            }
        }

        private decimal SetPenaltyAmount(decimal varItemCost, decimal varRate, int varItemIndex, decimal varUnits)
        {
            decimal varItemPenaltyAmount = 0;
            if (varItemCost != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (varRate < varItemCost)
                {
                    (grdItemInformation.Items[varItemIndex][pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).BackColor = System.Drawing.Color.Red;
                    return varItemPenaltyAmount = (varUnits * (varItemCost - varRate));
                }
                else
                {
                    (grdItemInformation.Items[varItemIndex][pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).BackColor = System.Drawing.Color.White;
                    return varItemPenaltyAmount = 0;
                }
            }
            else
            {
                (grdItemInformation.Items[varItemIndex][pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).BackColor = System.Drawing.Color.White;
                return varItemPenaltyAmount = 0;
            }
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalNetAmount = 0;
            decimal varDiscountAmount = 0;
            decimal varItemNetAmount = 0;


            if ((Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Select]) == true)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount]);
                        varDiscountAmount = varDiscountAmount + Convert.ToDecimal(row[pconst_grdItemInformation_DiscountAmount]);
                        varItemNetAmount = varItemNetAmount + Convert.ToDecimal(row[pconst_grdItemInformation_ItemNetAmount]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalNetAmount.ToString());
                //  txtGrossAmount.Text = varTotalNetAmount.ToString();
                //ViewState["GrossAmount"] = varTotalNetAmount.ToString();

                if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) + "," + Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())) + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");

                }
            }

            if (e.Column.UniqueName == pconst_grdItemInformation_DiscountAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDiscountAmount.ToString());
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_ItemNetAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varItemNetAmount.ToString());
                ViewState["GrossAmount"] = varItemNetAmount.ToString();
                txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varItemNetAmount.ToString());
            }

        }

        protected void grdItemInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;

            if ((sender as CheckBox).Checked == true)
            {

                if (Convert.ToBoolean((grdItemInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_FromPS].Controls[0] as TextBox).Text == "" ? "false" : ((grdItemInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_FromPS].Controls[0] as TextBox).Text)) && ((grdItemInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_CustomerPONo].Controls[0] as TextBox).Text != ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_CustomerPONo].Controls[0] as TextBox));
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
            }
        }

        protected void grdItemInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdItemInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdItemInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    if (i < grdItemInformation.Items.Count)
                    {
                        grdItemInformation.Items[i].Edit = true;
                    }
                }
                grdItemInformation.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).Text)) > Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        grdItemInformation.Items[i][pconst_grdItemInformation_PenaltyAmount].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        grdItemInformation.Items[i][pconst_grdItemInformation_PenaltyAmount].ForeColor = System.Drawing.Color.White;
                    }
                }
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdItemInformation,

           pconst_grdItemInformation_Units,
           grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocRate].UniqueName,
           pconst_grdItemInformation_Rate,
           pconst_grdItemInformation_PenaltyAmount,
           pconst_grdItemInformation_Amount,
           pconst_grdItemInformation_DiscountAmount,
           pconst_grdItemInformation_ItemNetAmount,
           pconst_grdItemInformation_CreationDate,
           pconst_grdItemInformation_ModificationDate,
           pconst_grdItemInformation_SaleOrderDate,
                pconst_grdItemInformation_RefDocDate);
        }


        #endregion

        private void set_OtherInfoRelatedToPackSlip()
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            //(DataSet)Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"]
            if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OnePackSlip_OneInvoice))
            {
                if (grdItemInformation.Items.Count > 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                    BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNoto.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoto.ID, out My_DataRow, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNoto.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven));

                    //txtModeOfShipment.Text = varDetailDataset.Tables[0].Rows[0]["ModeOfShipment"].ToString();
                    txtPlaceOrPortOfLoading.Text = My_DataRow["PlaceOrPortOfLoading"].ToString();
                    txtPortOfDestination.Text = My_DataRow["PortOfDestination"].ToString();
                    txtFinalDestination.Text = My_DataRow["FinalDestination"].ToString();
                    txtTypesOfGoods.Text = My_DataRow["TypesOfGoods"].ToString();
                    hdfBankID.Value = My_DataRow["BankDetailID"].ToString();
                    txtBankCode.Text = My_DataRow["BankDetailCode"].ToString();
                    txtBank.Text = My_DataRow["BankDetail"].ToString();
                }
                else
                {
                    txtModeOfShipment.Text = "";
                    txtPlaceOrPortOfLoading.Text = "";
                    txtPortOfDestination.Text = "";
                    txtFinalDestination.Text = "";
                    txtTypesOfGoods.Text = "";
                    hdfBankID.Value = "";
                    txtBankCode.Text = "";
                    txtBank.Text = "";
                    txtNetWeight.Text = "";
                    txtGrossWeight.Text = "";
                }

            }
            else
            {
                txtModeOfShipment.Text = "";
                txtPlaceOrPortOfLoading.Text = "";
                txtPortOfDestination.Text = "";
                txtFinalDestination.Text = "";
                txtTypesOfGoods.Text = "";
                hdfBankID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";
                txtNetWeight.Text = "";
                txtGrossWeight.Text = "";
            }
        }

        //<<<<<        
        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
        }


        protected void txtSalesOrderNoFrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Regular_Invoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtSalesOrderNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrderNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtSalesOrderNoFrom.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                txtSalesOrderNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Dropship_Invoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtSalesOrderNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrderNoFrom.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtSalesOrderNoFrom.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                txtSalesOrderNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            if (txtSalesOrderNoFrom.Text != "")
            {
                if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneOrder_OneInvoice))
                {
                    txtSalesOrderNoTo.Text = txtSalesOrderNoFrom.Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else
                {
                    txtSalesOrderNoTo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderNoTo);
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderNoFrom);
            }
        }

        protected void txtSalesOrderNoTo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Regular_Invoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtSalesOrderNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrderNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtSalesOrderNoTo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                txtSalesOrderNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Dropship_Invoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtSalesOrderNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrderNoTo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtSalesOrderNoTo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                txtSalesOrderNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            if (txtSalesOrderNoTo.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderNoTo);
            }
        }

        protected void txtRefDocNoFrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Regular_Invoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoFrom.ID, out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNoFrom.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                txtRefDocNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Dropship_Invoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtRefDocNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNoFrom.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                txtRefDocNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            if (txtRefDocNoFrom.Text != "")
            {
                if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneDropshipReceipt_OneInvoice) || Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OnePackSlip_OneInvoice))
                {
                    txtRefDocNoto.Text = txtRefDocNoFrom.Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                else
                {
                    txtRefDocNoto.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoto);
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
            }
        }

        protected void txtRefDocNoto_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Regular_Invoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNoto.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoto.ID, out My_DataRow, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNoto.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                txtRefDocNoto.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Dropship_Invoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtRefDocNoto.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoto.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNoto.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                txtRefDocNoto.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            if (txtRefDocNoto.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoto);
            }
        }

        protected void txtInvoiceNo_textChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtInvoiceNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow);
                txtReversalNumber.Text = "";
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtInvoiceNo.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                ViewState["ImageButtonClicked"] = false;
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Reversal_Information();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Currency"] = true;
                return;
            }
            currencyChange();
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            SetFocus(sender as Control);
        }

        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.Enabled = false;
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.Enabled = true;
            }
        }

        protected void cmbInvoiceCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_InvoiceCategory"] = true;
                return;
            }
            SetSearchCriteriaInvoiceCategory();
            ViewState["InvoiceCategory"] = cmbInvoiceCategory.SelectedValue;
        }
        private void SetSearchCriteriaInvoiceCategory()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Regular_Invoice))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtSalesOrderNoFrom, txtSalesOrderNoFrom.ID, imgbtnSalesOrderNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtSalesOrderNoTo, txtSalesOrderNoTo.ID, imgbtnSalesOrderNoTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceGenerationType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_RM_acc_CustOrderInvoiceGenerationType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbInvoiceCategory.SelectedValue), true);
            }
            else if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Dropship_Invoice))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtSalesOrderNoFrom, txtSalesOrderNoFrom.ID, imgbtnSalesOrderNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtSalesOrderNoTo, txtSalesOrderNoTo.ID, imgbtnSalesOrderNoTo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceGenerationType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_RM_acc_CustOrderInvoiceGenerationType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbInvoiceCategory.SelectedValue), true);
            }
            else
            {
                cmbInvoiceGenerationType.Items.Clear();
                txtSalesOrderNoFrom.Attributes.Remove("onketdown");
                txtSalesOrderNoTo.Attributes.Remove("onketdown");
                txtRefDocNoFrom.Attributes.Remove("onketdown");
                txtRefDocNoto.Attributes.Remove("onketdown");
            }
            txtSalesOrderNoFrom.Text = "";
            txtSalesOrderNoTo.Text = "";
            txtRefDocNoFrom.Text = "";
            txtRefDocNoto.Text = "";
            dtpRefDocDateFrom.SelectedDate = null;
            dtpRefDocDateTo.SelectedDate = null;
        }


        protected void cmbInvoiceGenerationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetSearchCriteriaInvoiceGenerationType();
        }
        private void SetSearchCriteriaInvoiceGenerationType()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Regular_Invoice))
            {
                if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneOrder_OneInvoice) || Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OnePackSlip_OneInvoice))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNoFrom, txtRefDocNoFrom.ID, imgbtnRefDocNoFrom.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNoto, txtRefDocNoto.ID, imgbtntRefDocNoto.ID, "", 0, "");

                }
            }
            else if (Convert.ToByte(cmbInvoiceCategory.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustorderInvoiceCategory.Dropship_Invoice))
            {

                if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneOrder_OneInvoice) || Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneDropshipReceipt_OneInvoice))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtRefDocNoFrom, txtRefDocNoFrom.ID, imgbtnRefDocNoFrom.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtRefDocNoto, txtRefDocNoto.ID, imgbtntRefDocNoto.ID, "", 0, "");
                }
            }
            else
            {
                txtRefDocNoFrom.Attributes.Remove("onketdown");
                txtRefDocNoto.Attributes.Remove("onketdown");
            }


            if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OnePackSlip_OneInvoice) || Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneDropshipReceipt_OneInvoice))
            {

                txtRefDocNoto.ReadOnly = true;
                imgbtntRefDocNoto.Enabled = false;
                txtRefDocNoto.Attributes.Remove("onketdown");
            }
            else
            {
                txtRefDocNoto.ReadOnly = false;
                imgbtntRefDocNoto.Enabled = true;
            }
            if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneOrder_OneInvoice))
            {

                txtSalesOrderNoTo.ReadOnly = true;
                imgbtnSalesOrderNoTo.Enabled = false;
                txtSalesOrderNoTo.Attributes.Remove("onketdown");
            }
            else
            {
                txtSalesOrderNoTo.ReadOnly = false;
                imgbtnSalesOrderNoTo.Enabled = true;
            }
        }


        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerType"] = true;
                return;
            }
            SetCustomerControl(true);
            ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
        }

        private void SetCustomerControl(bool varSetFocus)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                lblCustomerBranch.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                imgbtnCustomerName.Enabled = true;

                txtCustomerName.ReadOnly = false;
                lblCustomerName.Font.Bold = true;

                rqfvCustomerCode.Enabled = false;
                rqfvDetailCustomerCode.Enabled = false;

                rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = true;
                rqfvDetailCustomerName.Enabled = true;
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                //Set_MultiLanguage_Attribute(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier));
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;
                //lblCustomerBranch.Font.Bold = true;

                txtCustomerCode.ReadOnly = false;
                txtCustomerBranchCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
                imgbtnCustomerBranch.Enabled = true;
                imgbtnCustomerName.Enabled = false;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                lblCustomerName.Font.Bold = false;

                rqfvCustomerCode.Enabled = true;
                rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = false;
                rqfvDetailCustomerCode.Enabled = true;
                rqfvDetailCustomerName.Enabled = false;
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }

            }
            else
            {
                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                lblCustomerCode.Font.Bold = false;
                lblCustomerBranch.Font.Bold = false;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                lblCustomerName.Font.Bold = false;
                imgbtnCustomerName.Enabled = false;

                rqfvCustomerCode.Enabled = false;
                rqfvDetailCustomerCode.Enabled = false;
                rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = false;
                rqfvDetailCustomerName.Enabled = false;
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }

            }

        }
        //protected void Set_MultiLanguage_Attribute(short varSoftwareSubComponent_FunctionID)
        //{

        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) + ",'" + ViewState["CustomerOrderInvoiceID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSoftwareSubComponent_FunctionID + "')");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) + ",'" + ViewState["CustomerOrderInvoiceID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSoftwareSubComponent_FunctionID + "')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) + ",'" + ViewState["CustomerOrderInvoiceID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        //>>>>>

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Set_Numbering_System_ViewState();
                txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystemDescription.Text = "";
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
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), (Session["RM_ACC_TCustomerOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                txtInvoiceNo.Text = ViewState["CustomerOrderInvoiceNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerOrderInvoiceNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerOrderInvoiceNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerOrderInvoiceNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerOrderInvoiceNo"];
                                }
                            }
                            ViewState["CustomerOrderInvoiceNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateRefrenceData"] = true;
                                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                set_OtherInfoRelatedToPackSlip();
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }

                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerName"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }
                                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                set_OtherInfoRelatedToPackSlip();
                                txtCustomername_TextChanged(sender, e);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                            }
                            else
                            {
                                txtCustomerName.Text = ViewState["CustomerName"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                            }
                            ViewState["ConfirmationPostBack_CustomerName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerName.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerCode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }
                                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                set_OtherInfoRelatedToPackSlip();
                                hdfPayTermID.Value = "";
                                txtPayTermCode.Text = "";
                                txtPayTerm.Text = "";
                                hdfGroupTCDID.Value = "";
                                txtGroupTCDCode.Text = "";
                                txtGroupTCD.Text = "";
                                hdfCreditDays.Value = "";
                                btnCalculateTCD.Enabled = false;
                                txtCustomerCode_TextChanged(sender, e);


                            }
                            else
                            {
                                txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            ViewState["ConfirmationPostBack_CustomerCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtPayTermCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtGroupTCDCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                        }


                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerType"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }
                                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                set_OtherInfoRelatedToPackSlip();
                                cmbCustomerType_SelectedIndexChanged(sender, e);

                            }
                            else
                            {
                                cmbCustomerType.SelectedValue = ViewState["CustomerType"].ToString();
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                            ViewState["ConfirmationPostBack_CustomerType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCustomerType.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Currency"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }
                                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                set_OtherInfoRelatedToPackSlip();
                                cmbCurrency_SelectedIndexChanged(sender, e);

                            }
                            else
                            {
                                cmbCurrency.SelectedValue = ViewState["Currency"].ToString();
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                            ViewState["ConfirmationPostBack_Currency"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_InvoiceCategory"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }
                                (Session["RM_ACC_TCustomerOrderInvoice_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                set_OtherInfoRelatedToPackSlip();
                                cmbInvoiceCategory_SelectedIndexChanged(sender, e);

                            }
                            else
                            {
                                cmbInvoiceCategory.SelectedValue = ViewState["InvoiceCategory"].ToString();
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                            ViewState["ConfirmationPostBack_InvoiceCategory"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbInvoiceCategory.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                        }

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNo);


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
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


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesTypeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesTypeID);
                                                varControlArrayList.Add(txtSalesTypeCode);
                                                varControlArrayList.Add(txtSalesTypeDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfSalesTypeID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTypeCode);

                                                    hdfCostAsBenchMark.Value = "";
                                                    hdfPriceListAsBenchMark.Value = "";
                                                    hdfParentPriceListID.Value = "";
                                                    hdfPriceListID.Value = "";
                                                }
                                                Set_Focus_To_Next_Control(txtSalesTypeCode);

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesPersonCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesPersonID);
                                                varControlArrayList.Add(txtSalesPersonCode);
                                                varControlArrayList.Add(txtSalesPerson);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfSalesPersonID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtPenaltySalesPersonCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPenaltySalesPersonID);
                                                varControlArrayList.Add(txtPenaltySalesPersonCode);
                                                varControlArrayList.Add(txtPenaltySalesPerson);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfPenaltySalesPersonID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGeneratePenalty);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtManufacturerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfManufacturerID);
                                                varControlArrayList.Add(txtManufacturerCode);
                                                varControlArrayList.Add(txtManufacturer);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtManufacturerCode.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
                                                }
                                            }


                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                        txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        DataRow My_DataRow;
                                                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);

                                                        hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                                                        txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                        txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                                                        hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                                                        txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                                                        txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingSystem.Items.Clear();
                                                        txtNumberingSystemDescription.Text = "";
                                                        ViewState["AutomaticNumberingSystem"] = false;
                                                        lblInvoiceNo.Font.Bold = true;
                                                        lblInvoiceNo.Font.Italic = true;
                                                        rqfvInvoiceno.Enabled = true;

                                                        hdfSaleOrganizationID.Value = "";
                                                        txtSaleOrganizationCode.Text = "";
                                                        txtSaleOrganization.Text = "";
                                                        hdfDistributionChannel.Value = "";
                                                        txtDistributionChannelCode.Text = "";
                                                        txtDistributionChannel.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystemDescription.Text = "";
                                                    ViewState["AutomaticNumberingSystem"] = false;
                                                    lblInvoiceNo.Font.Bold = true;
                                                    lblInvoiceNo.Font.Italic = true;
                                                    rqfvInvoiceno.Enabled = true;

                                                    hdfSaleOrganizationID.Value = "";
                                                    txtSaleOrganizationCode.Text = "";
                                                    txtSaleOrganization.Text = "";
                                                    hdfDistributionChannel.Value = "";
                                                    txtDistributionChannelCode.Text = "";
                                                    txtDistributionChannel.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }

                                                hdfSalesTypeID.Value = "";
                                                txtSalesTypeCode.Text = "";
                                                txtSalesTypeDescription.Text = "";
                                                SetSystemConfigurationInfoForDefaultSaleType(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSaleOrganizationCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSaleOrganizationID);
                                                varControlArrayList.Add(txtSaleOrganizationCode);
                                                varControlArrayList.Add(txtSaleOrganization);
                                                varControlArrayList.Add(hdfDistributionChannel);
                                                varControlArrayList.Add(txtDistributionChannelCode);
                                                varControlArrayList.Add(txtDistributionChannel);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                ViewState["DistributionChannelCode"] = txtDistributionChannelCode.Text;

                                                Set_Focus_To_Next_Control(txtSaleOrganizationCode);
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDistributionChannelCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDistributionChannel);
                                                varControlArrayList.Add(txtDistributionChannelCode);
                                                varControlArrayList.Add(txtDistributionChannel);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                                ViewState["DistributionChannelID_SO"] = hdfDistributionChannel.Value;
                                                ViewState["DistributionChannelCode_SO"] = txtDistributionChannelCode.Text;
                                                ViewState["DistributionChannel_SO"] = txtDistributionChannel.Text;

                                                Set_Focus_To_Next_Control(txtDistributionChannelCode);
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankID);
                                                varControlArrayList.Add(txtBankCode);
                                                varControlArrayList.Add(txtBank);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtBankCode.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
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
                                                varControlArrayList.Add(txtCustomer);
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranch);
                                                varControlArrayList.Add(hdfPayTermID);
                                                varControlArrayList.Add(txtPayTermCode);
                                                varControlArrayList.Add(txtPayTerm);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCDCode);
                                                varControlArrayList.Add(txtGroupTCD);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfPriceListID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                ViewState["Customer"] = txtCustomerCode.Text;

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);

                                                if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
                                                {
                                                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                                    ViewState["Currency"] = cmbCurrency.SelectedValue;
                                                }

                                                currencyChange();
                                                // BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);
                                                //  BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerBranchCode.ID, false);

                                                // DataRow My_DataRow;
                                                if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                                                {
                                                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInvoiceDate.Text)), BL_Common.Common.Enum_SituationID.Two);

                                                    //if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    //{
                                                    //    hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                                                    //    txtPayTermCode.Text = My_DataRow["ParentPayTermCode"].ToString();
                                                    //    txtPayTerm.Text = My_DataRow["ParentPayTerm"].ToString();
                                                    //    txtDueDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objLogin_Information.ServerDate.Date.AddDays(Convert.ToDouble(My_DataRow["CreditDays"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CreditDays"])).ToShortDateString());
                                                    //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTermCode.ID, (sender as Control).ID, true);
                                                    //}
                                                    //else
                                                    //{
                                                    //    txtDueDate.Text = "";
                                                    //}

                                                    //if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    //{
                                                    //    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                    //    txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                                                    //    txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();

                                                    //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCDCode.ID, (sender as Control).ID, true);
                                                    //}
                                                }
                                                if (hdfCustomerID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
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
                                                ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                                if (txtCustomerName.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {

                                            if (varSearchComponent[2].ToString() == txtCustomerBranchCode.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranch);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(hdfPayTermID);
                                                varControlArrayList.Add(txtPayTermCode);
                                                varControlArrayList.Add(txtPayTerm);
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCDCode);
                                                varControlArrayList.Add(txtGroupTCD);
                                                varControlArrayList.Add(hdfPriceListID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfCustomerBranchID.Value != "")
                                                {
                                                    searchRelatedInformation(Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), sender);

                                                }
                                                else
                                                {
                                                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                                    currencyChange();
                                                }
                                                if (hdfCustomerBranchID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCDCode);
                                                varControlArrayList.Add(txtGroupTCD);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfGroupTCDID.Value != "")
                                                {
                                                    btnCalculateTCD.Enabled = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                                }
                                                else
                                                {
                                                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                                                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                    txtTCDAmount.Text = "";
                                                    txtTotalItemTCDAmount.Text = "";
                                                    txtAdjustmentAmount.Text = "";
                                                    txtDiscountAmount.Text = "";
                                                    txtSuspenseAmount.Text = "";
                                                    btnCalculateTCD.Enabled = false;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                                }

                                            }
                                            if (varSearchComponent[2].ToString() == txtOtherGroupTCDCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOtherGroupTCDID);
                                                varControlArrayList.Add(txtOtherGroupTCDCode);
                                                varControlArrayList.Add(txtOtherGroupTCDDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOtherGroupTCDID.Value != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    lnkbtnOtherTCD.Enabled = true;
                                                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) + "," + Convert.ToInt32(ViewState["CustomerOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
                                                }
                                                else
                                                {
                                                    Session["ItemLevelTCDAmount"] = null;
                                                    hdfOtherGroupTCDAmount.Value = "";
                                                    lnkbtnOtherTCD.Enabled = false;
                                                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPayTermID);
                                                varControlArrayList.Add(txtPayTermCode);
                                                varControlArrayList.Add(txtPayTerm);
                                                varControlArrayList.Add(hdfCreditDays);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (hdfPayTermID.Value != "")
                                                {
                                                    dtpDueDate.SelectedDate = objLogin_Information.ServerDate.Date.AddDays(Convert.ToDouble(hdfCreditDays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditDays.Value));
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesOrderNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtSalesOrderNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneOrder_OneInvoice))
                                                {
                                                    txtSalesOrderNoTo.Text = txtSalesOrderNoFrom.Text;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                                                }
                                                else
                                                {
                                                    txtSalesOrderNoTo.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderNoTo);
                                                }

                                            }
                                            else if (varSearchComponent[2].ToString() == txtSalesOrderNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtSalesOrderNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesOrderNoTo);

                                            }
                                            else if (varSearchComponent[2].ToString() == txtRefDocNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtRefDocNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                                if (Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OneDropshipReceipt_OneInvoice) || Convert.ToByte(cmbInvoiceGenerationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_acc_CustOrderInvoiceGenerationType.OnePackSlip_OneInvoice))
                                                {
                                                    txtRefDocNoto.Text = txtRefDocNoFrom.Text;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    txtRefDocNoto.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoto);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtRefDocNoto.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtRefDocNoto);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtRefDocNoto.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoto);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesOrderNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtSalesOrderNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesOrderNoFrom);

                                            }
                                            else if (varSearchComponent[2].ToString() == txtSalesOrderNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtSalesOrderNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesOrderNoTo);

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

        protected void cmbPenaltyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetPenaltyTypeControl(true);
        }
        private void SetPenaltyTypeControl(bool varSetFocus)
        {
            if (Convert.ToByte(cmbPenaltyType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person))
            {
                if (Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value) == 0 && Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value) != 0)
                {
                    hdfPenaltySalesPersonID.Value = hdfSalesPersonID.Value;
                    txtPenaltySalesPersonCode.Text = txtSalesPersonCode.Text;
                    txtPenaltySalesPerson.Text = txtSalesPerson.Text;
                }
                else
                {
                    hdfPenaltySalesPersonID.Value = "";
                    txtPenaltySalesPersonCode.Text = "";
                    txtPenaltySalesPerson.Text = "";
                }
                imgbtnPenaltySalesPersonCode.Enabled = true;
                txtPenaltySalesPersonCode.ReadOnly = false;
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                }
            }
            else
            {
                imgbtnPenaltySalesPersonCode.Enabled = false;
                txtPenaltySalesPersonCode.ReadOnly = true;
                hdfPenaltySalesPersonID.Value = "";
                txtPenaltySalesPersonCode.Text = "";
                txtPenaltySalesPerson.Text = "";
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGeneratePenalty);
                }
            }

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
        //            Set_Calendar_Property(sender, varSelectedDate);
        //            Set_Focus_To_Next_Control((sender as TextBox));
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calInvoiceDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInvoiceDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtInvoiceDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calRefDocDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefDocDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefDocDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRefDocDateFrom);
        //}
        //protected void calRefDocDateTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefDocDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefDocDateTo.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRefDocDateTo);
        //}
        //protected void calDueDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDueDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDueDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtDueDate);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtInvoiceDate.ID)
        //    {
        //        calInvoiceDate.VisibleDate = varDate;
        //        calInvoiceDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtDueDate.ID)
        //    {
        //        calDueDate.VisibleDate = varDate;
        //        calDueDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtRefDocDateFrom.ID)
        //    {
        //        calRefDocDateFrom.VisibleDate = varDate;
        //        calRefDocDateFrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtRefDocDateTo.ID)
        //    {
        //        calRefDocDateTo.VisibleDate = varDate;
        //        calRefDocDateTo.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }

        //}

    }
}
