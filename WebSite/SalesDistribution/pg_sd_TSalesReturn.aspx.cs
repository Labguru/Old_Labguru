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

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TSalesReturn : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_TSaleReturn = 0;
        const byte pconstDataSet_Table_SD_TSaleReturndetail = 0;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        const byte varConstNewRow = 0;
        const byte varConstOrganizationUnit = 1;
        const byte varConstWarehouse = 2;
        const byte varConstStorageLocation = 3;

        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_SaleReturnDetailID = "SaleReturnDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_SaleReturnID = "SaleReturnID";
        const string pconst_grdItemInformation_RefDocSoftwaresubcomponentID = "RefDocSoftwaresubcomponentID";
        const string pconst_grdItemInformation_RefDocID = "RefDocID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";


        const string pconst_grdItemInformation_BarcodeID = "BarcodeID";
        const string pconst_grdItemInformation_BarcodeNo = "BarcodeNo";

        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        //const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_ItemComp = "Item#";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_Item1 = "Item1";
        const string pconst_grdItemInformation_Item1Comp = "Item1#";

        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_ReturnUnits = "ReturnUnits#";
        const string pconst_grdItemInformation_ReturnUnits_Not_Compulsory = "ReturnUnits";
        //const string pconst_grdItemInformation_NetSaleReturnRateIncludingOtherTCD = "NetSaleReturnRateIncludingOtherTCD";
        const string pconst_grdItemInformation_AdhocCost = "AdhocCost";
        const string pconst_grdItemInformation_AdhocCostComp = "AdhocCost#";
        const string pconst_grdItemInformation_NetSaleRate = "NetSaleRate";
        const string pconst_grdItemInformation_Rate = "Rate";
        const string pconst_grdItemInformation_CompareRate = "CompareRate";
        const string pconst_grdItemInformation_PenaltyAmount = "PenaltyAmount";
        const string pconst_grdItemInformation_Amount = "Amount";
        const string pconst_grdItemInformation_TCDAmount = "TCDAmount";
        const string pconst_grdItemInformation_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdItemInformation_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdItemInformation_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdItemInformation_NetAmount = "NetAmount";
        const string pconst_grdItemInformation_NetSaleRateComp = "NetSaleRate#";
        const string pconst_grdItemInformation_NetSaleReturnRate = "NetSaleReturnRate";
        const string pconst_grdItemInformation_Cost = "Cost";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID";
        const string pconst_grdItemInformation_StockType = "StockType";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID";
        const string pconst_grdItemInformation_StockSubType = "StockSubType";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID";
        const string pconst_grdItemInformation_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_AcceptRejectID = "AcceptRejectID";
        const string pconst_grdItemInformation_AcceptReject = "AcceptReject";
        const string pconst_grdItemInformation_ReplacementModeID = "ReplacementModeID";
        const string pconst_grdItemInformation_ReplacementMode = "ReplacementMode";
        const string pconst_grdItemInformation_CreditNoteUnits = "CreditNoteUnits";

        const string pconst_grdItemInformation_ReasonUserDefineTypeID = "ReasonUserDefineTypeID";
        const string pconst_grdItemInformation_ReasonUserDefineTypeCode = "ReasonUserDefineTypeCode@";
        const string pconst_grdItemInformation_ReasonUserDefineType = "ReasonUserDefineType$$";
        const string pconst_grdItemInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdItemInformation_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdItemInformation_OrganizationUnit = "OrganizationUnit$$";
        const string pconst_grdItemInformation_StorageLocationID = "StorageLocationID#";
        const string pconst_grdItemInformation_StorageLocationID_Not_Compulsary = "StorageLocationID";
        const string pconst_grdItemInformation_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdItemInformation_StorageLocation = "StorageLocation$$";
        const string pconst_grdItemInformation_WarehouseID = "WarehouseID";
        const string pconst_grdItemInformation_WarehouseCode = "WarehouseCode@";
        const string pconst_grdItemInformation_Warehouse = "Warehouse$$";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_NetSaleReturnRateExcludingOtherTCD = "NetSaleReturnRateExcludingOtherTCD";
        const string pconst_grdItemInformation_BaseUOMUnits = "BaseUOMUnits";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_AdjustmentAmount = "AutoAdjustedInvoiceAmount";
        const string pconst_grdItemInformation_NoteAmount = "CreditNoteAmount";
        const string pconst_grdItemInformation_OldUnits = "OldUnits";


        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_SaleReturnDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_SaleReturnID = 5;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwaresubcomponentID = 6;
        const int pconst_grdItemInformation_ColIndex_RefDocID = 7;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 9;

        const int pconst_grdItemInformation_ColIndex_BarcodeID = 10;
        const int pconst_grdItemInformation_ColIndex_BarcodeNo = 11;
        const int pconst_grdItemInformation_ColIndex_BarcodeDetailID = 12;

        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 13;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 14;
        const int pconst_grdItemInformation_ColIndex_ItemID = 15;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 16;
        const int pconst_grdItemInformation_ColIndex_Item = 17;
        const int pconst_grdItemInformation_ColIndex_Item1 = 18;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 19;
        const int pconst_grdItemInformation_ColIndex_UOMID = 20;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 21;
        const int pconst_grdItemInformation_ColIndex_UOM = 22;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 23;
        const int pconst_grdItemInformation_ColIndex_ReturnUnits = 24;
        const int pconst_grdItemInformation_ColIndex_AdhocCost = 25;
        const int pconst_grdItemInformation_ColIndex_NetSaleRate = 26;
        const int pconst_grdItemInformation_ColIndex_Rate = 27;
        const int pconst_grdItemInformation_ColIndex_CompareRate = 28;
        const int pconst_grdItemInformation_ColIndex_PenaltyAmount = 29;
        const int pconst_grdItemInformation_ColIndex_Amount = 30;
        const int pconst_grdItemInformation_ColIndex_TCDAmount = 31;
        const int pconst_grdItemInformation_ColIndex_ItemTCDAmount = 32;
        const int pconst_grdItemInformation_ColIndex_ItemTCDDiscountAmount = 33;
        const int pconst_grdItemInformation_ColIndex_SuspenseAmount = 34;
        const int pconst_grdItemInformation_ColIndex_NetAmount = 35;
        const int pconst_grdItemInformation_ColIndex_NetSaleReturnRate = 36;
        const int pconst_grdItemInformation_ColIndex_Cost = 37;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 38;
        const int pconst_grdItemInformation_ColIndex_StockType = 39;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 40;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 41;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 42;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 43;
        const int pconst_grdItemInformation_ColIndex_AcceptRejectID = 44;
        const int pconst_grdItemInformation_ColIndex_AcceptReject = 45;
        const int pconst_grdItemInformation_ColIndex_ReplacementModeID = 46;
        const int pconst_grdItemInformation_ColIndex_ReplacementMode = 47;
        const int pconst_grdItemInformation_ColIndex_CreditNoteUnits = 48;
        const int pconst_grdItemInformation_ColIndex_ReasonUserDefineTypeID = 49;
        const int pconst_grdItemInformation_ColIndex_ReasonUserDefineTypeCode = 50;
        const int pconst_grdItemInformation_ColIndex_ReasonUserDefineType = 51;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitID = 52;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitCode = 53;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnit = 54;
        const int pconst_grdItemInformation_ColIndex_StorageLocationID = 55;
        const int pconst_grdItemInformation_ColIndex_StorageLocationCode = 56;
        const int pconst_grdItemInformation_ColIndex_StorageLocation = 57;
        const int pconst_grdItemInformation_ColIndex_WarehouseID = 58;
        const int pconst_grdItemInformation_ColIndex_WarehouseCode = 59;
        const int pconst_grdItemInformation_ColIndex_Warehouse = 60;
        const int pconst_grdItemInformation_ColIndex_Remark = 61;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 62;
        const int pconst_grdItemInformation_ColIndex_BaseUOMUnits = 63;
        const int pconst_grdItemInformation_ColIndex_NetSaleReturnRateExcludingOtherTCD = 64;
        const int pconst_grdItemInformation_ColIndex_Createdby = 65;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 66;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 67;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 68;
        const int pconst_grdItemInformation_ColIndex_AdjustmentAmount = 69;
        const int pconst_grdItemInformation_ColIndex_NoteAmount = 70;

        //const int pconst_grdItemInformation_ColIndex_Edit = 0;
        //const int pconst_grdItemInformation_ColIndex_Delete = 1;
        //const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        //const int pconst_grdItemInformation_ColIndex_SaleReturnDetailID = 4;
        //const int pconst_grdItemInformation_ColIndex_ReferenceID = 5;
        //const int pconst_grdItemInformation_ColIndex_SaleReturnID = 6;
        //const int pconst_grdItemInformation_ColIndex_RefDocSoftwaresubcomponentID = 7;
        //const int pconst_grdItemInformation_ColIndex_RefDocID = 8;
        //const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 9;
        //const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 10;

        //const int pconst_grdItemInformation_ColIndex_ItemNatureID = 11;
        //const int pconst_grdItemInformation_ColIndex_ItemID = 12;
        //const int pconst_grdItemInformation_ColIndex_ItemCode = 13;
        //const int pconst_grdItemInformation_ColIndex_Item = 14;
        //const int pconst_grdItemInformation_ColIndex_Item1 = 15;

        //const int pconst_grdItemInformation_ColIndex_ClassManagementID = 16;
        //const int pconst_grdItemInformation_ColIndex_UOMID = 17;
        //const int pconst_grdItemInformation_ColIndex_UOMCode = 18;
        //const int pconst_grdItemInformation_ColIndex_UOM = 19;
        //const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 20;
        //const int pconst_grdItemInformation_ColIndex_ReturnUnits = 21;

        //const int pconst_grdItemInformation_ColIndex_AdhocCost = 22;
        //const int pconst_grdItemInformation_ColIndex_Rate = 23;
        //const int pconst_grdItemInformation_ColIndex_CompareRate = 24;
        //const int pconst_grdItemInformation_ColIndex_PenaltyAmount = 25;
        //const int pconst_grdItemInformation_ColIndex_Amount = 26;
        //const int pconst_grdItemInformation_ColIndex_TCDAmount = 27;
        //const int pconst_grdItemInformation_ColIndex_ItemTCDAmount = 28;
        //const int pconst_grdItemInformation_ColIndex_ItemDiscountAmount = 29;
        //const int pconst_grdItemInformation_ColIndex_SuspenseAmount = 30;
        //const int pconst_grdItemInformation_ColIndex_NetAmount = 31;
        //const int pconst_grdItemInformation_ColIndex_NetSaleReturnRate = 32;

        //const int pconst_grdItemInformation_ColIndex_Cost = 33;

        //const int pconst_grdItemInformation_ColIndex_StockTypeID = 34;
        //const int pconst_grdItemInformation_ColIndex_StockType = 35;
        //const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 36;
        //const int pconst_grdItemInformation_ColIndex_StockSubType = 37;
        //const int pconst_grdItemInformation_ColIndex_StockStatusID = 38;
        //const int pconst_grdItemInformation_ColIndex_StockStatus = 39;
        //const int pconst_grdItemInformation_ColIndex_RefDocUnits = 40;

        //const int pconst_grdItemInformation_ColIndex_AcceptRejectID = 41;
        //const int pconst_grdItemInformation_ColIndex_AcceptReject = 42;
        //const int pconst_grdItemInformation_ColIndex_ReplacementModeID = 43;
        //const int pconst_grdItemInformation_ColIndex_ReplacementMode = 44;
        //const int pconst_grdItemInformation_ColIndex_CreditNoteUnits = 45;

        //const int pconst_grdItemInformation_ColIndex_ReasonUserDefineTypeID = 46;
        //const int pconst_grdItemInformation_ColIndex_ReasonUserDefineTypeCode = 47;
        //const int pconst_grdItemInformation_ColIndex_ReasonUserDefineType = 48;
        //const int pconst_grdItemInformation_ColIndex_OrganizationUnitID = 49;
        //const int pconst_grdItemInformation_ColIndex_OrganizationUnitCode = 50;
        //const int pconst_grdItemInformation_ColIndex_OrganizationUnit = 51;
        //const int pconst_grdItemInformation_ColIndex_StorageLocationID = 52;
        //const int pconst_grdItemInformation_ColIndex_StorageLocationCode = 53;
        //const int pconst_grdItemInformation_ColIndex_StorageLocation = 54;
        //const int pconst_grdItemInformation_ColIndex_WarehouseID = 55;
        //const int pconst_grdItemInformation_ColIndex_WarehouseCode = 56;
        //const int pconst_grdItemInformation_ColIndex_Warehouse = 57;
        //const int pconst_grdItemInformation_ColIndex_Remark = 58;
        //const int pconst_grdItemInformation_ColIndex_Remark1 = 59;
        //const int pconst_grdItemInformation_ColIndex_Createdby = 60;
        //const int pconst_grdItemInformation_ColIndex_CreationDate = 61;
        //const int pconst_grdItemInformation_ColIndex_ModifyBy = 62;
        //const int pconst_grdItemInformation_ColIndex_ModificationDate = 63;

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
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 19;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 20;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 21;
        const int pconst_grdInvoiceTCD_ColIndex_IsDocumentLevel = 22;
        const int pconst_grdInvoiceTCD_ColIndex_IsItemWise = 23;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 24;


        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtSaleReturnNumber, txtSaleReturnNumber.ID, imgbtnSaleReturnNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode, txtSaleOrganizationCode.ID, imgbtnSaleOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode, txtCustomerBranchCode.ID, imgbtnCustomerBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD, txtGroupTCD.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn_Reversal));

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode, txtOtherGroupTCDCode.ID, imgbtnOtherGroupTCD.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSaleTypeCode, txtSaleTypeCode.ID, imgbtnSaleTypeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtSaleTypeCode, txtSaleTypeCode.ID, imgbtnSaleTypeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPerson.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesSalesPersonCode, txtSalesSalesPersonCode.ID, imgbtnSalesSalesPerson.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtPenaltySalesPersonCode, txtPenaltySalesPersonCode.ID, imgbtnPenaltySalesPersonCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn));

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtCreditNoteNumSystem, txtCreditNoteNumSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote));

            Open_Search_Component_Window_based_ON_Reference_Doc();
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbCustomerType.SelectedValue != "" && cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + ",'" + ViewState["SalesReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SD_TCustomerInquiry_CustomerName) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + ",'" + ViewState["SalesReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SD_TCustomerInquiry_CustomerName) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + ",'" + ViewState["SalesReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + ",'" + ViewState["SalesReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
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

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + ",'" + ViewState["SalesReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSituationID + ")", true);
        }

        #region Image_Button_Click_events

        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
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
        protected void imgbtnPenaltySalesPersonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPenaltySalesPersonCode_TextChanged(sender, e);
        }

        protected void imgbtnSaleReturnNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleReturnNumber_TextChanged(sender, e);
        }

        protected void imgRefDocNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumber_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerBranchCode_OnTextChanged(sender, e);
        }

        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerName_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void imgbtnOtherGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOtherGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgbtnSaleTypeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnSalesPerson_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesPersonCode_TextChanged(sender, e);
        }

        protected void imgbtnSalesSalesPerson_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesSalesPersonCode_TextChanged(sender, e);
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

        #endregion

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;
                ViewState["ConfirmationFrom_Sales_organization"] = false;
                ViewState["ConfirmationFrom_Organization_Unit"] = true;
                return;
            }

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnitDescription.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["OrganizationUnit"] = txtOrganizationUnitDescription.Text;
            ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

            if (hdfOrganizationUnitID.Value != "" && hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSaleOrganizationCode.ID, (sender as Control).ID, true);

                hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, (sender as Control).ID, true);

                Set_Numbering_System_Sales_organization();
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbNumberingType.ID, (sender as Control).ID, true);

                Clear_Controls_On_Change(false, false, false, true, true);
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingSystem.Text = "";
                Clear_Controls_On_Change(true, true, true, true, true);
            }

            hdfSaleTypeID.Value = "";
            txtSaleTypeCode.Text = "";
            txtSaleTypeDescription.Text = "";

            ViewState["ImageButtonClicked"] = false;
            ViewState["ConfirmationFrom_Organization_Unit"] = false;
            SetSystemConfigurationInfoForDefaultSaleType(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);

        }

        protected void txtSaleReturnNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtSaleReturnNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleReturnNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, objLogin_Information.LoginReferenceID, 0, txtSaleReturnNumber.Text.Trim(), (byte)BL_Common.Common.Enum_SituationID.One, Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value));

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtSaleReturnNumber.Text = My_DataRow["TransactionNumber"].ToString();
                    txtReversalNumber.Text = "";
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    if (dtpSaleReturnDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleReturnDate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleReturnDate);
            }
        }

        protected void txtSaleOrganization_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack"] = true;
                    ViewState["ConfirmationFrom_Organization_Unit"] = false;
                    ViewState["ConfirmationFrom_Sales_organization"] = true;
                    return;
                }

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

                Clear_Controls_On_Change(false, true, false, false, false);

                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();
                hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                Set_Focus_To_Next_Control(sender as Control);

                ViewState["SaleOrganizationID"] = hdfSaleOrganizationID.Value;
                ViewState["SaleOrganizationCode"] = txtSaleOrganizationCode.Text;
                ViewState["SaleOrganization"] = txtSaleOrganization.Text;

                ViewState["DistributionChannelID_SO"] = hdfDistributionChannel.Value;
                ViewState["DistributionChannelCode_SO"] = txtDistributionChannelCode.Text;
                ViewState["DistributionChannel_SO"] = txtDistributionChannel.Text;

                ViewState["ImageButtonClicked"] = false;
                ViewState["ConfirmationFrom_Sales_organization"] = false;

            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtDistributionChannel_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSaleOrganizationID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannel.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                ViewState["DistributionChannelID_SO"] = hdfDistributionChannel.Value;
                ViewState["DistributionChannelCode_SO"] = txtDistributionChannelCode.Text;
                ViewState["DistributionChannel_SO"] = txtDistributionChannel.Text;

                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesReturndetail_Dataset"];
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            objWS_Common = new WS_DentaSoft.WS_Common();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                // validation alwayss..................START
                if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // validation for status............
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), Convert.ToInt32(ViewState["SalesReturnID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] = SQL_MyDataSet_MultiLanguage_Information;


                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    //ViewState["Set_Edit_Delete_Column"] = true;
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_OrganizationUnitID, pconst_grdItemInformation_ColIndex_StorageLocationID, pconst_grdItemInformation_ColIndex_WarehouseID, pconst_grdItemInformation_ColIndex_StockTypeID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StockStatusID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblSaleReturnDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleReturnDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblSaleReturnDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if ((cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))) || (cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))))
                //{
                if (GeneratePenalty() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                decimal varPenaltyAmount = 0;
                varPenaltyAmount = Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text));
                if (varPenaltyAmount != Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType) && (cmbPenaltyType.SelectedValue == "" || cmbPenaltyType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPenaltyType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToByte(cmbPenaltyType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person) && Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value) == 0)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //}

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (Session["SD_TSaleReturn_DataSet"] as DataSet);
                    if (
                        (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                        || (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"])))
                    {
                        ViewState["UpdateReferenceData"] = true;
                    }
                    else
                    {
                        ViewState["UpdateReferenceData"] = false;
                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_NetSaleRate]) == 0)
                        //{
                        //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_NetSaleRateComp, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        //if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice) && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate]) == 0)
                        //{
                        //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReturnUnits.Remove(pconst_grdItemInformation_ReturnUnits.Length - 1)]) == 0)
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReturnUnits, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]) == 0 && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]) == 0 && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WareHouseID"]) == 0)
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocationCode, true);
                            }
                            else
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocation, true);
                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                        else if (Convert.ToInt32(hdfOrganizationUnitID.Value) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]))
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]) == 0)
                            {
                                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocationCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocation, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReplacementModeID.Remove(pconst_grdItemInformation_ReplacementModeID.Length - 1)]) == 0)
                        //{
                        //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReplacementModeID, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }

                }
                //if ((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet) != null && (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                //{
                //    for (int i = 0; i < (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                //    {
                //        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                //            Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                //            Convert.ToDateTime(dtpSaleReturnDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                //        {
                //            ajxmngr.Alert("Applied TCD Account is not available for : " + (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCD"]);
                //            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }

                //    }
                //}
                //if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                //{
                //    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                //    {
                //        //*** Common Message Will come 
                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OldUnits]) < Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReturnUnits"]) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        string varOldUnit = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OldUnits]), 2).ToString();
                        string varReturnUnit = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReturnUnits"]), 2).ToString();
                        ajxmngr.Alert("Return Units : " + varReturnUnit + " Should Not Be Greater Then Original Units : " + varOldUnit + " .");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReturnUnits, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                // *** Saving Validation for Credit Note Numbering System 




                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                //    {
                //        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReplacementModeID.Remove(pconst_grdItemInformation_ReplacementModeID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmode.Credit_Note))
                //        {

                //            if (cmbCreditNoteNumSystem.Items.Count == 0)
                //            {
                //                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
                //            }

                //            if (cmbCreditNoteNumSystem.Items.Count == 0)
                //            {
                //                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }

                //            if (Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue) == 0)
                //            {
                //                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                //                Set_Credit_Note_Compulsory(false);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //            else if (Convert.ToDateTime(txtCreditDebitNoteDate.Text).Date != null && Convert.ToDateTime(txtCreditDebitNoteDate.Text).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,  false, txtSaleReturnDate.Text)).Date)
                //            {
                //                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                //                Set_Credit_Note_Compulsory(false);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        else
                //        {
                //            rqfvCreditDebitNoteDate.Enabled = false;
                //            rqfvCreditDebitNumSystemID.Enabled = false;
                //            lblCreditNoteDate.Font.Bold = false;
                //            lblCreditNoteNumSystem.Font.Bold = false;
                //            cmbCreditNoteNumSystem.Enabled = true;
                //            txtCreditDebitNoteDate.ReadOnly = false;
                //            txtCreditDebitNoteDate.Text = "";
                //            txtCreditDebitNoteDate.DatePopupButton.Enabled = true;
                //            txtCreditnoteamount.Text = "";

                //            if (cmbCreditNoteNumSystem.Items.Count > 0)
                //            {
                //                cmbCreditNoteNumSystem.Items.Clear();
                //            }
                //            txtCreditNoteNumSystem.Text = "";
                //        }
                //    }
                //}
                // validation always.................END
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{

                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblSaleReturnDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReversalDate.SelectedDate.ToString()), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))).Date, objLogin_Information.LoginReferenceID) == true)
                //    {
                //        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    int varReturnValue = 0;
                //    varReturnValue = objWS_SalesDistribution.SD_TSaleReturn_SavingValidations_Reverse(Convert.ToInt32(ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
                //    switch (varReturnValue)
                //    {
                //        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree:
                //            {
                //                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }

                //    }

                //    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                //        {
                //            int varValue = 0;
                //            varValue = objWS_SalesDistribution.SD_TSaleReturn_SavingValidations_Grid_Reverse(Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                //               Convert.ToDateTime(objLogin_Information.NullDate),
                //                objLogin_Information.LoginCompanyID,
                //                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]),
                //                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]),
                //                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]),
                //                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]),
                //                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID_Not_Compulsary].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID_Not_Compulsary]),
                //                Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockTypeID]),
                //                Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockSubTypeID]),
                //                Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockStatusID]),
                //                Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReturnUnits_Not_Compulsory]),
                //                Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_BaseUOMUnits]));
                //            switch (varValue)
                //            {
                //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                //                    {
                //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);

                //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                    }

                //            }
                //        }



                //    }
                //}
                //==


                //if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                //{
                // << Check for item is deactivated or not ...............

                //if (Convert.ToByte(CmbReplacementMode.SelectedValue) != (byte)BL_Common.Common.Enum_Auto_sd_replacementmode.Packslip)
                //{
                //    if (Convert.ToDouble(ViewState["GrossNoteAmount"]) != 0)
                //    {
                //        if (cmbCreditNoteNumSystem.Items.Count == 0)
                //        {
                //            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
                //        }

                //        if (cmbCreditNoteNumSystem.Items.Count == 0)
                //        {
                //            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }

                //        if (Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue) == 0)
                //        {
                //            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                //            Set_Credit_Note_Compulsory(false);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        else if (Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate.ToString()).Date != objLogin_Information.NullDate && Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate.ToString()).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())).Date)
                //        {
                //            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                //            Set_Credit_Note_Compulsory(false);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}
                //else
                //{
                //    rqfvCreditDebitNoteDate.Enabled = false;
                //    rqfvCreditDebitNumSystemID.Enabled = false;
                //    lblCreditNoteDate.Font.Bold = false;
                //    lblCreditNoteNumSystem.Font.Bold = true;
                //    cmbCreditNoteNumSystem.Enabled = true;
                //    dtpCreditDebitNoteDate.Enabled = true;
                //    dtpCreditDebitNoteDate.SelectedDate = null;
                //    // txtCreditDebitNoteDate.DatePopupButton.Enabled = true;
                //    //txtCreditDebitNoteDate.DateInput.ReadOnly = false;
                //    txtCreditnoteamount.Text = "";

                //    if (cmbCreditNoteNumSystem.Items.Count > 0)
                //    {
                //        cmbCreditNoteNumSystem.Items.Clear();
                //    }
                //    txtCreditNoteNumSystem.Text = "";
                //}

                objWS_Admin = new WS_DentaSoft.WS_Admin();
                byte varReturnVal = 0;
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        varReturnVal = (objWS_Admin.Check_ZeroValue_Purchase_Sale(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_OrganizationUnitID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_WarehouseID]),
                            Convert.ToByte(BL_Common.Common.Enum_SituationID.One)));

                        if (varReturnVal != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Delete]) == false && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Rate]) == 0)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ZeroValueSale_NotAllowedToLoginUser]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.One) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Delete]) == false && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Rate]) == 0)
                            {
                                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                int varReturnValue = 0;

                varReturnValue = objWS_SalesDistribution.SD_TSaleReturn_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                    //Convert.ToDateTime(txtRefDocDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRefDocDate.Text))),
                    Convert.ToDateTime(dtpRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefDocDate.SelectedDate.ToString()))),
                    Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyNine:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyNine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleReturnDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }

                //Validation For Customer
                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                {
                    byte varRetVal = 0;
                    varRetVal = objWS_Common.Saving_Validation_For_Customer(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                    switch (varRetVal)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Delivery_Block:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Delivery_Block]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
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
                }

                // Validation For Sales Person
                if (Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value) != 0)
                {
                    varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
                                txtSalesSalesPersonCode.ReadOnly = false;
                                imgbtnSalesSalesPerson.Enabled = true;
                                lblSalesSalesPersonID.Font.Bold = false;
                                rqfvSalesSalesPerson.Enabled = false;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                txtSalesSalesPersonCode.ReadOnly = false;
                                imgbtnSalesSalesPerson.Enabled = true;
                                lblSalesSalesPersonID.Font.Bold = false;
                                rqfvSalesSalesPerson.Enabled = false;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                txtSalesSalesPersonCode.ReadOnly = false;
                                imgbtnSalesSalesPerson.Enabled = true;
                                lblSalesSalesPersonID.Font.Bold = false;
                                rqfvSalesSalesPerson.Enabled = false;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                txtSalesSalesPersonCode.ReadOnly = false;
                                imgbtnSalesSalesPerson.Enabled = true;
                                lblSalesSalesPersonID.Font.Bold = false;
                                rqfvSalesSalesPerson.Enabled = false;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }

                // Validation For Sales Person
                if (Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value) != 0)
                {
                    varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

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
                    varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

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

                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        int varValue = 0;
                        varValue = (objWS_SalesDistribution.SD_TSaleReturn_SavingValidations_Grid((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn,
                            Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue),
                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())),
                            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.Length - 1)]),
                            objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReasonUserDefineTypeID]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID_Not_Compulsary].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID_Not_Compulsary]),
                            Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                            Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID]),
                            Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PenaltyAmount]),
                            Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReturnUnits_Not_Compulsory].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReturnUnits_Not_Compulsory]),
                            Convert.ToByte(cmbCustomerType.SelectedValue), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                            Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value), Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                            Convert.ToByte(cmbPenaltyType.SelectedValue), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                            ));
                        switch (varValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySix:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySix:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftyEight:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySeven:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight:
                                {
                                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item_COGSAccount:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item_COGSAccount]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyThree:
                                {
                                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyThree]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredSixty:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOM, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySeven:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOM, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                                {
                                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReasonUserDefineTypeCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReasonUserDefineType, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                                {
                                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnitCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnit, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                                {
                                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_WarehouseCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Warehouse, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                                {
                                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocationCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocation, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight:
                                {
                                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReturnUnits, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }
                // }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Credit_Note_Compulsory(bool varFromClear)
        {
            if (varFromClear == false)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                txtCreditNoteNumSystem.Text = (cmbCreditNoteNumSystem.Items[cmbCreditNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditNoteNumSystem);

                rqfvCreditDebitNoteDate.Enabled = true;
                rqfvCreditDebitNumSystemID.Enabled = true;
                lblCreditNoteDate.Font.Bold = true;
                lblCreditNoteNumSystem.Font.Bold = true;
                dtpCreditDebitNoteDate.Enabled = true;
                cmbCreditNoteNumSystem.Enabled = true;
                //txtCreditDebitNoteDate.DatePopupButton.Enabled = true;
                //txtCreditDebitNoteDate.DateInput.ReadOnly = false;
                dtpCreditDebitNoteDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                txtCreditnoteamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalCreditAmount"].ToString());
            }
            else
            {
                txtCreditNoteNumSystem.Text = "";
                rqfvCreditDebitNoteDate.Enabled = false;
                rqfvCreditDebitNumSystemID.Enabled = false;
                lblCreditNoteDate.Font.Bold = false;
                lblCreditNoteNumSystem.Font.Bold = true;
                dtpCreditDebitNoteDate.Enabled = true;
                cmbCreditNoteNumSystem.Enabled = false;
                //txtCreditDebitNoteDate.DatePopupButton.Enabled = false;
                //txtCreditDebitNoteDate.DateInput.ReadOnly = true;
                dtpCreditDebitNoteDate.SelectedDate = null;
                txtCreditnoteamount.Text = "";
            }

        }

        //protected void Status_Changed(bool varFromAuthorize)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


        //    //if ((Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)
        //    //    || varFromAuthorize == true)
        //    //    && (Convert.ToDouble(ViewState["GrossNoteAmount"]) != 0)
        //    //    )
        //    if (Convert.ToDouble(ViewState["GrossNoteAmount"]) != 0)
        //    {
        //        lblCreditNoteNumSystem.Font.Bold = true;
        //        rqfvCreditDebitNumSystemID.Enabled = true;
        //        lblCreditNoteDate.Font.Bold = true;
        //        rqfvCreditDebitNoteDate.Enabled = true;

        //        cmbCreditNoteNumSystem.Enabled = true;
        //        dtpCreditDebitNoteDate.Enabled = true;
        //        //txtCreditDebitNoteDate.DatePopupButton.Enabled = true;
        //        //txtCreditDebitNoteDate.DateInput.ReadOnly = false;
        //        //dtpCreditDebitNoteDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   true, (dtpCreditDebitNoteDate.SelectedDate == null ? BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate) : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   false, dtpCreditDebitNoteDate.SelectedDate.ToString());
        //        dtpCreditDebitNoteDate.SelectedDate = (dtpCreditDebitNoteDate.SelectedDate == null ? BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate) : Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate.ToString()));

        //        txtCreditnoteamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossNoteAmount"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditNoteNumSystem);

        //        if (hdfOrganizationUnitID.Value != "" || hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        {
        //            //if (cmbCreditNoteNumSystem.Items.Count == 0)
        //            //{
        //            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
        //            //}

        //            if (cmbCreditNoteNumSystem.Items.Count == 0)
        //            {
        //                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditNoteNumSystem);
        //            }
        //            else
        //            {
        //                txtCreditNoteNumSystem.Text = (cmbCreditNoteNumSystem.Items[cmbCreditNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //            }
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //        }
        //    }
        //    else
        //    {

        //        lblCreditNoteNumSystem.Font.Bold = true;
        //        rqfvCreditDebitNumSystemID.Enabled = false;
        //        lblCreditNoteDate.Font.Bold = false;
        //        rqfvCreditDebitNoteDate.Enabled = false;

        //        cmbCreditNoteNumSystem.Enabled = false;
        //        cmbCreditNoteNumSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //        txtCreditNoteNumSystem.Text = "";

        //        dtpCreditDebitNoteDate.Enabled = true;
        //        //txtCreditDebitNoteDate.DatePopupButton.Enabled = false;
        //        // txtCreditDebitNoteDate.DateInput.ReadOnly = true;
        //        dtpCreditDebitNoteDate.SelectedDate = null;
        //        txtCreditNoteNumber.Text = "";
        //        txtCreditnoteamount.Text = "";

        //    }

        //}

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbInvoice_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            // ViewState["StatusID"] = cmbStatus.SelectedValue;
            //cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            dtpSaleReturnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtSaleReturnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            CmbReplacementMode.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_replacementmode);
            SetCustomerControl();
            SetLoginOrganizationUnitDetail(false);

            SqlDataAdapter SQL_MyDataAdapter_SystemConfing = new SqlDataAdapter();
            DataSet Sql_MyDataSet_SystemConfing = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            //SearchResult = objWS_Admin.Admin_USystemConfiguration_Search(objLogin_Information.LoginCompanyID, out Sql_MyDataSet_SystemConfing, out SQL_MyDataAdapter_SystemConfing);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["AllowSaleReturnWithoutReference"] = Convert.ToBoolean(Sql_MyDataSet_SystemConfing.Tables[0].Rows[0]["AllowSaleReturnWithouReference"]);
                if (Convert.ToBoolean(ViewState["AllowSaleReturnWithoutReference"]) == false)
                {
                    lblRefDocType.Font.Bold = true;
                    rqfvRefDocType.Enabled = true;
                }
                else
                {
                    lblRefDocType.Font.Bold = false;
                    rqfvRefDocType.Enabled = false;
                }
            }
        }

        private void SetLoginOrganizationUnitDetail(bool varFromClear)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnitDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                DataRow My_DataRow;
                if (varFromClear == false)
                {
                    SetSystemConfigurationInfoForDefaultSaleType(objLogin_Information.LoginOrganizationUnitID);
                }
                if (hdfOrganizationUnitID.Value != "" && hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                    hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                    txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                    txtSaleOrganization.Text = My_DataRow["Description"].ToString();
                    hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                    txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                    txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                    txtSaleOrganizationCode.ReadOnly = true;
                    imgbtnSaleOrganization.Enabled = false;

                    Set_Numbering_System_Sales_organization();
                    Clear_Controls_On_Change(false, false, false, false, false);
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                    Clear_Controls_On_Change(true, true, true, true, true);
                }
            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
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
                imgbtnSaleOrganization.Enabled = false;
            }
        }

        protected void Set_Numbering_System_Sales_organization()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
            ViewState["NumberingSyatem_DefaultValue"] = cmbNumberingType.SelectedValue;
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SalesReturnID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn + "," + 0 + ")");
            }
            else
            {
                //lnkbtnUploadDocument.Enabled = false;
                //lnkbtnUploadDocument.Attributes.Remove("OnClick");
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
                //  BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                // SearchResult = objWS_Admin.Admin_USystemConfiguration_OU_SSCSalesType_Search(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, varOrganizationUnitID, out Sql_MyDataSet_OU, out SQL_MyDataAdapter_OU);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfSaleTypeID.Value = Sql_MyDataSet_OU.Tables[0].Rows[0]["SalesTypeID"].ToString();
                    txtSaleTypeCode.Text = Sql_MyDataSet_OU.Tables[0].Rows[0]["SalesTypeCode"].ToString();
                    txtSaleTypeDescription.Text = Sql_MyDataSet_OU.Tables[0].Rows[0]["SalesType"].ToString();
                    //if (Convert.ToBoolean(Sql_MyDataSet_OU.Tables[0].Rows[0]["IsFixed"]) == true)
                    //{
                    //    txtSaleTypeCode.ReadOnly = true;
                    //    imgbtnSaleTypeCode.Enabled = false;
                    //}
                    //else
                    //{
                    //    txtSaleTypeCode.ReadOnly = false;
                    //    imgbtnSaleTypeCode.Enabled = true;
                    //}
                }
                else
                {
                    hdfSaleTypeID.Value = "";
                    txtSaleTypeCode.Text = "";
                    txtSaleTypeDescription.Text = "";
                }
            }
            else
            {
                hdfSaleTypeID.Value = "";
                txtSaleTypeCode.Text = "";
                txtSaleTypeDescription.Text = "";
            }
        }
        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["SD_TSaleReturn_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTSalesReturn);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["SalesReturnID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["StatusID"] = 1;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ConfirmationFrom_Organization_Unit"] = false;
                    ViewState["ConfirmationFrom_Sales_organization"] = false;
                    ViewState["ConfirmationPostBack_RefDocNo"] = false;
                    ViewState["ConfirmationPostBack_Customer"] = false;
                    ViewState["ConfirmationPostBack_CustomerBranch"] = false;
                    ViewState["UpdateReferenceData"] = false;
                    ViewState["Set_Readonly_Columns_RefDoc"] = false;
                    ViewState["ProperReference_GetDetail"] = true;

                    ViewState["OrganizationUnitID"] = 0;
                    ViewState["OrganizationUnitCode"] = "";
                    ViewState["OrganizationUnit"] = "";
                    ViewState["OUCalendarStartingDate"] = null;
                    ViewState["SaleOrganizationID"] = 0;
                    ViewState["SaleOrganizationCode"] = "";
                    ViewState["SaleOrganization"] = "";
                    ViewState["DistributionChannelID_SO"] = 0;
                    ViewState["DistributionChannelCode_SO"] = "";
                    ViewState["DistributionChannel_SO"] = "";
                    ViewState["RefDocID"] = 0;
                    ViewState["RefDocReferanceID"] = 0;
                    ViewState["RefDocNo"] = "";
                    ViewState["RefDocDate"] = null;
                    ViewState["cmbRefDocType"] = "";

                    ViewState["GrossAmount"] = 0;
                    ViewState["TotalItemTCDAmount"] = 0;
                    ViewState["TotalItemDiscountAmount"] = 0;
                    ViewState["TotalAmount"] = 0;
                    ViewState["NetAmount"] = 0;

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    Set_Operation_Button();

                    Set_Default_Value_In_Controls();
                    SetReferenceDocument();
                    Set_Currency_Ref_Doc_Type_Wise();
                    ActivateRelatedButtons();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, true);
                    //Set_Reversal_Information();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, null);
                    //Status_Changed(false);
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;

                            grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                        }

                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOM].HeaderStyle.Font.Italic = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReasonUserDefineType].HeaderStyle.Font.Italic = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOM].HeaderStyle.Font.Italic = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReasonUserDefineType].HeaderStyle.Font.Italic = false;

                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;

                    }

                    currencyChange();
                    Set_Focus_login_wise();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtSaleReturnNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundingOffTo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPenaltyType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SD_Penaltytype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, CmbReplacementMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_replacementmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice_Top, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), objLogin_Information.LoginLanguageID, false);

            BL_Common.Form_Common_Method.Set_PenaltyCombo_Record(false, (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], cmbPenaltyType);
        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
            }
        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, objLogin_Information.LoginLanguageID, Convert.ToByte(BL_Common.Common.Enum_StockTpe.Valueated_Stock), false, true);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, true);
        }



        protected void dsAcceptReject_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAcceptReject, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_acceptreject);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
            }
        }

        protected void dsReplacementMode_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReplacementMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_replacementmode, objLogin_Information.LoginLanguageID, false);
        }

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TSaleReturn_DataSet"] == null ? null : (Session["SD_TSaleReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TSaleReturn]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TSaleReturn_DataSet"] == null ? null : (Session["SD_TSaleReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TSaleReturn]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingType.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSaleReturnNumber.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSaleReturnDate.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvDistributionChannel.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvRefDocNumber.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvSaleOrganization.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvCreditDebitNumSystemID.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString();
                rqfvCreditDebitNoteDate.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString();
                rqfvSaleTypeCode.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString();
                rqfvSalesSalesPerson.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString();
                //rqfvSalesPersonCode.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive]["Description"].ToString();
                //rqfvReversalDate.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString();
                rqfvReplacementMode.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvRefDocType.ErrorMessage = (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySeven]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        protected void cmbRefDocType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocNo"] = true;
                return;
            }

            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;

            SetReferenceDocument();

            Set_Customer_And_Branch_Readonly();
            SetCustomerControl();
            Set_Currency_Ref_Doc_Type_Wise();

            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSaleTypeCode.ID, (sender as Control).ID, true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSalesSalesPerson.ID, (sender as Control).ID, true);

            Open_Search_Component_Window_based_ON_Reference_Doc();
            Set_Focus_To_Next_Control(cmbRefDocType);
        }

        protected void CmbReplacementMode_SelectedIndex(object sender, EventArgs e)
        {
            enablecreditnoteinfo();
            cmbCreditNoteNumSystem_SelectedIndexChanged(sender, e);
        }

        protected void enablecreditnoteinfo()
        {
            if (Convert.ToByte(CmbReplacementMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmode.Packslip))
            {
                cmbCreditNoteNumSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpCreditDebitNoteDate.SelectedDate = null;
                txtCreditnoteamount.Text = "";
                txtCreditNoteNumber.Text = "";

                cmbCreditNoteNumSystem.Enabled = false;
                dtpCreditDebitNoteDate.Enabled = true;
                txtCreditNoteNumber.ReadOnly = true;
                txtCreditnoteamount.ReadOnly = true;
                btnGenerateCreditNote.Enabled = false;

            }
            else
            {
                cmbCreditNoteNumSystem.Enabled = true;
                dtpCreditDebitNoteDate.Enabled = true;
                txtCreditNoteNumber.ReadOnly = false;
                txtCreditnoteamount.ReadOnly = false;
                btnGenerateCreditNote.Enabled = true;
            }
        }

        protected void Set_Customer_And_Branch_Readonly()
        {
            if (hdfRefDocID.Value != "")
            {
                cmbCustomerType.Enabled = false;
                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomerBranch.Enabled = false;
                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
            }
            else
            {
                cmbCustomerType.Enabled = true;
                txtCustomerCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
                txtCustomerBranchCode.ReadOnly = false;
                imgbtnCustomerBranch.Enabled = true;
                txtCustomerName.ReadOnly = false;
                imgbtnCustomerName.Enabled = true;
            }
        }

        protected void Set_Penalty_RefdocWise_and_CreditNoteDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbPenaltyType.Enabled = true;
            cmbPenaltyType.SelectedValue = "";
            txtPenaltyAmount.Text = "";
            hdfPenaltySalesPersonID.Value = "";
            txtPenaltySalesPersonCode.Text = "";
            txtPenaltySalesPerson.Text = "";
            imgbtnPenaltySalesPersonCode.Enabled = false;
            txtPenaltySalesPersonCode.ReadOnly = true;
            //cmbCreditNoteNumSystem.Items.Clear();
            //cmbCreditNoteNumSystem.SelectedValue = "";
            //txtCreditNoteNumSystem.Text = "";
            dtpCreditDebitNoteDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //txtCreditNoteNumber.Text = "";
            //txtCreditnoteamount.Text = "";
        }

        protected void Open_Search_Component_Window_based_ON_Reference_Doc()
        {
            if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType.ToString())
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
            }
        }

        protected void SetReferenceDocument()
        {
            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                dtpRefDocDate.SelectedDate = null;
                txtRefDocNumber.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                lblRefDocNo.Font.Bold = false;
                rqfvRefDocNumber.Enabled = false;
                txtRefDocNumber.ReadOnly = true;
                imgbtnRefDocNo.Enabled = false;
            }
            else
            {
                lblRefDocNo.Font.Bold = true;
                rqfvRefDocNumber.Enabled = true;
                txtRefDocNumber.ReadOnly = false;
                imgbtnRefDocNo.Enabled = true;
            }

        }

        #region Clear_Controls_On_Change
        protected void Clear_Controls_On_Change(bool varDeleteOUinfo, bool varFromSalesOrganization, bool varDeleteSOInfo, bool varFromCustomer, bool varDeleteCustomerInfo)
        {
            if (varDeleteOUinfo)
            {
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnitDescription.Text = "";
            }

            if (varFromSalesOrganization == true)
            {
                if (varDeleteSOInfo == true)
                {
                    hdfSaleOrganizationID.Value = "";
                    txtSaleOrganizationCode.Text = "";
                    txtSaleOrganization.Text = "";
                }
                hdfDistributionChannel.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";

                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.Text = "";
                dtpRefDocDate.SelectedDate = null;
            }

            if (varFromCustomer == true)
            {
                if (varDeleteCustomerInfo == true)
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomerDescription.Text = "";
                }
                hdfCustomerBranchID.Value = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranchDescription.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCD.Text = "";
                txtGroupTCDDescription.Text = "";
                cmbCurrency.SelectedValue = "";
            }
            lblStatusSet.Text = "";

        }
        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSalesReturnID, int varReferenceID, int varRefDocID, bool varFromPageLoad, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true && varSalesReturnID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["SD_TSalesReturndetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TSalesReturndetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == true && varSalesReturnID == 0 && varRefDocID == 0)
                {
                    (Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    Session["SD_TSalesReturndetail_Dataset_Original"] = (Session["SD_TSalesReturndetail_Dataset"] as DataSet).Copy();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();


                    SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_TSaleReturn_Search_Detail_Information(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0,
                        varSalesReturnID,
                        varReferenceID,
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                        varRefDocID,
                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                         (Session["SD_TSalesReturndetail_Dataset"] == null ? null : (Session["SD_TSalesReturndetail_Dataset"] as DataSet)),
                        varSituationID);
                    Session["SD_TSalesReturndetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TSalesReturndetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    // to set serial number
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                    //if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                    //{
                    //    if (SQL_MyDataSet_Detail_Information != null)
                    //    {
                    //        Set_DeleteAll_RefDocWise(SQL_MyDataSet_Detail_Information);
                    //    }
                    //}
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

        protected void Set_DeleteAll_RefDocWise(DataSet MyDataSet)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = Session["SD_TSalesReturndetail_Dataset"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = true;
            }
            Session["SD_TSalesReturndetail_Dataset"] = Sql_MyDetailDataset;
            ViewState["Set_Edit_Delete_Column"] = true;
            grdItemInformation.DataBind();
            btnUnDeleteAll.Enabled = true;
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSalesReturnID, int varReferenceID, int varRefDocID, bool varFromPageLoad, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varSalesReturnID, varReferenceID, varRefDocID, varFromPageLoad, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                    grdItemInformation.DataSource = (DataSet)Session["SD_TSalesReturndetail_Dataset"];
                    ViewState["Set_Edit_Delete_Column"] = true;
                    grdItemInformation.DataBind();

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
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = Session["SD_TSaleReturn_DataSet"] as DataSet;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["SalesReturnID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SaleReturnID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ReferenceID"]));
                objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                for (int i = 0; i < cmbInvoice.Items.Count; i++)
                {
                    if (Convert.ToByte(cmbInvoice.Items[i].Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Sales_Return_Invoice))
                    {
                        //if (Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"]) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                        //{
                        cmbInvoice.Items[i].Enabled = true;
                        cmbInvoice_Top.Items[i].Enabled = true;
                        //}
                        //else
                        //{
                        //    cmbInvoice.Items[i].Enabled = false;
                        //    cmbInvoice_Top.Items[i].Enabled = false;
                        //}
                    }
                }

                //if (Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"]) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                //{
                cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                cmbInvoice_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                //}
                //else
                //{
                //    cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                //    cmbInvoice_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                //}

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                cmbNumberingType.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();

                ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                ViewState["OrganizationUnit"] = txtOrganizationUnitDescription.Text;
                ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

                hdfSaleOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSaleOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSaleOrganization.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();
                hdfDistributionChannel.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Status"].ToString();

                ViewState["SaleOrganizationID"] = hdfSaleOrganizationID.Value;
                ViewState["SaleOrganizationCode"] = txtSaleOrganizationCode.Text;
                ViewState["SaleOrganization"] = txtSaleOrganization.Text;

                ViewState["DistributionChannelID_SO"] = hdfDistributionChannel.Value;
                ViewState["DistributionChannelCode_SO"] = txtDistributionChannelCode.Text;
                ViewState["DistributionChannel_SO"] = txtDistributionChannel.Text;

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtSaleReturnNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                dtpSaleReturnDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                //Set_Calendar_Property(txtSaleReturnDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"].ToString();
                hdfRefDocID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtRefDocNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();

                SetPenaltyTypeControl(false);

                hdfPenaltySalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeID"].ToString();
                txtPenaltySalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeCode"].ToString();
                txtPenaltySalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployee"].ToString();

                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocDate"] == DBNull.Value)
                {
                    dtpRefDocDate.SelectedDate = null;
                }
                else
                {
                    dtpRefDocDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocDate"]);
                    //txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocDate"]).ToShortDateString());
                }
                if (hdfRefDocID.Value != "" && hdfRefDocID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["Set_Readonly_Columns_RefDoc"] = true;
                }
                else
                {
                    ViewState["Set_Readonly_Columns_RefDoc"] = false;
                }

                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                ViewState["RefDocID"] = hdfRefDocID.Value;
                ViewState["RefDocReferenceID"] = hdfRefDocReferenceID.Value;
                ViewState["RefDocDate"] = dtpRefDocDate.SelectedDate;

                cmbPenaltyType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltyTypeID"].ToString();
                txtPenaltyAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltyAmount"].ToString());

                hdfSaleTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesTypeID"].ToString();
                txtSaleTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesTypeCode"].ToString();
                txtSaleTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesType"].ToString();

                hdfCostAsBenchMark.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CostAsBenchMark"].ToString();
                hdfPriceListAsBenchMark.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PriceListAsBenchMark"].ToString();
                hdfParentPricelistID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ParentPriceListID"].ToString();
                hdfPriceListID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();

                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();
                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();

                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtCustomerName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                }
                else
                {
                    txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                }
                hdfCustomerBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustomerBranchCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustomerBranchDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();
                txtContactPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());
                cmbRoundingOffTo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString();
                hdfGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCD.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                CmbReplacementMode.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReplacementModeID"].ToString();

                if (hdfGroupTCDID.Value != "")
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, false);
                }
                hdfOtherGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"].ToString();
                txtOtherGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"].ToString();
                txtOtherGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"].ToString();

                ViewState["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value;
                ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;
                ViewState["OtherGroupTCDDescription"] = txtOtherGroupTCDDescription.Text;
                //Set_Reversal_Information();
                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString();
                txtTotalItemTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                txtTotalItemDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtSuspenseAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"].ToString();
                ViewState["NetAmount"] = txtNetAmount.Text;
                hdfOtherGroupTCDAmount.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"].ToString();
                Session["ItemLevelTCDAmount"] = hdfOtherGroupTCDAmount.Value;
                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, pnlTCDAmount);

                if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    txtNetAmountIncludingOH.Text = Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))) - Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value));
                    txtNetAmountIncludingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtNetAmountIncludingOH.Text);
                }

                if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + "," + Convert.ToInt32(ViewState["SalesReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpSaleReturnDate.SelectedDate + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                }


                hdfSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();

                hdfSalesSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Sales_SalesPersonEmployeeID"].ToString();
                txtSalesSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Sales_SalesPersonEmployeeCode"].ToString();
                txtSalesSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Sales_SalesPersonEmployee"].ToString();


                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"]) == DBNull.Value)
                {
                    dtpCreditDebitNoteDate.SelectedDate = null;
                }
                else
                {
                    dtpCreditDebitNoteDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"]);
                    //Set_Calendar_Property(txtCreditDebitNoteDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"]));

                }



                txtRemarks.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                ActivateRelatedButtons();

                //Set_Control_Status_Wise();
                SetReferenceDocument();
                SetCustomerControl();
                Set_Customer_And_Branch_Readonly();
                Set_Currency_Ref_Doc_Type_Wise();

                cmbNumberingType.Enabled = false;
                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = false;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                //DataSet SQL_MyDataSet_Detail_Information;
                //SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesReturndetail_Dataset"];
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                //{
                //    if (Convert.ToByte(CmbReplacementMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmode.No_Replacement))
                //    {
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                //        txtCreditnoteamount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteAmount"].ToString();
                //        rqfvCreditDebitNumSystemID.Enabled = true;
                //        rqfvCreditDebitNoteDate.Enabled = true;
                //        lblCreditNoteDate.Font.Bold = true;
                //        lblCreditNoteNumSystem.Font.Bold = true;

                //        txtCreditDebitNoteDate.ReadOnly = false;
                //        txtCreditDebitNoteDate.DatePopupButton.Enabled = true;
                //    }
                //    else
                //    {
                //        txtCreditnoteamount.Text = "";
                //        rqfvCreditDebitNumSystemID.Enabled = false;
                //        rqfvCreditDebitNoteDate.Enabled = false;
                //        lblCreditNoteDate.Font.Bold = false;
                //        lblCreditNoteNumSystem.Font.Bold = false;
                //        txtCreditDebitNoteDate.ReadOnly = true;
                //        txtCreditDebitNoteDate.DatePopupButton.Enabled = false;
                //    }
                //}
                //else if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                //{
                //    if (Convert.ToByte(CmbReplacementMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmode.No_Replacement))
                //    {
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                //        txtCreditnoteamount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteAmount"].ToString();
                //        rqfvCreditDebitNumSystemID.Enabled = false;
                //        rqfvCreditDebitNoteDate.Enabled = false;
                //        lblCreditNoteDate.Font.Bold = false;
                //        lblCreditNoteNumSystem.Font.Bold = false;
                //        txtCreditDebitNoteDate.ReadOnly = true;
                //        txtCreditDebitNoteDate.DatePopupButton.Enabled = false;
                //    }
                //}
                //}
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
                cmbCreditNoteNumSystem.SelectedValue = (Sql_MyDataSet).Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumberingsystemID"].ToString();
                txtCreditNoteNumSystem.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumberingsystem"].ToString();

                txtCreditNoteNumber.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumber"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"] == DBNull.Value || Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"]) == objLogin_Information.NullDate)
                {
                    dtpCreditDebitNoteDate.SelectedDate = null;
                }
                else
                {
                    dtpCreditDebitNoteDate.SelectedDate = Convert.ToDateTime((Sql_MyDataSet).Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"]);
                    //Set_Calendar_Property(txtCreditDebitNoteDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"]));

                }

                txtCreditnoteamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Sql_MyDataSet).Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteAmount"].ToString());

                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)))
                //{
                cmbCreditNoteNumSystem.Enabled = false;
                dtpCreditDebitNoteDate.Enabled = true;

                //}
                //else
                //{
                //    cmbCreditNoteNumSystem.Enabled = true;
                //    dtpCreditDebitNoteDate.Enabled = true;

                //}
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] = null;



                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
                ViewState["ProperReference_GetDetail"] = true;

                btnUnDeleteAll.Visible = true;
                btnUnDeleteAll.Enabled = false;
                btnDeleteAll.Visible = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Currency_Ref_Doc_Type_Wise

        protected void Set_Currency_Ref_Doc_Type_Wise()
        {
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)
                || Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
                )
            {
                cmbCurrency.Enabled = false;
                txtSaleTypeCode.ReadOnly = true;
                imgbtnSaleTypeCode.Enabled = false;

                if (Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value) != 0)
                {
                    lblSalesSalesPersonID.Font.Bold = true;
                    rqfvSalesSalesPerson.Enabled = true;

                    txtSalesSalesPersonCode.ReadOnly = true;
                    imgbtnSalesSalesPerson.Enabled = false;
                }
                else
                {
                    lblSalesSalesPersonID.Font.Bold = false;
                    rqfvSalesSalesPerson.Enabled = false;

                    txtSalesSalesPersonCode.ReadOnly = true;
                    imgbtnSalesSalesPerson.Enabled = false;

                }
            }
            else
            {
                cmbCurrency.Enabled = true;

                //txtSaleTypeCode.ReadOnly = false;
                //imgbtnSaleTypeCode.Enabled = true;

                lblSalesSalesPersonID.Font.Bold = false;
                rqfvSalesSalesPerson.Enabled = false;

                txtSalesSalesPersonCode.ReadOnly = false;
                imgbtnSalesSalesPerson.Enabled = true;
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesSalesPersonCode, txtSalesSalesPersonCode.ID, imgbtnSalesSalesPerson.ID, "", 0, "");

            }
        }

        #endregion

        //#region Set_Control_Status_Wise
        //protected void Set_Control_Status_Wise()
        //{
        //    //if (Session["SD_TSalesReturndetail_Dataset"] != null && Session["SD_TSaleOrder_DataSet"] != null)
        //    //{
        //    //    if (Convert.ToByte(((Session["SD_TSaleOrder_DataSet"]) as DataSet).Tables[pconstDataSet_Table_SaleOrder].Rows[pvarDataSet_RowCounter]["StatusID"].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)
        //    //        || (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh) && cmbAmendmentNo.Items.Count > 0))
        //    //    {
        //    //        txtCustomerCode.ReadOnly = true;
        //    //        imgbtnSupplier.Enabled = false;
        //    //        cmbCurrency.Enabled = false;
        //    //        txtExchangerate.ReadOnly = true;
        //    //    }
        //    //    else
        //    //    {
        //    //        txtSupplierCode.ReadOnly = false;
        //    //        imgbtnSupplier.Enabled = true;
        //    //        cmbCurrency.Enabled = true;
        //    //        txtExchangerate.ReadOnly = false;
        //    //    }
        //    //}

        //    if (cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)))
        //    {
        //        cmbRefDocType.Enabled = false;
        //        txtRefDocNumber.ReadOnly = true;
        //        imgbtnRefDocNo.Enabled = false;
        //        btnGetDetail.Enabled = false;
        //        cmbCustomerType.Enabled = false;
        //        txtCustomerCode.ReadOnly = true;
        //        imgbtnCustomer.Enabled = false;
        //        txtCustomerName.ReadOnly = true;
        //        imgbtnCustomerName.Enabled = false;
        //    }
        //    else
        //    {
        //        cmbRefDocType.Enabled = true;
        //        txtRefDocNumber.ReadOnly = false;
        //        imgbtnRefDocNo.Enabled = true;
        //        btnGetDetail.Enabled = true;
        //        cmbCustomerType.Enabled = true;
        //        txtCustomerCode.ReadOnly = false;
        //        imgbtnCustomer.Enabled = true;
        //        txtCustomerName.ReadOnly = false;
        //        imgbtnCustomerName.Enabled = true;
        //    }
        //}

        //#endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (Session["SD_TSaleReturn_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtSaleReturnNumber.Text;
                }

                //*** Screen wise changes
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToInt32(cmbStatus.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnitDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"] = Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"] = txtSaleOrganizationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesOrganization"] = txtSaleOrganization.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["DistributionChannelID"] = Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"] = txtDistributionChannelCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["DistributionChannel"] = txtDistributionChannel.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingType.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"] = Convert.ToInt32(cmbRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtRefDocNumber.Text.Trim();
                if (dtpRefDocDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocDate"] = System.DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RefDocDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefDocDate.SelectedDate.ToString());//BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRefDocDate.Text);
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltyTypeID"] = cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltyAmount"] = txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesTypeID"] = Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesTypeCode"] = txtSaleTypeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesType"] = txtSaleTypeDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CostAsBenchMark"] = hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PriceListAsBenchMark"] = hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = hdfParentPricelistID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPricelistID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PriceListID"] = hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReplacementModeID"] = Convert.ToByte(CmbReplacementMode.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"] = Convert.ToInt32(cmbCustomerType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeID"] = hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeCode"] = txtPenaltySalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployee"] = txtPenaltySalesPerson.Text.Trim();

                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerName.Text;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustomerBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustomerBranchDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactPerson.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["RoundTypeID"] = Convert.ToInt32(cmbRoundingOffTo.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"] = txtOtherGroupTCDDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesPerson.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Sales_SalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Sales_SalesPersonEmployeeCode"] = txtSalesSalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Sales_SalesPersonEmployee"] = txtSalesSalesPerson.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, pnlTCDAmount);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemDiscountAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSuspenseAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"] = hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value;


                if (dtpCreditDebitNoteDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"] = objLogin_Information.NullDate;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCreditDebitNoteDate.SelectedDate.ToString());
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumberingsystemID"] = cmbCreditNoteNumSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumberingsystem"] = txtCreditNoteNumSystem.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteAmount"] = Convert.ToDecimal(txtCreditnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCreditnoteamount.Text));

                Sql_MyDataSet.AcceptChanges();
                Session["SD_TSaleReturn_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["SalesReturnID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                txtSaleReturnNumber.Text = "";
                dtpSaleReturnDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                hdfDistributionChannel.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                cmbCustomerType.Enabled = true;
                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranchDescription.Text = "";
                txtCustomerName.Text = "";
                txtContactPerson.Text = "";
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCD.Text = "";
                txtGroupTCDDescription.Text = "";
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtRemarks.Text = "";
                cmbRoundingOffTo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtRefDocNumber.Text = "";
                dtpRefDocDate.SelectedDate = null;
                cmbRefDocType.Enabled = true;
                txtRefDocNumber.ReadOnly = false;
                txtSaleOrganizationCode.ReadOnly = false;
                imgbtnSaleOrganization.Enabled = true;
                txtDistributionChannelCode.ReadOnly = false;
                imgbtnDistributionChannel.Enabled = true;
                CmbReplacementMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtSaleTypeCode.Text = "";
                txtSaleTypeDescription.Text = "";
                hdfSaleTypeID.Value = "";

                hdfCostAsBenchMark.Value = "";
                hdfPriceListAsBenchMark.Value = "";
                hdfParentPricelistID.Value = "";
                hdfPriceListID.Value = "";

                hdfPenaltySalesPersonID.Value = "";
                txtPenaltySalesPersonCode.Text = "";
                txtPenaltySalesPerson.Text = "";
                imgbtnPenaltySalesPersonCode.Enabled = false;
                txtPenaltySalesPersonCode.ReadOnly = true;
                cmbCreditNoteNumSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtCreditnoteamount.Text = "";
                txtCreditNoteNumber.Text = "";
                txtCreditNoteNumSystem.Text = "";
                dtpCreditDebitNoteDate.SelectedDate = null;

                cmbPenaltyType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtPenaltyAmount.Text = "";

                hdfOtherGroupTCDID.Value = "";
                txtOtherGroupTCDCode.Text = "";
                txtOtherGroupTCDDescription.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                btnCalculateTCD.Enabled = true;
                btnGetDetail.Enabled = true;
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtNetAmount.Text = "";
                txtNetAmountIncludingOH.Text = "";
                ViewState["NetAmount"] = txtNetAmount.Text;

                txtReversalRemark.Text = "";
                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                hdfRevarsalSalesReturnID.Value = "";

                hdfSalesPersonID.Value = "";
                txtSalesPersonCode.Text = "";
                txtSalesPerson.Text = "";

                hdfSalesSalesPersonID.Value = "";
                txtSalesSalesPersonCode.Text = "";
                txtSalesSalesPerson.Text = "";

                cmbCreditNoteNumSystem.Items.Clear();
                txtCreditNoteNumSystem.Text = "";
                dtpCreditDebitNoteDate.SelectedDate = null;
                txtCreditNoteNumber.Text = "";
                txtCreditnoteamount.Text = "";
                hdfSearchComponent.Value = "";
                //Set_Reversal_Information();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] = null;

                SetCustomerControl();

                //Set_Calendar_Property(txtSaleReturnDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtCreditDebitNoteDate, objLogin_Information.ServerDate);


                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                }
                SetReferenceDocument();
                Set_Customer_And_Branch_Readonly();
                Set_Credit_Note_Compulsory(true);
                Set_Currency_Ref_Doc_Type_Wise();
                cmbNumberingType.SelectedValue = "0";

                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["ConfirmationPostBack"] = false;
                ViewState["ConfirmationFrom_Organization_Unit"] = false;
                ViewState["ConfirmationFrom_Sales_organization"] = false;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                ViewState["ConfirmationPostBack_Customer"] = false;
                ViewState["ConfirmationPostBack_CustomerBranch"] = false;
                ViewState["UpdateReferenceData"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                ViewState["OrganizationUnitID"] = 0;
                ViewState["OrganizationUnitCode"] = "";
                ViewState["OrganizationUnit"] = "";
                ViewState["OUCalendarStartingDate"] = null;
                ViewState["SaleOrganizationID"] = 0;
                ViewState["SaleOrganizationCode"] = "";
                ViewState["SaleOrganization"] = "";
                ViewState["DistributionChannelID_SO"] = 0;
                ViewState["DistributionChannelCode_SO"] = "";
                ViewState["DistributionChannel_SO"] = "";
                ViewState["RefDocID"] = 0;
                ViewState["RefDocReferanceID"] = 0;
                ViewState["RefDocNo"] = "";
                ViewState["RefDocDate"] = null;
                ViewState["cmbRefDocType"] = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Readonly_Columns_RefDoc"] = false;

                Session["SD_TSaleReturn_DataAdapter"] = null;
                Session["SD_TSaleReturn_DataSet"] = null;
                Session["ItemLevelTCDAmount"] = null;

                ViewState["ProperReference_GetDetail"] = true;


                Set_Focus_login_wise();
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, false);
                //Status_Changed(false);
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    SetLoginOrganizationUnitDetail(true);
                    if ((arrArgumentClearPage.GetUpperBound(0) != -1) == false)
                    {
                        cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        cmbNumberingType.Enabled = true;
                        txtNumberingSystem.Text = "";
                    }
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                {
                    SetLoginOrganizationUnitDetail(true);
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnitDescription.Text = "";
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtNumberingSystem.Text = "";
                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnitDescription.Text = "";
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtNumberingSystem.Text = "";
                    hdfSaleOrganizationID.Value = "";
                    txtSaleOrganizationCode.Text = "";
                    txtSaleOrganization.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                btnUnDeleteAll.Visible = true;
                btnUnDeleteAll.Enabled = false;
                btnDeleteAll.Visible = false;
                cmbCreditNoteNumSystem.Enabled = true;
                dtpCreditDebitNoteDate.Enabled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                //ViewState["AutomaticNumberingSystem"] = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Focus_login_wise()
        protected void Set_Focus_login_wise()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                if (cmbNumberingType.Items.Count == 0 || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else
                {
                    if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                    {
                        Set_Focus_To_Next_Control(cmbNumberingType);
                    }
                }
            }
        }
        #endregion

        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbNumberingType);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSaleOrganizationCode);
                }
            }
            else if (sender == txtSaleOrganizationCode || sender == imgbtnSaleOrganization)
            {
                if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtDistributionChannelCode);
                }
            }
            else if (sender == txtDistributionChannelCode || sender == imgbtnDistributionChannel)
            {
                if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSaleReturnNumber);
                }
            }

            else if (sender == txtSaleReturnNumber || sender == imgbtnSaleReturnNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSaleReturnNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
                }
                if (dtpSaleReturnDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleReturnDate);
                }
            }
            else if (sender == dtpSaleReturnDate)
            {
                if (dtpSaleReturnDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleReturnDate);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
                }
            }
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtRefDocNumber);
                }
            }
            else if (sender == txtRefDocNumber || sender == imgbtnRefDocNo)
            {
                if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtSaleTypeCode || sender == imgbtnSaleTypeCode)
            {
                if (txtSaleTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                }
                else if (txtSalesSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
            }
            else if (sender == txtSalesSalesPersonCode || sender == imgbtnSalesSalesPerson)
            {
                if (txtSalesSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
                }
                else if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
            }
            else if (sender == txtSalesPersonCode || sender == imgbtnSalesPerson)
            {
                if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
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
                    Set_Focus_To_Next_Control(txtCustomerName);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtCustomerCode);
                }
            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomer)
            {
                if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtCustomerBranchCode);
                }
            }
            else if (sender == txtCustomerName)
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
            else if (sender == txtCustomerBranchCode || sender == imgbtnCustomerBranch)
            {
                if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                }
            }
            else if (sender == txtGroupTCD || sender == imgbtnGroupTCD)
            {

                if (txtGroupTCD.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtReversalNumber || sender == imgbtnReversalNumber)
            {
                if (txtReversalNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.Items.Count > 0)
            {
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
        }

        protected void cmbRoundingOffTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Decimal varRoundingValue = BL_Common.Form_Common_Method.Get_RoundingValue(Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue), Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["NetAmount"].ToString())));
            txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varRoundingValue.ToString());
            txtAdjustmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString()))));
        }


        protected void cmbCreditNoteNumSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCreditNoteNumSystem.Items.Count > 0)
            {
                txtCreditNoteNumSystem.Text = (cmbCreditNoteNumSystem.Items[cmbCreditNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCreditDebitNoteDate);
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined_Credit()
        {
            if (cmbCreditNoteNumSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblSaleReturnNumber.Font.Bold = true;
                lblSaleReturnNumber.Font.Italic = true;
                rqfvSaleReturnNumber.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblSaleReturnNumber.Font.Bold = false;
                lblSaleReturnNumber.Font.Italic = false;
                rqfvSaleReturnNumber.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            }

            Set_Focus_To_Next_Control(cmbNumberingType);
        }

        protected void txtGroupTCD_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD.ID, out My_DataRow);
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCD.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(txtGroupTCD);
        }

        protected void txtOtherGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            //if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfOtherGroupTCDAmount.Value != "" && hdfOtherGroupTCDAmount.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OtherTCD"] = true;
            //    return;
            //}

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOtherGroupTCDCode.ID, out My_DataRow, 0, txtOtherGroupTCDCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            hdfOtherGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtOtherGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtOtherGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;

            if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                lnkbtnOtherTCD.Enabled = true;
                lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + "," + Convert.ToInt32(ViewState["SalesReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpSaleReturnDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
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

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, objLogin_Information.LoginReferenceID, 0, txtSaleReturnNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Ten);

            if (My_DataRow["ID"].ToString() != "")
            {
                txtSaleReturnNumber.Text = "";
                hdfRevarsalSalesReturnID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetCustomerControl();
            btnLanguage.Attributes.Remove("onclick");
            btnLanguage_Top.Attributes.Remove("onclick");

        }


        protected void txtPenaltySalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            if (hdfOrganizationUnitID.Value == "")
            {
                txtPenaltySalesPersonCode.Text = "";
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtPenaltySalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPenaltySalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, txtPenaltySalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(dtpSaleReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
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


        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value == "")
            {
                txtSalesPersonCode.Text = "";
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), 0, 0, txtSalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtSaleReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   false, txtSaleReturnDate.Text))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            hdfSalesPersonID.Value = My_DataRow["ID"].ToString();
            txtSalesPersonCode.Text = My_DataRow["Code"].ToString();
            txtSalesPerson.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(sender as Control);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtSalesSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value == "")
            {
                txtSalesSalesPersonCode.Text = "";
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesSalesPersonCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesSalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), 0, 0, txtSalesSalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtSaleReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   false, txtSaleReturnDate.Text))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            hdfSalesSalesPersonID.Value = My_DataRow["ID"].ToString();
            txtSalesSalesPersonCode.Text = My_DataRow["Code"].ToString();
            txtSalesSalesPerson.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(sender as Control);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtSaleTypeCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationUnitID.Value != "")
            {
                if (dtpSaleReturnDate.SelectedDate == null)
                {
                    txtSaleTypeCode.Text = "";
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleReturnDate);
                    return;
                }
                else
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    DataRow My_DataRow;
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSaleTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeCode.ID, out My_DataRow, 0, txtSaleTypeCode.Text.Trim(), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   false, dtpSaleReturnDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtSaleTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeCode.ID, out My_DataRow, 0);
                    ViewState["ImageButtonClicked"] = false;
                    hdfSaleTypeID.Value = My_DataRow["ID"].ToString();
                    txtSaleTypeCode.Text = My_DataRow["Code"].ToString();
                    txtSaleTypeDescription.Text = My_DataRow["Description"].ToString();
                    if (hdfSaleTypeID.Value != "")
                    {
                        setRelatedInformation(Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn));
                    }
                    else
                    {
                        hdfCostAsBenchMark.Value = "";
                        hdfPriceListAsBenchMark.Value = "";
                        hdfParentPricelistID.Value = "";
                        hdfPriceListID.Value = "";
                    }
                    Set_Focus_To_Next_Control(txtSaleTypeCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        private void setRelatedInformation(int varSalesTypeID, short varRefDocSoftwareSubComponentID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSaleTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeCode.ID, out My_DataRow, varSalesTypeID, txtSaleTypeCode.Text.Trim(), varRefDocSoftwareSubComponentID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            hdfCostAsBenchMark.Value = My_DataRow["CostAsBenchMark"].ToString();
            hdfPriceListAsBenchMark.Value = My_DataRow["PriceListAsBenchMark"].ToString();
            hdfParentPricelistID.Value = My_DataRow["ParentPriceListID"].ToString();
            hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
        }

        #region Currency_And_ExchangeRate
        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                txtExchangeRate.Text = (Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpSaleReturnDate.SelectedDate == null ? objLogin_Information.NullDate : (dtpSaleReturnDate.SelectedDate)), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            currencyChange();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
        }

        #endregion

        protected void txtCustomerBranchCode_OnTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtCustomerBranchCode.Text.Trim(), txtSaleReturnDate.Text, BL_Common.Common.Enum_SituationID.None);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerBranchCode.Text.Trim(), 0, false, 0, true);

                hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["Code"].ToString();
                txtCustomerBranchDescription.Text = My_DataRow["Description"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();



                ViewState["CustomerBranchID"] = hdfCustomerBranchID.Value.ToString();
                ViewState["CustomerBranchCode"] = txtCustomerBranchCode.Text.ToString();
                ViewState["CustomerBranchDescription"] = txtCustomerBranchDescription.Text.ToString();

                if (hdfCustomerBranchID.Value != "")
                {
                    ViewState["ImageButtonClicked"] = true;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), dtpSaleReturnDate.SelectedDate.ToString(), BL_Common.Common.Enum_SituationID.Two);

                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);


                }
                ViewState["ImageButtonClicked"] = false;
                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }

        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                //if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                //{
                //    BL_Common.Error_Message.ShowConfirm((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                //    ViewState["ConfirmationPostBack_Customer"] = true;
                //    return;
                //}

                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtCustomerBranchDescription.Text = My_DataRow["Branch"].ToString();

                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
                txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                //hdfCustomerID.Value = My_DataRow["ID"].ToString();
                //txtCustomerCode.Text = My_DataRow["Code"].ToString();
                //txtCustomerDescription.Text = My_DataRow["Description"].ToString();

                //cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();

                //hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                //txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                //txtCustomerBranchDescription.Text = My_DataRow["Branch"].ToString();

                //if (hdfCustomerBranchID.Value != "")
                //{
                //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), txtSaleReturnDate.Text, BL_Common.Common.Enum_SituationID.Two);

                //    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                //    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                //    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                //}

                ViewState["ImageButtonClicked"] = false;
                if (hdfCustomerID.Value != "")
                {
                    Set_Focus_To_Next_Control(sender as Control);
                }
                else
                {
                    Set_Cmb(cmbCurrency.SelectedValue);
                    Set_Focus_To_Next_Control(sender as Control);
                    Clear_Controls_On_Change(false, false, false, true, false);
                }
            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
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
            Set_Focus_To_Next_Control(txtCustomerName);
            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtRefDocNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (hdfOrganizationUnitID.Value != "" && hdfSaleOrganizationID.Value != "" && hdfDistributionChannel.Value != "")
                {

                    if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_RefDocNo"] = true;
                        return;
                    }

                    ViewState["ProperReference_GetDetail"] = false;
                    DataRow My_DataRow = null;
                    DataSet My_DataSet = new DataSet();

                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), 0, 0, "", 0, 0, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
                    {
                        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), 0, 0, "", 0, 0, BL_Common.Common.Enum_SituationID.None);
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtRefDocNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                        objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtRefDocNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Nine, 0);

                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtRefDocNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNumber.Text.Trim(), 0, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 0);
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), 0, 0, "", 0, BL_Common.Common.Enum_SituationID.None);
                    }
                    else
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), 0, 0, "", Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    }

                    ViewState["ImageButtonClicked"] = false;
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
                    {
                        txtRefDocNumber.Text = My_DataRow["code"].ToString();
                    }
                    else
                    {
                        txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                    }
                    hdfRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
                    {
                        if (My_DataRow["code"].ToString() != "")
                        {
                            dtpRefDocDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                        }
                        else
                        {
                            dtpRefDocDate.SelectedDate = null;
                        }
                    }
                    else
                    {
                        if (My_DataRow["TransactionNumber"].ToString() != "")
                        {
                            dtpRefDocDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                        }
                        else
                        {
                            dtpRefDocDate.SelectedDate = null;
                        }
                    }
                    ViewState["RefDocNo"] = txtRefDocNumber.Text;
                    ViewState["Set_Readonly_Columns_RefDoc"] = true;
                    Set_Focus_To_Next_Control(txtRefDocNumber);
                }
                else
                {
                    if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else if (hdfSaleOrganizationID.Value == "") // when SO not provided -------------
                    {
                        ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                    }
                    else // when DC not provided -------------
                    {
                        ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                    }
                }
            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
        }

        private void SetCustomerControl()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                //lblCustomerBranch.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranchDescription.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerBranchCode.ReadOnly = true;
                txtCustomerBranchDescription.Enabled = false;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;

                cmbAddress.Enabled = true;


                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, Convert.ToInt32(ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);
                if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 2 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnAddressDetail.Enabled = true;
                }
                else
                {
                    btnAddressDetail.Enabled = false;
                    btnAddressDetail.Attributes.Remove("onclick");
                }

                if (hdfRefDocID.Value != "" && hdfRefDocID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtCustomerName.ReadOnly = true;
                    imgbtnCustomerName.Enabled = false;
                }
                else
                {
                    txtCustomerName.ReadOnly = false;
                    imgbtnCustomerName.Enabled = true;
                }

                lblCustomerName.Font.Bold = true;
                rqfvCustomerCode.Enabled = false;
                //rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;
                //lblCustomerBranch.Font.Bold = true;

                if (hdfRefDocID.Value != "" && hdfRefDocID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtCustomerCode.ReadOnly = true;
                    txtCustomerBranchCode.ReadOnly = true;
                    txtCustomerBranchDescription.Enabled = false;
                    imgbtnCustomer.Enabled = false;
                    imgbtnCustomerBranch.Enabled = false;
                }
                else
                {
                    txtCustomerCode.ReadOnly = false;

                    txtCustomerBranchCode.ReadOnly = false;
                    txtCustomerBranchDescription.Enabled = true;
                    imgbtnCustomer.Enabled = true;
                    imgbtnCustomerBranch.Enabled = true;
                }
                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                lblCustomerName.Font.Bold = false;

                rqfvCustomerCode.Enabled = true;
                //rqfvCustomerBranch.Enabled = true;
                rqfvCustomerName.Enabled = false;

                cmbAddress.Enabled = false;
                cmbAddress.Items.Clear();
                btnAddressDetail.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {

                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranchDescription.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerBranchCode.ReadOnly = true;
                txtCustomerBranchDescription.Enabled = false;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                lblCustomerCode.Font.Bold = false;
                //lblCustomerBranch.Font.Bold = false;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                lblCustomerName.Font.Bold = false;
                rqfvCustomerCode.Enabled = false;
                //rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = false;

                cmbAddress.Items.Clear();
                cmbAddress.Enabled = false;
                btnAddressDetail.Enabled = false;
            }
            grdItemInformation.Rebind();
        }

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetDeliveryAddAttrubute();
        }

        protected void cmbInvoice_Top_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice.SelectedValue = cmbInvoice_Top.SelectedValue;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoice_Top);
        }

        protected void cmbInvoice_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice_Top.SelectedValue = cmbInvoice.SelectedValue;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoice);
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //Status_Changed(false);
            //Set_Reversal_Information();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
        }

        //protected void Set_Reversal_Information()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        rqfvReversalDate.Enabled = true;
        //        lblReversalDate.Font.Bold = true;
        //    }
        //    else
        //    {
        //        lblReversalDate.Font.Bold = false;
        //        rqfvReversalDate.Enabled = false;
        //        txtReversalNumber.Text = "";
        //        dtpReversalDate.SelectedDate = null;
        //        txtReversalRemark.Text = "";
        //    }
        //}

        private void SetDeliveryAddAttrubute()
        {
            if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 2 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
            }
            else
            {
                btnAddressDetail.Enabled = false;
                btnAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["SalesUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["SalesUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["SalesUOM"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);

                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedOrganizationUnitID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["PreferedOrganizationUnitCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["PreferedOrganizationUnit"].ToString();

                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedWareHouseID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["PreferedWareHouseCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = My_DataRow["PreferedWareHouse"].ToString();

                        if (Convert.ToInt32(My_DataRow["PreferedOrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["PreferedOrganizationUnitID"].ToString()) != 0)
                        {
                            Set_Receiving_Locations(varGridEditableItem, varConstOrganizationUnit);
                        }
                        else if (Convert.ToInt32(My_DataRow["PreferedWareHouseID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["PreferedWareHouseID"].ToString()) != 0)
                        {
                            Set_Receiving_Locations(varGridEditableItem, varConstWarehouse);
                        }
                        else
                        {
                            Set_Receiving_Locations(varGridEditableItem, varConstStorageLocation);
                        }

                    }
                }
                else
                {
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = "";

                    Set_Receiving_Locations(varGridEditableItem, varConstNewRow);
                }
            }

            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }


            hdfSearchComponent.Value = "";
        }

        private void Set_Receiving_Locations(GridEditableItem varGridItem, byte varCase)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (varCase)
            {
                case varConstOrganizationUnit:
                    {
                        if (
                            (varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ||
                            (varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                            )
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }

                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                if (
                                    (varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != hdfOrganizationUnitID.Value)
                                {
                                    (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                                    (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                }
                                else
                                {
                                    (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                    (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                }
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                if (
                                    (varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != hdfOrganizationUnitID.Value)
                                {
                                    (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                                    (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                }
                                else
                                {
                                    (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                    (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                }
                            }

                            if (
                            (varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != hdfOrganizationUnitID.Value)
                            {
                                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID_Not_Compulsary;
                            }
                            else
                            {
                                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                            }
                        }
                    }
                    break;

                case varConstWarehouse:
                    {
                        if (
                             (varGridItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text == "" ||
                             (varGridItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                             )
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }

                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID_Not_Compulsary;
                        }
                    }
                    break;
                case varConstStorageLocation:
                    {
                        if (
                            (varGridItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ||
                            (varGridItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                            )
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            if (
                            (varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != hdfOrganizationUnitID.Value)
                            {
                                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID_Not_Compulsary;
                            }
                            else
                            {
                                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                            }
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }

                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID_Not_Compulsary;
                        }
                    }
                    break;

                case varConstNewRow:
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        }
                        else
                        {
                            (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        }

                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                    }
                    break;
            }
        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), out My_DataRow,objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text, false, true, BL_Common.Common.Enum_SituationID.Two);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = "";

            (varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = "";


            Set_Receiving_Locations(varGridEditableItem, varConstOrganizationUnit);
            if ((varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox));
                }
            }
            else
            {
                if ((varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == hdfOrganizationUnitID.Value)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtWareHouse_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), out My_DataRow,
                objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text, 0, false, true, false, true, BL_Common.Common.Enum_SituationID.Three);


            (varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";

            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = "";


            Set_Receiving_Locations(varGridEditableItem, varConstWarehouse);
            if ((varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;


            //if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != 0)
            //{
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), out My_DataRow,
            0, (sender as TextBox).Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            Set_Receiving_Locations(varGridEditableItem, varConstStorageLocation);
            if ((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            //}
            //else
            //{
            //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox));
            //    }
            //}
            hdfSearchComponent.Value = "";
        }

        protected void txtReasonType_TextChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ReasonUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sale_Return_Reason, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


            if ((varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            //int varItemID;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, 0, false, true, BL_Common.Common.Enum_SituationID.Two);
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;

        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfRefDocID.Value != "")
            {
                //if (hdfSaleTypeID.Value != "")
                //{
                DataRow My_DataRow;
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                    ViewState["ProperReference_GetDetail"] = true;
                    cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    txtCustomerDescription.Text = My_DataRow["Customer"].ToString();
                    txtCustomerName.Text = My_DataRow["CustomerName"].ToString();

                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["CustomerBranch"].ToString();
                    txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();

                    txtSaleTypeCode.ReadOnly = false;
                    imgbtnSaleTypeCode.Enabled = true;

                    //txtSalesSalesPersonCode.ReadOnly = false;
                    //imgbtnSalesSalesPerson.Enabled = true;
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value), 0, Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), 0, 0, "", 0, 0, BL_Common.Common.Enum_SituationID.Two);
                    ViewState["ProperReference_GetDetail"] = true;
                    cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        txtCustomerName.Text = My_DataRow["Customer"].ToString();
                    }
                    else
                    {
                        txtCustomerDescription.Text = My_DataRow["Customer"].ToString();
                    }

                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["CustomerBranch"].ToString();

                    txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();

                    hdfSaleTypeID.Value = My_DataRow["SalesTypeID"].ToString();
                    txtSaleTypeCode.Text = My_DataRow["SalesTypeCode"].ToString();
                    txtSaleTypeDescription.Text = My_DataRow["SalesType"].ToString();

                    if (hdfSaleTypeID.Value != "")
                    {
                        setRelatedInformation(Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue));
                    }
                    else
                    {
                        hdfCostAsBenchMark.Value = "";
                        hdfPriceListAsBenchMark.Value = "";
                        hdfParentPricelistID.Value = "";
                        hdfPriceListID.Value = "";
                    }

                    txtSaleTypeCode.ReadOnly = true;
                    imgbtnSaleTypeCode.Enabled = false;

                    hdfSalesSalesPersonID.Value = My_DataRow["SalesPersonEmployeeID"].ToString();
                    txtSalesSalesPersonCode.Text = My_DataRow["SalesPersonEmployeeCode"].ToString();
                    txtSalesSalesPerson.Text = My_DataRow["SalesPersonEmployee"].ToString();

                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    currencyChange();

                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());

                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                    txtSalesSalesPersonCode.ReadOnly = true;
                    imgbtnSalesSalesPerson.Enabled = false;

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSaleTypeCode.ID, (sender as Control).ID, true);
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSalesSalesPerson.ID, (sender as Control).ID, true);

                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), 0, 0, "", 0, BL_Common.Common.Enum_SituationID.Two);

                    ViewState["ProperReference_GetDetail"] = true;
                    cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        txtCustomerName.Text = My_DataRow["Customer"].ToString();
                    }
                    else
                    {
                        txtCustomerDescription.Text = My_DataRow["Customer"].ToString();
                    }

                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["CustomerBranch"].ToString();

                    hdfSaleTypeID.Value = My_DataRow["SalesTypeID"].ToString();
                    txtSaleTypeCode.Text = My_DataRow["SalesTypeCode"].ToString();
                    txtSaleTypeDescription.Text = My_DataRow["SalesType"].ToString();

                    if (hdfSaleTypeID.Value != "")
                    {
                        setRelatedInformation(Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue));
                    }
                    else
                    {
                        hdfCostAsBenchMark.Value = "";
                        hdfPriceListAsBenchMark.Value = "";
                        hdfParentPricelistID.Value = "";
                        hdfPriceListID.Value = "";
                    }

                    txtSaleTypeCode.ReadOnly = true;
                    imgbtnSaleTypeCode.Enabled = false;

                    hdfSalesSalesPersonID.Value = My_DataRow["SalesPersonEmployeeID"].ToString();
                    txtSalesSalesPersonCode.Text = My_DataRow["SalesPersonEmployeeCode"].ToString();
                    txtSalesSalesPerson.Text = My_DataRow["SalesPersonEmployee"].ToString();

                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    currencyChange();
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());

                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                    txtSalesSalesPersonCode.ReadOnly = true;
                    imgbtnSalesSalesPerson.Enabled = false;

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSaleTypeCode.ID, (sender as Control).ID, true);
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSalesSalesPerson.ID, (sender as Control).ID, true);

                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtRefDocNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtRefDocNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Seven, 0);

                    ViewState["DirectSaleID"] = My_DataRow["ID"].ToString();
                    ViewState["DirectSaleReferenceID"] = My_DataRow["ReferenceID"].ToString();
                    ViewState["ProperReference_GetDetail"] = true;
                    cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        txtCustomerName.Text = My_DataRow["Customer"].ToString();
                    }
                    else
                    {
                        txtCustomerDescription.Text = My_DataRow["Customer"].ToString();
                    }

                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["CustomerBranch"].ToString();

                    hdfSaleTypeID.Value = My_DataRow["SalesTypeID"].ToString();
                    txtSaleTypeCode.Text = My_DataRow["SalesTypeCode"].ToString();
                    txtSaleTypeDescription.Text = My_DataRow["SalesType"].ToString();

                    if (hdfSaleTypeID.Value != "")
                    {
                        //setRelatedInformation(Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue));
                    }
                    else
                    {
                        hdfCostAsBenchMark.Value = "";
                        hdfPriceListAsBenchMark.Value = "";
                        hdfParentPricelistID.Value = "";
                        hdfPriceListID.Value = "";
                    }
                    CmbReplacementMode.SelectedIndex = 3;
                    CmbReplacementMode.Enabled = false;
                    //txtSaleTypeCode.ReadOnly = true;
                    //imgbtnSaleTypeCode.Enabled = false;

                    hdfSalesSalesPersonID.Value = My_DataRow["SalesPersonEmployeeID"].ToString();
                    txtSalesSalesPersonCode.Text = My_DataRow["SalesPersonEmployeeCode"].ToString();
                    txtSalesSalesPerson.Text = My_DataRow["SalesPersonEmployee"].ToString();

                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    currencyChange();

                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                    txtSalesSalesPersonCode.ReadOnly = true;
                    imgbtnSalesSalesPerson.Enabled = false;

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSaleTypeCode.ID, (sender as Control).ID, true);
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSalesSalesPerson.ID, (sender as Control).ID, true);

                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtRefDocNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                   objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNumber.Text.Trim(), 0, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 1);

                    ViewState["ProperReference_GetDetail"] = true;
                    cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        txtCustomerName.Text = My_DataRow["Customer"].ToString();
                    }
                    else
                    {
                        txtCustomerDescription.Text = My_DataRow["Customer"].ToString();
                    }

                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["CustomerBranch"].ToString();

                    hdfSaleTypeID.Value = My_DataRow["SalesTypeID"].ToString();
                    txtSaleTypeCode.Text = My_DataRow["SalesTypeCode"].ToString();
                    txtSaleTypeDescription.Text = My_DataRow["SalesType"].ToString();

                    CmbReplacementMode.SelectedIndex = 2;
                    CmbReplacementMode.Enabled = false;

                    if (hdfSaleTypeID.Value != "")
                    {
                        //setRelatedInformation(Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue));
                    }
                    else
                    {
                        hdfCostAsBenchMark.Value = "";
                        hdfPriceListAsBenchMark.Value = "";
                        hdfParentPricelistID.Value = "";
                        hdfPriceListID.Value = "";
                    }

                    //txtSaleTypeCode.ReadOnly = true;
                    //imgbtnSaleTypeCode.Enabled = false;

                    hdfSalesSalesPersonID.Value = My_DataRow["SalesPersonEmployeeID"].ToString();
                    txtSalesSalesPersonCode.Text = My_DataRow["SalesPersonEmployeeCode"].ToString();
                    txtSalesSalesPerson.Text = My_DataRow["SalesPersonEmployee"].ToString();

                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    currencyChange();

                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                    txtSalesSalesPersonCode.ReadOnly = true;
                    imgbtnSalesSalesPerson.Enabled = false;

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSaleTypeCode.ID, (sender as Control).ID, true);
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnSalesSalesPerson.ID, (sender as Control).ID, true);

                }
                else
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Closed), txtRefDocNumber.Text.Trim(), 0, 0, "", Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    ViewState["ProperReference_GetDetail"] = true;
                    cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        txtCustomerName.Text = My_DataRow["Customer"].ToString();
                    }
                    else
                    {
                        txtCustomerDescription.Text = My_DataRow["Customer"].ToString();
                    }

                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["CustomerBranch"].ToString();
                    txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();

                    //txtSaleTypeCode.ReadOnly = false;
                    //imgbtnSaleTypeCode.Enabled = true;

                    txtSalesSalesPersonCode.ReadOnly = false;
                    imgbtnSalesSalesPerson.Enabled = true;
                }

                Set_Customer_And_Branch_Readonly();
                SetCustomerControl();
                Set_Penalty_RefdocWise_and_CreditNoteDetail();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                //Set_Focus_To_Next_Control(txtSaleTypeCode);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, true);
                for (int i = 0; i < (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
                {
                    (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = "0";
                }

                CmbReplacementMode_SelectedIndex(sender, e);
                //CalculateTCDAmount((Session["SD_TSalesReturndetail_Dataset"] as DataSet), Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)));
                //}
                //else 
                //{
                //    ajxmngr.Alert("Please Provide Sale type.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                //}
            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
            }
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varSalesReturnTransactionID)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varSalesReturnTransactionNumber;
            int varError_Number = 0;
            varSalesReturnTransactionID = 0;

            try
            {

                varError_Number = objWS_SalesDistribution.SD_TSaleReturn_Insert(
                              Convert.ToInt32(hdfOrganizationUnitID.Value),
                              1,
                              Convert.ToInt32(hdfSaleOrganizationID.Value),
                              Convert.ToInt32(hdfDistributionChannel.Value),
                              Convert.ToInt32(cmbNumberingType.SelectedValue), txtSaleReturnNumber.Text.Trim(),
                              Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())),
                              txtReferenceEntryNumber.Text.Trim(),
                              Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                              Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                              Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                              Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                              Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                              Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                              txtCustomerName.Text,
                              Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                              Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                              txtContactPerson.Text,
                              Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                              Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                              Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                              Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                              Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                              Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                              Convert.ToByte(CmbReplacementMode.SelectedValue),
                              Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value),
                              Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                              Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                              Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)),
                              Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                              Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                              Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text)),
                              Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)),
                              Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                              Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                              Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                              Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                              Convert.ToDecimal(txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text)),
                              Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCreditDebitNoteDate.SelectedDate.ToString()))),
                              Convert.ToDecimal(txtCreditnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCreditnoteamount.Text)),
                              Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue),
                              txtRemarks.Text.Trim(),
                              varFromAuthorized,
                              (bool)ViewState["AutomaticNumberingSystem"],
                              (Session["SD_TSalesReturndetail_Dataset"] as DataSet),
                              (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet),
                              (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet).Copy(),
                              ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet).Copy()),
                              ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet)),
                              out varSalesReturnTransactionNumber,
                              out varSalesReturnTransactionID);



                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();

                    }
                    if (varFromAmendment == false)
                    {

                        ViewState["FromAuthorized"] = varFromAuthorized;
                        ViewState["SalesReturnTransactionNumber"] = varSalesReturnTransactionNumber;
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_Save"] = true;

                    }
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
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_SalesDistribution.SD_TSaleReturn_Update(
                                   Convert.ToInt32(hdfOrganizationUnitID.Value),
                                   Convert.ToInt32(ViewState["SalesReturnID"]),
                                   Convert.ToInt32(ViewState["ReferenceID"]),
                                   txtSaleReturnNumber.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())),
                                   txtReferenceEntryNumber.Text.Trim(),
                                   Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                                   Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                                   Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                   Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                   Convert.ToByte(cmbCustomerType.SelectedValue),
                                   Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                   txtCustomerName.Text,
                                   Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                                   Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                                   txtContactPerson.Text,
                                   Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                   Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                                   Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                   Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                                   Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                                   Convert.ToByte(CmbReplacementMode.SelectedValue),
                                   Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value),
                                   Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                                   Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                                   Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)),
                                   Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                                   Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                                   Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text)),
                                   Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)),
                                   Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                                   Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                                   Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                                   Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                                   Convert.ToDecimal(txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text)),
                                   Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCreditDebitNoteDate.SelectedDate.ToString()))),
                                   Convert.ToDecimal(txtCreditnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCreditnoteamount.Text)),
                                   Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue),
                                   txtRemarks.Text.Trim(),
                                   varFromAuthorized,
                                   (bool)ViewState["AutomaticNumberingSystem"],
                                   (bool)ViewState["UpdateReferenceData"],
                                   (Session["SD_TSalesReturndetail_Dataset"] as DataSet),
                                   (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet),
                                   (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet).Copy(),
                                   ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet).Copy()),
                                   ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet))
                                   );


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                    }
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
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
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion

        //#region Cancel_Record

        //protected void Cancel_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), Convert.ToInt32(ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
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

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn_Reversal, 0, Convert.ToInt32(ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        txtReversalNumber.Text = varOutputReversalTransactionNumber;
        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblSaleReturnNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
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
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TSales_return.rpt"));
                        if (objWS_Report.Sale_Return(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["SalesReturnID"].ToString().ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            return;
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Sales_Return_Invoice:
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TSaleReturn_Invoice.rpt"));
                        if (objWS_Report.SaleReturn_Sale_Return_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            return;
                        }

                    }
                    break;
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));

                    //Status_Changed(false);
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                        int varError_Number = 0;
                        int varSalesReturnTransactionID = 0;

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
                            }
                        }
                        else
                        {
                            varError_Number = Insert_Record(false, true, out varSalesReturnTransactionID);
                            if (cmbCreditNoteNumSystem.SelectedValue == "4432")
                            {
                                btnGenerateCreditNote_Click(sender, e);
                            }
                        }
                        //}
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        //    {
                        //        // AS WE UPDATE THE RECORD ON AUTHORIZE
                        //        //Authorize_Record();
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
                        //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                        //    {
                        //        Cancel_Record();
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
        //        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //        objWS_General = new WS_DentaSoft.WS_General();

        //        if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            Session["SaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

        //            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));
        //            //Status_Changed(true);

        //            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {

        //                int varError_Number = 0;
        //                int varSalesReturnTransactionID = 0;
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

        //                            }
        //                        }
        //                        else
        //                        {
        //                            varError_Number = Insert_Record(false, true, out varSalesReturnTransactionID);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());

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
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_TSaleReturn_Search(0, 0,
                            0, 0, 0, 0, txtSaleReturnNumber.Text,
                            objLogin_Information.NullDate,
                            "", objLogin_Information.NullDate,
                            txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                            0, 0, 0, 0, 0, "", 0, "", 0, 0, 0, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, 0, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    //    *** Screen wise changes for parameter
                    SearchResult = objWS_SalesDistribution.SD_TSaleReturn_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0, 0,
                        Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                        Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtSaleReturnNumber.Text.Trim(),
                        Convert.ToDateTime(dtpSaleReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                        Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        txtCustomerName.Text.Trim(),
                        Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                        txtContactPerson.Text.Trim(),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                        Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                        Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value),
                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                        Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                        Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCreditDebitNoteDate.SelectedDate.ToString()))),
                        //Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue),
                        0,
                        txtReversalNumber.Text.Trim(), txtRemarks.Text.Trim(),
                        out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //  $$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TSaleReturn_DataSet"] = Sql_MyDataSet;
                    Session["SD_TSaleReturn_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_SalesDistribution = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["SD_TSaleReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TSaleReturn].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TSaleReturn_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_TSaleReturn_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows.Count)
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }

        }

        #region Item Grid Code

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TSaleReturndetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["SD_TSalesReturndetail_Dataset"] as DataSet);
            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PenaltyAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PenaltyAmount]) > 0)
                    {
                        grdItemInformation.Items[i][pconst_grdItemInformation_PenaltyAmount].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        grdItemInformation.Items[i][pconst_grdItemInformation_PenaltyAmount].ForeColor = System.Drawing.Color.White;
                    }
                }
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdItemInformation,
              pconst_grdItemInformation_ReturnUnits,
              grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName,
              grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NetSaleRate].UniqueName,
              pconst_grdItemInformation_Rate,
              pconst_grdItemInformation_CompareRate,
              pconst_grdItemInformation_PenaltyAmount,
              pconst_grdItemInformation_Amount,
              pconst_grdItemInformation_CreationDate,
              pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["SD_TSalesReturndetail_Dataset"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdItemInformation);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NetSaleRate].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdItemInformation_PenaltyAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                //(item[pconst_grdItemInformation_CompareRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as RadNumericTextBox).Enabled = false;

                (item[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = txtOrganizationUnitCode.Text.Trim();
                (item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = hdfOrganizationUnitID.Value.ToString();
                (item[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = txtOrganizationUnitDescription.Text.Trim();
                // for grid shortcuts...............
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }

                if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                }


                if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue != "" && (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType.ToString())
                {
                    if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;


                        if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                        {
                            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")) == false)
                            {
                                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1Comp;
                            }
                        }
                        else
                        {
                            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")) == true)
                            {
                                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                            }
                        }
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                        (item[pconst_grdItemInformation_OldUnits].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_OldUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));

                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName.Contains("#")) == false)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName = pconst_grdItemInformation_AdhocCostComp;
                        }
                        (item[pconst_grdItemInformation_AdhocCostComp].Controls[0] as TextBox).ReadOnly = false;

                    }
                    else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;

                        //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                        //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                        }
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                        if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName.Contains("#"))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName = pconst_grdItemInformation_AdhocCost;
                        }
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                    }
                }

                if (hdfRefDocID.Value != "" && hdfRefDocID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && (bool)ViewState["Set_Readonly_Columns_RefDoc"] == true)
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;

                    //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }

                    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    //(item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    //(item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    //(item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    //(item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    switch (Convert.ToInt16(cmbRefDocType.SelectedValue.ToString()))
                    {
                        case (short)(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints):
                        case (short)(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip):
                            {
                                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NetSaleRate].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                            }
                            break;
                        case (short)(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice):
                        case (short)(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice):
                            {
                                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NetSaleRate].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                            }
                            break;

                    }

                    //(item[pconst_grdItemInformation_].Controls[0] as RadDatePicker).Enabled = false;
                    //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = true;

                    if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;


                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;


                    }

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = false;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = false;
                    }
                    //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).Enabled = true;
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOM].HeaderStyle.Font.Italic = true;
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReasonUserDefineType].HeaderStyle.Font.Italic = true;
                    (item[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOM].HeaderStyle.Font.Italic = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReasonUserDefineType].HeaderStyle.Font.Italic = false;
                }

                if (grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    DataSet Sql_MyDataSet = new DataSet();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    // BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    // SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sale_Return_Reason, "", false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);


                    if (((e.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                    }
                    if (((e.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                    }
                    if (((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    }
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (item[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[0]["UserDefineTypeID"].ToString();
                        (item[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[0]["Code"].ToString();
                        (item[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[0]["Description"].ToString();
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                        (item[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                        (item[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).Text = "";
                    }

                    //if (
                    //((item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "") &&
                    //((item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //)
                    //{
                    //    Set_Receiving_Locations(item, varConstOrganizationUnit);
                    //}
                    //else if (
                    //((item[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != "") &&
                    //((item[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //)
                    //{
                    //    Set_Receiving_Locations(item, varConstWarehouse);
                    //}
                    //else if (
                    //    ((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text != "") &&
                    //    ((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    )
                    //{
                    //    Set_Receiving_Locations(item, varConstStorageLocation);
                    //}
                    //else
                    //{
                    //    Set_Receiving_Locations(item, varConstNewRow);
                    //}

                    //  (item[pconst_grdItemInformation_ReplacementModeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_replacementmode);
                }

                if (
                    ((item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                {
                    Set_Receiving_Locations(item, varConstOrganizationUnit);
                }
                else if (
                    ((item[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                {
                    Set_Receiving_Locations(item, varConstWarehouse);
                }
                else if (
                    ((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                {
                    Set_Receiving_Locations(item, varConstStorageLocation);
                }
                else
                {
                    Set_Receiving_Locations(item, varConstNewRow);
                }
                ViewState["Sales_Return_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;

                (item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PenaltyAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_NetSaleRate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_NetSaleRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation,
               pconst_grdItemInformation_ReturnUnits,
               grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName,
               grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NetSaleRate].UniqueName,
               pconst_grdItemInformation_Rate,
               pconst_grdItemInformation_CompareRate,
               pconst_grdItemInformation_PenaltyAmount,
               pconst_grdItemInformation_Amount,
               pconst_grdItemInformation_CreationDate,
               pconst_grdItemInformation_ModificationDate);
            }

            if (e.Item is GridCommandItem)
            {
                // BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);  
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtReasonType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReasonUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sale_Return_Reason);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtReasonType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReasonUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sale_Return_Reason);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                }

                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemType_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);

                //((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockStatus_SelectedIndexChanged);


                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName, pconst_grdItemInformation_CompareRate, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NetSaleRate].UniqueName);
            }
        }

        protected void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedOrganizationUnitID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["PreferedOrganizationUnitCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["PreferedOrganizationUnit"].ToString();

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedWareHouseID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["PreferedWareHouseCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = My_DataRow["PreferedWareHouse"].ToString();


                    if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                        }
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox));
            }
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);
            (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox);
        }

        protected void cmbItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                    }
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;

                    (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName = pconst_grdItemInformation_AdhocCost;
                    (varGridEditableItem[pconst_grdItemInformation_AdhocCost].Controls[0] as TextBox).ReadOnly = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")) == false)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1Comp;
                        }
                    }
                    else
                    {
                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")) == true)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                        }
                    }
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;

                    (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocCost].UniqueName = pconst_grdItemInformation_AdhocCostComp;
                    (varGridEditableItem[pconst_grdItemInformation_AdhocCostComp].Controls[0] as TextBox).ReadOnly = false;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
                }
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));

            }

        }

        private bool CheckForDefaultValueInGrid(GridEditableItem item, DataRow dr, GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                set_DefaultStorageLocationForItem(item, dr);
                int varWHID = Convert.ToInt32(dr[pconst_grdItemInformation_WarehouseID]);
                int varNewOUID = Convert.ToInt32(dr[pconst_grdItemInformation_OrganizationUnitID]);

                if (Convert.ToInt32(dr["StorageLocationID"]) == 0 && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == varNewOUID && varNewOUID != 0)
                {
                    //ajxmngr.Alert((Session["RM_ACC_TCustomerDirectInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_StorageLocation, false);
                    }

                    return false;
                }
                else
                {

                    return true;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return false;
            }
        }

        private void set_DefaultStorageLocationForItem(GridEditableItem varGridEditableItem, DataRow dr)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //int varModuleDetailID = Convert.ToInt32(dr[pconst_grdItemInformation_CustomerDirectInvoiceDetailID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dr[pconst_grdItemInformation_CustomerDirectInvoiceDetailID]);
            int varOUID = Convert.ToInt32(dr[pconst_grdItemInformation_OrganizationUnitID]);
            int varWHID = Convert.ToInt32(dr[pconst_grdItemInformation_WarehouseID]);
            if (varOUID == 0 && varWHID == 0)
            {
                dr[pconst_grdItemInformation_OrganizationUnitID] = hdfOrganizationUnitID.Value;
                dr["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                dr["OrganizationUnit"] = txtOrganizationUnitDescription.Text.Trim();
                (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = hdfOrganizationUnitID.Value;
                (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = txtOrganizationUnitCode.Text.Trim();
                (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = txtOrganizationUnitDescription.Text.Trim();

            }
            if (Convert.ToByte(dr["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && varWHID == 0)
            {
                int varNewOUID = Convert.ToInt32(dr[pconst_grdItemInformation_OrganizationUnitID]);

                if (Convert.ToInt32(dr["StorageLocationID"]) == 0 && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == varNewOUID && varNewOUID != 0)
                {
                    DataSet SQL_MyDataSet;
                    SqlDataAdapter returnDataAdapter;

                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    SearchResult = objWS_MaterialManagement.MM_MItem_Configuration_QuickSearch(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem), objLogin_Information.LoginCompanyID,
                    0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), varNewOUID, varWHID,
                    Convert.ToByte((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue),
                    Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text),
                    Convert.ToByte(BL_Common.Common.Enum_SituationID.Eight),
                    out SQL_MyDataSet, out returnDataAdapter);

                    dr["StorageLocationID"] = Convert.ToInt32(SQL_MyDataSet.Tables[0].Rows[0]["StorageLocationID"].ToString());
                    dr["StorageLocationCode"] = SQL_MyDataSet.Tables[0].Rows[0]["StorageLocationCode"].ToString();
                    dr["StorageLocation"] = SQL_MyDataSet.Tables[0].Rows[0]["StorageLocation"].ToString();

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet.Tables[0].Rows[0]["StorageLocationID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = SQL_MyDataSet.Tables[0].Rows[0]["StorageLocationCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = SQL_MyDataSet.Tables[0].Rows[0]["StorageLocation"].ToString();
                }
            }

        }


        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            double varItemWiseTotalTCDAmount = 0;
            double varItemwiseTotalDiscountAmount = 0;
            double varTotalCreditAmount = 0;
            double varTotalNoteAmount = 0;

            if ((Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount]);
                        varItemWiseTotalTCDAmount = varItemWiseTotalTCDAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemTCDAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemTCDAmount]);
                        varItemwiseTotalDiscountAmount = varItemwiseTotalDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemDiscountAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemDiscountAmount]);
                        varTotalNoteAmount = varTotalNoteAmount + Convert.ToDouble(row[pconst_grdItemInformation_NoteAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_NoteAmount]);

                        if (Convert.ToByte(CmbReplacementMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmode.No_Replacement))
                        {
                            varTotalCreditAmount = varTotalCreditAmount + Convert.ToDouble(row[pconst_grdItemInformation_NoteAmount]);
                            ViewState["TotalCreditAmount"] = varTotalCreditAmount;
                        }
                    }
                }
            }

            ViewState["GrossNoteAmount"] = varTotalNoteAmount.ToString();


            if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalNetAmount.ToString());
                ViewState["GrossAmount"] = varTotalNetAmount.ToString();

                if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + "," + Convert.ToInt32(ViewState["SalesReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpSaleReturnDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                }

            }
            if (e.Column.UniqueName == pconst_grdItemInformation_ItemTCDAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varItemWiseTotalTCDAmount.ToString());
                ViewState["TotalItemTCDAmount"] = varItemWiseTotalTCDAmount.ToString();
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_ItemDiscountAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varItemwiseTotalDiscountAmount.ToString());
                ViewState["TotalItemDiscountAmount"] = varItemwiseTotalDiscountAmount.ToString();
            }
            if (varTotalNetAmount != 0)
            {

            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            // as to store data in grid sales organization is mandatory as based on these some validation are there..
            // if user have already provided reference document type then cannot insert thhe record in the grid manually
            hdfSearchComponent.Value = "";
            if (BL_Common.Form_Common_Method.Check_For_Grid_Operation_AllowedOrNot(e, Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                e.Canceled = true;
                return;
            }
            //if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            //{
            //    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
            //    {
            //        //*** Common Message Will come 
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
            //        return;
            //    }
            //}

            if (hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                e.Canceled = true;
                return;
            }

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                if (ViewState["AllowSaleReturnWithoutReference"] != null)
                {
                    if (Convert.ToBoolean(ViewState["AllowSaleReturnWithoutReference"]) == false && Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == 0)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySix]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                        return;
                    }
                }

                if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                    e.Canceled = true;
                    return;
                }
            }
            if (Convert.ToByte(cmbCustomerType.SelectedValue) != 0)
            {
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)
                {
                    if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) == 0)
                    {
                        ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        e.Canceled = true;
                        return;
                    }
                }
            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                e.Canceled = true;
                return;
            }

            if (cmbRefDocType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Provide Ref. doc. type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                    if (hdfRefDocID.Value != "")
                    {
                        DataRow[] dr;
                        dr = (Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0].Select("Delete=False");

                        if (dr.Length > 0)
                        {
                            btnUnDeleteAll.Visible = false;
                            btnDeleteAll.Visible = true;
                            btnDeleteAll.Enabled = true;

                        }
                        else
                        {
                            btnUnDeleteAll.Visible = true;
                            btnDeleteAll.Visible = false;
                            btnUnDeleteAll.Enabled = true;
                        }
                    }
                }
                if (e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["Sales_Return_Detail_SerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                }

            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["Sales_Return_Detail_SerialNo"] = 0;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_TSalesReturndetail_Dataset"] = null;
                Session["SD_TSalesReturndetail_Dataset"] = (Session["SD_TSalesReturndetail_Dataset_Original"] as DataSet).Copy();
                ViewState["Sales_Return_Detail_SerialNo"] = 0;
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
                    ViewState["Sales_Return_Detail_SerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ItemComp)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemComp, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Item1Comp)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_UOM, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ReturnUnits)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReturnUnits, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ReasonUserDefineType)
                {
                    ajxmngr.Alert("Please Provide Reason");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReasonUserDefineType, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Rate, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_AcceptRejectID)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_AcceptRejectID, false);
                }
                //if (varColumnUniqueName == pconst_grdItemInformation_ReplacementModeID)
                //{
                //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReplacementModeID, false);
                //}

                if (varColumnUniqueName == pconst_grdItemInformation_AdhocCostComp)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyFour]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_AdhocCostComp, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ReasonUserDefineTypeID)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReasonUserDefineTypeCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReasonUserDefineType, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_StorageLocationID)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_StorageLocation, false);
                    }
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesReturndetail_Dataset"];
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
                            GridEditableItem item = (GridEditableItem)e.Item;

                            if (CheckForDefaultValueInGrid(item, DataSet_Row, e))
                            {
                                if (e.Item.OwnerTableView.IsItemInserted)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                    DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                    DataSet_Row[pconst_grdItemInformation_SaleReturnDetailID] = 0;
                                    DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                    ViewState["Sales_Return_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;

                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                    Session["SD_TSalesReturndetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                    Session["SD_TSalesReturndetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                }

                                if ((cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && txtRefDocNumber.Text == "")
                                {
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                                }
                            }
                            else
                            {
                                e.Canceled = true;
                            }

                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesReturndetail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    Session["SD_TSalesReturndetail_Dataset"] = SQL_MyDataSet_Detail_Information;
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

        #endregion End Item Grid

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] == grdItemInformation.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                        }
                    }


                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtReasonType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtReasonType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox), e);
                        }
                    }
                }

                if (varGridSearchComponent[2] == grdInvoiceTCD.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                    {

                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void btnDeleteAll_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = Session["SD_TSalesReturndetail_Dataset"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = true;
            }
            Session["SD_TSalesReturndetail_Dataset"] = Sql_MyDetailDataset;
            BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
            ViewState["Set_Edit_Delete_Column"] = true;
            grdItemInformation.Rebind();
            btnUnDeleteAll.Visible = true;
            btnDeleteAll.Visible = false;
            btnUnDeleteAll.Enabled = true;

        }
        protected void btnUnDeleteAll_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = Session["SD_TSalesReturndetail_Dataset"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = false;
            }
            Session["SD_TSalesReturndetail_Dataset"] = Sql_MyDetailDataset;
            ViewState["Set_Edit_Delete_Column"] = true;
            BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
            grdItemInformation.Rebind();
            btnUnDeleteAll.Visible = false;
            btnDeleteAll.Visible = true;
            btnDeleteAll.Enabled = true;
        }

        #region Search_For_NumberingSystem

        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }

        }

        #endregion

        #region Search_For_NumberingSystem

        protected void Search_For_NumberingSystem_CreditNote()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
            if (Numbering_Type_Defined_Credit() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtCreditNoteNumSystem.Text = (cmbCreditNoteNumSystem.Items[cmbCreditNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                cmbCreditNoteNumSystem.Items.Clear();
                txtCreditNoteNumSystem.Text = "";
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

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                #region ForNumberingSystem
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        if (varSearchComponent[1].ToString() == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote))
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCreditNoteNumSystem.ID, false);

                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                            {
                                Search_For_NumberingSystem_CreditNote();
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                            {
                                Search_For_NumberingSystem();
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), (Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }
                        }
                        hdfSoftwareSubComponentID.Value = "";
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
                                txtSaleReturnNumber.Text = ViewState["SalesReturnTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SalesReturnTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SalesReturnTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SalesReturnTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SalesReturnTransactionNumber"];
                                }
                            }
                            ViewState["SalesReturnTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }

                                (Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                                grdItemInformation.Rebind();

                                if (Convert.ToBoolean(ViewState["ConfirmationFrom_Sales_organization"]) == true)
                                {
                                    Clear_Controls_On_Change(false, true, true, false, false);
                                    ViewState["ConfirmationFrom_Sales_organization"] = false;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                }
                                else if (Convert.ToBoolean(ViewState["ConfirmationFrom_Organization_Unit"]) == true)
                                {
                                    Clear_Controls_On_Change(true, true, true, true, true);
                                    cmbNumberingType.Items.Clear();
                                    txtNumberingSystem.Text = "";
                                    ViewState["ConfirmationFrom_Organization_Unit"] = false;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                            }
                            else
                            {
                                hdfOrganizationUnitID.Value = ViewState["OrganizationUnitID"].ToString();
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                                txtOrganizationUnitDescription.Text = ViewState["OrganizationUnit"].ToString();
                                hdfOUCalendarStartingDate.Value = ViewState["OUCalendarStartingDate"].ToString();

                                hdfSaleOrganizationID.Value = ViewState["SaleOrganizationID"].ToString();
                                txtSaleOrganizationCode.Text = ViewState["SaleOrganizationCode"].ToString();
                                txtSaleOrganization.Text = ViewState["SaleOrganization"].ToString();

                                hdfDistributionChannel.Value = ViewState["DistributionChannelID_SO"].ToString();
                                txtDistributionChannelCode.Text = ViewState["DistributionChannelCode_SO"].ToString();
                                txtDistributionChannel.Text = ViewState["DistributionChannel_SO"].ToString();

                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";

                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }

                                hdfRefDocID.Value = "";
                                hdfRefDocReferenceID.Value = "";
                                txtRefDocNumber.Text = "";
                                dtpRefDocDate.SelectedDate = null;

                                SetCustomerControl();
                                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            }
                            else
                            {
                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();
                                txtRefDocNumber.Text = ViewState["RefDocNo"].ToString();
                            }
                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            Open_Search_Component_Window_based_ON_Reference_Doc();
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNumber.ID.ToString(), false);
                        }

                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_OrganizationUnitCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox);
                                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        Set_Receiving_Locations((e1.Item as GridEditableItem), varConstOrganizationUnit);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == hdfOrganizationUnitID.Value)
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnitDescription);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOrganizationUnitID.Value != "" && hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    DataRow My_DataRow;
                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                                                    hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                                                    txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                    txtSaleOrganization.Text = My_DataRow["Description"].ToString();
                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSaleOrganizationCode.ID, (sender as Control).ID, true);

                                                    hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
                                                    txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                                                    txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, (sender as Control).ID, true);

                                                    Set_Numbering_System_Sales_organization();
                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbNumberingType.ID, (sender as Control).ID, true);
                                                    Clear_Controls_On_Change(false, false, false, true, true);
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    Clear_Controls_On_Change(true, true, true, true, true);
                                                }

                                                ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                ViewState["OrganizationUnit"] = txtOrganizationUnitDescription.Text;
                                                ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

                                                hdfSaleTypeID.Value = "";
                                                txtSaleTypeCode.Text = "";
                                                txtSaleTypeDescription.Text = "";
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

                                                ViewState["SaleOrganizationID"] = hdfSaleOrganizationID.Value;
                                                ViewState["SaleOrganizationCode"] = txtSaleOrganizationCode.Text;
                                                ViewState["SaleOrganization"] = txtSaleOrganization.Text;

                                                ViewState["DistributionChannelID_SO"] = hdfDistributionChannel.Value;
                                                ViewState["DistributionChannelCode_SO"] = txtDistributionChannelCode.Text;
                                                ViewState["DistributionChannel_SO"] = txtDistributionChannel.Text;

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
                                                Set_Focus_To_Next_Control(txtDistributionChannelCode);
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSaleReturnNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtSaleReturnNumber);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtSaleReturnNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtSaleReturnNumber);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {

                                                varControlArrayList.Add(txtReversalNumber);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                                if (txtReversalNumber.Text != "")
                                                {
                                                    txtSaleReturnNumber.Text = "";
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtReversalNumber);
                                                }
                                                Set_Focus_To_Next_Control(txtReversalNumber);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtRefDocNumber);
                                                varControlArrayList.Add(dtpRefDocDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_10, varSearchComponent.Length);
                                                ViewState["ProperReference_GetDetail"] = false;
                                                Set_Focus_To_Next_Control(txtRefDocNumber);

                                                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtRefDocNumber);
                                                varControlArrayList.Add(dtpRefDocDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["ProperReference_GetDetail"] = false;
                                                Set_Focus_To_Next_Control(txtRefDocNumber);

                                                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtRefDocNumber);
                                                varControlArrayList.Add(dtpRefDocDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_15, varSearchComponent.Length);
                                                //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["ProperReference_GetDetail"] = false;
                                                Set_Focus_To_Next_Control(txtRefDocNumber);

                                                ViewState["RefDocNo"] = txtRefDocNumber.Text;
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
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranchDescription);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCD);
                                                varControlArrayList.Add(txtGroupTCDDescription);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfPriceListID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtContactPerson);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //if (hdfCustomerBranchID.Value != "")
                                                //{
                                                //DataRow My_DataRow;
                                                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(txtSaleReturnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   false, txtSaleReturnDate.Text))), BL_Common.Common.Enum_SituationID.Two);

                                                //hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                //txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                                                //txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                                                //}

                                                Set_Focus_To_Next_Control(txtCustomerCode);
                                                Set_Cmb(cmbCurrency.SelectedValue);
                                            }

                                            if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtCustomerName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtCustomerName);
                                                ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                                Set_Focus_To_Next_Control(txtCustomerName);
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
                                                varControlArrayList.Add(txtCustomerBranchDescription);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCD);
                                                varControlArrayList.Add(txtGroupTCDDescription);
                                                varControlArrayList.Add(hdfPriceListID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (hdfCustomerBranchID.Value != "")
                                                {
                                                    DataRow My_DataRow;
                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(dtpSaleReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);

                                                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                                                    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                                                }
                                                Set_Focus_To_Next_Control(txtCustomerBranchCode);

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGroupTCD.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCD);
                                                varControlArrayList.Add(txtGroupTCDDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtGroupTCD);
                                            }

                                            if (varSearchComponent[2].ToString() == txtOtherGroupTCDCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOtherGroupTCDID);
                                                varControlArrayList.Add(txtOtherGroupTCDCode);
                                                varControlArrayList.Add(txtOtherGroupTCDDescription);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);    
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value;
                                                ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;
                                                ViewState["OtherGroupTCDDescription"] = txtOtherGroupTCDDescription.Text;
                                                if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    lnkbtnOtherTCD.Enabled = true;
                                                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn) + "," + Convert.ToInt32(ViewState["SalesReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpSaleReturnDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                    hdfSearchComponent.Value = "";
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                    DataRow My_DataRow = null;
                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text) == 0)
                                                            {

                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToString(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                                                                ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                                                                ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedOrganizationUnitID"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["PreferedOrganizationUnitCode"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["PreferedOrganizationUnit"].ToString();

                                                                ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedWareHouseID"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["PreferedWareHouseCode"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = My_DataRow["PreferedWareHouse"].ToString();

                                                                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text);
                                                                if (Convert.ToInt32(My_DataRow["PreferedOrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["PreferedOrganizationUnitID"].ToString()) != 0)
                                                                {
                                                                    Set_Receiving_Locations((e1.Item as GridEditableItem), varConstOrganizationUnit);
                                                                }
                                                                else if (Convert.ToInt32(My_DataRow["PreferedWareHouseID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["PreferedWareHouseID"].ToString()) != 0)
                                                                {
                                                                    Set_Receiving_Locations((e1.Item as GridEditableItem), varConstWarehouse);
                                                                }
                                                                else
                                                                {
                                                                    Set_Receiving_Locations((e1.Item as GridEditableItem), varConstStorageLocation);
                                                                }

                                                            }
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = "";

                                                            ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";

                                                            ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = "";

                                                            Set_Receiving_Locations((e1.Item as GridEditableItem), varConstNewRow);
                                                        }
                                                    }


                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["AccountDefinationInformationCommon"] = null;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_UOMCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                    hdfSearchComponent.Value = "";

                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["AccountDefinationInformationCommon"] = null;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSaleTypeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSaleTypeID);
                                                varControlArrayList.Add(txtSaleTypeCode);
                                                varControlArrayList.Add(txtSaleTypeDescription);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (hdfSaleTypeID.Value != "")
                                                {
                                                    setRelatedInformation(Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn));
                                                }
                                                else
                                                {
                                                    hdfCostAsBenchMark.Value = "";
                                                    hdfPriceListAsBenchMark.Value = "";
                                                    hdfParentPricelistID.Value = "";
                                                    hdfPriceListID.Value = "";
                                                }
                                                Set_Focus_To_Next_Control(txtSaleTypeCode);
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
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[2]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesPersonCode);
                                            }
                                            if (varSearchComponent[2].ToString() == txtSalesSalesPersonCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesSalesPersonID);
                                                varControlArrayList.Add(txtSalesSalesPersonCode);
                                                varControlArrayList.Add(txtSalesSalesPerson);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesSalesPersonCode);
                                            }
                                            if (varSearchComponent[2].ToString() == txtPenaltySalesPersonCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPenaltySalesPersonID);
                                                varControlArrayList.Add(txtPenaltySalesPersonCode);
                                                varControlArrayList.Add(txtPenaltySalesPerson);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ReasonUserDefineTypeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox);
                                                            }
                                                            else
                                                            {

                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox);
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                    hdfSearchComponent.Value = "";
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            if (varSearchComponent_Grid.Length > 1)
                                            {
                                                if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_SupplierCode)
                                                    {
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                        if ((grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdInvoiceTCD_Row"] = null;
                                                }
                                            }
                                            ajxmngr.AjaxSettings.AddAjaxSetting(btnrdwinClose, pnlTCDInformation);
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_WarehouseCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        Set_Receiving_Locations((e1.Item as GridEditableItem), varConstWarehouse);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }

                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageLocationCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        Set_Receiving_Locations((e1.Item as GridEditableItem), varConstStorageLocation);
                                                        if (((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                                                            }

                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }

                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtRefDocNumber);
                                                varControlArrayList.Add(dtpRefDocDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (hdfRefDocReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtRefDocNumber);
                                                varControlArrayList.Add(dtpRefDocDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfRefDocID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                                }
                                            }
                                        }
                                        break;
                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";

                        }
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

        # region  INVOICELEVELTCD

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, bool IsFromGetDetail)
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
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(1, 1, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Session["SaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SaleReturn_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (IsFromGetDetail == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["DirectSaleReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpSaleReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpSaleReturnDate.SelectedDate)),
                         Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                         Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    Session["SaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SaleReturn_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, Convert.ToInt32(ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpSaleReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpSaleReturnDate.SelectedDate)),
                    //   Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    //    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),
                    //   Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    //Session["SaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //Session["SaleReturn_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();


                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(1, 1, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, Convert.ToInt32(ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpSaleReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    Session["SaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SaleReturn_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, bool IsFromGetDetail)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, IsFromGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                    if (txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        objWS_General = new WS_DentaSoft.WS_General();
                        objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), 0, (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                        grdInvoiceTCD.Rebind();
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
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);

        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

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

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, item, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);

            }
        }

        //Change
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row["TCDTypeID"]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row["HasEffectOnNetRate"]) == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                    if (Convert.ToByte(row["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                    if (Convert.ToBoolean(row["HasEffectOnNetRate"]) == false)
                    {
                        varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }

                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDiscountAmount.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSuspenseAmount.ToString());
                    txtNetAmount.Text = objWS_General.Compute_Net_Amount_New(0, Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                    ViewState["NetAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtNetAmount.Text);

                    Decimal varRoundingValue = BL_Common.Form_Common_Method.Get_RoundingValue(Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue), Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString())));
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varRoundingValue.ToString());
                    txtAdjustmentAmount.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString())));
                    txtAdjustmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtAdjustmentAmount.Text);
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckForSupplierIsMandatory()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString() + (i + 1).ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }


        protected void btnCalculateTCD_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
            txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemTCDAmount"].ToString());
            txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemDiscountAmount"].ToString());

            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
                return;
            }
            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0) //if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) == 0) //
            {
                if (Session["SaleReturn_Invoice_TCD_DataSet"] == null || (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                }
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    grdInvoiceTCD.Rebind();
                    CalculateTCDAmount((Session["SD_TSalesReturndetail_Dataset"] as DataSet), Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)));
                }
            }
            else
            {
                txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                ViewState["NetAmount"] = txtNetAmount.Text;
            }

            if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                txtNetAmountIncludingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))) - Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value)));
            }

        }

        //protected void btnShowColumn_Click(object sender, EventArgs e)
        //{
        //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_FreeUnits].Visible = !grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_FreeUnits].Visible;
        //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PurchaseInvoiceNo].Visible = !grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PurchaseInvoiceNo].Visible;
        //    grdItemInformation.Rebind();
        //}

        protected void btnGeneratePenalty_Click(object sender, EventArgs e)
        {
            if ((hdfSaleTypeID.Value == "" || hdfSaleTypeID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                return;
            }

            GeneratePenalty();
        }

        protected void btnGenerateCreditNote_Click(object sender, EventArgs e)
        {
            if (CmbReplacementMode.SelectedValue != "0")
            {
                if (cmbCreditNoteNumSystem.SelectedValue != "0")
                {
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));
                    //Status_Changed(true);
                }
                else
                {
                    ajxmngr.Alert("Please Select Credit Note Numbering System.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditNoteNumSystem);
                    return;
                }
            }
            else
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbReplacementMode);
                return;
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GetSalesTypeRelatedInformation(int varSalesTypeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSaleTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeCode.ID, out My_DataRow, varSalesTypeID, txtSaleTypeCode.Text.Trim(), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), 0, Convert.ToDateTime(dtpSaleReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            hdfCostAsBenchMark.Value = My_DataRow["CostAsBenchMark"].ToString();
            hdfPriceListAsBenchMark.Value = My_DataRow["PriceListAsBenchMark"].ToString();
            hdfParentPricelistID.Value = My_DataRow["ParentPriceListID"].ToString();
            hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();

            if (hdfCostAsBenchMark.Value == "" || hdfPriceListAsBenchMark.Value == "" || hdfParentPricelistID.Value == "" || hdfPriceListID.Value == "")
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GeneratePenalty()
        {
            txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
            txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemTCDAmount"].ToString());
            txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemDiscountAmount"].ToString());

            if (Session["ItemLevelTCDAmount"] != null)
            {
                hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TSalesReturndetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_ReturnUnits, pconst_grdItemInformation_Delete, false) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                //Commented by sudhir 
                //if (Convert.ToDecimal(ViewState["GrossAmount"]) == 0 && Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                //{
                //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyOne]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Convert.ToDecimal(ViewState["GrossAmount"]) == 0 && (Convert.ToDecimal(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value) != 0 || Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0))
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["SaleReturn_Invoice_TCD_DataSet"] == null || (Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                    }

                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["SaleReturn_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["SaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                        objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                        grdInvoiceTCD.Rebind();
                    }
                }
                if (CalculateTCDAmount((Session["SD_TSalesReturndetail_Dataset"] as DataSet), Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                ViewState["Set_Edit_Delete_Column"] = true;
                grdItemInformation.Rebind();
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, decimal varInvoiceTCDAmount, decimal varGrossAmount, decimal varTotalDiscount)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Session["ItemLevelTCDAmount"] != null)
            {
                hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
            }

            if (txtExchangeRate.Text == "" || txtExchangeRate.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale) && Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice) && Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
                {
                    if (GetSalesTypeRelatedInformation(Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale) && Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
            {
                if (hdfCostAsBenchMark.Value == "" || hdfPriceListAsBenchMark.Value == "" || (hdfParentPricelistID.Value == "" && hdfPriceListID.Value == ""))
                {
                    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            decimal varItemPenaltyAmount = 0;
            decimal varTotalPenaltyAmount = 0;
            ///decimal varItemCost = 0;
            decimal varNewItemCost = 0;
            decimal varRate = 0, varBaseUOMUnits, varNetSaleReturnRateExcludingOtherTCD = 0, varSalesmanNetRate = 0;
            //int varCostingReferenceID = 0;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    //byte varReturnVal = 0;
                    varRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Rate]);

                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                    {
                        //varReturnVal = (objWS_Admin.Check_ZeroValue_Purchase_Sale(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_OrganizationUnitID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_WarehouseID]),
                        //    Convert.ToByte(BL_Common.Common.Enum_SituationID.One)));

                        //if (varReturnVal != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        //{
                        //    if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Delete]) == false && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Rate]) == 0)
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ZeroValueSale_NotAllowedToLoginUser]["Description"].ToString());
                        //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //    else if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.One) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Delete]) == false && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Rate]) == 0)
                        //    {
                        //        ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine]["Description"].ToString());
                        //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}
                    }
                    else
                    {
                        //if (varRate == 0)
                        //{
                        //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        //}
                    }
                    decimal varNetSaleRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleRate]);

                    //if (varNetSaleRate == 0)
                    //{
                    //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight]["Description"].ToString());
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_NetSaleRate, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    //}


                    decimal varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Amount]);
                    decimal varUnits = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ReturnUnits.Remove(pconst_grdItemInformation_ReturnUnits.IndexOf("#"))]);
                    decimal varNetSaleRaturnValue = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleReturnRate]);

                    varRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[i][pconst_grdItemInformation_Rate]);
                    varBaseUOMUnits = objWS_MaterialManagement.MM_MUOM_Get_BaseUOMUnits(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    if (varBaseUOMUnits == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOM, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    decimal varMinimumRate = 0, varMaximumRate = 0;
                    bool varIsValid;
                    int varValidPriceListID;
                    byte varOutPutSituationID;
                    if (varGrossAmount != 0)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ItemDiscountAmount] = (((varAmount * varTotalDiscount) / varGrossAmount));
                    }
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && (Convert.ToBoolean(hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value) == true) && (Convert.ToBoolean(hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value) == false))
                    {
                        //if (objWS_MaterialManagement.MM_MItem_Get_ItemCost(Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.IndexOf("#"))]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ReturnUnits.Remove(pconst_grdItemInformation_ReturnUnits.IndexOf("#"))]), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varItemCost, out varCostingReferenceID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        //{
                        //    varNewItemCost = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtExchangeRate.Text.Trim())), varRate, varAmount, varTotalDiscount, varUnits, 0, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleRaturnValue, out varNetSaleReturnRateExcludingOtherTCD, out varSalesmanNetRate);
                        //    //varNewItemCost = CalculateSellingPriceIncludingOtherTCD(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,  false, txtExchangeRate.Text.Trim())), varRate, varAmount, varUnits, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varNetSaleRaturnValue, out varNetSaleReturnRateExcludingOtherTCD);
                        //    varItemPenaltyAmount = SetPenaltyAmount(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleRate]) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtExchangeRate.Text.Trim())), Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.IndexOf("#"))]), varNetSaleRaturnValue, i, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ReturnUnits.Remove(pconst_grdItemInformation_ReturnUnits.IndexOf("#"))]));
                        //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleReturnRate] = Math.Round(varNewItemCost, 4).ToString();
                        //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();
                        //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_CompareRate] = Math.Round((varItemCost * varBaseUOMUnits), 4).ToString();
                        //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Edit] = true;
                        //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_BaseUOMUnits] = varBaseUOMUnits;
                        //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleReturnRateExcludingOtherTCD] = Math.Round(varNetSaleReturnRateExcludingOtherTCD, 4).ToString();
                        //    varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_PenaltyAmount]);
                        //}
                        //else
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }
                    else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && (Convert.ToBoolean(hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value) == false) && (Convert.ToBoolean(hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value) == true))
                    {
                        // PriceListRelatedChecking

                        objWS_SalesDistribution.Check_SD_MPricelist_Valid_New(Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), 0, 0, 0,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0,
                        Convert.ToInt32(hdfParentPricelistID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPricelistID.Value),
                        Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value),
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSaleReturnDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ItemID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.IndexOf("#"))]),
                        Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ReturnUnits.Remove(pconst_grdItemInformation_ReturnUnits.IndexOf("#"))]),
                        Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Rate]),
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Two:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Three:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Four:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Five:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Six:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Seven:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Eight:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                        else
                        {
                            varNewItemCost = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), varRate, varAmount, varTotalDiscount, varUnits, 0, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleRaturnValue, out varNetSaleReturnRateExcludingOtherTCD, out varSalesmanNetRate);
                            //varNewItemCost = CalculateSellingPriceIncludingOtherTCD(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,  false, txtExchangeRate.Text.Trim())), varRate, varAmount, varUnits, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varNetSaleRaturnValue, out varNetSaleReturnRateExcludingOtherTCD);
                            varItemPenaltyAmount = SetPenaltyAmount(varMinimumRate, Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.IndexOf("#"))]), varNetSaleRaturnValue, i, 0);
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleReturnRate] = Math.Round(varNewItemCost, 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_CompareRate] = Math.Round((varMinimumRate * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim()))), 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Edit] = true;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_BaseUOMUnits] = varBaseUOMUnits;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleReturnRateExcludingOtherTCD] = Math.Round(varNetSaleReturnRateExcludingOtherTCD, 4).ToString();
                            varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_PenaltyAmount]);

                        }
                    }
                    else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        // varNewItemCost = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,  false, txtExchangeRate.Text.Trim())), varRate, varAmount, varTotalDiscount, varUnits, 0, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, out varNetSaleRateLocal, out varNetSaleReturnRateExcludingOtherTCD);
                        varNewItemCost = CalculateSellingPriceIncludingOtherTCD(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), varRate, varAmount, varUnits, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varNetSaleRaturnValue, out varNetSaleReturnRateExcludingOtherTCD);
                        varItemPenaltyAmount = SetPenaltyAmount(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_AdhocCost]), Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.IndexOf("#"))]), varNetSaleRaturnValue, i, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_ReturnUnits.Remove(pconst_grdItemInformation_ReturnUnits.IndexOf("#"))]));
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleReturnRate] = Math.Round(varNewItemCost, 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_CompareRate] = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_AdhocCost]) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_Edit] = true;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_BaseUOMUnits] = varBaseUOMUnits;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_NetSaleReturnRateExcludingOtherTCD] = Math.Round(varNetSaleReturnRateExcludingOtherTCD, 4).ToString();
                        varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSaleReturndetail].Rows[i][pconst_grdItemInformation_PenaltyAmount]);

                    }
                }
            }
            decimal varExchangeRate = 0;
            varExchangeRate = Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim()));
            decimal varTotalPenaltyAmountWithExchangeRate = 0;
            varTotalPenaltyAmountWithExchangeRate = Convert.ToDecimal(Math.Round((varTotalPenaltyAmount * varExchangeRate), 4));

            txtPenaltyAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalPenaltyAmountWithExchangeRate.ToString());
            Session["SD_TSalesReturndetail_Dataset"] = SQL_MyDataSet_Detail_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private decimal CalculateSellingPriceAfterDiscountFreeUnits(decimal varExchangeRate, decimal varRate, decimal varAmount, decimal varInvoiceDiscount, decimal varUnits, decimal varFreeUnits, decimal varInvoiceGrossAmount, decimal varOtherTCDAmount, decimal varBaseUOMUnits, decimal varInvoiceTCDAmount, out decimal varNetSaleRateLocal, out decimal varNetSaleReturnRateExcludingOtherTCD, out decimal varSalesmanNetRate)
        {
            return BL_Common.Form_Common_Method.GetItemSellingPrice(varExchangeRate, varRate, varAmount, varInvoiceDiscount, varUnits, varFreeUnits, varInvoiceGrossAmount, varOtherTCDAmount, varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleRateLocal, out varNetSaleReturnRateExcludingOtherTCD, out varSalesmanNetRate);
        }
        private decimal CalculateSellingPriceIncludingOtherTCD(decimal varExchangeRate, decimal varRate, decimal varAmount, decimal varUnits, decimal varInvoiceGrossAmount, decimal varOtherTCDAmount, decimal varBaseUOMUnits, decimal varNetSaleRaturnValue, out decimal varNetSaleReturnRateExcludingOtherTCD)
        {
            return BL_Common.Form_Common_Method.GetItemSellingPriceIncludingTCD(varExchangeRate, varRate, varAmount, varUnits, varInvoiceGrossAmount, varOtherTCDAmount, varBaseUOMUnits, varNetSaleRaturnValue, out varNetSaleReturnRateExcludingOtherTCD);
        }

        private decimal SetPenaltyAmount(decimal varItemCost, byte varItemNature, decimal varRate, int varItemIndex, decimal varUnits)
        {
            decimal varItemPenaltyAmount = 0;
            if (varRate != 0)
            {
                if (varItemCost != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (varRate > varItemCost)
                    {
                        return varItemPenaltyAmount = (varUnits * (varRate - varItemCost));
                    }
                    else
                    {
                        return varItemPenaltyAmount = 0;
                    }
                }
                else
                {
                    return varItemPenaltyAmount = 0;
                }
            }
            else
            {
                return varItemPenaltyAmount = varItemCost;
            }
        }


        # endregion

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        //if (System.DateTime.TryParse((sender as TextBox).Text, out varSelectedDate) == false)
        //        //{
        //        //    (sender as TextBox).Text = "";
        //        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        //}
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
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

        //protected void calSaleReturnDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceSaleReturnDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   true, calSaleReturnDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtSaleReturnDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calCreditDebitNoteDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceCreditDebitNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   true, calCreditDebitNoteDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtCreditDebitNoteDate);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,   true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtSaleReturnDate.ID)
        //    {
        //        calSaleReturnDate.VisibleDate = varDate;
        //        calSaleReturnDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtCreditDebitNoteDate.ID)
        //    {
        //        calCreditDebitNoteDate.VisibleDate = varDate;
        //        calCreditDebitNoteDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //}

        protected void Set_Cmb(string varCurrency)
        {
            if (varCurrency != null)
            {
                cmbCurrency.Enabled = false;
            }
            else
            {
                cmbCurrency.Enabled = true;
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesReturndetail_Dataset"];
            try
            {
                ////// ref Reverse...   

                int varReturnValue = 0;
                varReturnValue = objWS_SalesDistribution.SD_TSaleReturn_SavingValidations_Reverse(Convert.ToInt32(ViewState["SalesReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree:
                        {
                            ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree]["Description"].ToString());
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            return;
                        }
                }

                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    bool varIsExist = false;
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        int varValue = 0;
                        varValue = objWS_SalesDistribution.SD_TSaleReturn_SavingValidations_Grid_Reverse(Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                           Convert.ToDateTime(objLogin_Information.NullDate),
                            objLogin_Information.LoginCompanyID,
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID_Not_Compulsary].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID_Not_Compulsary]),
                            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockTypeID]),
                            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockSubTypeID]),
                            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockStatusID]),
                            Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReturnUnits_Not_Compulsory]),
                            Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_BaseUOMUnits]));
                        switch (varValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);

                                    return;
                                }
                        }
                    }


                    varIsExist = objWS_SalesDistribution.fn_check_UnitExistForSalesReturn(
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_BarcodeID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]),
                        Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_BarcodeNo]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReturnUnits_Not_Compulsory]));
                    if (varIsExist)
                    {
                        ajxmngr.Alert("Delete Not Allowed as Return Units Not Valid");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        return;
                    }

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

                    Sql_MyDataSet = (Session["SD_TSaleReturn_DataSet"] as DataSet);
                    int varTotalCount = (Session["SD_TSaleReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TSaleReturn].Rows.Count;
                    int varDeletedPurchaseOrderID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["SaleReturnID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TSaleReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"];
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_SalesDistribution.SD_TSaleReturn_Delete(varDeletedPurchaseOrderID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["SD_TSaleReturn_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            }
            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;
            }
        }

        protected void dtpSaleReturnDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Check for Lock setup

            if (dtpSaleReturnDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), Convert.ToInt32(objLogin_Information.LoginUserID), dtpSaleReturnDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpSaleReturnDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleReturnDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); 
                    btnSave_Top.Enabled = Convert.ToBoolean((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }
    }
}
