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
using AjaxControlToolkit;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using Ionic.Zip;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage;
using ClosedXML.Excel;
using System.Text;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TGoodsReceipt : System.Web.UI.Page
    {
        //TEST22April2022
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TGoodsReceipt = 0;
        const byte pconstDataSet_Table_MM_TGoodsReceiptDetail = 0;
        const byte pconstDataSet_Table_MM_TGRLotNumberDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;
        const byte pconstDataSet_Table_MM_TInspectionDetail = 0;

        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Common objWS_Common;
        //WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdReferenceDocItemDetails_Edit = "Edit";
        const string pconst_grdReferenceDocItemDetails_Delete = "Delete";
        const string pconst_grdReferenceDocItemDetails_GoodsReceiptDetailID = "GoodsReceiptDetailID";
        const string pconst_grdReferenceDocItemDetails_ReferenceID = "ReferenceID";
        const string pconst_grdReferenceDocItemDetails_GoodsReceiptID = "GoodsReceiptID";
        const string pconst_grdReferenceDocItemDetails_RefDocSoftwaresubcomponentID = "RefDocSoftwaresubcomponentID";
        const string pconst_grdReferenceDocItemDetails_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdReferenceDocItemDetails_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdReferenceDocItemDetails_SerialNo = "SerialNo";
        const string pconst_grdReferenceDocItemDetails_ItemNatureID = "ItemNatureID";
        const string pconst_grdReferenceDocItemDetails_ItemID = "ItemID";
        const string pconst_grdReferenceDocItemDetails_ItemCode = "ItemCode";
        const string pconst_grdReferenceDocItemDetails_Item = "Item";
        const string pconst_grdReferenceDocItemDetails_Item1 = "Item1";
        const string pconst_grdReferenceDocItemDetails_UOMID = "UOMID";
        const string pconst_grdReferenceDocItemDetails_UOMCode = "UOMCode@";
        const string pconst_grdReferenceDocItemDetails_UOM = "UOM$$";

        const string pconst_grdReferenceDocItemDetails_LotNumber = "LotNumber";
        const string pconst_grdReferenceDocItemDetails_Inspection = "Inspection";

        const string pconst_grdReferenceDocItemDetails_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdReferenceDocItemDetails_StockTypeID = "StockTypeID#";
        const string pconst_grdReferenceDocItemDetails_StockSubTypeID = "StockSubTypeID#";
        const string pconst_grdReferenceDocItemDetails_RefDocUnits = "RefDocUnits";
        const string pconst_grdReferenceDocItemDetails_RefDocBalanceUnits = "RefDocBalanceUnits";
        const string pconst_grdReferenceDocItemDetails_ReceivedUnits = "ReceivedUnits#";
        const string pconst_grdReferenceDocItemDetails_Rate = "Rate";
        const string pconst_grdReferenceDocItemDetails_Amount = "Amount";
        const string pconst_grdReferenceDocItemDetails_TCDAmount = "TCDAmount";
        const string pconst_grdReferenceDocItemDetails_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdReferenceDocItemDetails_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdReferenceDocItemDetails_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdReferenceDocItemDetails_NetAmount = "NetAmount";
        const string pconst_grdReferenceDocItemDetails_NetRate = "NetRate";
        const string pconst_grdReferenceDocItemDetails_AcceptedUnits = "AcceptedUnits";
        const string pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate = "AcceptedUnits#";
        const string pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID = "AcceptedStorageLocationID";
        const string pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode = "AcceptedStorageLocationCode@";
        const string pconst_grdReferenceDocItemDetails_AcceptedStorageLocation = "AcceptedStorageLocation$$";
        const string pconst_grdReferenceDocItemDetails_RejectedUnits = "RejectedUnits";
        const string pconst_grdReferenceDocItemDetails_RejectedStorageLocationID = "RejectedStorageLocationID";
        const string pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode = "RejectedStorageLocationCode@";
        const string pconst_grdReferenceDocItemDetails_RejectedStorageLocation = "RejectedStorageLocation$$";
        const string pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID = "RejectionReasonUserDefineTypeID";
        const string pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode = "RejectionReasonUserDefineTypeCode@";
        const string pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType = "RejectionReasonUserDefineType$$";
        const string pconst_grdReferenceDocItemDetails_EmployeeID = "EmployeeID";
        const string pconst_grdReferenceDocItemDetails_EmployeeCode = "EmployeeCode@";
        const string pconst_grdReferenceDocItemDetails_Employee = "Employee";
        const string pconst_grdReferenceDocItemDetails_MfgDate = "MfgDate";
        const string pconst_grdReferenceDocItemDetails_ExpiryDate = "ExpiryDate";
        const string pconst_grdReferenceDocItemDetails_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdReferenceDocItemDetails_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdReferenceDocItemDetails_OrganizationUnit = "OrganizationUnit$$";
        const string pconst_grdReferenceDocItemDetails_WarehouseID = "WarehouseID";
        const string pconst_grdReferenceDocItemDetails_WarehouseCode = "WarehouseCode@";
        const string pconst_grdReferenceDocItemDetails_Warehouse = "Warehouse$$";
        const string pconst_grdReferenceDocItemDetails_Remark = "Remark";
        const string pconst_grdReferenceDocItemDetails_Remark1 = "Remark1";
        const string pconst_grdReferenceDocItemDetails_Cost = "Cost";
        const string pconst_grdReferenceDocItemDetails_PurchaseReturnUnits = "PurchaseReturnUnits";
        const string pconst_grdReferenceDocItemDetails_SupDiscountAmountPerUnit = "SupDiscountAmountPerUnit";
        const string pconst_grdReferenceDocItemDetails_SupDiscountAmount = "SupDiscountAmount";
        const string pconst_grdReferenceDocItemDetails_SupDiscountAmount_INR = "SupDiscountAmount_INR";

        const string pconst_grdReferenceDocItemDetails_IGSTRate = "IGSTRate";
        const string pconst_grdReferenceDocItemDetails_IGSTAmount = "IGSTAmount";
        const string pconst_grdReferenceDocItemDetails_CGSTRate = "CGSTRate";
        const string pconst_grdReferenceDocItemDetails_CGSTAmount = "CGSTAmount";
        const string pconst_grdReferenceDocItemDetails_SGSTRate = "SGSTRate";
        const string pconst_grdReferenceDocItemDetails_SGSTAmount = "SGSTAmount";


        const string pconst_grdReferenceDocItemDetails_Createdby = "Createdby";
        const string pconst_grdReferenceDocItemDetails_CreationDate = "CreationDate";
        const string pconst_grdReferenceDocItemDetails_ModifyBy = "ModifyBy";
        const string pconst_grdReferenceDocItemDetails_ModificationDate = "ModificationDate";
        const string pconst_grdReferenceDocItemDetails_StockTaxAmount = "StockTaxAmount";

        const int pconst_grdReferenceDocItemDetails_ColIndex_Edit = 0;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Delete = 1;
        const int pconst_grdReferenceDocItemDetails_ColIndex_GoodsReceiptDetailID = 2;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ReferenceID = 3;
        const int pconst_grdReferenceDocItemDetails_ColIndex_GoodsReceiptID = 4;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RefDocSoftwaresubcomponentID = 5;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RefDocDetailID = 6;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdReferenceDocItemDetails_ColIndex_SerialNo = 8;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ItemNatureID = 9;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ItemID = 10;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ItemCode = 11;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Item = 12;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Item1 = 13;
        const int pconst_grdReferenceDocItemDetails_ColIndex_UOMID = 14;

        const int pconst_grdReferenceDocItemDetails_ColIndex_LotNumber = 15;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Inspection = 16;

        const int pconst_grdReferenceDocItemDetails_ColIndex_UOMCode = 17;
        const int pconst_grdReferenceDocItemDetails_ColIndex_UOM = 18;
        const int pconst_grdReferenceDocItemDetails_ColIndex_DecimalAllowed = 19;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RefDocUnits = 20;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RefDocBalanceUnits = 21;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ReceivedUnits = 22;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Rate = 23;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Amount = 24;
        const int pconst_grdReferenceDocItemDetails_ColIndex_OrganizationUnitID = 25;
        const int pconst_grdReferenceDocItemDetails_ColIndex_OrganizationUnitCode = 26;
        const int pconst_grdReferenceDocItemDetails_ColIndex_OrganizationUnit = 27;
        const int pconst_grdReferenceDocItemDetails_ColIndex_WarehouseID = 28;
        const int pconst_grdReferenceDocItemDetails_ColIndex_WarehouseCode = 29;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Warehouse = 30;
        const int pconst_grdReferenceDocItemDetails_ColIndex_AcceptedUnits = 31;
        const int pconst_grdReferenceDocItemDetails_ColIndex_AcceptedStorageLocationID = 32;
        const int pconst_grdReferenceDocItemDetails_ColIndex_AcceptedStorageLocationCode = 33;
        const int pconst_grdReferenceDocItemDetails_ColIndex_AcceptedStorageLocation = 34;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RejectedUnits = 35;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RejectedStorageLocationID = 36;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RejectedStorageLocationCode = 37;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RejectedStorageLocation = 38;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RejectionReasonUserDefineTypeID = 39;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RejectionReasonUserDefineTypeCode = 40;
        const int pconst_grdReferenceDocItemDetails_ColIndex_RejectionReasonUserDefineType = 41;
        const int pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID = 42;
        const int pconst_grdReferenceDocItemDetails_ColIndex_StockSubTypeID = 43;
        const int pconst_grdReferenceDocItemDetails_ColIndex_EmployeeID = 44;
        const int pconst_grdReferenceDocItemDetails_ColIndex_EmployeeCode = 45;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Employee = 46;
        const int pconst_grdReferenceDocItemDetails_ColIndex_MfgDate = 47;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ExpiryDate = 48;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Remark = 49;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Remark1 = 50;
        const int pconst_grdReferenceDocItemDetails_ColIndex_TCDAmount = 51;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ItemTCDAmount = 52;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ItemTCDDiscountAmount = 53;
        const int pconst_grdReferenceDocItemDetails_ColIndex_SuspenseAmount = 54;
        const int pconst_grdReferenceDocItemDetails_ColIndex_NetAmount = 55;
        const int pconst_grdReferenceDocItemDetails_ColIndex_NetRate = 56;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Cost = 57;
        const int pconst_grdReferenceDocItemDetails_ColIndex_PurchaseReturnUnits = 58;
        const int pconst_grdReferenceDocItemDetails_ColIndex_SupDiscountAmountPerUnit = 59;
        const int pconst_grdReferenceDocItemDetails_ColIndex_SupDiscountAmount = 60;
        const int pconst_grdReferenceDocItemDetails_ColIndex_SupDiscountAmount_INR = 61;
        const int pconst_grdCustomerDirectInvoice_ColIndex_CGSTRate = 62;
        const int pconst_grdCustomerDirectInvoice_ColIndex_CGSTAmount = 63;
        const int pconst_grdCustomerDirectInvoice_ColIndex_SGSTRate = 64;
        const int pconst_grdCustomerDirectInvoice_ColIndex_SGSTAmount = 65;
        const int pconst_grdCustomerDirectInvoice_ColIndex_IGSTRate = 66;
        const int pconst_grdCustomerDirectInvoice_ColIndex_IGSTAmount = 67;
        const int pconst_grdReferenceDocItemDetails_ColIndex_Createdby = 68;
        const int pconst_grdReferenceDocItemDetails_ColIndex_CreationDate = 69;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ModifyBy = 70;
        const int pconst_grdReferenceDocItemDetails_ColIndex_ModificationDate = 71;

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
        const string pconst_grdInvoiceTCD_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdInvoiceTCD_Fixed = "Fixed";
        const string pconst_grdInvoiceTCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdInvoiceTCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdInvoiceTCD_IsDocumentLevel = "IsDocumentLevel";
        const string pconst_grdInvoiceTCD_IsItemWise = "IsItemWise";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_SupplierIsMandatory = "SupplierIsMandatory";
        const string pconst_grdInvoiceTCD_Value = "Value";
        const string pconst_grdInvoiceTCD_HasEffectOnNetRate = "HasEffectOnNetRate";
        const string pconst_grdInvoiceTCD_ExcludefromReport = "ExcludefromReport";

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
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 19;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 20;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 21;
        const int pconst_grdInvoiceTCD_ColIndex_IsDocumentLevel = 22;
        const int pconst_grdInvoiceTCD_ColIndex_IsItemWise = 23;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 24;

        const string pconst_grdGoodsReceipt_TCD_Delete = "Delete";
        const string pconst_grdGoodsReceipt_TCD_Edit = "Edit";
        const string pconst_grdGoodsReceipt_TCD_TCDID = "TCDID";
        const string pconst_grdGoodsReceipt_TCD_TCDCode = "TCDCode";
        const string pconst_grdGoodsReceipt_TCD_TCD = "TCD";
        const string pconst_grdGoodsReceipt_TCD_Percentage = "Percentage";
        const string pconst_grdGoodsReceipt_TCD_Amount = "Amount";
        const string pconst_grdGoodsReceipt_TCD_CommonTCDDetailID = "CommonTCDDetailID";
        const string pconst_grdGoodsReceipt_TCD_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdGoodsReceipt_TCD_ModuleID = "ModuleID";
        const string pconst_grdGoodsReceipt_TCD_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdGoodsReceipt_TCD_Fixed = "Fixed";
        const string pconst_grdGoodsReceipt_TCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdGoodsReceipt_TCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdGoodsReceipt_TCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdGoodsReceipt_TCD_Value = "Value";
        const string pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate = "HasEffectOnNetRate";
        const string pconst_grdGoodsReceipt_TCD_TCDType = "TCDType";
        const string pconst_grdGoodsReceipt_TCD_TCDLevelID = "TCDLevelID";
        const string pconst_grdGoodsReceipt_TCD_TCDAppliedOnID = "TCDAppliedOnID";
        const string pconst_grdGoodsReceipt_TCD_TCDAccountRuleID = "TCDAccountRuleID";
        const string pconst_grdGoodsReceipt_TCD_Remark = "Remark";
        const string pconst_grdGoodsReceipt_TCD_SlabBased = "SlabBased";

        const int pconst_grdGoodsReceipt_TCD_ColIndex_Delete = 0;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingtype.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvOrganizationUnit.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvGoodsReceiptNumber.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvGoodsReceiptDate.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvStatusID.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvRefDocType.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvRefDocNo.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //rqfvReversalDate.ErrorMessage = (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TGoodsReceipt_DataSet"] == null ? null : (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TGoodsReceipt_DataSet"] == null ? null : (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TGoodsReceipt_Detail_Dataset"];
            //decimal varNetQuantityStorageLocationWise = 0, varItemWiseNetQuantity = 0;
            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            WS_DentaSoft.WS_Account objWS_Account = new WS_DentaSoft.WS_Account();
            //int varReturnValue1 = 0;
            try
            {
                if (txtRefDocDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Ref Doc not found");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate).Split('-').ToArray();
                //DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));


                //if (Convert.ToDateTime(txtRefDocDate.Text).Date <= Convert.ToDateTime(newGSTEffectDate).Date)
                //{
                //    if (Convert.ToDateTime(dtpReceiptDate.SelectedDate).Date > Convert.ToDateTime(newGSTEffectDate).Date)
                //    {
                //        ajxmngr.Alert("PO created before GST. Good Receipt date cannot be greater than GST Effective Date(" + newGSTEffectDate.ToString("dd/MMM/yyyy"));
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(ViewState["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    DateTime varEffectiveFrom;
                    DateTime varEffectiveTo;

                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)


                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReceiptDate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), objLogin_Information.NullDate, Convert.ToDateTime(dtpReceiptDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdReferenceDocItemDetails, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0], pconst_grdReferenceDocItemDetails_ItemCode, pconst_grdReferenceDocItemDetails_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReferenceDocItemDetails);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet);

                    //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                    //{
                    //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //}
                    //else
                    //{
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //}
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] = SQL_MyDataSet_MultiLanguage_Information;

                    //if (txtExchangeRate.Text == "" || txtExchangeRate.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet);
                        if (
                            (Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                            || (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"])))
                        {
                            ViewState["RecordToBeDeleted"] = true;
                        }
                        else
                        {
                            ViewState["RecordToBeDeleted"] = false;
                        }
                    }
                    if (chkSupplierOrderInvoice.Checked == true && cmbNumberingSystemsoi.SelectedValue == "0")
                    {
                        ajxmngr.Alert("Please Select Supplier Order Invoice Numbering System.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystemsoi);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (chkSupplierOrderInvoice.Checked == true && txtSupplierinvno.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Supplier Invoice No.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierinvno);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //sudhir
                    //Added by Sudhir for Authorize Recode on GoodsReceipt for Supplier Invoice Order

                    //if (chkSupplierOrderInvoice.Checked == true && grdReferenceDocItemDetails.Items.Count > 0)
                    //{
                    //    for (int i = 0; i < grdReferenceDocItemDetails.Items.Count; i++)
                    //    {
                    //        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    //        {
                    //            varReturnValue1 = (objWS_Account.PM_ACC_TSupplierOrderInvoice_SavingValidations_Detail(
                    //                            Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                    //                            5006,
                    //                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RefDocDetailID]),
                    //                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RefDocReferenceID]),
                    //                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RefDocDetailID]),
                    //                            Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RefDocUnits]),
                    //                            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemNatureID]),
                    //                            objLogin_Information.LoginCompanyID,
                    //                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemID]),
                    //                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_UOMID]),
                    //                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    //                            Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    //                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, 
                    //                            Session, false, dtpReceiptDate.SelectedDate.ToString())),
                    //                            Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ExpiryDate] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ExpiryDate]),
                    //                            2));

                    //            switch (varReturnValue1)
                    //            {
                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySix:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySix:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftyEight:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySeven:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredSixty:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                    //                        if (objLogin_Information.MultiLanguageSupported == true)
                    //                        {
                    //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_UOMCode, true);
                    //                        }
                    //                        else
                    //                        {
                    //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_UOM, true);
                    //                        }
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySeven:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                    //                        if (objLogin_Information.MultiLanguageSupported == true)
                    //                        {
                    //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_UOMCode, true);
                    //                        }
                    //                        else
                    //                        {
                    //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_UOM, true);
                    //                        }
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }

                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive:
                    //                    {
                    //                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RefDocDetailID, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix:
                    //                    {
                    //                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySix]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedUnits, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //            }
                    //        }
                    //    }
                    //}

                    //sudhir
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_Delete]) == false)
                        {
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedUnits]) != Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ReceivedUnits.Remove(pconst_grdReferenceDocItemDetails_ReceivedUnits.Length - 1)]) && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedUnits]) == 0)
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemNatureID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                            {
                                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_StockTypeID.Remove(pconst_grdReferenceDocItemDetails_StockTypeID.Length - 1)]) == 0)
                                {
                                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_StockTypeID, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_StockSubTypeID.Remove(pconst_grdReferenceDocItemDetails_StockSubTypeID.Length - 1)]) == 0)
                                {
                                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_StockSubTypeID, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedUnits]) + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedUnits])) == 0)
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ReceivedUnits.Remove(pconst_grdReferenceDocItemDetails_ReceivedUnits.Length - 1)]) != (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedUnits]) + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedUnits])))
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedUnits]) != 0)
                            {
                                if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID]) == 0) && (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_OrganizationUnitID])))
                                {
                                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedStorageLocation, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID]) != 0))
                                {
                                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedStorageLocation, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedUnits]) != 0)
                            {
                                //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedStorageLocationID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedStorageLocationID]) == 0) && (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0))
                                //{
                                //    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                //    if (objLogin_Information.MultiLanguageSupported == true)
                                //    {
                                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode, true);
                                //    }
                                //    else
                                //    {
                                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectedStorageLocation, true);
                                //    }
                                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //}
                                if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID]) == 0))
                                {
                                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedStorageLocationID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedStorageLocationID]) != 0))
                                {
                                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectedStorageLocation, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID]) != 0))
                                {
                                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }

                    if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["MM_TGoodsReceipt_DataSet"];

                        //if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(dtpReceiptDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        //{
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        //if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))).Date, objLogin_Information.LoginReferenceID) == true)
                        //{
                        //    ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        int varReturnValue11 = 0;
                        DataSet SQL_MyDataSet = new DataSet();

                        varReturnValue11 = objWS_MaterialManagement.MM_TGOODSRECEIPT_REVERSAL_VALIDATION(
                                    Convert.ToInt32(ViewState["GoodsReceiptID"]),
                                    Convert.ToInt32(ViewState["ReferenceID"]), 0, objLogin_Information.LoginCompanyID, 0, 0, 0, 0,
                                    0, 0, 0, 0, 0, 0, objLogin_Information.NullDate,
                                    0
                                   );
                        switch (varReturnValue11)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour:
                                {
                                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                        SQL_MyDataSet = objWS_MaterialManagement.MM_TCommonValidation((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0);

                        if (Convert.ToInt32(SQL_MyDataSet.Tables[0].Rows[0]["COUNT"].ToString()) != 0)
                        {
                            ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //varReturnValue = 0;
                        //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        //{
                        //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_Delete]) == false)
                        //    {
                        //        varReturnValue = objWS_MaterialManagement.MM_TGOODSRECEIPT_REVERSAL_VALIDATION(
                        //            0, 0,
                        //            Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedUnits]),
                        //            objLogin_Information.LoginCompanyID,
                        //            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_OrganizationUnitID]),
                        //            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_WarehouseID]),
                        //            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemID]),
                        //            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID]),
                        //            0, 0,
                        //            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_UOMID]),
                        //            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_StockTypeID.Remove(pconst_grdReferenceDocItemDetails_StockTypeID.Length - 1)]),
                        //            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_StockSubTypeID.Remove(pconst_grdReferenceDocItemDetails_StockSubTypeID.Length - 1)]),
                        //            0,
                        //            Convert.ToDateTime(objLogin_Information.NullDate),
                        //            Convert.ToInt32(ViewState["ReferenceID"])
                        //           );


                        //        switch (varReturnValue)
                        //        {
                        //            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                        //                {
                        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                        //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate, true);
                        //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //                }
                        //        }
                        //    }
                        //}
                    }

                    //if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                    //{
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdReferenceDocItemDetails, (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdReferenceDocItemDetails_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdReferenceDocItemDetails_ColIndex_ItemNatureID, pconst_grdReferenceDocItemDetails_ColIndex_ItemID, pconst_grdReferenceDocItemDetails_ColIndex_UOMID, pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID, pconst_grdReferenceDocItemDetails_ColIndex_StockSubTypeID, pconst_grdReferenceDocItemDetails_ColIndex_ReceivedUnits, pconst_grdReferenceDocItemDetails_ColIndex_OrganizationUnitID, pconst_grdReferenceDocItemDetails_ColIndex_WarehouseID) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if ((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet) != null && (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdGoodsReceipt_TCD_Delete]) == false &&
                            //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                            Convert.ToByte((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                            BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                                Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0,
                                Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                Convert.ToDateTime(dtpReceiptDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCD"]);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }


                    //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory), Convert.ToInt32(hdfPurchaseCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseCategoryID.Value),
                    //    Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                    //   Convert.ToDateTime(dtpReceiptDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtPurchasecategorycode.Text);
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasecategorycode);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    ///Add By Rupesh  bob1
                    if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                                                Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                                                objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                                                Convert.ToDateTime(dtpReceiptDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                                                0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        ajxmngr.Alert("General Ledger Account is not available for : " + txtSupplierCode.Text);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }







                    if ((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows)
                        {
                            if (Convert.ToBoolean(row[pconst_grdReferenceDocItemDetails_Delete]) == false)
                            {

                                // varAcceptedQuantity = varAcceptedQuantity + Convert.ToDecimal(row[pconst_grdReferenceDocItemDetails_ItemID]);

                                DataSet dsMM_TDirectSale_GetItemGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), Convert.ToInt32(row[pconst_grdReferenceDocItemDetails_ItemID]),
                              0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)
                                     , objLogin_Information.LoginOrganizationUnitID);


                                if (dsMM_TDirectSale_GetItemGSTRate != null)
                                {

                                    if (dsMM_TDirectSale_GetItemGSTRate != null && dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count; i++)
                                        {
                                            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString()),
                                                                objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                                                Convert.ToDateTime(dtpReceiptDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                                 Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                            {

                                                ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[0]["TypeCode"].ToString());
                                                //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                            if (cmbCurrency.SelectedValue == objLogin_Information.LocalCurrencyID.ToString())
                                            {
                                              if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDID"].ToString()),
                                                   objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                                   Convert.ToDateTime(dtpReceiptDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase,
                                                   (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                                {
                                                    ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDCode"]);
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            }
                                        }
                                    }
                                }



                            }
                        }

                    }






                    if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpReceiptDate.SelectedDate), Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfPurchaseCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseCategoryID.Value),
                        objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                        ))
                    {
                        ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtPurchasecategorycode.Text);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasecategorycode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_TGoodsReceipt_SavingValidations(
                        Convert.ToInt32(ViewState["GoodsReceiptID"]),
                        objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                        Convert.ToInt32(ViewState["ReferenceID"]),
                        Convert.ToByte(cmbCurrency.SelectedValue),
                        Convert.ToDateTime(dtpReceiptDate.SelectedDate),
                        Convert.ToDateTime(txtRefDocDate.SelectedDate),
                        Convert.ToInt16(cmbReferenceDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                        (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet).Copy(),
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
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine:
                            {
                                //ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txt

                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty:
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne:
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix:
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine:
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty:
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne:
                            {
                                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    // new checking related to supplier;
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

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
                    // << Check for item is deactivated or not ...............

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_Delete]) == false)
                        {
                            varReturnValue = 0;
                            varReturnValue = (objWS_MaterialManagement.MM_TGoodsReceipt_SavingValidations_Detail(
                                objLogin_Information.LoginCompanyID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_UOMID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectedStorageLocationID]),
                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt_Reason),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_EmployeeID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_OrganizationUnitID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_WarehouseID]),
                                objLogin_Information.LoginReferenceID,
                                (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination,
                                Convert.ToByte(cmbCurrency.SelectedValue),
                                Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemNatureID]),
                                Convert.ToDateTime(dtpReceiptDate.SelectedDate),
                                (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0,
                                Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_MfgDate].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_MfgDate])),
                                Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ExpiryDate].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ExpiryDate])),
                                Convert.ToInt16(cmbReferenceDocType.SelectedValue),
                                Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_RefDocDetailID]),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ReceivedUnits.Remove(pconst_grdReferenceDocItemDetails_ReceivedUnits.Length - 1)]),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)));


                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Delete, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Delete, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Delete, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Delete, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Delete, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Delete, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Delete, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_Purchase_Suspense_Account:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_Purchase_Suspense_Account]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Delete, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_MfgDate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_MfgDate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_ExpiryDate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_AcceptedStorageLocation, true);
                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectedStorageLocation, true);
                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_OrganizationUnitCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_OrganizationUnit, true);
                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_WarehouseCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_Warehouse, true);
                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType, true);
                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, i, pconst_grdReferenceDocItemDetails_ReceivedUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                    }
                    //}
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        protected void Set_Focus_To_Next_Control(Control sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtGoodsReceiptNumber.Text == "" && (bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                }
                else if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtGoodsReceiptNumber.Text == "" && (bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                }
                else if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtGoodsReceiptNumber)
            {
                if (txtGoodsReceiptNumber.Text == "" && (bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                }
                else if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpReceiptDate)
            {
                if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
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
                else if (Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpSupplierDocumentDate)
            {
                if (dtpSupplierDocumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierDocumentDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbReferenceDocType)
            {
                if (Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocNo)
            {
                if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtReversalDate)
            {
                if (txtReversalDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            if (cmbReferenceDocType.SelectedValue == "" || cmbReferenceDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                return;
            }
            else if (txtRefDocNo.Text == "")
            {
                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                return;
            }
            else if (dtpSupplierDocumentDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Select Supplier Inv. Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierDocumentDate);
                return;
            }
            else
            {
                ViewState["ProperReference_GetDetail"] = true;
                SetRelatedInfo();
                Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 0, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet);
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    // set_DefaultStorageLocationForItem(SQL_MyDataSet_Detail_Information);
                    grdReferenceDocItemDetails.Rebind();
                }
            }

            //if (hdfGroupTCDID.Value != "" && hdfGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false, (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet));
            for (int i = 0; i < (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = "0";
            }


            btnCalculateTCD.Enabled = true;
            //}
            //else
            //{
            //    Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, true);
            //    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
            //    txtTCDAmount.Text = "";
            //    txtNetAmount.Text = "";
            //    txtTotalItemTCDAmount.Text = "";
            //    txtAdjustmentAmount.Text = "";
            //    txtTotalItemDiscountAmount.Text = "";
            //    txtSuspenseAmount.Text = "";
            //    txtDiscountAmount.Text = "";
            //    btnCalculateTCD.Enabled = false;
            //    grdInvoiceTCD.Rebind();
            //}
        }

        private void set_DefaultStorageLocationForItem(DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_SerialNo] = (i + 1).ToString();
                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemNatureID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemCode].ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_ItemCode.ToString()), out My_DataRow, (objLogin_Information.LoginCompanyID), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Auto_MM_StockStatus.Accepted), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemID]), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_ItemCode].ToString(), false, false, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eight));
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID] = My_DataRow["StorageLocationID"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode.Remove(pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode.IndexOf("@"))] = My_DataRow["StorageLocationCode"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReferenceDocItemDetails_AcceptedStorageLocation.Remove(pconst_grdReferenceDocItemDetails_AcceptedStorageLocation.IndexOf("$"))] = My_DataRow["StorageLocation"];
                }
            }
            SQL_MyDataSet_Detail_Information.AcceptChanges();
            ViewState["MM_TGoodsReceipt_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;

        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                short varRefDocSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varRefDocID,
                int varRefDocReferanceID,
                int varGoodsReceiptDetailID,
                int varGoodsReceiptID,
                int varReferenceID,
                bool varFromClearScreen,
                byte varSituationID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdReferenceDocItemDetails);
                    ViewState["MM_TGoodsReceipt_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TGoodsReceipt_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TGoodsReceipt_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, varOrganizationUnitID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID, varGoodsReceiptDetailID, varGoodsReceiptID, varReferenceID, varSituationID);

                    ViewState["MM_TGoodsReceipt_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TGoodsReceipt_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                }
                objWS_MaterialManagement.Dispose();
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

        //private void Reversal_Information_Related()
        //{
        //    if ((bool)ViewState["ScreenInEditMode"] == true)
        //    {
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //        {
        //            pnlReverseInformation.Enabled = true;
        //            lblReversalDate.Font.Bold = true;
        //            //rqfvReversalDate.Enabled = true;
        //        }
        //        else
        //        {
        //            pnlReverseInformation.Enabled = false;
        //            lblReversalDate.Font.Bold = false;
        //            //rqfvReversalDate.Enabled = false;
        //        }
        //    }
        //    else
        //    {
        //        pnlReverseInformation.Enabled = true;
        //        lblReversalDate.Font.Bold = false;
        //        //rqfvReversalDate.Enabled = false;
        //    }
        //}


        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               short varRefDocSoftwareSubComponentID,
                int varOrganizationUnitID,
               int varRefDocID,
               int varRefDocReferanceID,
               int varGoodsReceiptDetailID,
               int varGoodsReceiptID,
               int varReferenceID,
               bool varFromClearScreen,
               byte varSituationID
           )
        {
            try
            {
                if (Search_Detail_Information(varRefDocSoftwareSubComponentID, varOrganizationUnitID, varRefDocID, varRefDocReferanceID, varGoodsReceiptDetailID, varGoodsReceiptID, varReferenceID, varFromClearScreen, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdReferenceDocItemDetails.DataSource = (DataSet)ViewState["MM_TGoodsReceipt_Detail_Dataset"];
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0], pconst_grdReferenceDocItemDetails_Edit, pconst_grdReferenceDocItemDetails_Delete, pconst_grdReferenceDocItemDetails_SerialNo);
                    grdReferenceDocItemDetails.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["GoodsReceiptID"] = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GoodsReceiptID"].ToString();
                ViewState["ReferenceID"] = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ReferenceID"]));
                objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;
                ViewState["SupplierOrderInvoiceID"] = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierOrderInvoiceID"].ToString();
                ViewState["SOIReferenceID"] = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SOIReferenceID"].ToString();
                ViewState["chkSupplierOrderInvoice"] = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierOrderInvoice"].ToString();
                hdfOrganizationUnitID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                Set_Numbering_System_ViewState();
                cmbNumberingSystem.SelectedValue = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystemDescription.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();

                txtGoodsReceiptNumber.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpReceiptDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(dtpReceiptDate, Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]));


                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();

                hdfPayTermID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTermDescription.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                hdfDueDays.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["DueDays"].ToString();

                cmbStatus.SelectedValue = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                lblStatusSet.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Status"].ToString();

                txtBillOfEntryNumber.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["BillOfEntryNumber"].ToString();

                txtReferenceEntryNumber.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                txtSupplierDocumentNumber.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierDocumentNumber"].ToString();

                cmbFormtoissue.SelectedValue = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["FormID"].ToString();//AdDeD bY vIvEk




                txtFormSerialNo.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["FormSerialNo"].ToString();
                if ((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["FormIssueDate"] == DBNull.Value)
                {
                    dtpFormIssueDate.SelectedDate = null;
                }
                else
                {
                    dtpFormIssueDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["FormIssueDate"]);
                }




                if ((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierDocumentDate"] == DBNull.Value)
                {
                    dtpSupplierDocumentDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpSupplierDocumentDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpSupplierDocumentDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierDocumentDate"]);
                    //Set_Calendar_Property(dtpSupplierDocumentDate, Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierDocumentDate"]));
                }
                txtRemark.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                cmbReferenceDocType.SelectedValue = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                hdfRefDocID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtRefDocNo.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocTransactionNumber"].ToString();
                //txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocDate"]).ToShortDateString());

                if ((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocDate"] == DBNull.Value)
                {
                    txtRefDocDate.SelectedDate = null;
                }
                else
                {
                    txtRefDocDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocDate"]);
                }
                cmbCurrency.SelectedValue = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocCurrencyID"].ToString();
                txtExchangeRate.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocExchangeRate"].ToString();

                if (Convert.ToInt32(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }

                chkSupplierOrderInvoice.Checked = Convert.ToBoolean((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierOrderInvoice"]);
                txtSupplierinvno.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierInvNo"].ToString();
                cmbNumberingSystemsoi.SelectedValue = ((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["NumberingSystemsoiID"]).ToString();
                chkIsRCMinvoice.Checked = Convert.ToBoolean((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["IsRCMinvoice"]);
                if (chkSupplierOrderInvoice.Checked == true)
                {
                    lnkbtnSOITransactionNo.Text = ((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SOITransactionNo"]).ToString();
                }
                else
                {
                    lnkbtnSOITransactionNo.Text = "";
                }
                if (chkSupplierOrderInvoice.Checked == true)
                {
                    cmbNumberingSystemsoi.Enabled = true;
                    lblNumberingSystemsoi.Font.Bold = true;
                    lblSupplierinvno.Font.Bold = true;
                    lblSOITransactionNo.Font.Bold = true;
                    txtSupplierinvno.Enabled = true;
                }
                else
                {
                    cmbNumberingSystemsoi.Enabled = false;
                    lblNumberingSystemsoi.Font.Bold = false;
                    lblSupplierinvno.Font.Bold = false;
                    lblSOITransactionNo.Font.Bold = false;
                    txtSupplierinvno.Enabled = false;
                }
                //hdfGateEntryID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GateEntryID"].ToString();
                // hdfGateEntryReferenceID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GateEntryReferenceID"].ToString();
                // txtGateEntryNo.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GateEntryNumber"].ToString();
                if (((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GateEntryDate"]).ToString() == "")
                {
                    txtGateEntryDate.Text = "";
                }
                else
                {
                    txtGateEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GateEntryDate"]).ToShortDateString());
                }
                ViewState["RecordToBeDeleted"] = false;
                ViewState["ProperReference_GetDetail"] = true;
                cmbSupplierType.SelectedValue = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();
                hdfSupplierID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplierDescription.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                txtSupplierName.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierName"].ToString();

                hdfSupplierBranchID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierBranchID"].ToString();
                txtBranchCode.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["BranchCode"].ToString();
                txtBranch.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Branch"].ToString();

                hdfPurchaseCategoryID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["PurchaseCategoryID"].ToString();
                txtPurchasecategorycode.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["PurchaseCategoryCode"].ToString();
                txtPurchaseCategory.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["PurchaseCategory"].ToString();

                hdfGroupTCDID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();
                hdfOtherGroupTCDID.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"].ToString();
                txtOtherGroupTCDCode.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"].ToString();
                txtOtherGroupTCDDescription.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"].ToString();
                ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;

                txtGrossAmount.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                txtTCDAmount.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtStockTaxAmt.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["StockTaxAmt"].ToString();
                txtDiscountAmount.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString();
                txtTotalItemTCDAmount.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                txtTotalItemDiscountAmount.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtGSTAmount.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GSTAmount"].ToString();
                txtSuspenseAmount.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString();
                txtNetAmount.Text = Math.Round(Convert.ToDecimal((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"]), 2).ToString();
                hdfOtherGroupTCDAmount.Value = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"].ToString();
                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, pnlTCDAmount);

                if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, BL_Common.Common.Const_Zero_Value_In_String_DataType)))
                {
                    txtNetAmountIncludingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtNetAmount.Text)) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))) + Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, hdfOtherGroupTCDAmount.Value))));

                    //if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
                    //{
                    //    txtNetAmountIncludingOH.Text = Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text)) + Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value));
                    //}
                    //else
                    //{
                    //    txtNetAmountIncludingOH.Text = "";
                    //}
                }
                ViewState["ItemLevelTCDAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, hdfOtherGroupTCDAmount.Value);
                ViewState["RefDocType"] = cmbReferenceDocType.SelectedValue;
                ViewState["RefDocNo"] = txtRefDocNo.Text;
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) + "," + Convert.ToInt32(ViewState["GoodsReceiptID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpReceiptDate.SelectedDate + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                }

                //if (txtGroupTCDCode.Text != "")
                //{

                btnCalculateTCD.Enabled = true;
                //}
                //else
                //{
                //    Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, true);
                //    btnCalculateTCD.Enabled = false;
                //}

                txtReversalNumber.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();

                if (((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    txtReversalDate.Text = "";
                    //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }

                txtReversalRemark.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbNumberingSystem.Enabled = false;

                //Payment Due Date      
                if (hdfDueDays.Value.ToString() == "0")
                {
                    dtpPaymentDueDate.SelectedDate = null;
                }
                else
                    dtpPaymentDueDate.SelectedDate = Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate).AddDays(Convert.ToDouble(hdfDueDays.Value.ToString()));

                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_LotNumber"] = true;
                ViewState["Set_Edit_Delete_Column_Inspection"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 0, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, false, (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet));
                //Reversal_Information_Related();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] = null;
                Session[BL_Common.Common.Const_MM_Common_StorageSectionWiseInfo + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] = null;

                ActivateRelatedButtons();

                lblCreatedBy.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows.Count.ToString());
                set_ReferenceDocumentLinkWIndow(false);



                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize
                    || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Closed)
                {
                    lnkbtnPrintBarcode.Enabled = true;
                    lnkbtnPrintBarcode_Top.Enabled = true;

                    lnkbtnPrintBarcodeSerialNo.Enabled = true;
                    lnkbtnPrintBarcodeSerialNo_Top.Enabled = true;
                    btnAssociatedInfo.Visible = true;
                    btnAssociatedInfo_Top.Visible = true;
                    btnUpdateRate.Visible = true;
                    btnUpdateRate_Top.Visible = true;
                    btnupdateLOTNumber_Top.Visible = true;
                    btnupdateLOTNumber.Visible = true;
                    lnkbtnPrintNewBarcode.Enabled = true;
                    lnkbtnPrintNewBarcode_Top.Enabled = true;
                }
                else
                {
                    lnkbtnPrintBarcode.Enabled = false;
                    lnkbtnPrintBarcode_Top.Enabled = false;
                    lnkbtnPrintBarcodeSerialNo.Enabled = false;
                    lnkbtnPrintBarcodeSerialNo_Top.Enabled = false;
                    btnAssociatedInfo.Visible = false;
                    btnAssociatedInfo_Top.Visible = false;
                    btnUpdateRate.Visible = false;
                    btnUpdateRate_Top.Visible = false;
                    btnupdateLOTNumber_Top.Visible = false;
                    btnupdateLOTNumber.Visible = false;
                    lnkbtnPrintNewBarcode.Visible = false;
                    lnkbtnPrintNewBarcode_Top.Visible = false;
                }
                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Closed || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse_Process || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Process)
                {
                    btnAccountEffect.Visible = true;
                    btnAccountEffect_Top.Visible = true;
                    btnShowBarcodeDetail.Visible = true;
                    btnShowBarcodeDetail_Top.Visible = true;
                    btnInspectionReport.Visible = true;
                    btnInspectionReport_Top.Visible = true;

                }
                else
                {
                    btnAccountEffect.Visible = false;
                    btnAccountEffect_Top.Visible = false;
                    btnShowBarcodeDetail.Visible = false;
                    btnShowBarcodeDetail_Top.Visible = false;
                    btnInspectionReport.Visible = false;
                    btnInspectionReport_Top.Visible = false;
                }
                Set_Grid_Value_From_DataSet_Invoice_TCD_New(false,
                5006,
                Convert.ToInt32(ViewState["GoodsReceiptID"]),
                Convert.ToInt32(ViewState["ReferenceID"])
                );

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Set_Grid_Value_From_DataSet_Invoice_TCD_New(bool fromPageLoad, int varModuleSoftwareSubComponentID, int varModuleID, int varModuleReferenceID)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD_New(fromPageLoad, varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdGoodsReceipt_TCD.DataSource = (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0];
                    ViewState["Set_Edit_Delete_Column_Ext_Invoice_TCD"] = true;
                    grdGoodsReceipt_TCD.DataBind();

                    if (grdGoodsReceipt_TCD.Items.Count >= 1)
                    {
                        grdGoodsReceipt_TCD.Enabled = true;
                    }
                    else
                    {
                        grdGoodsReceipt_TCD.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }
        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD_New(bool fromPageLoad, int varModuleSoftwareSubComponentID, int varModuleID, int varModuleReferenceID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            try
            {
                if (fromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGoodsReceipt_TCD);
                    ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.Search_GoodsReceipt_TCD_Information(varModuleSoftwareSubComponentID,
                    varModuleID,
                    varModuleReferenceID,
                    Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
                objWS_MaterialManagement.Dispose();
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

        private int GetColumnIndexByUniqueNameUnits(RadGrid grid, string uniquename)
        {
            try
            {
                foreach (GridColumn Gcol in grid.Columns)
                {
                    if (Gcol.UniqueName.ToLower().Trim() == uniquename.ToLower().Trim())
                    {
                        return grid.Columns.IndexOf(Gcol);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }

            return -1;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtGoodsReceiptNumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpReceiptDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["BillOfEntryNumber"] = txtBillOfEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierDocumentNumber"] = txtSupplierDocumentNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["FormID"] = cmbFormtoissue.SelectedValue;//AdDeD bY vIvEk
                if (dtpSupplierDocumentDate.SelectedDate == null)
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierDocumentDate"] = DBNull.Value;
                else
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierDocumentDate"] = dtpSupplierDocumentDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = cmbSupplierType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierID"] = hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplierDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierName"] = txtSupplierName.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierBranchID"] = hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["BranchCode"] = txtBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Branch"] = txtBranch.Text.Trim();


                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"] = txtOtherGroupTCDDescription.Text.Trim();


                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, pnlTCDAmount);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["StockTaxAmt"] = txtStockTaxAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStockTaxAmt.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GSTAmount"] = txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemDiscountAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSuspenseAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"] = hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                if (txtReversalDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text);
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = cmbReferenceDocType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocID"] = hdfRefDocID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = hdfRefDocReferenceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocTransactionNumber"] = txtRefDocNo.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text);



                if (txtRefDocDate.SelectedDate == null)
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocDate"] = DBNull.Value;
                else
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["RefDocDate"] = txtRefDocDate.SelectedDate;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierOrderInvoice"] = chkSupplierOrderInvoice.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SupplierInvNo"] = txtSupplierinvno.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["NumberingSystemsoiID"] = cmbNumberingSystemsoi.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["SOITransactionNo"] = lnkbtnSOITransactionNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["FormID"] = cmbFormtoissue.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["IsRCMinvoice"] = chkIsRCMinvoice.Checked;

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TGoodsReceipt_DataSet"] = Sql_MyDataSet;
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                lblStatusSet.Text = "";
                lnkbtnPrintBarcode.Enabled = false;
                lnkbtnPrevious_Top.Enabled = false;
                btnAssociatedInfo.Visible = false;
                btnAssociatedInfo_Top.Visible = false;
                btnUpdateRate.Visible = false;
                btnUpdateRate_Top.Visible = false;
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                btnShowBarcodeDetail_Top.Visible = false;
                btnShowBarcodeDetail.Visible = false;
                btnupdateLOTNumber_Top.Visible = false;
                btnupdateLOTNumber.Visible = false;
                btnInspectionReport.Visible = false;
                btnInspectionReport_Top.Visible = false;
                lnkbtnPrintNewBarcode.Enabled = false;
                lnkbtnPrintNewBarcode_Top.Enabled = false;
                //*** Screen wise changes
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                ViewState["GoodsReceiptID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["ProperReference_GetDetail"] = true;
                ViewState["RefDocNo"] = "";
                ViewState["RefDocType"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";

                //hdfWarehouseID.Value = "";
                //txtWareHouseCode.Text = "";
                //txtWareHouse.Text = "";
                //hdfWarehouseCalendarStartingDate.Value = "";

                hdfPurchaseCategoryID.Value = "";
                txtPurchasecategorycode.Text = "";
                txtPurchaseCategory.Text = "";
                txtBillOfEntryNumber.Text = "";
                txtGateEntryNo.Text = "";
                txtGateEntryDate.Text = "";
                txtGoodsReceiptNumber.Text = "";
                txtNumberingSystemDescription.Text = "";
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbReferenceDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtRemark.Text = "";
                txtRefDocNo.Text = "";
                txtReferenceEntryNumber.Text = "";
                chkSupplierOrderInvoice.Checked = false;
                txtSupplierCode.Text = "";
                txtSupplierinvno.Text = "";
                cmbNumberingSystemsoi.SelectedValue = "0";
                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTermDescription.Text = "";
                chkIsRCMinvoice.Checked = false;
                cmbNumberingSystemsoi.Enabled = false;
                lnkbtnSOITransactionNo.Text = "";
                lblNumberingSystemsoi.Font.Bold = false;
                lblSupplierinvno.Font.Bold = false;
                txtSupplierinvno.Enabled = false;
                lblSOITransactionNo.Font.Bold = false;
                txtSupplierDescription.Text = "";
                txtSupplierDocumentNumber.Text = "";
                cmbFormtoissue.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;//AdDeD bY vIvEk
                dtpFormIssueDate.SelectedDate = null;
                txtFormSerialNo.Text = "";


                dtpEntryDate.SelectedDate = null;
                dtpReceiptDate.SelectedDate = null;
                dtpSupplierDocumentDate.SelectedDate = null;
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                hdfSupplierBranchID.Value = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocDate.SelectedDate = null;
                cmbCurrency.SelectedValue = "";
                txtExchangeRate.Text = "";
                cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";
                hdfOtherGroupTCDID.Value = "";
                txtOtherGroupTCDCode.Text = "";
                txtOtherGroupTCDDescription.Text = "";
                hdfGateEntryID.Value = "";
                hdfGateEntryReferenceID.Value = "";
                hdfOtherGroupTCDAmount.Value = "";
                ViewState["ItemLevelTCDAmount"] = null;
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                txtSupplierName.Text = "";
                btnCalculateTCD.Enabled = false;
                txtRefDocNo.Attributes.Remove("onkeydown");
                ViewState["RowIndex"] = 0;
                ViewState["ModuleDetailID"] = 0;
                ViewState["ItemBatchLevelID"] = 0;
                ViewState["ItemLotNumberingID"] = 0;
                ViewState["GoodsReceipt_Detail_SerialNo"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_LotNumber"] = true;
                ViewState["Set_Edit_Delete_Column_Inspection"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["Enable_Edit_Delete_Column"] = false;
                ViewState["Item_Deleted"] = false;
                ViewState["Search_From_TextChange"] = false;
                ViewState["DataSearchedFromReference"] = false;

                ViewState["ConfirmationPostBack_OU"] = false;
                ViewState["ConfirmationPostBack_WH"] = false;
                ViewState["ConfirmationPostBack_Company"] = false;
                ViewState["ConfirmationPostBack_RefDocType"] = false;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                ViewState["ConfirmationPostBack_btnGetDetail"] = false;
                ViewState["ConfirmationPostBack_OtherTCD"] = false;
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtStockTaxAmt.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtGSTAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtNetAmount.Text = "";
                txtNetAmountIncludingOH.Text = "";
                cmbNumberingSystem.Enabled = true;
                txtNumberingSystemDescription.Text = "";



                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lnkbtnOtherTCD.Enabled = false;
                lnkbtnOtherTCD.Attributes.Remove("onclick");
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                txtReversalDate.Text = "";
                txtReversalNumber.Text = "";
                txtReversalRemark.Text = "";
                //Reversal_Information_Related();

                //Set_Calendar_Property(dtpReceiptDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpSupplierDocumentDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

                //Set_Supplier_Info(true);
                Set_Control_Value_AsPerLoginRoleType();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    Set_Control_Value_AsPerLoginRoleType();
                    //cmbNumberingSystem.SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual).ToString();
                }
                //Set_Numbering_System_ViewState();

                BL_Common.Grid_Common_Function.Clear_Grid(grdReferenceDocItemDetails);

                SetReferentialControls(true);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["MM_TGoodsReceipt_DataAdapter"] = null;
                ViewState["MM_TGoodsReceipt_DataSet"] = null;

                (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                // (ViewState["MM_TGoodsReceipt_Detail_LotNumber_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdReferenceDocItemDetails.DataSource = (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0];
                grdReferenceDocItemDetails.DataBind();
                // grdLotDetails.DataSource = (ViewState["MM_TGoodsReceipt_Detail_LotNumber_DataSet"] as DataSet).Tables[0];
                //  grdLotDetails.DataBind();

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, true, (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet));
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] = null;
                Session[BL_Common.Common.Const_MM_Common_StorageSectionWiseInfo + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] = null;

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                }

                (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).AcceptChanges();
                grdGoodsReceipt_TCD.DataSource = (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet);
                grdGoodsReceipt_TCD.DataBind();
                lblTotalTaxAndChragesAmount.Text = "";
                lblExtTCDDiscountAmount.Text = "";
                lblExtTCDAmount.Text = "";

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["GoodsReceiptID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt + "," + 0 + ")");

                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varGoodsReceiptNo = Regex.Replace(regEx.Replace(txtGoodsReceiptNumber.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocuments.Enabled = true;
                lnkbtnUploadDocuments.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["GoodsReceiptID"]) + " ,'" + Server.UrlEncode(varGoodsReceiptNo).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "')");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");

                lnkbtnUploadDocuments.Enabled = false;
                lnkbtnUploadDocuments.Attributes.Remove("Onclick");
            }
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) + ",'" + ViewState["GoodsReceiptID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) + ",'" + ViewState["GoodsReceiptID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            //byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            ////if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            //}

            //Page page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) + ",'" + ViewState["GoodsReceiptID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSituationID + ")", true);
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtGoodsReceiptNumber, txtGoodsReceiptNumber.ID, imgbtnGoodsReceipt.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry, txtGateEntryNo, txtGateEntryNo.ID, imgbtnGageEntryNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode, txtOtherGroupTCDCode.ID, imgbtnOtherGroupTCD.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtBranchCode, txtBranchCode.ID, imgbtnBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.Ten, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt_Reversal));

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystemDescription, txtNumberingSystemDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt);

        }

        protected void Page_Load(object sender, EventArgs e)
        {

            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt);
                    ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, hlnkHelp);
                    // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTGoodsReceipt);

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["GoodsReceiptID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["RowIndex"] = 0;
                    ViewState["ModuleDetailID"] = 0;
                    ViewState["ItemBatchLevelID"] = 0;
                    ViewState["ItemLotNumberingID"] = 0;
                    ViewState["GoodsReceipt_Detail_SerialNo"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_Delete_Column_LotNumber"] = true;
                    ViewState["Set_Edit_Delete_Column_Inspection"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Enable_Edit_Delete_Column"] = false;
                    ViewState["Item_Deleted"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["DataSearchedFromReference"] = false;
                    ViewState["ProperReference_GetDetail"] = true;
                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["ConfirmationPostBack_WH"] = false;
                    ViewState["ConfirmationPostBack_Company"] = false;
                    ViewState["ConfirmationPostBack_RefDocType"] = false;
                    ViewState["ConfirmationPostBack_RefDocNo"] = false;
                    ViewState["ConfirmationPostBack_btnGetDetail"] = false;
                    ViewState["ConfirmationPostBack_OtherTCD"] = false;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["Set_Edit_grdAssetDetails"] = false;

                    ViewState["Set_Edit_ShowBarcodeDetail"] = false;
                    ViewState["Set_Edit_grdUpdatelotnumber"] = false;
                    trSupName.Visible = false;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdUpdatelotnumber);


                    ViewState["LotNumber_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["LotNumber_Dataset_MySQLDataSet_org"] = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Copy();
                    grdUpdatelotnumber.DataSource = ViewState["LotNumber_Dataset_MySQLDataSet"];
                    grdUpdatelotnumber.DataBind();

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Control_Value_AsPerLoginRoleType();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 0, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, true, (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet));
                    Set_Grid_Value_From_DataSet_Invoice_TCD_New(true, 0, 0, 0);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReferenceDocItemDetails, null);
                    Set_Operation_Button();
                    ActivateRelatedButtons();
                    //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
                    if (Convert.ToBoolean((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        btnExportToExcel.Visible = false;
                    }
                    else
                    {
                        btnExportToExcel.Visible = true;
                    }//end
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Remark1].Visible = true;
                        grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Item1].Visible = true;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    }
                    else
                    {
                        grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Remark1].Visible = false;
                        grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Item1].Visible = false;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                    }
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtGoodsReceiptNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    if (chkSupplierOrderInvoice.Checked == true && hdfOrganizationUnitID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemsoi, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    }

                    if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                    {
                        btnUpdateRate.Visible = true;
                        btnUpdateRate_Top.Visible = true;
                    }
                    else
                    {
                        btnUpdateRate.Visible = false;
                        btnUpdateRate_Top.Visible = false;
                    }
                    if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize ||
                        Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Closed ||
                        Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse ||
                        Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse_Process ||
                        Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Process)
                    {
                        btnAccountEffect.Visible = true;
                        btnAccountEffect_Top.Visible = true;
                        btnShowBarcodeDetail_Top.Visible = true;
                        btnShowBarcodeDetail.Visible = true;
                        btnInspectionReport.Visible = true;
                        btnInspectionReport_Top.Visible = true;
                    }
                    else
                    {
                        btnAccountEffect.Visible = false;
                        btnAccountEffect_Top.Visible = false;
                        btnShowBarcodeDetail_Top.Visible = false;
                        btnShowBarcodeDetail.Visible = false;
                        btnInspectionReport.Visible = false;
                        btnInspectionReport_Top.Visible = false;
                    }
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement.Dispose(); ;
                }
            }
        }

        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);

            hdfPayTermID.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTermDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfPayTermID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            }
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
                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystemDescription.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    if (chkSupplierOrderInvoice.Checked == true)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemsoi, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    }

                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    cmbNumberingSystemsoi.Items.Clear();
                    txtNumberingSystemDescription.Text = "";
                }
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtOrganizationUnitCode.Attributes.Remove("onkeydown");
            }
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpReceiptDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbReferenceDocType.SelectedValue = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder));
            chkSupplierOrderInvoice.Checked = true;
            //Set_Calendar_Property(dtpReceiptDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            if (chkSupplierOrderInvoice.Checked == true)
            {
                cmbNumberingSystemsoi.Enabled = true;
                lblNumberingSystemsoi.Font.Bold = true;
                lblSupplierinvno.Font.Bold = true;
                txtSupplierinvno.Enabled = true;
                lblSOITransactionNo.Font.Bold = true;
            }
            set_ReferenceDocumentLinkWIndow(false);
            //Reversal_Information_Related();
            ViewState["RefDocType"] = cmbReferenceDocType.SelectedValue;
            ViewState["StatusID"] = cmbStatus.SelectedValue;
        }

        #region Operation butons....

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    objWS_General = new WS_DentaSoft.WS_General();
                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                        //if (CheckForSupplierIsMandatory(SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        //{
                        Save();
                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            if (ViewState["ItemLevelTCDAmount"] != null)
                            {
                                hdfOtherGroupTCDAmount.Value = ViewState["ItemLevelTCDAmount"].ToString();
                            }
                            int varGoodsReceiptID = 0;
                            int varrGoodsReceiptReferenceID = 0;
                            int varError_Number = 0;
                            string varGoodReceiptTransactionNumber = "";
                            btnCalculateTCD_Click(sender, e);
                            //switch (Convert.ToByte(cmbStatus.SelectedValue))
                            //{
                            //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            //{
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    imgbtnGoodsReceipt_Click(sender, e);
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varGoodReceiptTransactionNumber, out varGoodsReceiptID, out varrGoodsReceiptReferenceID);
                            }
                            //}
                            //break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            //    {
                            //        if ((bool)ViewState["ScreenInEditMode"] == true)
                            //        {
                            //            varError_Number = Update_Record(true);
                            //            if (varError_Number == 0)
                            //            {
                            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                            //            }
                            //            else
                            //            {
                            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            //            }
                            //        }
                            //    }
                            //    break;


                            //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            //    {
                            //        Update_Record_Status();
                            //    }
                            //    break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            //    {
                            //        Reverse_Record(sender);
                            //    }
                            //    break;
                            //}
                        }
                        //}
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    //objWS_MaterialManagement.Dispose();
                }
            }
        }
        protected bool Save()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == 2 &&
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0 &&
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) !=
                    objLogin_Information.LoginOrganizationUnitID &&
                    BL_Common.Common.const_CheckSession == true)
            {
                ajxmngr.Alert("It seems that you are using Labguru in Multiple Tabs which is not allowed on this page.Kindly re-start Labguru in Single Tab only and proceed.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return false;
            }
            return false;
        }


        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out string varGoodReceiptTransactionNumber, out int varGoodsReceiptID, out int varrGoodsReceiptReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            varGoodsReceiptID = 0;
            varrGoodsReceiptReferenceID = 0;
            varGoodReceiptTransactionNumber = "";
            int varError_Number = 0;

            try
            {
                short varReferenceSoftwareSubcomponentid = 0;
                if (Convert.ToInt32(hdfGateEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGateEntryID.Value) != 0)
                {
                    varReferenceSoftwareSubcomponentid = (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry;
                    hdfRefDocID.Value = hdfGateEntryID.Value;
                    hdfRefDocReferenceID.Value = hdfGateEntryReferenceID.Value;
                }
                else
                {
                    varReferenceSoftwareSubcomponentid = Convert.ToInt16(cmbReferenceDocType.SelectedValue);
                }

                varError_Number = objWS_MaterialManagement.MM_TGoodsReceipt_Insert(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                    Convert.ToInt32(objLogin_Information.LoginCompanyID),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    1, Convert.ToInt32(cmbNumberingSystem.SelectedValue),
                    txtGoodsReceiptNumber.Text.Trim(), Convert.ToDateTime(dtpReceiptDate.SelectedDate),
                    txtSupplierDocumentNumber.Text.Trim(),
                    dtpSupplierDocumentDate.SelectedDate == null ? Convert.ToDateTime(objLogin_Information.NullDate) : Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate),
                    txtBillOfEntryNumber.Text.Trim(), txtReferenceEntryNumber.Text.Trim(),
                    Convert.ToDateTime(dtpEntryDate.SelectedDate),
                    Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                    Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                    txtSupplierName.Text.Trim(),
                    "", objLogin_Information.NullDate, Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text.Trim()),
                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                    Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                    Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                    Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                    Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text)),
                    Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, hdfOtherGroupTCDAmount.Value)),
                    varReferenceSoftwareSubcomponentid,
                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                    Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                txtRemark.Text.Trim(), "", (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
                (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet),
                (ViewState["MM_TGoodsReceipt_Detail_LotNumber_DataSet"] as DataSet),
                ((Session[BL_Common.Common.Const_MM_Common_StorageSectionWiseInfo + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_MM_Common_StorageSectionWiseInfo + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet)),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet).Copy()),
                (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet),
                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet).Copy(),
                chkSupplierOrderInvoice.Checked, Convert.ToInt32(cmbNumberingSystemsoi.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemsoi.SelectedValue), txtSupplierinvno.Text,
                Convert.ToByte(cmbFormtoissue.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoissue.SelectedValue),//AdDeD bY vIvEk
                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet).Copy()),
                out varGoodReceiptTransactionNumber, out varGoodsReceiptID, out varrGoodsReceiptReferenceID, Convert.ToDecimal(txtStockTaxAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockTaxAmt.Text)), chkIsRCMinvoice.Checked
                 , Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGSTAmount.Text)));

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["GoodsReceiptNumber"] = varGoodReceiptTransactionNumber;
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
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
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
                objWS_MaterialManagement.Dispose();
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TGoodsReceipt_Update(
                BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 1,
                Convert.ToInt32((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GoodsReceiptID"].ToString()),
                Convert.ToInt32((ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                txtGoodsReceiptNumber.Text.Trim(), Convert.ToDateTime(dtpReceiptDate.SelectedDate),
                txtSupplierDocumentNumber.Text.Trim(),
                dtpSupplierDocumentDate.SelectedDate == null ? Convert.ToDateTime(objLogin_Information.NullDate) : Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate),
                txtBillOfEntryNumber.Text.Trim(), txtReferenceEntryNumber.Text.Trim(),
                Convert.ToDateTime(dtpEntryDate.SelectedDate),
                Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                txtSupplierName.Text.Trim(),
                Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim()),
                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text)),
                Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, hdfOtherGroupTCDAmount.Value)),
                Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue),
                Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                txtRemark.Text.Trim(), chkSupplierOrderInvoice.Checked, txtSupplierinvno.Text, Convert.ToInt32(cmbNumberingSystemsoi.SelectedValue == "0" ? "0" : cmbNumberingSystemsoi.SelectedValue), Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["SOIReferenceID"]), (bool)ViewState["AutomaticNumberingSystem"], (bool)ViewState["RecordToBeDeleted"], varFromAuthorized,
                (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet), (ViewState["MM_TGoodsReceipt_Detail_LotNumber_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_MM_Common_StorageSectionWiseInfo + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_MM_Common_StorageSectionWiseInfo + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet)), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet).Copy()),
                (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet),
                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet).Copy(),
                Convert.ToByte(cmbFormtoissue.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoissue.SelectedValue),
                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet).Copy())
                , Convert.ToDecimal(txtStockTaxAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockTaxAmt.Text)), chkIsRCMinvoice.Checked
                , Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGSTAmount.Text)));

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //ViewState["FromAuthorized"] = varFromAuthorized;
                    //ViewState["GoodsReceiptNumber"] = txtGoodsReceiptNumber.Text;
                    //ViewState["ConfirmationPostBack_Save"] = true;
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Control_Value_From_DataSet();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                    //}
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                    }

                    Set_Operation_Button();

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
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
            return varError_Number;
        }

        #endregion

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt_Reversal, 0, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(objLogin_Information.ServerDate.Date), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] as DataSet)));

            if (varError_Number == 0)
            {
                //Added by Sudhir for Reverse Recode on GoodsReceipt Supplier Invoice Order
                if (chkSupplierOrderInvoice.Checked == true)
                {
                    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierOrderInvoice_Reversal, 0, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["SOIReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(objLogin_Information.ServerDate.Date), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet)));
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + " " + varOutputReversalTransactionNumber;
                cmbStatus.SelectedValue = (Convert.ToByte((BL_Common.Common.Enum_Common_Status.Reverse))).ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;

                ((DataSet)ViewState["MM_TGoodsReceipt_DataSet"]).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)ViewState["MM_TGoodsReceipt_DataSet"]).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                //((DataSet)ViewState["MM_TGoodsReceipt_DataSet"]).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = txtReversalDate.Text;
                ((DataSet)ViewState["MM_TGoodsReceipt_DataSet"]).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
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

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_PrintBarcode.rpt"));
            //if (objWS_Report.Goods_Reciepts(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 
            //    Convert.ToInt32(ViewState["GoodsReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), 
            //    (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet), 
            //    (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, 
            //    Convert.ToInt32(ViewState["GoodsReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), 
            //    Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value), 
            //    Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate == null ? objLogin_Information.NullDate : dtpSupplierDocumentDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //    return;
            //}


            if (objWS_Report.MM_TCommon_BacodePrint(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                Convert.ToInt32(ViewState["GoodsReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceiptID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                if ((bool)ViewState["Search_From_TextChange"] == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TGoodsReceipt_Search(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                        objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0,
                        objLogin_Information.LoginReferenceID, 0, 0,
                        txtGoodsReceiptNumber.Text.Trim(), objLogin_Information.NullDate, "",
                        objLogin_Information.NullDate, "", "", objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, 0, 0,
                        0, 0, 0, 0, 0, "", "", "", "", 0, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TGoodsReceipt_Search(
                        BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                        objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0,
                        objLogin_Information.LoginReferenceID, 0,
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtGoodsReceiptNumber.Text.Trim(),
                        Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpReceiptDate.SelectedDate)),
                        txtSupplierDocumentNumber.Text.Trim(),
                        Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate)),
                        txtBillOfEntryNumber.Text.Trim(), txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)),
                        txtReversalNumber.Text.Trim(), Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                        Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                        Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                        txtSupplierName.Text.Trim(),
                        txtRefDocNo.Text.Trim(), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(),
                        Convert.ToByte(cmbFormtoissue.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoissue.SelectedValue),//AdDeD bY vIvEk
                        out SQL_MyDataAdapter, out Sql_MyDataSet);
                }
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    ViewState["MM_TGoodsReceipt_DataSet"] = Sql_MyDataSet;
                    Session["MM_TGoodsReceipt_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //        objWS_General = new WS_DentaSoft.WS_General();
        //        if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

        //            // if (CheckForSupplierIsMandatory(SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            //{
        //            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {
        //                if (ViewState["ItemLevelTCDAmount"] != null)
        //                {
        //                    hdfOtherGroupTCDAmount.Value = ViewState["ItemLevelTCDAmount"].ToString();
        //                }
        //                int varError_Number = 0;
        //                int varGoodsReceiptID = 0;
        //                int varGoodsReceiptReferenceID = 0;
        //                string varGoodReceiptTransactionNumber = "";
        //                btnCalculateTCD_Click(sender, e);
        //                switch (Convert.ToByte(cmbStatus.SelectedValue))
        //                {
        //                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                        if ((bool)ViewState["ScreenInEditMode"] == true)
        //                        {
        //                            varError_Number = Update_Record(true);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //                            }
        //                        }
        //                        else
        //                        {
        //                            varError_Number = Insert_Record(false, true, out varGoodReceiptTransactionNumber, out varGoodsReceiptID, out varGoodsReceiptReferenceID);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varGoodReceiptTransactionNumber;
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
        //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //                            }
        //                        }
        //                        break;
        //                }
        //            }
        //            // }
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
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
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                if (Delete_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    try
                    {
                        Sql_MyDataSet = (DataSet)ViewState["MM_TGoodsReceipt_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows.Count;

                        int varDeletedGoodsReceiptID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["GoodsReceiptID"]; ;
                        int varReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"]; ;


                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_TGoodsReceipt_Delete(varDeletedGoodsReceiptID, varReferenceID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["MM_TGoodsReceipt_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.

                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                }
                                else
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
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
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_MaterialManagement.Dispose();
                        Sql_MyDataSet = null;
                    }
                    //}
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TGoodsReceipt_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TGoodsReceipt_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows.Count)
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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion

        //#region Update_Record_Status

        //protected void Update_Record_Status()
        //{
        //    try
        //    {
        //        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, Convert.ToInt32(ViewState["GoodsReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(cmbStatus.SelectedValue), 0, false, 0, null, null) == 0)
        //        {
        //            Set_Operation_Button();
        //            ViewState["StatusID"] = cmbStatus.SelectedValue;
        //            ((DataSet)ViewState["MM_TGoodsReceipt_DataSet"]).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //            Set_Control_Value_From_DataSet();
        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //    }
        //    finally
        //    {

        //    }

        //}

        //#endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows[pvarDataSet_RowCounter].Delete();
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

        #region navigation button events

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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_TGoodsReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceipt].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region Grid Events....

        protected void ReferenceDocItemDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdReferenceDocItemDetails.DataSource = (DataSet)ViewState["MM_TGoodsReceipt_Detail_Dataset"];
            }
        }

        protected void grdReferenceDocItemDetails_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdReferenceDocItemDetails.Items.Count; i++)
                {
                    //grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_SerialNo].Text = Convert.ToString((grdReferenceDocItemDetails.CurrentPageIndex * grdReferenceDocItemDetails.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdReferenceDocItemDetails, (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail], pconst_grdReferenceDocItemDetails_Edit, pconst_grdReferenceDocItemDetails_Delete, i);
                    for (int j = 0; j < (grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_MfgDate].Controls.Count); j++)
                    {
                        if ((grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_MfgDate].Controls[j] is TextBox))
                        {
                            if ((grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_MfgDate].Controls[j] as TextBox).Text != "")
                            {
                                (grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_MfgDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_MfgDate].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                    for (int j = 0; j < (grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_ExpiryDate].Controls.Count); j++)
                    {
                        if ((grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_ExpiryDate].Controls[j] is TextBox))
                        {
                            if ((grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_ExpiryDate].Controls[j] as TextBox).Text != "")
                            {
                                (grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_ExpiryDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdReferenceDocItemDetails.Items[i][pconst_grdReferenceDocItemDetails_ExpiryDate].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdReferenceDocItemDetails, pconst_grdReferenceDocItemDetails_SerialNo, pconst_grdReferenceDocItemDetails_ReceivedUnits, pconst_grdReferenceDocItemDetails_Rate, pconst_grdReferenceDocItemDetails_Amount, pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate, pconst_grdReferenceDocItemDetails_RejectedUnits, pconst_grdReferenceDocItemDetails_CreationDate, pconst_grdReferenceDocItemDetails_ModificationDate);
        }

        protected void grdReferenceDocItemDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdReferenceDocItemDetails.DataSource = (DataSet)ViewState["MM_TGoodsReceipt_Detail_Dataset"];
            }
        }

        protected void grdReferenceDocItemDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReferenceDocItemDetails, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdReferenceDocItemDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdReferenceDocItemDetails_Rate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Enabled = false;
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdReferenceDocItemDetails_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdReferenceDocItemDetails_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdReferenceDocItemDetails_RejectedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdReferenceDocItemDetails_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdReferenceDocItemDetails_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdReferenceDocItemDetails_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdReferenceDocItemDetails_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdReferenceDocItemDetails_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdReferenceDocItemDetails_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdReferenceDocItemDetails_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdReferenceDocItemDetails_SerialNo].Controls[0] as TextBox).Text = (grdReferenceDocItemDetails.Items.Count + 1).ToString();



                if (Convert.ToByte((item[pconst_grdReferenceDocItemDetails_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockSubTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockSubTypeID.Remove(pconst_grdReferenceDocItemDetails_StockSubTypeID.IndexOf("#"));
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockTypeID.Remove(pconst_grdReferenceDocItemDetails_StockTypeID.IndexOf("#"));

                    (item[pconst_grdReferenceDocItemDetails_StockTypeID.Remove(pconst_grdReferenceDocItemDetails_StockTypeID.Length - 1)].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdReferenceDocItemDetails_StockSubTypeID.Remove(pconst_grdReferenceDocItemDetails_StockSubTypeID.Length - 1)].Controls[0] as RadComboBox).Enabled = false;

                }
                else
                {
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockSubTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockSubTypeID;
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockTypeID;

                    (item[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).Enabled = true;

                    if (((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    }
                }
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReferenceDocItemDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate].Controls[0] as TextBox), (item[pconst_grdReferenceDocItemDetails_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReferenceDocItemDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate].Controls[0] as TextBox), (item[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));

                    }
                    //else
                    // {

                    //     if ((grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID].UniqueName.Contains("#")) == true)
                    //     {
                    //         BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReferenceDocItemDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdReferenceDocItemDetails_StockTypeID.Remove(pconst_grdReferenceDocItemDetails_StockTypeID.Length-1)].Controls[0] as RadComboBox), (item[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));
                    //     }
                    //     else
                    //     {
                    //         BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReferenceDocItemDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox), (item[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));

                    //     }

                    //}
                }
                else
                {
                    (item[pconst_grdReferenceDocItemDetails_UOM].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).ReadOnly = true;

                    (item[pconst_grdReferenceDocItemDetails_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReferenceDocItemDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate].Controls[0] as TextBox), (item[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));
                }

                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Closed)
                {
                    (item[pconst_grdReferenceDocItemDetails_Rate].Controls[0] as TextBox).Enabled = true;
                    //(item[pconst_grdReferenceDocItemDetails_Amount].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox).Enabled = false;
                    //(item[pconst_grdReferenceDocItemDetails_LotNumber].Controls[0] as LinkButton).Enabled = false;
                    (item[pconst_grdReferenceDocItemDetails_LotNumber].FindControl("lnkbtnUpdateLotNumber") as LinkButton).Enabled = true;
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_LotNumber].Visible = true;
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_LotNumber].UniqueName = pconst_grdReferenceDocItemDetails_LotNumber.Remove(pconst_grdReferenceDocItemDetails_LotNumber.Length - 1);

                    (item[pconst_grdReferenceDocItemDetails_Inspection].FindControl("lnkbtnInspection") as LinkButton).Enabled = true;
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Inspection].Visible = true;
                }
                else
                {
                    (item[pconst_grdReferenceDocItemDetails_LotNumber].FindControl("lnkbtnUpdateLotNumber") as LinkButton).Enabled = false;
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Inspection].Visible = false;

                    (item[pconst_grdReferenceDocItemDetails_Inspection].FindControl("lnkbtnInspection") as LinkButton).Enabled = false;
                    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Inspection].Visible = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdReferenceDocItemDetails, pconst_grdReferenceDocItemDetails_SerialNo, pconst_grdReferenceDocItemDetails_ReceivedUnits, pconst_grdReferenceDocItemDetails_Rate, pconst_grdReferenceDocItemDetails_Amount, pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate, pconst_grdReferenceDocItemDetails_RejectedUnits, pconst_grdReferenceDocItemDetails_CreationDate, pconst_grdReferenceDocItemDetails_ModificationDate);

                if (objLogin_Information.AllowChangePurchaseRate)
                {
                    (item[pconst_grdReferenceDocItemDetails_Rate].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdReferenceDocItemDetails_Rate].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdReferenceDocItemDetails_Rate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                (item[pconst_grdReferenceDocItemDetails_IGSTRate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_IGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdReferenceDocItemDetails_IGSTAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_IGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdReferenceDocItemDetails_CGSTRate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_CGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdReferenceDocItemDetails_CGSTAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_CGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdReferenceDocItemDetails_SGSTRate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_SGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdReferenceDocItemDetails_SGSTAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_SGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            }
            if (e.Item is GridCommandItem)
            {
                // BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero); 
                hdfFixedColumnText1.Value = pconst_grdReferenceDocItemDetails_ItemCode + "," + pconst_grdReferenceDocItemDetails_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        private void ItemNature_Changed()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
            GridEditableItem item = (GridEditableItem)e1.Item;

            if (Convert.ToByte((item[pconst_grdReferenceDocItemDetails_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {

                grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockSubTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockSubTypeID;
                grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockTypeID;

                (item[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).Enabled = true;


                if ((item[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }

                if ((item[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                }
                BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdReferenceDocItemDetails_StockSubTypeID);



            }
            else if (Convert.ToByte((item[pconst_grdReferenceDocItemDetails_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockSubTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockSubTypeID.Remove(pconst_grdReferenceDocItemDetails_StockSubTypeID.IndexOf("#"));
                grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockTypeID.Remove(pconst_grdReferenceDocItemDetails_StockTypeID.IndexOf("#"));

                (item[pconst_grdReferenceDocItemDetails_StockTypeID.Remove(pconst_grdReferenceDocItemDetails_StockTypeID.Length - 1)].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_StockSubTypeID.Remove(pconst_grdReferenceDocItemDetails_StockSubTypeID.Length - 1)].Controls[0] as RadComboBox).Enabled = false;

            }
            else
            {
                grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockSubTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockSubTypeID;
                grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID].UniqueName = pconst_grdReferenceDocItemDetails_StockTypeID;

                (item[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;

            }
        }


        protected void grdReferenceDocItemDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                e.Canceled = true;
                return;
            }
            if (BL_Common.Form_Common_Method.Check_For_Grid_Operation_AllowedOrNot(e, Convert.ToByte(1), ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                e.Canceled = true;
                return;
            }
            hdfSearchComponent.Value = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                e.Canceled = true;
                return;

            }
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0], pconst_grdReferenceDocItemDetails_Edit, pconst_grdReferenceDocItemDetails_Delete, pconst_grdReferenceDocItemDetails_SerialNo);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TGoodsReceipt_Detail_Dataset"] = null;
                ViewState["MM_TGoodsReceipt_Detail_Dataset"] = (ViewState["MM_TGoodsReceipt_Detail_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.InitInsertCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (grdReferenceDocItemDetails.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
            #region sanjay sir ka code
            //if (hdfOrganizationUnitID.Value == "")
            //{
            //    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    e.Canceled = true;
            //    return;
            //}

            //if (
            //    (e.CommandName == RadGrid.PerformInsertCommandName)
            //    || (e.CommandName == RadGrid.UpdateCommandName)
            //    || (e.CommandName == RadGrid.DeleteCommandName)
            //   )
            //{
            //    Update_Single_Row_In_Dataset(e);
            //    if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
            //    {
            //        BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0], pconst_grdReferenceDocItemDetails_Edit, pconst_grdReferenceDocItemDetails_Delete, pconst_grdReferenceDocItemDetails_SerialNo);
            //    }
            //    ViewState["Set_Edit_Delete_Column_LotNumber"] = true;

            //    if (e.Canceled == true)
            //    {
            //        return;
            //    }

            //    if (e.CommandName == RadGrid.DeleteCommandName)
            //    {
            //        ViewState["ModuleDetailID"] = grdReferenceDocItemDetails.Items[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_GoodsReceiptDetailID].Text;
            //        if (ViewState["ModuleDetailID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //        {
            //            ViewState["GoodsReceipt_Detail_SerialNo"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        }
            //        else
            //        {
            //            ViewState["GoodsReceipt_Detail_SerialNo"] = grdReferenceDocItemDetails.Items[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_SerialNo].Text;
            //        }
            //        MarkUnmarkDeleteForGrids();
            //        ViewState["Set_Edit_Delete_Column_LotNumber"] = true;
            //        //grdLotDetails.Rebind();
            //        ViewState["Enable_Edit_Delete_Column"] = false;
            //    }
            //}
            //else if (e.CommandName == RadGrid.RebindGridCommandName)
            //{
            //    ViewState["MM_TGoodsReceipt_Detail_Dataset"] = null;
            //    ViewState["MM_TGoodsReceipt_Detail_Dataset"] = (ViewState["MM_TGoodsReceipt_Detail_Original"] as DataSet).Copy();
            //    ViewState["Set_Edit_Delete_Column_LotNumber"] = true;
            //}

            //if (
            //        (e.CommandName == RadGrid.EditCommandName)
            //        || (e.CommandName == RadGrid.CancelCommandName)
            //        || (e.CommandName == RadGrid.UpdateCommandName)
            //        || (e.CommandName == RadGrid.InitInsertCommandName)
            //        || (e.CommandName == RadGrid.PerformInsertCommandName)
            //        || (e.CommandName == RadGrid.DeleteCommandName)
            //    )
            //{
            //    ViewState["Set_Edit_Delete_Column"] = true;
            //    ViewState["Set_Edit_Delete_Column_LotNumber"] = true;

            //    if (e.CommandName == RadGrid.EditCommandName)
            //    {
            //        if (e.Item.OwnerTableView.IsItemInserted == true)
            //        {
            //            e.Canceled = true;
            //        }
            //        else
            //        {
            //            ViewState["ModuleDetailID"] = grdReferenceDocItemDetails.Items[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_GoodsReceiptDetailID].Text;
            //            if (ViewState["ModuleDetailID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //            {
            //                ViewState["GoodsReceipt_Detail_SerialNo"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //            }
            //            else
            //            {
            //                ViewState["GoodsReceipt_Detail_SerialNo"] = grdReferenceDocItemDetails.Items[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_SerialNo].Text;
            //            }

            //            ViewState["Enable_Edit_Delete_Column"] = true;
            //            // grdLotDetails.Rebind();
            //        }
            //    }


            //    if ((e.CommandName == RadGrid.UpdateCommandName) || (e.CommandName == RadGrid.PerformInsertCommandName) || (e.CommandName == RadGrid.CancelCommandName))
            //    {

            //        ViewState["ModuleDetailID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        ViewState["GoodsReceipt_Detail_SerialNo"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        ViewState["Enable_Edit_Delete_Column"] = true;
            //        //grdLotDetails.Rebind();
            //    }

            //    if (e.CommandName == RadGrid.InitInsertCommandName)
            //    {
            //        if ((grdReferenceDocItemDetails.EditItems.Count != 0) || (grdReferenceDocItemDetails.MasterTableView.IsItemInserted == true))
            //        {
            //            e.Canceled = true;
            //        }
            //        else
            //        {
            //            ViewState["ModuleDetailID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //            ViewState["GoodsReceipt_Detail_SerialNo"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //            ViewState["Enable_Edit_Delete_Column"] = true;
            //            //grdLotDetails.Rebind();
            //        }
            //    }
            //}

            //if ((e.CommandName == "RowClick"))
            //{
            //    if ((grdReferenceDocItemDetails.EditItems.Count == 0) && (grdReferenceDocItemDetails.MasterTableView.IsItemInserted == false))
            //    {
            //        ViewState["ModuleDetailID"] = grdReferenceDocItemDetails.Items[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_GoodsReceiptDetailID].Text;
            //        if (ViewState["ModuleDetailID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //        {
            //            ViewState["GoodsReceipt_Detail_SerialNo"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        }
            //        else
            //        {
            //            ViewState["GoodsReceipt_Detail_SerialNo"] = grdReferenceDocItemDetails.Items[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_SerialNo].Text;
            //        }
            //        ViewState["Set_Edit_Delete_Column_LotNumber"] = true;
            //        // grdLotDetails.Rebind();
            //    }
            //}
            #endregion
        }

        protected void grdReferenceDocItemDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdReferenceDocItemDetails_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    //Accepted:-
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    //Rejected:-
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtRejectedStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWarehouseCode_TextChanged);
                    // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtReasonUserDefine_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);
                }
                else
                {
                    //Accepted:-
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);
                    //Rejected:-
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtRejectedStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).TextChanged += new EventHandler(txtWarehouseCode_TextChanged);
                    //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_Warehouse.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_OrganizationUnit.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtReasonUserDefine_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReferenceDocItemDetails.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype);

                }

                if (grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_StockTypeID].UniqueName == pconst_grdReferenceDocItemDetails_StockTypeID)
                {
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);
                }
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Amount].Controls[0] as TextBox));

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOfGST(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Rate].Controls[0] as TextBox), null, ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Amount].Controls[0] as TextBox),
                 ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_IGSTRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_CGSTRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_SGSTRate].Controls[0] as TextBox),
                  ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_IGSTAmount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_CGSTAmount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_SGSTAmount].Controls[0] as TextBox));

            }
        }

        #endregion

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdReferenceDocItemDetails_ReceivedUnits)
                {
                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, varItemIndex, pconst_grdReferenceDocItemDetails_ReceivedUnits, false);
                }
                if (varColumnUniqueName == pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate)
                {
                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, varItemIndex, pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate, false);
                }
                if (varColumnUniqueName == pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID)
                {
                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString()); if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, varItemIndex, pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, varItemIndex, pconst_grdReferenceDocItemDetails_AcceptedStorageLocation, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdReferenceDocItemDetails_RejectedStorageLocationID)
                {
                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, varItemIndex, pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, varItemIndex, pconst_grdReferenceDocItemDetails_RejectedStorageLocation, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdReferenceDocItemDetails_StockTypeID)
                {
                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, varItemIndex, pconst_grdReferenceDocItemDetails_StockTypeID, false);
                }
                if (varColumnUniqueName == pconst_grdReferenceDocItemDetails_StockSubTypeID)
                {
                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdReferenceDocItemDetails, varItemIndex, pconst_grdReferenceDocItemDetails_StockSubTypeID, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TGoodsReceipt_Detail_Dataset"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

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
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdReferenceDocItemDetails_Delete] = false;
                                DataSet_Row[pconst_grdReferenceDocItemDetails_GoodsReceiptDetailID] = 0;
                                DataSet_Row[pconst_grdReferenceDocItemDetails_SerialNo] = grdReferenceDocItemDetails.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TGoodsReceipt_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdReferenceDocItemDetails_Edit] = true;
                                ViewState["MM_TGoodsReceipt_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TGoodsReceipt_Detail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_Delete].ToString()));
                    ViewState["Item_Deleted"] = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdReferenceDocItemDetails_Delete]);
                    ViewState["MM_TGoodsReceipt_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void Set_Supplier_Info(bool varenable)
        {
            cmbSupplierType.Enabled = varenable;
            if (varenable)
            {
                txtSupplierCode.ReadOnly = false;
                txtSupplierDescription.ReadOnly = false;
                txtSupplierName.ReadOnly = false;
            }
            else
            {
                txtSupplierCode.ReadOnly = true;
                txtSupplierDescription.ReadOnly = true;
                txtSupplierName.ReadOnly = true;
            }
        }
        #region TextChanged

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdReferenceDocItemDetails.Items.Count > 0 || grdReferenceDocItemDetails.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystemDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                if (chkSupplierOrderInvoice.Checked == true)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemsoi, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                }

            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystemsoi.Items.Clear();
                txtNumberingSystemDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNo.Text = "";
                txtRefDocDate.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNo.ID, (sender as Control).ID, true);
            }
            if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
            {
                cmbSupplierType.SelectedValue = "";
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                hdfSupplierBranchID.Value = "";
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";
                cmbCurrency.SelectedValue = "";
                txtExchangeRate.Text = "";

                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierCode.ID, (sender as Control).ID, true);
            }
            ViewState["ConfirmationPostBack_OU"] = false;

            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        protected void txtGoodsReceiptNumber_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtGoodsReceiptNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGoodsReceiptNumber.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    hdfGoodsReceiptNumber.Value = My_DataRow["ID"].ToString();
                    txtGoodsReceiptNumber.Text = My_DataRow["Transactionnumber"].ToString();
                    dtpReceiptDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
            }
        }

        protected void txtGateEntryNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry, txtGateEntryNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGateEntryNo.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfGateEntryID.Value = My_DataRow["ID"].ToString();
            hdfGateEntryReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtGateEntryNo.Text = My_DataRow["TransactionNumber"].ToString();
            if (hdfGateEntryID.Value != "")
            {
                txtGateEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                txtGateEntryDate.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGateEntryNo);
            }
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplierDescription.Text = My_DataRow["Description"].ToString();
            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            hdfSupplierBranchID.Value = My_DataRow["BranchID"].ToString();
            txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
            txtBranch.Text = My_DataRow["Branch"].ToString();

            if (hdfSupplierID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGateEntryNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }
        protected void txtBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), 0, txtBranchCode.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            hdfSupplierBranchID.Value = My_DataRow["ID"].ToString();
            txtBranchCode.Text = My_DataRow["Code"].ToString();
            txtBranch.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
            }

        }

        protected void txtOtherGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfOtherGroupTCDAmount.Value != "" && hdfOtherGroupTCDAmount.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OtherTCD"] = true;
                return;
            }
            DataRow My_DataRow;
            //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOtherGroupTCDCode.ID, out My_DataRow, 0, txtOtherGroupTCDCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);

            hdfOtherGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtOtherGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtOtherGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;
            if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                lnkbtnOtherTCD.Enabled = true;
                lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) + "," + Convert.ToInt32(ViewState["GoodsReceiptID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpReceiptDate.SelectedDate + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
            }
            else
            {
                ViewState["ItemLevelTCDAmount"] = null;
                hdfOtherGroupTCDAmount.Value = "";
                lnkbtnOtherTCD.Enabled = false;
                lnkbtnOtherTCD.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }

        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow);

            txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
        }

        protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && grdReferenceDocItemDetails.Items.Count > 0 || grdReferenceDocItemDetails.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocNo"] = true;
                return;
            }
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                txtRefDocNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            if (cmbReferenceDocType.SelectedValue != "" && cmbReferenceDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow;
                if (cmbReferenceDocType.SelectedValue == Convert.ToString(Convert.ToUInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                    BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]),
                    txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    0, 0, objLogin_Information.LoginReferenceID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.None);
                }
                else if (cmbReferenceDocType.SelectedValue == Convert.ToString(Convert.ToUInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                }
                else
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                }
                ViewState["ProperReference_GetDetail"] = false;
                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() == "")
                {
                    ViewState["RefDocNo"] = txtRefDocNo.Text;
                    txtRefDocDate.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    txtRefDocDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                ViewState["RefDocNo"] = txtRefDocNo.Text;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                ViewState["ImageButtonClicked"] = false;
                //cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                //txtExchangeRate.Text = My_DataRow["ExchangeRate"].ToString();

                //    if (hdfRefDocID.Value != "")
                //    {
                //        SetRelatedInfo();
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //    }
                //    else
                //    {
                //        cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //        hdfRefDocID.Value = "";
                //        hdfRefDocReferenceID.Value = "";
                //        txtRefDocNo.Text = "";
                //        txtRefDocDate.Text = "";
                //        cmbCurrency.SelectedValue = "";
                //        txtExchangeRate.Text = "";
                //        hdfSupplierID.Value = "";
                //        txtSupplierCode.Text = "";
                //        txtSupplierDescription.Text = "";
                //        txtBranchCode.Text = "";
                //        txtBranch.Text = "";
                //        hdfSupplierBranchID.Value = "";
                //        txtGroupTCDCode.Text = "";
                //        txtGroupTCDDescription.Text = "";
                //        hdfGroupTCDID.Value = "";
                //        txtGateEntryDate.Text = "";
                //        hdfGateEntryID.Value = "";
                //        hdfGateEntryReferenceID.Value = "";
                //        txtGrossAmount.Text = "";
                //        txtTCDAmount.Text = "";
                //        txtTotalItemTCDAmount.Text = "";
                //        txtAdjustmentAmount.Text = "";
                //        txtTotalItemDiscountAmount.Text = "";
                //        txtSuspenseAmount.Text = "";
                //        txtDiscountAmount.Text = "";
                //        txtNetAmount.Text = "";
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                //    }
                //}
                //else
                //{
                //    cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //    hdfRefDocID.Value = "";
                //    hdfRefDocReferenceID.Value = "";
                //    txtRefDocNo.Text = "";
                //    txtRefDocDate.Text = "";
                //    cmbCurrency.SelectedValue = "";
                //    txtExchangeRate.Text = "";
                //    hdfSupplierID.Value = "";
                //    txtSupplierCode.Text = "";
                //    txtSupplierDescription.Text = "";
                //    txtBranchCode.Text = "";
                //    txtBranch.Text = "";
                //    hdfSupplierBranchID.Value = "";
                //    txtGroupTCDCode.Text = "";
                //    txtGroupTCDDescription.Text = "";
                //    hdfGroupTCDID.Value = "";
                //    txtGateEntryDate.Text = "";
                //    hdfGateEntryID.Value = "";
                //    hdfGateEntryReferenceID.Value = "";
                //    txtGrossAmount.Text = "";
                //    txtTCDAmount.Text = "";
                //    txtTotalItemTCDAmount.Text = "";
                //    txtAdjustmentAmount.Text = "";
                //    txtTotalItemDiscountAmount.Text = "";
                //    txtSuspenseAmount.Text = "";
                //    txtDiscountAmount.Text = "";
                //    txtNetAmount.Text = "";
                //}
            }
            else
            {

                ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
            }
        }

        private void SetRelatedInfo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (cmbReferenceDocType.SelectedValue == Convert.ToString(Convert.ToUInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Two);
                hdfSupplierBranchID.Value = My_DataRow["BranchID"].ToString();
                txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtBranch.Text = My_DataRow["Branch"].ToString();
                txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
                hdfPurchaseCategoryID.Value = My_DataRow["PurchaseCategoryID"].ToString();
                txtPurchasecategorycode.Text = My_DataRow["PCCode"].ToString();
                txtPurchaseCategory.Text = My_DataRow["PCDescription"].ToString();
                hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                txtPayTermDescription.Text = My_DataRow["PayTerm"].ToString();
                hdfDueDays.Value = My_DataRow["DueDays"].ToString();
            }
            else if (cmbReferenceDocType.SelectedValue == Convert.ToString(Convert.ToUInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Two);
                hdfSupplierBranchID.Value = "";
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                txtSupplierName.Text = "";
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Two);
                hdfSupplierBranchID.Value = "";
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                txtSupplierName.Text = "";
            }
            cmbSupplierType.SelectedValue = My_DataRow["OnetimeRegularID"].ToString();
            hdfSupplierID.Value = My_DataRow["SupplierID"].ToString();
            txtSupplierCode.Text = My_DataRow["SupplierCode"].ToString();
            txtSupplierDescription.Text = My_DataRow["Supplier"].ToString();
            hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());
            DateTime CalculateDate = Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate);
            dtpPaymentDueDate.SelectedDate = CalculateDate.AddDays(Convert.ToDouble(hdfDueDays.Value.ToString() == "" ? null : hdfDueDays.Value.ToString()));

            if (Convert.ToInt32(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                txtExchangeRate.ReadOnly = false;
            }


            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierCode.ID, btnGetDetail.ID, true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtBranchCode.ID, btnGetDetail.ID, true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCDCode.ID, btnGetDetail.ID, true);

        }

        protected void txtSupplierDocumentNumber_TextChanged(object sender, EventArgs e)
        {
            if (txtSupplierDocumentNumber.Text.Trim() != "")
            {
                if (dtpSupplierDocumentDate.SelectedDate == null)
                {
                    if (dtpReceiptDate.SelectedDate != null)
                    {
                        dtpSupplierDocumentDate.SelectedDate = dtpReceiptDate.SelectedDate;
                    }
                }
            }
            else
            {
                dtpSupplierDocumentDate.SelectedDate = null;

            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_UpdateControl(ajxmngr, dtpSupplierDocumentDate.ID, dtpSupplierDocumentDate.ID, false);
            //Set_Focus_To_Next_Control(sender);
        }
        // Grid Text changes....

        protected void txtReasonUserDefine_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode.ToString()), out My_DataRow,
                0, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt_Reason, (sender as TextBox).Text, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode].Controls[0] as TextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            //hdfSearchComponent.Value = "";

        }


        //protected void txtAcceptedUnits_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
        //    RadNumericTextBox txtReceivedQuantity = (varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox);
        //    (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToDecimal((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Text) - Convert.ToDecimal(((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text)));
        //    if (txtReceivedQuantity.Text == "" || txtReceivedQuantity.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivedQuantity);
        //    }
        //    else
        //    {
        //        if (Convert.ToDecimal((sender as RadNumericTextBox).Text) > Convert.ToDecimal(txtReceivedQuantity.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReceivedQuantity.Text))
        //        {
        //            (sender as RadNumericTextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox));
        //        }
        //        else
        //        {
        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode].Controls[0] as TextBox));
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox));
        //            }
        //        }
        //    }
        //    //if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    //{
        //    //}
        //    //if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReturnedUnits].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[pconst_grdReferenceDocItemDetails_ReturnedUnits].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //   // {
        //     //   (varGridEditableItem[pconst_grdReferenceDocItemDetails_ReturnedUnits].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToDecimal((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Text) - Convert.ToDecimal(((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text)) - Convert.ToDecimal(((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text)));
        //   // }

        //    //GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
        //    //if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
        //    //{

        //    //}
        //    //else
        //    //{
        //    //    if (objLogin_Information.MultiLanguageSupported == true)
        //    //    {
        //    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSectionCode].Controls[0] as TextBox));
        //    //    }
        //    //    else
        //    //    {
        //    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSection].Controls[0] as TextBox));
        //    //    }
        //    //}

        //    //if (txtRejectedQuantity.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || txtRejectedQuantity.Text == "")
        //    //{
        //    //    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_ReasonUserDefineTypeID].UniqueName = pconst_grdReferenceDocItemDetails_ReasonID;
        //    //    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_ReasonUserDefineTypeCode].HeaderStyle.Font.Bold = false;
        //    //}
        //    //else
        //    //{
        //    //    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_ReasonUserDefineTypeID].UniqueName = pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID;
        //    //    grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_ReasonUserDefineTypeCode].HeaderStyle.Font.Bold = true;
        //    //}
        //}

        //protected void txtRejectedInUnits_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
        //    RadNumericTextBox txtReceivedQuantity = (varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox);
        //    if (txtReceivedQuantity.Text == "" || txtReceivedQuantity.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivedQuantity);
        //    }
        //    else
        //    {
        //        if (Convert.ToDecimal((sender as RadNumericTextBox).Text) > Convert.ToDecimal(txtReceivedQuantity.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReceivedQuantity.Text))
        //        {
        //            (sender as RadNumericTextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox));
        //        }
        //        else
        //        {
        //            if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //            {
        //                (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToDecimal((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Text) - Convert.ToDecimal(((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text)));
        //            }

        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox));
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox));
        //            }
        //        }
        //    }

        //    //if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReturnedUnits].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[pconst_grdReferenceDocItemDetails_ReturnedUnits].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    //{
        //    //    (varGridEditableItem[pconst_grdReferenceDocItemDetails_ReturnedUnits].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToDecimal((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Text) - Convert.ToDecimal(((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text)) - Convert.ToDecimal(((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text)));
        //    //}

        //    //GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
        //    //if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
        //    //{
        //    //    if (objLogin_Information.MultiLanguageSupported == true)
        //    //    {
        //    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox));
        //    //    }
        //    //    else
        //    //    {
        //    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox));
        //    //    }
        //    //}
        //    //else
        //    //{
        //    //    if (objLogin_Information.MultiLanguageSupported == true)
        //    //    {
        //    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSectionCode].Controls[0] as TextBox));
        //    //    }
        //    //    else
        //    //    {
        //    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSection].Controls[0] as TextBox));
        //    //    }
        //    //}
        //}

        //protected void txtReturnedUnits_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
        //    RadNumericTextBox txtReceivedQuantity = (varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox);

        //    if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToDecimal(((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Text)) - Convert.ToDecimal((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text));
        //    }
        //    if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedUnits].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToDecimal((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReceivedUnits].Controls[0] as TextBox).Text) - Convert.ToDecimal(((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox).Text)));
        //    }


        //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
        //    if (objLogin_Information.MultiLanguageSupported == true)
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox));
        //    }
        //}

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow = null;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_WarehouseCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_WarehouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_WarehouseID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));

            }
            else
            {
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_OrganizationUnitCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_WarehouseID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

        }


        protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            //hdfSearchComponent.Value = "";
        }

        protected void txtRejectedStorageLocation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedStorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectedStorageLocationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            //hdfSearchComponent.Value = "";
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_EmployeeCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_EmployeeCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdReferenceDocItemDetails_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdReferenceDocItemDetails_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        #endregion

        #region imgbtn Click

        //protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtCompanyCode_TextChanged(sender, e);
        //}

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        //protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtWareHouseCode_TextChanged(sender, e);
        //}

        protected void imgbtnGoodsReceipt_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGoodsReceiptNumber_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNo_TextChanged(sender, e);
        }

        protected void imgbtnGageEntryNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGateEntryNo_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);

        }
        protected void imgbtnOtherGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOtherGroupTCDCode_TextChanged(sender, e);
        }
        protected void imgbtnBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        //protected void imgbtnPayTerm_click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtPayTermCode_TextChanged(sender, e);
        //}
        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferenceDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSupplierType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFormtoissue, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_Form, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_Form), objLogin_Information.LoginLanguageID, true);//AdDeD bY vIvEk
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
        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingSystem.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }

        protected void cmbFormtoissue_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.Items.Count != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblGoodsReceiptNumber.Font.Bold = true;
                    lblGoodsReceiptNumber.Font.Italic = true;
                    rqfvGoodsReceiptNumber.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                }
                else
                {
                    hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                    hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                    ViewState["AutomaticNumberingSystem"] = true;
                    lblGoodsReceiptNumber.Font.Bold = false;
                    lblGoodsReceiptNumber.Font.Italic = false;
                    rqfvGoodsReceiptNumber.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillOfEntryNumber);
                }
            }
        }

        #endregion

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }
        protected void SetReferentialControls(bool varEnable)
        {
            if (varEnable == true)
            {
                cmbReferenceDocType.Enabled = true;
                txtRefDocNo.ReadOnly = false;
                imgbtnRefDocNo.Enabled = true;
                txtGateEntryNo.ReadOnly = false;
                imgbtnGageEntryNo.Enabled = true;

                if (Convert.ToByte(cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    txtSupplierCode.ReadOnly = true;
                    hdfSupplierRight.Value = false.ToString();
                    txtSupplierName.ReadOnly = false;
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)
                {
                    txtSupplierCode.ReadOnly = false;
                    hdfSupplierRight.Value = true.ToString();
                    txtSupplierName.ReadOnly = true;
                }
                else
                {
                    txtSupplierCode.ReadOnly = true;
                    hdfSupplierRight.Value = false.ToString();
                    txtSupplierName.ReadOnly = true;
                }
            }
            else
            {
                cmbReferenceDocType.Enabled = false;
                txtRefDocNo.ReadOnly = true;
                imgbtnRefDocNo.Enabled = false;
                txtGateEntryNo.ReadOnly = true;
                imgbtnGageEntryNo.Enabled = false;
                txtSupplierCode.ReadOnly = true;
                hdfSupplierRight.Value = false.ToString();
                txtSupplierName.ReadOnly = true;
            }
        }

        private void SetSupplierTypeControls()
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //if (cmbSupplierType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbSupplierType.SelectedValue != "")
            //{
            //    if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            //    {
            //        txtSupplierName.ReadOnly = false;
            //        lblSupplierName.Font.Bold = true;
            //        lblSupplierCode.Font.Bold = false;
            //        lblBranch.Font.Bold = false;
            //        imgbtnBranch.Enabled = false;
            //        imgbtnSupplierCode.Enabled = false;
            //        txtSupplierCode.Text = "";
            //        txtSupplierDescription.Text = "";
            //        hdfSupplierID.Value = "";
            //        txtBranchCode.Text = "";
            //        txtBranch.Text = "";
            //        hdfSupplierBranchID.Value = "";
            //        txtSupplierCode.ReadOnly = true;
            //        txtBranchCode.ReadOnly = true;
            //        //rqfvSuppliername.Enabled = true;
            //        //rqfvSupplierCode.Enabled = false;
            //        //rqfvBranchCode.Enabled = false;

            //    }
            //    else
            //    {
            //        txtSupplierName.ReadOnly = true;
            //        txtSupplierName.Text = "";
            //        lblSupplierName.Font.Bold = false;
            //        lblSupplierCode.Font.Bold = true;
            //        lblBranch.Font.Bold = true;
            //        imgbtnSupplierCode.Enabled = true;
            //        txtSupplierCode.ReadOnly = false;
            //        txtBranchCode.ReadOnly = false;
            //        imgbtnBranch.Enabled = true;
            //       // rqfvSuppliername.Enabled = false;
            //       // rqfvSupplierCode.Enabled = true;
            //       // rqfvBranchCode.Enabled = false;

            //    }
            //}
            //else
            //{
            //    txtSupplierName.ReadOnly = true;
            //    lblSupplierName.Font.Bold = false;
            //    lblSupplierCode.Font.Bold = false;
            //    lblBranch.Font.Bold = false;
            //    imgbtnSupplierCode.Enabled = false;
            //    txtSupplierName.Text = "";
            //    txtSupplierCode.Text = "";
            //    txtSupplierDescription.Text = "";
            //    hdfSupplierID.Value = "";
            //    txtBranchCode.Text = "";
            //    txtBranch.Text = "";
            //    hdfSupplierBranchID.Value = "";
            //    txtSupplierCode.ReadOnly = true;
            //    txtBranchCode.ReadOnly = true;
            //    imgbtnBranch.Enabled = false;
            //    rqfvSuppliername.Enabled = false;
            //    rqfvSupplierCode.Enabled = false;
            //    rqfvBranchCode.Enabled = false;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
            //}
        }

        protected void cmbSupplierType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetSupplierTypeControls();
        }

        private void MarkUnmarkDeleteForGrids()
        {
            //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //try
            //{
            //    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TGoodsReceipt_Detail_LotNumber_DataSet"];
            //    DataRow[] dr;
            //    dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGRLotNumberDetail].Select("ModuleDetailID=" + Convert.ToInt32(ViewState["ModuleDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleDetailID"].ToString()) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["GoodsReceipt_Detail_SerialNo"]));
            //    for (int i = 0; i < dr.Length; i++)
            //    {
            //        dr[i][pconst_grdLotDetails_Delete] = Convert.ToBoolean(ViewState["Item_Deleted"]);
            //    }
            //    SQL_MyDataSet_Detail_Information.AcceptChanges();
            //    ViewState["MM_TGoodsReceipt_Detail_LotNumber_DataSet"] = SQL_MyDataSet_Detail_Information;
            //    ViewState["Set_Edit_Delete_Column_LotNumber"] = true;
            //}
            //catch
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            //}
            //finally
            //{
            //    SQL_MyDataSet_Detail_Information = null;
            //}
        }

        protected void grdReferenceDocItemDetails_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varReceivedQuantity = 0;
            decimal varAcceptedQuantity = 0;
            decimal varRejectedQuantity = 0;
            decimal varItemWiseTotalTCDAmount = 0;
            decimal varItemwiseTotalDiscountAmount = 0;
            decimal varAmount = 0;
            double varTotalUnits = 0;
            double varTotalRates = 0;

            double varTotalIGSTAmount = 0;
            double varTotalCGSTAmount = 0;
            double varTotalSGSTAmount = 0;

            double varGSTAmount = 0;

            if ((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdReferenceDocItemDetails_Delete]) == false)
                    {
                        varReceivedQuantity = varReceivedQuantity + Convert.ToDecimal(row[pconst_grdReferenceDocItemDetails_ReceivedUnits.Remove(pconst_grdReferenceDocItemDetails_ReceivedUnits.Length - 1)]);
                        varAcceptedQuantity = varAcceptedQuantity + Convert.ToDecimal(row[pconst_grdReferenceDocItemDetails_AcceptedUnits]);
                        varRejectedQuantity = varRejectedQuantity + Convert.ToDecimal(row[pconst_grdReferenceDocItemDetails_RejectedUnits]);
                        varAmount = varAmount + Convert.ToDecimal(row[pconst_grdReferenceDocItemDetails_Amount]);
                        varItemWiseTotalTCDAmount = varItemWiseTotalTCDAmount + Convert.ToDecimal(row[pconst_grdReferenceDocItemDetails_ItemTCDAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdReferenceDocItemDetails_ItemTCDAmount]);
                        varItemwiseTotalDiscountAmount = varItemwiseTotalDiscountAmount + Convert.ToDecimal(row[pconst_grdReferenceDocItemDetails_ItemDiscountAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdReferenceDocItemDetails_ItemDiscountAmount]);

                        varTotalUnits = varTotalUnits + Convert.ToDouble(row[pconst_grdReferenceDocItemDetails_ReceivedUnits.Remove(pconst_grdReferenceDocItemDetails_ReceivedUnits.IndexOf("#"))]);
                        varTotalRates = varTotalRates + Convert.ToDouble(row[pconst_grdReferenceDocItemDetails_Rate]);
                        ViewState["NetAmount"] = varAmount * Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text);

                        varTotalIGSTAmount = varTotalIGSTAmount + Convert.ToDouble(row[pconst_grdReferenceDocItemDetails_IGSTAmount]);
                        varTotalCGSTAmount = varTotalCGSTAmount + Convert.ToDouble(row[pconst_grdReferenceDocItemDetails_CGSTAmount]);
                        varTotalSGSTAmount = varTotalSGSTAmount + Convert.ToDouble(row[pconst_grdReferenceDocItemDetails_SGSTAmount]);

                        varGSTAmount = varTotalIGSTAmount + varTotalCGSTAmount + varTotalSGSTAmount;

                    }
                }

            }
            if (e.Column.UniqueName == pconst_grdReferenceDocItemDetails_ReceivedUnits)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varReceivedQuantity.ToString());
            }
            if (e.Column.UniqueName == pconst_grdReferenceDocItemDetails_AcceptedUnits_Mandate)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varAcceptedQuantity.ToString());
            }
            if (e.Column.UniqueName == pconst_grdReferenceDocItemDetails_RejectedUnits)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varRejectedQuantity.ToString());
            }
            if (e.Column.UniqueName == pconst_grdReferenceDocItemDetails_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Math.Round(varAmount, 2).ToString());
                txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Math.Round(varAmount, 2).ToString());
                txtGSTAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Math.Round(varGSTAmount, 2).ToString());

                txtNetAmount.Text =
                                   Convert.ToDecimal(Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text) +
                                   Convert.ToDecimal(txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text) +
                                   Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text) +
                                   Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text) -
                                    Convert.ToDecimal(txtDiscountAmount.Text == "" ? "0" : txtDiscountAmount.Text)

                                   ).ToString();  //rupesh 26Nov2019
                txtNetAmount.Text = Math.Round(Convert.ToDecimal(txtNetAmount.Text), 2).ToString();

                if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) + "," + Convert.ToInt32(ViewState["GoodsReceiptID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpReceiptDate.SelectedDate + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");

                }
            }
            if (e.Column.UniqueName == pconst_grdReferenceDocItemDetails_ItemTCDAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varItemWiseTotalTCDAmount.ToString());
                txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varItemWiseTotalTCDAmount.ToString());
            }
            if (e.Column.UniqueName == pconst_grdReferenceDocItemDetails_ItemDiscountAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varItemwiseTotalDiscountAmount.ToString());
                //txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varItemwiseTotalDiscountAmount.ToString());
            }

            if (e.Column.UniqueName == pconst_grdReferenceDocItemDetails_Rate)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalRates.ToString());
            }

            if (e.Column.UniqueName == pconst_grdReferenceDocItemDetails_ReceivedUnits)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalUnits.ToString());
            }
        }

        private void SetItemNatureControls(GridEditableItem varGridEditableItem, byte varItemNatureID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton lnkbtnStorageLocation = (LinkButton)varGridEditableItem[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].FindControl("lnkbtnStorageLocation");
            int varGoodsReceiptDetailID, varGoodsReceiptDetailReferenceID;
            varGoodsReceiptDetailID = Convert.ToInt32((varGridEditableItem[pconst_grdReferenceDocItemDetails_GoodsReceiptDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdReferenceDocItemDetails_GoodsReceiptDetailID].Controls[0] as RadNumericTextBox).Text);
            varGoodsReceiptDetailReferenceID = Convert.ToInt32((varGridEditableItem[pconst_grdReferenceDocItemDetails_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdReferenceDocItemDetails_ReferenceID].Controls[0] as RadNumericTextBox).Text);

        }

        protected void set_ReferenceDocumentLinkWIndow(bool varSetFocus)
        {
            if (Convert.ToInt16(cmbReferenceDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
            }
            else if (Convert.ToInt16(cmbReferenceDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
            }
            else if (Convert.ToInt16(cmbReferenceDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
            }
            else
            {
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }

                txtRefDocNo.Attributes.Remove("onkeydown");
            }
        }

        private void ReferenceDocType_Change()
        {

            if (cmbReferenceDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocDate.SelectedDate = null;
                txtRefDocNo.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNo.ReadOnly = true;
                txtRefDocDate.Enabled = false;
                imgbtnRefDocNo.Enabled = false;
                lblRefDocNo.Font.Bold = false;
            }
            else
            {
                txtRefDocNo.ReadOnly = false;
                lblRefDocNo.Font.Bold = true;
                imgbtnRefDocNo.Enabled = true;
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Reversal_Information_Related();
        }

        protected void cmbReferenceDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdReferenceDocItemDetails.Items.Count > 0 || grdReferenceDocItemDetails.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }
            else
            {
                set_ReferenceDocumentLinkWIndow(true);
                ReferenceDocType_Change();
                ViewState["RefDocType"] = cmbReferenceDocType.SelectedValue;

                if (cmbReferenceDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }

            //if (cmbReferenceDocType.SelectedValue != "" && cmbReferenceDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    set_ReferenceDocumentLinkWIndow(true);
            //    ViewState["RefDocType"] = cmbReferenceDocType.SelectedValue;
            //    cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //    hdfRefDocID.Value = "";
            //    hdfRefDocReferenceID.Value = "";
            //    txtRefDocNo.Text = "";
            //    txtRefDocDate.Text = "";
            //    cmbCurrency.SelectedValue = "";
            //    txtExchangeRate.Text = "";
            //    hdfSupplierID.Value = "";
            //    txtSupplierCode.Text = "";
            //    txtSupplierDescription.Text = "";
            //    txtBranchCode.Text = "";
            //    txtBranch.Text = "";
            //    hdfSupplierBranchID.Value = "";
            //    txtGroupTCDCode.Text = "";
            //    txtGroupTCDDescription.Text = "";
            //    hdfGroupTCDID.Value = "";
            //    txtGateEntryDate.Text = "";
            //    hdfGateEntryID.Value = "";
            //    hdfGateEntryReferenceID.Value = "";
            //    txtGrossAmount.Text = "";
            //    txtTCDAmount.Text = "";
            //    txtTotalItemTCDAmount.Text = "";
            //    txtAdjustmentAmount.Text = "";
            //    txtTotalItemDiscountAmount.Text = "";
            //    txtSuspenseAmount.Text = "";
            //    txtDiscountAmount.Text = "";
            //    txtNetAmount.Text = "";
            //}
            //else
            //{
            //    cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //    hdfRefDocID.Value = "";
            //    hdfRefDocReferenceID.Value = "";
            //    txtRefDocNo.Text = "";
            //    txtRefDocDate.Text = "";
            //    cmbCurrency.SelectedValue = "";
            //    txtExchangeRate.Text = "";
            //    hdfSupplierID.Value = "";
            //    txtSupplierCode.Text = "";
            //    txtSupplierDescription.Text = "";
            //    txtBranchCode.Text = "";
            //    txtBranch.Text = "";
            //    hdfSupplierBranchID.Value = "";
            //    txtGroupTCDCode.Text = "";
            //    txtGroupTCDDescription.Text = "";
            //    hdfGroupTCDID.Value = "";
            //    txtGateEntryDate.Text = "";
            //    hdfGateEntryID.Value = "";
            //    hdfGateEntryReferenceID.Value = "";
            //    txtGrossAmount.Text = "";
            //    txtTCDAmount.Text = "";
            //    txtTotalItemTCDAmount.Text = "";
            //    txtAdjustmentAmount.Text = "";
            //    txtTotalItemDiscountAmount.Text = "";
            //    txtSuspenseAmount.Text = "";
            //    txtDiscountAmount.Text = "";
            //    txtNetAmount.Text = "";
            //    txtRefDocNo.Attributes.Remove("onkeydown");
            //}
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdReferenceDocItemDetails_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdReferenceDocItemDetails_StockSubTypeID);
            (varGridEditableItem[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdReferenceDocItemDetails_StockSubTypeID].Controls[0] as RadComboBox);
        }

        #region btnSearchComponent And btnrdwin

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    if (HttpUtility.UrlDecode(varGridSearchComponent[3].ToString()) == pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode)
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtRejectedStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtRejectedStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox), e);
                        }
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtReasonUserDefine_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtReasonUserDefine_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox), e);
                    }
                }

                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection))
                //{
                //    if (HttpUtility.UrlDecode(varGridSearchComponent[3].ToString()) == pconst_grdReferenceDocItemDetails_AcceptedStorageSectionCode)
                //    {
                //        //if (objLogin_Information.MultiLanguageSupported == true)
                //        //{
                //        //    txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSectionCode].Controls[0] as TextBox), e);
                //        //}
                //        //else
                //        //{
                //        //    txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSection].Controls[0] as TextBox), e);
                //        //}
                //    }
                //    else
                //    {
                //        //if (objLogin_Information.MultiLanguageSupported == true)
                //        //{
                //        //    txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSectionCode].Controls[0] as TextBox), e);
                //        //}
                //        //else
                //        //{
                //        //    txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSection].Controls[0] as TextBox), e);
                //        //}
                //    }
                //}

                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin))
                //{
                //    if (HttpUtility.UrlDecode(varGridSearchComponent[3].ToString()) == pconst_grdReferenceDocItemDetails_AcceptedStorageBinCode)
                //    {
                //        //if (objLogin_Information.MultiLanguageSupported == true)
                //        //{
                //        //    txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBinCode].Controls[0] as TextBox), e);
                //        //}
                //        //else
                //        //{
                //        //    txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBin].Controls[0] as TextBox), e);
                //        //}
                //    }
                //    else
                //    {
                //        //if (objLogin_Information.MultiLanguageSupported == true)
                //        //{
                //        //    txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBinCode].Controls[0] as TextBox), e);
                //        //}
                //        //else
                //        //{
                //        //    txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBin].Controls[0] as TextBox), e);
                //        //}
                //    }
                //}

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox), e);
                    }
                }
                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    // GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        txtWarehouseCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox), e);
                //    }
                //    else
                //    {
                //        txtWarehouseCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox), e);
                //    }
                //}
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    //  GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e11 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                    txtTCD_TextChanged(((e11.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox), e);
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


            if (varSearchComponent[1] == "5")
            {
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                if (e1 != null)
                {
                    ((e1.Item as GridEditableItem)["FileName"].Controls[0] as TextBox).Text = Convert.ToString(Session["FileName"]);
                    ((e1.Item as GridEditableItem)["FilePath"].Controls[0] as TextBox).Text = Convert.ToString(Session["FilePath"]);
                    ((e1.Item as GridEditableItem)["FileNames"].FindControl("btnViewFile") as LinkButton).Text = Convert.ToString(Session["FileName"]);

                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdGoodsReceipt_TCD.ID.ToString(), false);
                }
            }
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), (ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        //{
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, 0, true);
                        //        Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, true);
                        //        cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        //        hdfRefDocID.Value = "";
                        //        hdfRefDocReferenceID.Value = "";
                        //        txtRefDocNo.Text = "";
                        //        txtRefDocDate.Text = "";
                        //        cmbCurrency.SelectedValue = "";
                        //        txtExchangeRate.Text = "";
                        //        hdfSupplierID.Value = "";
                        //        txtSupplierCode.Text = "";
                        //        txtSupplierDescription.Text = "";
                        //        txtBranchCode.Text = "";
                        //        txtBranch.Text = "";
                        //        hdfSupplierBranchID.Value = "";
                        //        txtGroupTCDCode.Text = "";
                        //        txtGroupTCDDescription.Text = "";
                        //        hdfGroupTCDID.Value = "";
                        //        txtGateEntryDate.Text = "";
                        //        hdfGateEntryID.Value = "";
                        //        hdfGateEntryReferenceID.Value = "";
                        //        txtGrossAmount.Text = "";
                        //        txtTCDAmount.Text = "";
                        //        txtTotalItemTCDAmount.Text = "";
                        //        txtAdjustmentAmount.Text = "";
                        //        txtTotalItemDiscountAmount.Text = "";
                        //        txtSuspenseAmount.Text = "";
                        //        txtDiscountAmount.Text = "";
                        //        txtNetAmount.Text = "";
                        //        txtOrganizationUnitCode_TextChanged(sender, e);
                        //    }
                        //    else
                        //    {
                        //        txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        //    }

                        //    ViewState["ConfirmationPostBack_OU"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbReferenceDocType.ID.ToString(), false);
                        //}

                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        //{
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, 0, true);
                        //        Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, true);
                        //        cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        //        hdfRefDocID.Value = "";
                        //        hdfRefDocReferenceID.Value = "";
                        //        txtRefDocNo.Text = "";
                        //        txtRefDocDate.Text = "";
                        //        cmbCurrency.SelectedValue = "";
                        //        txtExchangeRate.Text = "";
                        //        hdfSupplierID.Value = "";
                        //        txtSupplierCode.Text = "";
                        //        txtSupplierDescription.Text = "";
                        //        txtBranchCode.Text = "";
                        //        txtBranch.Text = "";
                        //        hdfSupplierBranchID.Value = "";
                        //        txtGroupTCDCode.Text = "";
                        //        txtGroupTCDDescription.Text = "";
                        //        hdfGroupTCDID.Value = "";
                        //        txtGateEntryDate.Text = "";
                        //        hdfGateEntryID.Value = "";
                        //        hdfGateEntryReferenceID.Value = "";
                        //        txtGrossAmount.Text = "";
                        //        txtTCDAmount.Text = "";
                        //        txtTotalItemTCDAmount.Text = "";
                        //        txtAdjustmentAmount.Text = "";
                        //        txtTotalItemDiscountAmount.Text = "";
                        //        txtSuspenseAmount.Text = "";
                        //        txtDiscountAmount.Text = "";
                        //        txtNetAmount.Text = "";
                        //    }
                        //    else
                        //    {
                        //        cmbReferenceDocType.SelectedValue = ViewState["RefDocType"].ToString();
                        //    }
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                        //    ViewState["ConfirmationPostBack_RefDocType"] = false;

                        //    hdfSoftwareSubComponentID.Value = "";
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbReferenceDocType.ID.ToString(), false);
                        //}
                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        //{
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, 0, true);
                        //        Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, true);
                        //        txtRefDocNo_TextChanged(sender, e);
                        //    }
                        //    else
                        //    {
                        //        txtRefDocNo.Text = ViewState["RefDocNo"].ToString();
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                        //    }
                        //    ViewState["ConfirmationPostBack_RefDocNo"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNo.ID.ToString(), false);
                        //}

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtGoodsReceiptNumber.Text = ViewState["GoodsReceiptNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                //Serial numbers are mandatory for Assets and Spare Parts
                                if (ViewState["MM_TGoodsReceipt_Detail_Dataset"] != null)
                                {
                                    string itemcodes = string.Empty;
                                    for (int i = 0; i < (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows.Count; i++)
                                    {
                                        if ((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows[i]["ItemTypeID"].ToString() == "1")
                                        {
                                            if (itemcodes == "")
                                                itemcodes = (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows[i]["ItemCode"].ToString();
                                            else
                                                itemcodes = itemcodes + ", " + (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows[i]["ItemCode"].ToString();
                                        }
                                    }
                                    if (itemcodes.Length > 0)
                                        ajxmngr.Alert("Item Codes: " + itemcodes + " is/are either Asset(s) or Spare part(s) and is/are need to go through View/Edit Assets Information.");
                                }
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["GoodsReceiptNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["GoodsReceiptNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["GoodsReceiptNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["GoodsReceiptNumber"];
                                }
                            }
                            ViewState["GoodsReceiptNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbReferenceDocType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                //if ((bool)ViewState["ScreenInEditMode"] == true)
                                //{
                                //    ViewState["RecordToBeDeleted"] = true;
                                //}
                                if (cmbReferenceDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    if (txtRefDocNo.Text != "")
                                    {
                                        txtRefDocDate.SelectedDate = null;
                                        txtRefDocNo.Text = "";
                                        hdfRefDocID.Value = "";
                                        hdfRefDocReferenceID.Value = "";
                                        ViewState["RefDocNo"] = txtRefDocNo.Text;
                                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNo.ID, false);
                                    }

                                    lblRefDocNo.Font.Bold = false;
                                    txtRefDocNo.ReadOnly = true;
                                    imgbtnRefDocNo.Enabled = false;
                                    rqfvRefDocNo.Enabled = false;
                                }
                                else if (cmbReferenceDocType.SelectedValue != ViewState["RefDocType"].ToString())
                                {
                                    lblRefDocNo.Font.Bold = true;
                                    txtRefDocNo.ReadOnly = false;
                                    imgbtnRefDocNo.Enabled = true;
                                    rqfvRefDocNo.Enabled = true;
                                    txtRefDocNo.Text = "";
                                    txtRefDocDate.SelectedDate = null;
                                }
                                else
                                {
                                    lblRefDocNo.Font.Bold = true;
                                    txtRefDocNo.ReadOnly = false;
                                    imgbtnRefDocNo.Enabled = true;
                                    rqfvRefDocNo.Enabled = true;
                                }
                                ViewState["RefDocType"] = cmbReferenceDocType.SelectedValue;

                                if (cmbReferenceDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                                }
                                else if (txtRefDocNo.Text == "")
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                }
                            }
                            else
                            {
                                cmbReferenceDocType.SelectedValue = ViewState["RefDocType"].ToString();
                            }
                            // Set_Focus_To_Next_Control(cmbReferenceDocType);
                            set_ReferenceDocumentLinkWIndow(true);
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNo.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                //if ((bool)ViewState["ScreenInEditMode"] == true)
                                //{
                                //    ViewState["RecordToBeDeleted"] = true;
                                //}
                                DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
                                if (cmbReferenceDocType.SelectedValue == Convert.ToString(Convert.ToUInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)))
                                {
                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.None);
                                }
                                else if (cmbReferenceDocType.SelectedValue == Convert.ToString(Convert.ToUInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)))
                                {
                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                                }
                                else
                                {
                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                                }
                                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                                txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();
                                if (My_DataRow["TransactionDate"].ToString() != "")
                                {
                                    txtRefDocDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                    txtRefDocDate.SelectedDate = null;
                                }

                                ViewState["RefDocNo"] = txtRefDocNo.Text;
                                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            }
                            else
                            {
                                txtRefDocNo.Text = ViewState["RefDocNo"].ToString();
                            }

                            if (txtRefDocNo.Text == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                            }

                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbSupplierType.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 0, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtOrganizationUnitCode_TextChanged(sender, e);
                                //Set_Customer_And_Branch_Readonly();
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            //Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_btnGedDetail"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 0, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, true, (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet));
                                btnGetDetail_Click(sender, e);
                            }
                            else
                            {
                            }

                            ViewState["ConfirmationPostBack_btnGedDetail"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OtherTCD"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfOtherGroupTCDAmount.Value = "";
                                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)] = null;
                                txtOtherGroupTCDCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOtherGroupTCDCode.Text = ViewState["OtherGroupTCDCode"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                            }
                            ViewState["ConfirmationPostBack_OtherTCD"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOtherGroupTCDCode.ID.ToString(), false);
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent[2].ToString(), "", false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent_Grid[2].ToString(), "", false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfCompanyID);
                                //            varControlArrayList.Add(txtCompanyCode);
                                //            varControlArrayList.Add(txtCompany);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            Set_Focus_To_Next_Control(txtCompanyCode);
                                //        }
                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization:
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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystemDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                                if (chkSupplierOrderInvoice.Checked == true)
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemsoi, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                }
                                                //hdfWarehouseID.Value = "";
                                                //txtWareHouseCode.Text = "";
                                                //txtWareHouse.Text = "";
                                                //txtWareHouseCode.ReadOnly = true;
                                                //imgbtnWareHouseCode.Enabled = false;
                                                //rqfvWareHouseCode.Enabled = false;
                                                //SetGridColumn(true, false);
                                                //SetGridColumn_Rejected(true, false);
                                            }
                                            else
                                            {
                                                //rqfvWareHouseCode.Enabled = true;
                                                //txtWareHouseCode.ReadOnly = false;
                                                //imgbtnWareHouseCode.Enabled = true;
                                                //SetGridColumn(false, false);
                                                //SetGridColumn_Rejected(false, false);
                                                cmbNumberingSystem.Items.Clear();
                                                cmbNumberingSystemsoi.Items.Clear();
                                                txtNumberingSystemDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                            //  Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                        }
                                        if (varSearchComponent_Grid.Length > 1)
                                        {
                                            if (varSearchComponent_Grid[2] == grdReferenceDocItemDetails.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdReferenceDocItemDetails_OrganizationUnitCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                                                        ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox));
                                                    }

                                                }
                                                Session["grdReferenceDocItemDetails_Row"] = null;

                                            }
                                            hdfSearchComponent.Value = "";
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                //    {
                                //        if (varSearchComponent_Grid[2] == grdReferenceDocItemDetails.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdReferenceDocItemDetails_WarehouseCode)
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Warehouse].Controls[0] as TextBox);
                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseID].Controls[0] as RadNumericTextBox).Text != "")
                                //                {
                                //                    ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                //                    ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                //                    ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
                                //                    ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
                                //                    ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).Text = "";
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));

                                //                }
                                //                else
                                //                {
                                //                    ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                //                    ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_WarehouseCode].Controls[0] as TextBox));
                                //                }

                                //            }
                                //            Session["grdReferenceDocItemDetails_Row"] = null;
                                //        }
                                //        hdfSearchComponent.Value = "";

                                //    }
                                //    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranch);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfSupplierBranchID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferenceDocType);
                                            }
                                        }

                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtWareHouseCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfWarehouseID);
                                //            varControlArrayList.Add(txtWareHouseCode);
                                //            varControlArrayList.Add(txtWareHouse);
                                //            varControlArrayList.Add(hdfWarehouseCalendarStartingDate);
                                //            varControlArrayList.Add(hdfStockIsManagedInSubDivision);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                //            if (hdfWarehouseID.Value != "")
                                //            {
                                //                hdfOrganizationUnitID.Value = "";
                                //                txtOrganizationUnitCode.Text = "";
                                //                txtOrganizationUnit.Text = "";
                                //                txtOrganizationUnitCode.ReadOnly = true;
                                //                imgbtnOrganizationUnit.Enabled = false;
                                //                rqfvOrganizationUnit.Enabled = false;
                                //                ViewState["WHStockIsManagedInSubDivision"] = Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? "false" : hdfStockIsManagedInSubDivision.Value);
                                //                SetGridColumn(false, true);
                                //                SetGridColumn_Rejected(false, true);
                                //            }
                                //            else
                                //            {
                                //                rqfvOrganizationUnit.Enabled = true;
                                //                txtOrganizationUnitCode.ReadOnly = false;
                                //                imgbtnOrganizationUnit.Enabled = true;
                                //                SetGridColumn(false, false);
                                //                SetGridColumn_Rejected(false, false);
                                //            }
                                //            Set_Focus_To_Next_Control(txtWareHouseCode);
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGoodsReceiptNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtGoodsReceiptNumber);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtGoodsReceiptNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            Clear_Page_Control();
                                            varControlArrayList.Add(txtReversalNumber);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);

                                            ViewState["Search_From_TextChange"] = true;

                                            txtGoodsReceiptNumber.Text = "";
                                            //txtProcessedReversalNumber.Text = "";
                                            if (txtReversalNumber.Text != "")
                                            {
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOtherGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOtherGroupTCDID);
                                            varControlArrayList.Add(txtOtherGroupTCDCode);
                                            varControlArrayList.Add(txtOtherGroupTCDDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;
                                            if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                            {
                                                lnkbtnOtherTCD.Enabled = true;
                                                lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) + "," + Convert.ToInt32(ViewState["GoodsReceiptID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpReceiptDate.SelectedDate + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
                                            }
                                            else
                                            {
                                                ViewState["ItemLevelTCDAmount"] = null;
                                                hdfOtherGroupTCDAmount.Value = "";
                                                lnkbtnOtherTCD.Enabled = false;
                                                lnkbtnOtherTCD.Attributes.Remove("onclick");
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }



                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNo);
                                            varControlArrayList.Add(txtRefDocDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["ProperReference_GetDetail"] = false;
                                            ViewState["RefDocNo"] = txtRefDocNo.Text;
                                            if (hdfRefDocID.Value != "")
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                            }
                                            //if (hdfRefDocID.Value != "")
                                            //{
                                            //    ViewState["RefDocNo"] = txtRefDocNo.Text;
                                            //    SetRelatedInfo();
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            //}
                                            //else
                                            //{

                                            //    cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                            //    hdfRefDocID.Value = "";
                                            //    hdfRefDocReferenceID.Value = "";
                                            //    txtRefDocNo.Text = "";
                                            //    txtRefDocDate.Text = "";
                                            //    cmbCurrency.SelectedValue = "";
                                            //    txtExchangeRate.Text = "";
                                            //    hdfSupplierID.Value = "";
                                            //    txtSupplierCode.Text = "";
                                            //    txtSupplierDescription.Text = "";
                                            //    txtBranchCode.Text = "";
                                            //    txtBranch.Text = "";
                                            //    hdfSupplierBranchID.Value = "";
                                            //    txtGroupTCDCode.Text = "";
                                            //    txtGroupTCDDescription.Text = "";
                                            //    hdfGroupTCDID.Value = "";
                                            //    txtGateEntryDate.Text = "";
                                            //    hdfGateEntryID.Value = "";
                                            //    hdfGateEntryReferenceID.Value = "";
                                            //    txtGrossAmount.Text = "";
                                            //    txtTCDAmount.Text = "";
                                            //    txtTotalItemTCDAmount.Text = "";
                                            //    txtAdjustmentAmount.Text = "";
                                            //    txtTotalItemDiscountAmount.Text = "";
                                            //    txtSuspenseAmount.Text = "";
                                            //    txtDiscountAmount.Text = "";
                                            //    txtNetAmount.Text = "";
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                            //}
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNo);
                                            varControlArrayList.Add(txtRefDocDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            ViewState["ProperReference_GetDetail"] = false;
                                            ViewState["RefDocNo"] = txtRefDocNo.Text;
                                            if (hdfRefDocID.Value != "")
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGateEntryNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGateEntryID);
                                            varControlArrayList.Add(hdfGateEntryReferenceID);
                                            varControlArrayList.Add(txtGateEntryNo);
                                            varControlArrayList.Add(txtGateEntryDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfGateEntryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGateEntryNo);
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
                                            varControlArrayList.Add(txtSupplierDescription);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranch);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                        }
                                    }
                                    break;

                                //      Grid Textchanges....

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {

                                        if (varSearchComponent_Grid[2] == grdReferenceDocItemDetails.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageLocation].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as TextBox));
                                                }
                                            }
                                            else
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageLocation].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox);
                                                }
                                            }
                                            Session["grdReferenceDocItemDetails_Row"] = null;
                                        }
                                        hdfSearchComponent.Value = "";
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdReferenceDocItemDetails.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineTypeCode].Controls[0] as TextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectionReasonUserDefineType].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdReferenceDocItemDetails_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                //    {
                                //        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                //        if (varSearchComponent_Grid[2] == grdReferenceDocItemDetails.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdReferenceDocItemDetails_AcceptedStorageSectionCode)
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSectionID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSectionCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSection].Controls[0] as TextBox);
                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                hdfSearchComponent.Value = "";

                                //                if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSectionID].Controls[0] as RadNumericTextBox).Text == "")
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSectionCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageSection].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //                else
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBinCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBin].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //            }
                                //            else
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSectionID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSectionCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSection].Controls[0] as TextBox);
                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                hdfSearchComponent.Value = "";

                                //                if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSectionID].Controls[0] as RadNumericTextBox).Text == "")
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSectionCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageSection].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //                else
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBinCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBin].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //            }
                                //            Session["grdReferenceDocItemDetails_Row"] = null;
                                //        }
                                //    }
                                //    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                //    {
                                //        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                //        if (varSearchComponent_Grid[2] == grdReferenceDocItemDetails.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdReferenceDocItemDetails_AcceptedStorageBinCode)
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBinID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBinCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBin].Controls[0] as TextBox);
                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                hdfSearchComponent.Value = "";

                                //                if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBinCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_AcceptedStorageBin].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //                else
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedUnits].Controls[0] as RadNumericTextBox);
                                //                }
                                //            }
                                //            else
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBinID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBinCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBin].Controls[0] as TextBox);
                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                hdfSearchComponent.Value = "";

                                //                if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBinCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_RejectedStorageBin].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //                else
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_ReturnedUnits].Controls[0] as RadNumericTextBox);
                                //                }
                                //            } Session["grdReferenceDocItemDetails_Row"] = null;
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                            if (varSearchComponent_Grid[2] == grdReferenceDocItemDetails.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReferenceDocItemDetails_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdReferenceDocItemDetails_EmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox);
                                                    // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReferenceDocItemDetails_Remark].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdReferenceDocItemDetails_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:
                                    {
                                        if (varSearchComponent_Grid[2] == grdGoodsReceipt_TCD.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdGoodsReceipt_TCD_TCDCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDType].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_RoundTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_SlabBased].Controls[0] as CheckBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).Text = ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox).Text;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).Text = "";
                                                    }
                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).Text = ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox).Text;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).Text = "";

                                                    }
                                                    if (((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Fixed].Controls[0] as CheckBox).Checked == true)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Remark].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox));
                                                }


                                            }
                                            Session["grdGoodsReceipt_TCD_Row"] = null;
                                        }
                                        hdfSearchComponent.Value = "";
                                    }
                                    break;
                            }
                        }

                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        #endregion

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }
        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype, objLogin_Information.LoginLanguageID, false, true);
        }
        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType, objLogin_Information.LoginLanguageID, false, true);
        }

        # region  INVOICELEVELTCD

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varCallingFromQuickSearch, bool varIsDocumentLevel, bool varFromPageLoad, DataSet Dataset)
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
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, 0, 0, 0, objLogin_Information.NullDate,
                         Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                         Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varCallingFromQuickSearch == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbReferenceDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpReceiptDate.SelectedDate)),
                         Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                         Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpReceiptDate.SelectedDate)),
                        Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                         Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }

                if (SQL_MyDataSet_Detail_Information != null)
                {
                    decimal Result = 0;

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
                        //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                        //{
                        //    decimal Amount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount].ToString());
                        //    decimal TCDAmt = Convert.ToDecimal(Dataset.Tables[0].Rows[i]["OldTCDAmount"].ToString());
                        //    Result = Amount - TCDAmt;
                        //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount] = Result;

                        //}
                    }

                    ViewState["Amount_TCD"] = TCDAmount;
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varCallingFromQuickSearch, bool varIsDocumentLevel, bool varFromPageLoad, DataSet Dataset)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varCallingFromQuickSearch, varIsDocumentLevel, varFromPageLoad, Dataset) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                    //objWS_General = new WS_DentaSoft.WS_General();
                    //objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    //txtTCDAmount.Text = objWS_General.Compute_Net_Amount(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                    //grdInvoiceTCD.Rebind();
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

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Invoice_TCD"]) == true)
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    //if ((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == false)
                    // {
                    grdInvoiceTCD.Items[i].Edit = true;
                    //  }
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
                grdInvoiceTCD.Rebind();
            }
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                (item[pconst_grdInvoiceTCD_ExcludefromReport].Controls[0] as CheckBox).Enabled = false;
                (item[pconst_grdInvoiceTCD_ExcludefromReport].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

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

                //if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                //{
                //    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //}
                //if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                //{
                //    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //}

                //if ((item[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                //}

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);

            }
        }

        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            double varStockTaxAmt = 0;
            objWS_General = new WS_DentaSoft.WS_General();
            if ((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row["TCDAppliedOnID"]) != (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount_With_TCD)
                    {
                        if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row[pconst_grdInvoiceTCD_HasEffectOnNetRate]) == true)
                        {
                            varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                        }
                        if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                        {
                            varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                        }
                        if (Convert.ToBoolean(row[pconst_grdInvoiceTCD_HasEffectOnNetRate]) == false)
                        {
                            varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                        }
                        if (Convert.ToByte(row["TCDTypeID"]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row["HasEffectOnNetRate"]) == true && Convert.ToBoolean(row["ExcludefromReport"]) == false)
                        {
                            varStockTaxAmt = varStockTaxAmt + Convert.ToDouble(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                        }
                    }
                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varDiscountAmount.ToString());
                    txtStockTaxAmt.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varStockTaxAmt.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varSuspenseAmount.ToString());

                    decimal varNetAmount = (Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) + objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                                                             Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                                                             (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]));

                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,
                        BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,
                        Session, true,
                      varNetAmount.ToString());

                }
            }




        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);

            }
        }

        protected void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), out My_DataRow);
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox));
                    }
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckForSupplierIsMandatory(DataSet SQL_MyDataSet_Detail_Information)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString() + (i + 1).ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Delete_Validation()
        {
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["MM_TGoodsReceipt_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                int varReturnValue11 = 0;
                DataSet SQL_MyDataSet = new DataSet();

                varReturnValue11 = objWS_MaterialManagement.MM_TGOODSRECEIPT_REVERSAL_VALIDATION(
                            Convert.ToInt32(ViewState["GoodsReceiptID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, objLogin_Information.LoginCompanyID, 0, 0, 0, 0,
                            0, 0, 0, 0, 0, 0, objLogin_Information.NullDate,
                            0
                           );
                switch (varReturnValue11)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour:
                        {
                            ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
                SQL_MyDataSet = objWS_MaterialManagement.MM_TCommonValidation((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0);

                if (Convert.ToInt32(SQL_MyDataSet.Tables[0].Rows[0]["COUNT"].ToString()) != 0)
                {
                    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception e)
            {
                ajxmngr.Alert(e.Message);
                throw;
            }

        }




        protected void btnCalculateTCD_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
                ViewState["Set_Edit_Delete_Column"] = true;
                grdReferenceDocItemDetails.Rebind();
                return;
            }
            if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                grdInvoiceTCD.Rebind();
                CalculateTCDAmount((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet), Convert.ToDouble(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)), Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
                CalculateTCDAmount_New((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet), Convert.ToDouble(txtStockTaxAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockTaxAmt.Text)), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
                grdReferenceDocItemDetails.Rebind();
            }

            if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                txtNetAmountIncludingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtNetAmount.Text)) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))) + Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, hdfOtherGroupTCDAmount.Value))));
                if (txtNetAmountIncludingOH.Text != "")
                {
                    txtNetAmountIncludingOH.Text = Math.Round(Convert.ToDecimal(txtNetAmountIncludingOH.Text), 2).ToString();
                }
                //if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
                //{
                //    txtNetAmountIncludingOH.Text = Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text)) + Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value));
                //}
                //else
                //{
                //    txtNetAmountIncludingOH.Text = "";
                //}
            }
            //else
            //{
            //    ajxmngr.Alert((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            //    return;
            //}
        }

        //protected void btnCalculateTCD_Click(object sender, EventArgs e)
        //{
        //    double varTotal;
        //    double varGrandTotal;
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    objWS_General = new WS_DentaSoft.WS_General();
        //    if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
        //        ViewState["Set_Edit_Delete_Column"] = true;
        //        grdReferenceDocItemDetails.Rebind();
        //        return;
        //    }
        //    if (objWS_General.Update_Into_TCD_Detail_DataSet((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //    {
        //        ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
        //        objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
        //        txtTCDAmount.Text = objWS_General.Compute_Net_Amount(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
        //        txtDiscountAmount.Text = objWS_General.Compute_Discount_Amount(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
        //        txtSuspenseAmount.Text = objWS_General.Compute_Suspense_Amount(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
        //        varTotal = Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDouble(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemTCDAmount.Text) + Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text);
        //        txtNetAmount.Text = varTotal.ToString();
        //        varGrandTotal = Convert.ToDouble(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) + Convert.ToDouble(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text);
        //        txtNetAmount.Text = varGrandTotal.ToString();
        //        grdInvoiceTCD.Rebind();
        //        CalculateTCDAmount((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet), Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text));
        //    }
        //}

        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
        {
            if (ViewState["ItemLevelTCDAmount"] != null)
            {
                hdfOtherGroupTCDAmount.Value = ViewState["ItemLevelTCDAmount"].ToString();
            }

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_Delete]) == false) //&& SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_GroupTCDID] != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_Amount]);
                    double varItemDiscount = ((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount);
                    if (Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_Amount]) == 0)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_TCDAmount] = 0;
                    }
                    else
                    {
                        double varTCDAmount;
                        if (varInvoiceTCDAmount == 0)
                        {
                            varTCDAmount = 0;
                        }
                        else
                        {
                            varTCDAmount = Math.Round(((varAmount * (varInvoiceTCDAmount == 0 ? 1 : varInvoiceTCDAmount)) / (varGrossAmount == 0 ? 1 : varGrossAmount)), 2);
                        }
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_TCDAmount] = varTCDAmount;
                        //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_ItemDiscountAmount] = ((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount);

                        double varIGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_IGSTRate]);
                        double varCGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_CGSTRate]);
                        double varSGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_SGSTRate]);

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_IGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varIGSTRate) / 100), 2);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_CGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varSGSTRate) / 100), 2);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_SGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varCGSTRate) / 100), 2);

                    }

                }
            }

            ViewState["MM_TGoodsReceipt_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
        }
        private void CalculateTCDAmount_New(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDAmount, double varGrossAmount)
        {
            if (ViewState["ItemLevelTCDAmount"] != null)
            {
                hdfOtherGroupTCDAmount.Value = ViewState["ItemLevelTCDAmount"].ToString();
            }

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_Delete]) == false) //&& SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_GroupTCDID] != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_Amount]);


                    if (Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_Amount]) == 0)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_StockTaxAmount] = 0;
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGoodsReceiptDetail].Rows[i][pconst_grdReferenceDocItemDetails_StockTaxAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);

                    }
                }
            }

            ViewState["MM_TGoodsReceipt_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
        }

        # endregion

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Focus_To_Next_Control(sender as TextBox);
                    //Set_Calendar_Property(sender as Control, varSelectedDate);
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

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpReceiptDate.ID)
        //    {
        //        calReceiptDate.VisibleDate = varDate;
        //        calReceiptDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpSupplierDocumentDate.ID)
        //    {
        //        calSupplierDocumentDate.VisibleDate = varDate;
        //        calSupplierDocumentDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //}

        //protected void calReceiptDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReceiptDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReceiptDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReceiptDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}

        //protected void calSupplierDocumentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceSupplierDocumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calSupplierDocumentDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpSupplierDocumentDate);
        //}

        protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtReversalDate);
        }
        protected void lnkbtnPrintBarcode_click(object sender, EventArgs e)
        {

            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            if (Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]) == "Kidsedent")
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_Kidsedent.rpt"));
            }
            else
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem.rpt"));
            }


            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                Convert.ToInt32(ViewState["GoodsReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceiptID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), "", txtGoodsReceiptNumber.Text, "", ""
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }


        }


        protected void grdGoodsReceipt_TCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdGoodsReceipt_TCD_Delete]) == false)//Srinivas
                    {
                        if (Convert.ToByte(row[pconst_grdGoodsReceipt_TCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row[pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate]) == true)
                        {
                            varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdGoodsReceipt_TCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdGoodsReceipt_TCD_Amount].ToString());
                        }
                        if (Convert.ToByte(row[pconst_grdGoodsReceipt_TCD_TCDTypeID]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                        {
                            varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdGoodsReceipt_TCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdGoodsReceipt_TCD_Amount].ToString());
                        }
                        if (Convert.ToBoolean(row[pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate]) == false)
                        {
                            varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdGoodsReceipt_TCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdGoodsReceipt_TCD_Amount].ToString());
                        }
                    }
                }
                if (e.Column.UniqueName == pconst_grdGoodsReceipt_TCD_Amount)
                {
                    e.Result = (varTotalAmount - varDiscountAmount).ToString();
                    lblTotalTaxAndChragesAmount.Text = (varTotalAmount).ToString();
                    lblExtTCDDiscountAmount.Text = varDiscountAmount.ToString();
                    lblExtTCDAmount.Text = (varTotalAmount - varDiscountAmount).ToString();
                }
            }

        }

        protected void grdGoodsReceipt_TCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdTCDDetail_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCD_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdGoodsReceipt_TCD_TCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdGoodsReceipt_TCD.ID);
            }
        }

        protected void grdGoodsReceipt_TCD_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_ExtTCD_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column_Ext_Invoice_TCD"] = true;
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
                ViewState["Set_Edit_Delete_Column_Ext_Invoice_TCD"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdGoodsReceipt_TCD.EditItems.Count != 0) || (grdGoodsReceipt_TCD.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

            }

        }

        protected void grdGoodsReceipt_TCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdGoodsReceipt_TCD.DataSource = (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0];
            }
        }

        protected void grdGoodsReceipt_TCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdGoodsReceipt_TCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdGoodsReceipt_TCD_TCDType].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdGoodsReceipt_TCD_TCDType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToByte((item[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if ((item[pconst_grdGoodsReceipt_TCD_Fixed].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdGoodsReceipt_TCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox), (item[pconst_grdGoodsReceipt_TCD_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdGoodsReceipt_TCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Ext_Invoice_TCD"] == true)
            {
                for (int i = 0; i < grdGoodsReceipt_TCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdGoodsReceipt_TCD, (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0], pconst_grdGoodsReceipt_TCD_Edit, pconst_grdGoodsReceipt_TCD_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Ext_Invoice_TCD"] = false;
            }
        }

        private void Update_ExtTCD_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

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
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdGoodsReceipt_TCD_Delete] = false;
                                DataSet_Row[pconst_grdGoodsReceipt_TCD_Edit] = false;
                                DataSet_Row[pconst_grdGoodsReceipt_TCD_CommonTCDDetailID] = 0;

                                if (Convert.ToByte(DataSet_Row[pconst_grdGoodsReceipt_TCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    DataSet_Row[pconst_grdGoodsReceipt_TCD_Value] = DataSet_Row[pconst_grdGoodsReceipt_TCD_Percentage];
                                }
                                if (Convert.ToByte(DataSet_Row[pconst_grdGoodsReceipt_TCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    DataSet_Row[pconst_grdGoodsReceipt_TCD_Value] = DataSet_Row[pconst_grdGoodsReceipt_TCD_Amount];
                                }

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdGoodsReceipt_TCD.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Convert.ToByte(DataSet_Row[pconst_grdGoodsReceipt_TCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    DataSet_Row[pconst_grdGoodsReceipt_TCD_Value] = DataSet_Row[pconst_grdGoodsReceipt_TCD_Percentage];
                                }
                                if (Convert.ToByte(DataSet_Row[pconst_grdGoodsReceipt_TCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    DataSet_Row[pconst_grdGoodsReceipt_TCD_Value] = DataSet_Row[pconst_grdGoodsReceipt_TCD_Amount];
                                }
                                DataSet_Row[pconst_grdGoodsReceipt_TCD_Edit] = true;
                                ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdGoodsReceipt_TCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdGoodsReceipt_TCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdGoodsReceipt_TCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdGoodsReceipt_TCD_Delete].ToString()));
                    ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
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
        protected void btnViewFile_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                string varFileType = "";

                if (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] != null && (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0 && item.ItemIndex != -1)
                {
                    //byte[] varImage = null;
                    string filepath = Convert.ToString((ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FilePath"]);
                    string filename = Convert.ToString((ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"]);
                    string ImageFile = filepath + filename;

                    //byte[] byteImage = GetBytesFromImage(ImageFile);

                    //varImage = byteImage;

                    varFileType = filename.Substring(filename.LastIndexOf('.') + 1);
                    viewPage(ImageFile, varFileType, filename);
                    //string varImageFile = ImageFile;
                    //if (varFileType.ToUpper() == "GIF" ||
                    //    varFileType.ToUpper() == "PNG" ||
                    //    varFileType.ToUpper() == "JPG" ||
                    //    varFileType.ToUpper() == "JPEG")
                    //{
                    //    if (varImage != null)
                    //    {
                    //        Session["QueryImage"] = varImage;
                    //        Page page = HttpContext.Current.CurrentHandler as Page;
                    //        ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFiles();", true);
                    //    }
                    //    else
                    //    {
                    //        ajxmngr.Alert("Preview Not Available");
                    //    }
                    //}
                    //else
                    //{


                    //    if (varFileType.ToUpper() == "PDF")
                    //    {
                    //        if (varImage != null)
                    //        {
                    //            Session["PDFContent"] = null;
                    //            Session["PDFContent"] = varImage;
                    //            Page page = HttpContext.Current.CurrentHandler as Page;
                    //            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                    //        }
                    //    }
                    //    if (varFileType.ToUpper() == "DOC" || varFileType.ToUpper() == "DOCX")
                    //    {
                    //        //ShowDocumentInBrowser(varImageFile);
                    //        if (varImage != null)
                    //        {
                    //            Session["WordContent"] = null;
                    //            Session["WordContent"] = varImageFile;
                    //            Page page = HttpContext.Current.CurrentHandler as Page;
                    //            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                    //        }
                    //    }
                    //    if (varFileType.ToUpper() == "XLS" || varFileType.ToUpper() == "XLSX")
                    //    {

                    //        if (varImage != null)
                    //        {
                    //            Session["ExcelContent"] = null;
                    //            Session["ExcelContent"] = varImageFile;
                    //            Page page = HttpContext.Current.CurrentHandler as Page;
                    //            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                    //        }
                    //    }
                    //}
                }
                else
                {
                    ajxmngr.Alert("File cannot be viewed at this stage, please save row first");
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        //void viewPage(string FilePath, string filetype)
        //{
        //    FileInfo myfile = new FileInfo(FilePath);
        //    if (myfile.Exists)
        //    {
        //        Response.ClearContent();
        //        Response.Buffer = true;
        //        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", myfile.Name));
        //        // Add the file size into the response header
        //        Response.AddHeader("Content-Length", myfile.Length.ToString());
        //        // Set the ContentType
        //        Response.ContentType = ReturnExtension(myfile.Extension.ToLower());
        //        // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
        //        Response.TransmitFile(myfile.FullName);
        //    }
        //    else
        //    {
        //        ajxmngr.Alert("File not available to download.");
        //    }
        //}

        void viewPage(string FilePath, string filetype, string filename)
        {
            string AzurePath = "";
            DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

            if (dsServerPath != null)
            {
                AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
            }
            if (!FilePath.Contains(AzurePath))
            {
                FileInfo myfile = new FileInfo(FilePath);
                if (myfile.Exists)
                {
                    Response.ClearContent();
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", myfile.Name));
                    // Add the file size into the response header
                    Response.AddHeader("Content-Length", myfile.Length.ToString());
                    // Set the ContentType
                    Response.ContentType = ReturnExtension(myfile.Extension.ToLower());
                    // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
                    Response.TransmitFile(myfile.FullName);
                }
                else
                {
                    ajxmngr.Alert("File not available to download.");
                }
            }
            else if (new BL_Common.AzureStorage().downloadFile_New(FilePath))
            {
                using (ZipFile zip = new ZipFile())
                {

                    string file = System.IO.Path.GetFileName(FilePath);
                    string downloadImagepath = @"C:\MyImages";
                    string finalFileName = string.Empty;
                    finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                    zip.AddFile(finalFileName, "Files").FileName = filename;

                    Response.ContentType = "application/zip";
                    Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(finalFileName) + ".zip"));
                    zip.Save(Response.OutputStream);

                    DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                    FileInfo[] args = dinfo.GetFiles();

                    for (int j = 0; j < args.Length; j++)
                    {
                        args[j].Delete();
                    }

                    Response.End();
                }
            }
        }

        //private bool downloadFile(string url)
        //{
        //    bool downloadresult = false;
        //    try
        //    {
        //        string file = System.IO.Path.GetFileName(url);

        //        var webClient = new WebClient();
        //        byte[] imageBytes = webClient.DownloadData(url);

        //        string downloadImagepath = @"C:\MyImages";
        //        string finalFileName = string.Empty;
        //        string directoryTomake;
        //        finalFileName = System.IO.Path.Combine(downloadImagepath, file);
        //        directoryTomake = downloadImagepath;

        //        if (!(Directory.Exists(directoryTomake)))
        //            Directory.CreateDirectory(directoryTomake);

        //        if (file != null)
        //        {
        //            try
        //            {
        //                using (var fileStream = System.IO.File.Create(finalFileName))
        //                {
        //                    using (BinaryWriter bw = new BinaryWriter(fileStream))
        //                    {
        //                        bw.Write(imageBytes); bw.Close();
        //                        downloadresult = true;
        //                    }
        //                }
        //            }
        //            catch (Exception)
        //            {

        //                downloadresult = false;
        //            }
        //        }
        //        DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
        //        FileInfo[] args = dinfo.GetFiles();

        //        for (int j = 0; j < args.Length; j++)
        //        {
        //            args[j].Delete();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        downloadresult = false;
        //    }
        //    return downloadresult;
        //}

        private string ReturnExtension(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                case ".log":
                    return "text/HTML";
                case ".txt":
                    return "text/plain";
                case ".doc":
                    return "application/ms-word";
                case ".tiff":
                case ".tif":
                    return "image/tiff";
                case ".asf":
                    return "video/x-ms-asf";
                case ".avi":
                    return "video/avi";
                case ".zip":
                    return "application/zip";
                case ".xls":
                case ".csv":
                    return "application/vnd.ms-excel";
                case ".gif":
                    return "image/gif";
                case ".jpg":
                case "jpeg":
                    return "image/jpeg";
                case ".bmp":
                    return "image/bmp";
                case ".wav":
                    return "audio/wav";
                case ".mp3":
                    return "audio/mpeg3";
                case ".mpg":
                case "mpeg":
                    return "video/mpeg";
                case ".rtf":
                    return "application/rtf";
                case ".asp":
                    return "text/asp";
                case ".pdf":
                    return "application/pdf";
                case ".fdf":
                    return "application/vnd.fdf";
                case ".ppt":
                    return "application/mspowerpoint";
                case ".dwg":
                    return "image/vnd.dwg";
                case ".msg":
                    return "application/msoutlook";
                case ".xml":
                case ".sdxl":
                    return "application/xml";
                case ".xdp":
                    return "application/vnd.adobe.xdp+xml";
                default:
                    return "application/octet-stream";
            }
        }

        #region Assets Associated Information

        protected void grdAssetDetails_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_grdAssetDetails"]) == true)
            {
                for (int i = 0; i < grdAssetDetails.Items.Count; i++)
                {
                    grdAssetDetails.Items[i].Edit = true;
                }
                ViewState["Set_Edit_grdAssetDetails"] = false;
                grdAssetDetails.Rebind();
            }
        }

        protected void grdAssetDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssetDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
        }

        protected void grdAssetDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetDetails.DataSource = (ViewState["Dataset_MySQLDataSet"] as DataSet).Tables[0];
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    DataSet ds_AssetINfo = new DataSet();
                    ds_AssetINfo = (ViewState["Dataset_MySQLDataSet"] as DataSet);

                    bool isRepeatedSerialNo = false;
                    DataTable dt = new DataTable();
                    dt = ds_AssetINfo.Tables[0];
                    DataTable TableSerialNoNotBlank = null;
                    if (dt.AsEnumerable().Where(r => r.Field<string>("SerialNo") != "").Count() > 0)
                    {
                        TableSerialNoNotBlank = dt.AsEnumerable().Where(r => r.Field<string>("SerialNo") != "").CopyToDataTable();
                    }

                    if (TableSerialNoNotBlank != null)
                    {

                        foreach (DataRow row in TableSerialNoNotBlank.Rows)
                        {
                            var varBarcodeNo = row.Field<string>("BarcodeNo");
                            var varSerialNo = row.Field<string>("SerialNo");

                            IEnumerable<DataRow> rows = TableSerialNoNotBlank.AsEnumerable()
                             .Where(r => r.Field<string>("BarcodeNo") != varBarcodeNo
                              && r.Field<string>("SerialNo") == varSerialNo);

                            if (rows.Count() > 0)
                            {
                                ajxmngr.Alert("Repeated Serial Number :-" + varSerialNo);
                                isRepeatedSerialNo = true;
                                tltpAssetDetails.Show();
                                return;
                            }

                        }
                    }

                    //ds or dt                    Serialno!= ''

                    //    dt -- for loop
                    //    1 st row barcode and  serial no nikalega -- variable mai set karega
                    //    ye serial no dt mai check karenge  barcode != 1

                    //linq     select serialno from table where BarcodeLib !='r' and serial no = '1st row'

                    //    row exists then give alert

                    if (isRepeatedSerialNo == false)
                    {
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_RepeatedSerialNumbers(ds_AssetINfo);


                        // Condition to check if dataset tables contains data or not
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                        {
                            string varBarcodeNo = "";
                            string ConBarcodeNo = "";
                            foreach (DataRow dr in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                            {
                                varBarcodeNo = dr["BarcodeNo"].ToString();
                                ConBarcodeNo += varBarcodeNo + ",";
                            }
                            ajxmngr.Alert("Serial Number alread exist in system for Barcode No :- " + ConBarcodeNo);
                            //tltpAssetDetails.Show();
                            //return;
                        }
                        else
                        {

                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            objWS_MaterialManagement.Save_Asset_Associated_Information((ViewState["Dataset_MySQLDataSet"] as DataSet), 0);
                            //grdAssetDetails.DataSource = objWS_MaterialManagement.Search_Asset_Associated_Information(
                            //(short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                            //grdAssetDetails.DataBind();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAssociatedInfo);
                            ajxmngr.Alert("Information update successfuly.");

                        }
                        tltpAssetDetails.Show();
                    }
                }



            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        bool IsFoundSerialNoBlank = false;
        protected void btnAutoGenertaeSerialNo_Click(object sender, EventArgs e)
        {
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (IsFoundSerialNoBlank == true)
                    {

                        objWS_MaterialManagement.Save_Asset_Associated_Information((ViewState["Dataset_MySQLDataSet"] as DataSet), 1);
                        grdAssetDetails.DataSource = objWS_MaterialManagement.Search_Asset_Associated_Information(
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                        grdAssetDetails.DataBind();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAssociatedInfo);
                        ajxmngr.Alert("Information update successfuly.");
                    }
                    else
                    {
                        ajxmngr.Alert("At Least One Serial No of Barcode Should Be Empty.");

                    }

                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        protected void btnAssociatedInfo_click(object sender, EventArgs e)
        {
            try
            {
                ViewState["Set_Edit_grdAssetDetails"] = true;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet Dataset_MySQLDataSet = new DataSet();
                Dataset_MySQLDataSet = objWS_MaterialManagement.Search_Asset_Associated_Information(
                5006, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                grdAssetDetails.DataSource = Dataset_MySQLDataSet;
                grdAssetDetails.DataBind();
                ViewState["Dataset_MySQLDataSet"] = Dataset_MySQLDataSet;
                if (Dataset_MySQLDataSet.Tables[0].Rows.Count > 0)
                {
                    tltpAssetDetails.Show();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetDetails);
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAssociatedInfo);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["Dataset_MySQLDataSet"] as DataSet);

                for (int i = 0; i < grdAssetDetails.Items.Count; i++)
                {
                    //for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                    //{
                    //    if ((grdAssetDetails.Items[i]["BarcodeNo"].Controls[0] as TextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j]["BarcodeNo"].ToString())
                    //    {


                    string SerialNo = (grdAssetDetails.Items[i]["SerialNo"].Controls[0] as TextBox).Text;
                    if (SerialNo == "")
                    {
                        IsFoundSerialNoBlank = true;
                    }

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"] = SerialNo;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarantyInDays"] = (grdAssetDetails.Items[i]["WarantyInDays"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdAssetDetails.Items[i]["WarantyInDays"].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["remark"] = (grdAssetDetails.Items[i]["remark"].Controls[0] as TextBox).Text;
                    if ((grdAssetDetails.Items[i]["PurchaseDate"].Controls[0] as RadDatePicker).SelectedDate != null)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseDate"] = (grdAssetDetails.Items[i]["PurchaseDate"].Controls[0] as RadDatePicker).SelectedDate;
                    }
                    //  }
                    // }
                }
                ViewState["Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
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



        #endregion

        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            if (dtpFromDate.SelectedDate != null && dtpToDate.SelectedDate != null)
            {
                //Make a DB Call to get the details and then export to excel the output datatable.
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().Get_MM_Common_InvoiceDetail(5006, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

                string FileName = "GoodsReceipt";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    dt = ds.Tables[0];
                    foreach (DataColumn dc in dt.Columns)
                    {
                        HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                    int i;
                    foreach (DataRow dr in dt.Rows)
                    {
                        sTab = "";
                        for (i = 0; i < dt.Columns.Count; i++)
                        {
                            HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                            sTab = "\t";
                        }
                        HttpContext.Current.Response.Write("\n");
                    }
                    HttpContext.Current.Response.End();
                }
            }
            else
            {
                ajxmngr.Alert("Please select both dates to export.");
            }
        }

        protected void chkSupplierOrderInvoice_CheckedChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (chkSupplierOrderInvoice.Checked == true)
            {
                cmbNumberingSystemsoi.Enabled = true;
                lblNumberingSystemsoi.Font.Bold = true;
                lblSupplierinvno.Font.Bold = true;
                txtSupplierinvno.Enabled = true;
                lblSOITransactionNo.Font.Bold = true;
                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemsoi, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                }
                else
                {
                    ajxmngr.Alert("Please Provide Organization Unit..");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                cmbNumberingSystemsoi.Enabled = false;
                lblNumberingSystemsoi.Font.Bold = false;
                lblSupplierinvno.Font.Bold = false;
                txtSupplierinvno.Enabled = false;
                lblSOITransactionNo.Font.Bold = false;
                cmbNumberingSystemsoi.SelectedValue = "0";
                txtSupplierinvno.Text = "";
                lnkbtnSOITransactionNo.Text = "";
            }
        }
        protected void lnkbtnSOITransactionNo_Click(object sender, EventArgs e)
        {
            string varSOITranstionNo;
            varSOITranstionNo = lnkbtnSOITransactionNo.Text;
            if (varSOITranstionNo != "")
            {
                DateTime vardtpSupplier = Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate == null ? System.DateTime.Now : dtpSupplierDocumentDate.SelectedDate);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_SupplierOrderInvoice('" + varSOITranstionNo + "','" + vardtpSupplier + "');", true);
            }
        }


        protected void lnkbtnCostCenter_Click(object sender, EventArgs e)
        {

            if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Supplier Type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                return;
            }
            if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfSupplierID.Value == "")
            {
                ajxmngr.Alert("Please Provide Supplier");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }
            if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Provide Supplier Name");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                return;
            }

            if (txtGrossAmount.Text == "")
            {
                ajxmngr.Alert("Please Provide Gross Amount");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGrossAmount);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(-1," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) + "," + Convert.ToInt32(ViewState["GoodsReceiptID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtSupplierCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtSupplierDescription.Text.Trim() == "" ? txtSupplierName.Text.Trim() : txtSupplierDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text.Trim())) + "',0,false)", true);
        }

        protected void txtTCD_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdGoodsReceipt_TCD_TCDCode.ToString()), out My_DataRow, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), 0, 0, "", (sender as TextBox).Text, 0, 0, false, 0, 0, 0, 0, "", false, true, 0);
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDType].Controls[0] as TextBox).Text = My_DataRow["Type"].ToString();

            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDTypeID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDBasisID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAppliedOnID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAccountRuleID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_RoundTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RoundTypeID"].ToString();

            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDLevelID].Controls[0] as RadNumericTextBox).Text = Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL).ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["HasEffectOnNetRate"]);
                (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Fixed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["Fixed"]);
                (varGridEditableItem[pconst_grdGoodsReceipt_TCD_SlabBased].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["SlabBased"]);


                if (Convert.ToByte((varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).Text = "";

                }
                if (Convert.ToByte((varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).Text = "";
                }

                if ((varGridEditableItem[pconst_grdGoodsReceipt_TCD_Fixed].Controls[0] as CheckBox).Checked == true)
                {
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox));

            }
        }

        protected void btnUpdateExtTCD_Click(object sender, EventArgs e)
        {
            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                btnCalculate_Click(null, null);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (Convert.ToDecimal(lblExtTCDAmount.Text == "" ? "0" : lblExtTCDAmount.Text) == 0)
                {
                    ajxmngr.Alert("TCD Amount Must Be More than Zero");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdateExtTCD);
                    return;
                }
                int varError_Number = 0;

                varError_Number = objWS_MaterialManagement.Save_GoodsReceipt_TCD(0,
                Convert.ToInt16(5006),
                Convert.ToInt32(ViewState["GoodsReceiptID"]),
                Convert.ToInt32(ViewState["ReferenceID"]),
                0, 0, (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet));

                varError_Number = objWS_MaterialManagement.Update_GoodsReceipt_TCD_ItemWise(0,
                Convert.ToInt16(5006),
                Convert.ToInt32(ViewState["GoodsReceiptID"]),
                Convert.ToInt32(ViewState["ReferenceID"]),
                Convert.ToDecimal(lblExtTCDAmount.Text == "" ? "0" : lblExtTCDAmount.Text),
                Convert.ToDecimal(ViewState["NetAmount"]), 0, txtBillOfEntryNumber.Text);

                if (varError_Number == 0)
                {
                    lblMessage.Text = "External TCD Confirmed Successfully";
                    ajxmngr.Alert("External TCD Confirmed Successfully");
                    Set_Grid_Value_From_DataSet_Invoice_TCD_New(false, 5006, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                    //btnRefresh_Click(sender, e);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);

                }
                else
                {
                    ajxmngr.Alert("External TCD Confirmed Failed");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdateExtTCD);
                }

            }
        }

        protected void lnkbtnFile_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string FileName = imgbtnview.Text;
            ViewState["GRNo"] = txtGoodsReceiptNumber.Text;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + Convert.ToString(ViewState["GRNo"]) + "','" + FileName + "',1);", true);
        }

        protected void btnUpdateRate_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

           


            if (txtSupplierinvno.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Provide Supplier inv no.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierinvno);
                return;
            }
            if (dtpSupplierDocumentDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Select Supplier Inv. Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierDocumentDate);
                return;
            }
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                                                Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                                                objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                                                Convert.ToDateTime(dtpReceiptDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                                                0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    ajxmngr.Alert("General Ledger Account is not available for : " + txtSupplierCode.Text);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    return;
                }



                if ((ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet).Tables[0].Rows)
                    {
                        if (Convert.ToBoolean(row[pconst_grdReferenceDocItemDetails_Delete]) == false)
                        {

                            // varAcceptedQuantity = varAcceptedQuantity + Convert.ToDecimal(row[pconst_grdReferenceDocItemDetails_ItemID]);

                            DataSet dsMM_TDirectSale_GetItemGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), Convert.ToInt32(row[pconst_grdReferenceDocItemDetails_ItemID]),
                          0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)
                                 , objLogin_Information.LoginOrganizationUnitID);


                            if (dsMM_TDirectSale_GetItemGSTRate != null)
                            {

                                if (dsMM_TDirectSale_GetItemGSTRate != null && dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count > 0)
                                {
                                    for (int i = 0; i < dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count; i++)
                                    {
                                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString()),
                                                            objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                                            Convert.ToDateTime(dtpReceiptDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                             Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        {

                                            ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[0]["TypeCode"].ToString());
                                            //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                            return;
                                        }
                                        if (cmbCurrency.SelectedValue == objLogin_Information.LocalCurrencyID.ToString())
                                        {
                                            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDID"].ToString()),
                                                 objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                                 Convert.ToDateTime(dtpReceiptDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase,
                                                 (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                  Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                            {
                                                ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDCode"]);
                                                return;
                                            }
                                        }
                                    }
                                }
                            }



                        }
                    }

                }

                if ((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet) != null && (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdGoodsReceipt_TCD_Delete]) == false &&
                        //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                        Convert.ToByte((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                        BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0,
                            Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                            Convert.ToDateTime(dtpReceiptDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCD"]);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);
                            return;
                        }

                    }
                }

                btnCalculateTCD_Click(sender, e);

                for (int i = 0; i < (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdGoodsReceipt_TCD_Edit] = true;
                }
                
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

               

                if (objWS_MaterialManagement.MM_TUpdateDetails_AfterAuthorize(5006, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["GoodsReceiptID"]), objLogin_Information.LoginUserID,
                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                (ViewState["MM_TGoodsReceipt_Detail_Dataset"] as DataSet), (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet)
                , Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim()))
                , Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["SOIReferenceID"])
                , txtBillOfEntryNumber.Text.Trim(), txtSupplierinvno.Text.Trim(),
               Convert.ToDateTime(dtpSupplierDocumentDate.SelectedDate),
               Convert.ToDecimal(txtStockTaxAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockTaxAmt.Text)),
               Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGSTAmount.Text))) == 0)
                {

                }
                ajxmngr.Alert("Updated successfully");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGoodsReceiptNumber);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdGoodsReceipt_TCD, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0], pconst_grdGoodsReceipt_TCD_TCDCode, pconst_grdGoodsReceipt_TCD_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGoodsReceipt_TCD);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdGoodsReceipt_TCD, (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdGoodsReceipt_TCD_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], 2) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGoodsReceipt_TCD);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    for (int i = 0; i < (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                        {
                            if ((ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["FileName"].ToString() == "" ||
                                (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["FilePath"].ToString() == "")
                            {
                                ajxmngr.Alert("Attachement is Mandatory for each TCD Types before Confirm");
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (grdGoodsReceipt_TCD.Items.Count == 0)
                {
                    ajxmngr.Alert("For TCD Calculation Please Provide TCD Details in Grid");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGoodsReceipt_TCD);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    return;
                }
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();
                //if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet), grdGoodsReceipt_TCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                // ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount(
                Convert.ToDecimal(ViewState["NetAmount"]), // total amount
                0, (ViewState["GoodsReceipt_Invoice_Ext_TCD_DataSet"] as DataSet).Tables[0], null, null, false);
                grdGoodsReceipt_TCD.Rebind();
                //}

            }
        }

        protected void btnUpdatelotnumber_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

                int varItemID = Convert.ToInt32((item[grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TUpdatelotnumber('" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt + "','" + Convert.ToInt32(ViewState["GoodsReceiptID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varItemID + "');", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
        }

        protected void btnUpdatelotnumbertooltip_Click(object sender, EventArgs e)
        {

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ViewState["Set_Edit_grdUpdatelotnumber"] = true;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet Dataset_MySQL_DataSet = new DataSet();
                Dataset_MySQL_DataSet = objWS_MaterialManagement.LotNumber_Barcode(
                Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), 0);
                grdUpdatelotnumber.DataSource = Dataset_MySQL_DataSet;
                grdUpdatelotnumber.DataBind();
                ViewState["LotNumber_Dataset_MySQLDataSet"] = Dataset_MySQL_DataSet;

                for (int i = 0; i < Dataset_MySQL_DataSet.Tables[0].Rows.Count; i++)
                {
                    if (((Dataset_MySQL_DataSet.Tables[0].Rows[i]["LotNoExpiryDate"]).ToString() == "") ||
                        (Convert.ToDateTime((Dataset_MySQL_DataSet.Tables[0].Rows[i]["LotNoExpiryDate"])) == objLogin_Information.NullDate))
                        (Dataset_MySQL_DataSet.Tables[0].Rows[i]["LotNoExpiryDate"]) = System.DBNull.Value;

                    if (((Dataset_MySQL_DataSet.Tables[0].Rows[i]["ManufacturingDate"]).ToString() == "") ||
                       (Convert.ToDateTime((Dataset_MySQL_DataSet.Tables[0].Rows[i]["ManufacturingDate"])) == objLogin_Information.NullDate))
                        (Dataset_MySQL_DataSet.Tables[0].Rows[i]["ManufacturingDate"]) = System.DBNull.Value;
                }

                if (Dataset_MySQL_DataSet.Tables[0].Rows.Count > 0)
                {
                    divfileupload.Visible = true;
                    divmanualupload.Visible = false;
                    lnkbtnViewErrorDetails.Visible = false;
                    tltpLotNumberDetails.Show();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUpdatelotnumber);
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnupdateLOTNumber);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }



        protected void grdUpdatelotnumber_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_grdUpdatelotnumber"]) == true)
            {
                for (int i = 0; i < grdUpdatelotnumber.Items.Count; i++)
                {
                    grdUpdatelotnumber.Items[i].Edit = true;
                }
                ViewState["Set_Edit_grdUpdatelotnumber"] = false;
                grdUpdatelotnumber.Rebind();
            }
        }

        protected void grdUpdatelotnumber_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem))
                {
                    (item["SequenceNumber"].Controls[0] as RadNumericTextBox).Enabled = false;
                    (item["SequenceNumber"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;


                    (item["LotNo"].Controls[0] as TextBox).Enabled = false;
                    (item["LotNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {

                    (item["SequenceNumber"].Controls[0] as RadNumericTextBox).Enabled = true;
                    (item["SequenceNumber"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;


                    (item["LotNo"].Controls[0] as TextBox).Enabled = true;
                    (item["LotNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                RadDatePicker rdp = item["LotNoExpiryDate"].Controls[0] as RadDatePicker;
                rdp.ZIndex = 9999;

            }


            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdUpdatelotnumber, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
        }

        protected void grdUpdatelotnumber_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUpdatelotnumber.DataSource = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0];
            }
        }

        protected void chkSetLotNumber_CheckedChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem))
            {
                txtLotNumber.Text = "";
                txtSequence.Text = "";
                txtLotNumber.ReadOnly = true;
                txtSequence.ReadOnly = true;
            }
            else
            {
                if (chkSetLotNumber.Checked == true)
                {
                    txtLotNumber.ReadOnly = false;
                    txtSequence.ReadOnly = false;
                    dtpSelectAll.Enabled = true;
                    dtpMfgDate.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLotNumber);
                }
                else
                {
                    txtLotNumber.ReadOnly = true;
                    txtLotNumber.Text = "";
                    txtSequence.Text = "";
                    dtpSelectAll.Enabled = false;
                    dtpSelectAll.SelectedDate = null;
                    dtpMfgDate.Enabled = false;
                    dtpMfgDate.SelectedDate = null;
                }
            }
        }
        protected void btnok_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (chkSetLotNumber.Checked == true && txtLotNumber.Text == "")
            {
                ajxmngr.Alert("Please Provide Lot Number.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLotNumber);
            }
            else
            {
                for (int i = 0; i < (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["LotNo"]) = txtLotNumber.Text;
                    ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["SequenceNumber"]) = txtSequence.Text == "" ? "0" : txtSequence.Text;
                    if (dtpSelectAll.SelectedDate != null)
                        ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["LotNoExpiryDate"]) = dtpSelectAll.SelectedDate;


                    else
                        ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["LotNoExpiryDate"]) = System.DBNull.Value;


                    if (dtpMfgDate.SelectedDate != null)
                        ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["ManufacturingDate"]) = dtpMfgDate.SelectedDate;


                    else
                        ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["ManufacturingDate"]) = System.DBNull.Value;


                }
                grdUpdatelotnumber.DataSource = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet);
                grdUpdatelotnumber.DataBind();
            }
        }
        protected void btnUpdatelotNumberdetail_Click(object sender, EventArgs e)
        {
            try
            {
                if ((Update_Into_Detail_DataSet_LotNumber() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    objWS_MaterialManagement.Update_LotItemBarCode_Information((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])
                        );
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdatelotNumberdetail);
                    ajxmngr.Alert("Information update successfuly.");
                    // btnUpdatelotnumber_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_LotNumber()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet);
                for (int i = 0; i < grdUpdatelotnumber.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNo"] = (grdUpdatelotnumber.Items[i]["LotNo"].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNoExpiryDate"] = (grdUpdatelotnumber.Items[i]["LotNoExpiryDate"].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdUpdatelotnumber.Items[i]["LotNoExpiryDate"].Controls[0] as RadDatePicker).SelectedDate;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNumber"] = (grdUpdatelotnumber.Items[i]["SequenceNumber"].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdUpdatelotnumber.Items[i]["SequenceNumber"].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ManufacturingDate"] = (grdUpdatelotnumber.Items[i]["LotNoExpiryDate"].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdUpdatelotnumber.Items[i]["ManufacturingDate"].Controls[0] as RadDatePicker).SelectedDate;
                }
                ViewState["LotNumber_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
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
        protected void btnAccountEffect_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, lnkbtnSOITransactionNo.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierOrderInvoice_Reversal);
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

        protected void btnShowBarcodeDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["Set_Edit_ShowBarcodeDetail"] = true;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_goodsreceipt_Barcode_Status(txtGoodsReceiptNumber.Text.Trim());
            grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information;
            grdFinanceReport.DataBind();
            ViewState["Dataset_ShowBarcodeDetail"] = SQL_MyDataSet_Detail_Information;

            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                tltpAccountEffect1.Visible = true;
                tltpAccountEffect1.Show();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetDetails);
            }
            else
            {
                ajxmngr.Alert("Nothing to display.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAssociatedInfo);
            }
        }

        protected void grdFinanceReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFinanceReport.DataSource = (ViewState["Dataset_ShowBarcodeDetail"] as DataSet).Tables[0];
            }
        }

        protected void grdFinanceReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdFinanceReport.Rebind();
        }

        protected void grdFinanceReport_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_ShowBarcodeDetail"]) == true)
            {
                for (int i = 0; i < grdAssetDetails.Items.Count; i++)
                {
                    grdAssetDetails.Items[i].Edit = true;
                }
                ViewState["Set_Edit_ShowBarcodeDetail"] = false;
                grdFinanceReport.Rebind();
            }
            ;
        }

        protected void btnInspection_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

                int varItemID = Convert.ToInt32((item[grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text);
                int varGoodsReceiptDatailID = Convert.ToInt32((item[grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_GoodsReceiptDetailID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_GoodsReceiptDetailID].UniqueName].Controls[0] as RadNumericTextBox).Text);
                string varItem = (item[grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdReferenceDocItemDetails.Columns[pconst_grdReferenceDocItemDetails_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text;

                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TInspection('" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt + "','" + Convert.ToInt32(ViewState["GoodsReceiptID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varItemID + "','" + varGoodsReceiptDatailID + "','" + varItem + "');", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
        }

        protected void btnInspectionReport_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_tgoodsreceipt_Inspection.rpt"));
            if (objWS_Report.Goods_Reciepts_IR(Session, this, myReportDocument, txtGoodsReceiptNumber.Text) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void dtpReceiptDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpReceiptDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), Convert.ToInt32(objLogin_Information.LoginUserID), dtpReceiptDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpReceiptDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                return;
            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void grdAccountEffect_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountEffect);

                }

            }
            //End

        }

        protected void grdFinanceReport_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);

                }

            }
            //End
        }

        protected void cmbLotNumberUpdateType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbLotNumberUpdateType.SelectedValue == "1") //file upload
            {
                divfileupload.Visible = true;
                divmanualupload.Visible = false;

            }
            else
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet);
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 100)
                {
                    ajxmngr.Alert("Barcode number has More than 100 Rows Manual Update  not Allow..");
                    cmbLotNumberUpdateType.SelectedValue = "1";
                    divfileupload.Visible = true;
                    divmanualupload.Visible = false;
                }
                else
                {
                    divfileupload.Visible = false;
                    divmanualupload.Visible = true;
                }


            }

        }
        protected void btnExports_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            ds = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet);
            DataTable dt = new DataTable();
            dt = ds.Tables[0].Copy();
            dt.Columns.Remove("ItemID");
            // dt.Columns.Remove("Code");
            dt.Columns.Remove("BarcodeDetailID");
            dt.Columns.Remove("BarcodeID");
            dt.Columns.Remove("ReferenceID");
            dt.Columns.Remove("SequenceNumber");
            dt.Columns.Remove("ModifyBy");
            dt.Columns.Remove("ModificationDate");
            dt.Columns.Remove("OrganizationUnitID");
            dt.Columns.Remove("Item");
            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(dt);
                ws.Name = "UpdateLotNumber";
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=UpdateLotNumber.xlsx");
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //DataSet ds = new DataSet();
            //ds = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet);
            //if (ds.Tables.Count > 0)
            //{

            //    if (ds.Tables[0].Rows.Count > 0)
            //    {
            //        DataTable dt = new DataTable();
            //        dt = ds.Tables[0].Copy();
            //        dt.Columns.Remove("ItemID");
            //        dt.Columns.Remove("Code");
            //        dt.Columns.Remove("BarcodeDetailID");
            //        dt.Columns.Remove("BarcodeID");
            //        dt.Columns.Remove("ReferenceID");
            //        dt.Columns.Remove("SequenceNumber");
            //        dt.Columns.Remove("ModifyBy");
            //        dt.Columns.Remove("ModificationDate");
            //        dt.Columns.Remove("OrganizationUnitID");
            //        dt.Columns.Remove("Item");

            //        // string FileName = "UpdateLotNumber" + "_" + txtGoodsReceiptNumber.Text;
            //        string FileName = "UpdateLotNumber";
            //        string attachment = "attachment; filename=" + FileName + ".xls";
            //        HttpContext.Current.Response.Clear();
            //       // HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            //        HttpContext.Current.Response.AddHeader("Content-Disposition", attachment);
            //        HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            //      //  HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //        string sTab = "";
            //        foreach (DataColumn dc in dt.Columns)
            //        {
            //            HttpContext.Current.Response.Write(sTab + dc.ColumnName);
            //            sTab = "\t";
            //        }
            //        HttpContext.Current.Response.Write("\n");
            //        int i;
            //        foreach (DataRow dr in dt.Rows)
            //        {
            //            sTab = "";
            //            string varValue = "";
            //            for (i = 0; i < dt.Columns.Count; i++)
            //            {
            //                if (dt.Columns[i].ColumnName == "LotNoExpiryDate")
            //                {
            //                    DateTime date = (Convert.ToDateTime(dr[i]));
            //                    varValue = (date).ToString("dd/MM/yyyy");
            //                }
            //                else
            //                {
            //                    varValue = dr[i].ToString();
            //                }
            //                varValue = dr[i].ToString();
            //                HttpContext.Current.Response.Write(sTab + varValue);
            //                sTab = "\t";
            //            }
            //            HttpContext.Current.Response.Write("\n");
            //        }
            //        HttpContext.Current.Response.End();

            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLotNumberUpdateType);
            //        ajxmngr.Alert("Nothing To Export");
            //    }
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLotNumberUpdateType);
            //    ajxmngr.Alert("Nothing To Export");
            //}

        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            DataSet ds_LotNumber = new DataSet();
            ds_LotNumber = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet);
            ViewState["Grid_Result"] = null;

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "UpdateLotNumber")
                    {
                        ajxmngr.Alert("File name is not same as dowloaded file name.");
                        return;
                    }

                    strFileType = ".xlsx";//".xlsx";
                    strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 5) + ".xlsx";// ".xlsx";
                    fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                    strNewPath = Server.MapPath("~/Import/" + strFileName);

                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    string varErrorMessage;
                    ds_result = objWS_MaterialManagement.MM_GoodReceipt_UpdateLotNumberFromExcelFile(
                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                  ds_LotNumber,
                                 out varErrorMessage
                               );

                    if (varErrorMessage == "")
                    {
                        ViewState["MM_MItem_UploadErrorDetails"] = ds_result;


                        if (ds_result != null && ds_result.Tables[1].Rows.Count > 0)
                        {
                            string varMessage = Convert.ToString(ds_result.Tables[1].Rows[0]["Message"]);

                            if (ds_result != null && Convert.ToBoolean(ds_result.Tables[1].Rows[0]["IsSuccess"]) == true)
                            {
                                lnkbtnViewErrorDetails.Visible = false;
                                tltpLotNumberDetails.Show();
                                ajxmngr.Alert(varMessage);
                            }
                            else
                            {
                                lnkbtnViewErrorDetails.Visible = true;
                                tltpLotNumberDetails.Show();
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
            grdUploadErrorDetails.DataSource = (ViewState["MM_MItem_UploadErrorDetails"] as DataSet).Tables[0];
            grdUploadErrorDetails.DataBind();
            tltpLotNumberDetails.Show();
            tltpImportErrorDetails.Show();
        }
        protected void grdUploadErrorDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdUploadErrorDetails.ExportSettings.FileName = "Error Details";
        }


        protected void btnExportToExcelError_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            ds = (ViewState["MM_MItem_UploadErrorDetails"] as DataSet);
            DataTable dt = new DataTable();
            dt = ds.Tables[0].Copy();

            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(dt);
                ws.Name = "UpdateLotNumber_Error";
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=UpdateLotNumber_Error.xlsx");
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }

        //below Code For Conformation 
        //public void OnConfirm(object sender, EventArgs e)
        //{
        //    string  confirmValue = Request.Form["confirm_value"];
        //    string[] arrStr = confirmValue.Split(',');
        //    string result = arrStr[arrStr.Length - 1];

        //    if (result == "Yes")
        //    {
        //        btnAutoGenertaeSerialNo_Click(null, null);
        //        tltpAssetDetails.Show();
        //        // this.Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('You clicked YES!')", true);
        //    }
        //    else
        //    {
        //        //this.Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('You clicked NO!')", true);
        //        tltpAssetDetails.Show();

        //    }

        //}

        protected void lnkbtnPrintBarcodeSerialNo_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_barcodeserialnumber.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                1, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                Convert.ToInt32(ViewState["GoodsReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceiptID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), "", txtGoodsReceiptNumber.Text, "", ""
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void lnkbtnPrintNewBarcode_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            if (Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]) == "Kidsedent")
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_Kidsedent.rpt"));
            }
            else
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_New.rpt"));
            }


            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                Convert.ToInt32(ViewState["GoodsReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceiptID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), "", txtGoodsReceiptNumber.Text, "", ""
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        //protected void btnAttached_Click(object sender, EventArgs e)
        //{
        //    HttpPostedFile file = Request.Files["myFile"];

        //    //check file was submitted
        //    if (file != null && file.ContentLength > 0)
        //    {
        //        string fname = Path.GetFileName(file.FileName);
        //        file.SaveAs(Server.MapPath(Path.Combine("~/App_Data/", fname)));
        //    }

        //}
    }
}


